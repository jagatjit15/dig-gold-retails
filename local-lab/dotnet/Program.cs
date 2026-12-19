global using System.IO;
using Microsoft.Data.Sqlite;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;
using System.Diagnostics;
using System.Text.Json;
using System.Reflection;

class Program {
    static string Resource(string name) {
        using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }
    static readonly Dictionary<string,string> Queries = JsonSerializer.Deserialize<Dictionary<string,string>>(Resource("queries"))!;
    static SqliteConnection Open(string path) {
        var db = new SqliteConnection(new SqliteConnectionStringBuilder {DataSource=path,Pooling=false}.ToString());
        db.Open();
        using var cmd=db.CreateCommand();
        cmd.CommandText=Resource("schema");
        cmd.ExecuteNonQuery();
        return db;
    }
    static string Request(SqliteConnection db,string op,string a="",string b=""){
        using var cmd=db.CreateCommand();
        if(!new[]{"post","save","lookup","receipt","history","load","result"}.Contains(op)
            || a.Length>500000 || b.Length>=512 || (op=="post" && a.Length!=36)) throw new ArgumentException();
        cmd.CommandText=Queries[op].Replace("?1","$a").Replace("?2","$b");
        if(cmd.CommandText.Contains("$a")) cmd.Parameters.AddWithValue("$a",a);
        if(cmd.CommandText.Contains("$b")) cmd.Parameters.AddWithValue("$b",b);
        if(op=="post" || op=="save"){
            cmd.ExecuteNonQuery();
            return op=="save" ? "true" : Request(db,"result",a);
        }
        return (string?)cmd.ExecuteScalar() ?? "null";
    }
    static void Bench(string dir){
        var path=Path.Combine(dir,$"bench-{Environment.ProcessId}.db");
        if(File.Exists(path)) throw new IOException();
        var t=Stopwatch.StartNew();
        using(var db=Open(path)){
            Console.WriteLine($"seed_ms={t.ElapsedMilliseconds}");
            foreach(var (op,n) in new[]{("lookup",1000),("post",100)}){
                var times=new List<long>();
                for(int j=1;j<=n;j++){
                    string id=(j*47).ToString(),key=j.ToString("D36"),payload="["+id+"]";
                    var a=op=="post"?key:id;
                    t.Restart();
                    var result=Request(db,op,a,payload);
                    times.Add((long)t.Elapsed.TotalMicroseconds);
                    if(result=="null" || (op=="post" && result!=Request(db,op,a,payload)))throw new Exception();
                }
                times.Sort();
                Console.WriteLine($"{op} p95_us={times[n*95/100-1]}");
            }
        }
        File.Delete(path);
    }
    [STAThread]
    static void Main(string[] args){
        var dir=Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SwarnaLab","dotnet")).FullName;
        if(args.Contains("--bench")){Bench(dir);return;}
        if(args.Contains("--vault-test")){Vault.Test();return;}
        if(args.Contains("--vault")){Vault.Run();return;}
        var smoke=args.Contains("--smoke");
        using var db=Open(smoke?":memory:":Path.Combine(dir,"demo.db"));
        ApplicationConfiguration.Initialize();
        var form=new Form{Width=1180,Height=800,MinimumSize=new Size(880,640),Text="Swarna · Local lab"};
        var view=new WebView2{Dock=DockStyle.Fill};
        if(smoke){form.ShowInTaskbar=false;form.Opacity=0;}
        form.Controls.Add(view);
        form.Shown+=async (_,_)=>{
            await view.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null,Path.Combine(dir,"webview")));
            var core=view.CoreWebView2;
            core.Settings.AreDevToolsEnabled=false;
            core.Settings.AreHostObjectsAllowed=false;
            core.NewWindowRequested+=(_,e)=>e.Handled=true;

            const string origin="https://swarnalab.invalid/";
            core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
            core.WebResourceRequested+=(_,e)=>{
                var asset=e.Request.Uri switch{
                    origin=>("index.html","text/html"),
                    origin+"style.css"=>("style.css","text/css"),
                    origin+"app.js"=>("app.js","text/javascript"),
                    _=>("","")
                };
                e.Response=asset.Item1=="" ? core.Environment.CreateWebResourceResponse(null,404,"Denied","") :
                    core.Environment.CreateWebResourceResponse(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(Resource(asset.Item1))),200,"OK","Content-Type: "+asset.Item2+"; charset=utf-8\r\nCache-Control: no-store");
            };
            core.NavigationStarting+=(_,e)=>e.Cancel=e.Uri!=origin;
            core.WebMessageReceived+=async (_,e)=>{
                if(e.Source!=origin)return;
                var data=JsonSerializer.Deserialize<string[]>(e.WebMessageAsJson);
                if(data is not [var id,var op,var a,var b])return;
                if(op=="mode"){core.PostWebMessageAsJson(JsonSerializer.Serialize(new[]{id,smoke?"true":"false"}));return;}
                if(smoke && op=="passed"){
                    var path=Path.Combine(dir,"sample-"+Guid.NewGuid()+".pdf");
                    bool printed=await core.PrintToPdfAsync(path);
                    Console.WriteLine("PASS desktop checkout and receipt. PDF "+printed+" "+path);
                    Environment.ExitCode=printed?0:1;
                    form.Close();return;
                }
                try{core.PostWebMessageAsJson(JsonSerializer.Serialize(new[]{id,Request(db,op,a,b)}));}
                catch(Exception){core.PostWebMessageAsJson(JsonSerializer.Serialize(new[]{id,"error"}));}
            };
            core.Navigate(origin);
        };
        Application.Run(form);
    }
}