using System.Reflection;
using System.Text;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using SystemEvents=Microsoft.Win32.SystemEvents;
using SessionSwitchEventArgs=Microsoft.Win32.SessionSwitchEventArgs;
using SessionSwitchReason=Microsoft.Win32.SessionSwitchReason;

namespace Swarna;
static class Program
{
    static string Assets(string name){
        using var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream(name)!);
        return reader.ReadToEnd();
    }
    const string Origin="https://local.swarna.invalid/";
    [STAThread]
    static int Main(string[] args){
        ApplicationConfiguration.Initialize();
        bool test=args.Contains("--test"),smoke=args.Contains("--smoke");
        var root=test||smoke?Directory.CreateTempSubdirectory("swarna-").FullName:
            Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SwarnaLocal")).FullName;
        try{
            using var instance=new FileStream(Path.Combine(root,"instance.lock"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            if(test){Checks.Run(root);Console.WriteLine("PASS storage, quote, access and restore");return 0;}
            using var shop=new Shop(root);
            using var form=new Form{Text="Swarna  /  Local",MinimumSize=new Size(900,650),Size=new Size(1240,850),StartPosition=FormStartPosition.CenterScreen};
            using var view=new WebView2{Dock=DockStyle.Fill};
            if(smoke){form.Opacity=0;form.ShowInTaskbar=false;}
            form.Controls.Add(view);
            long last=Environment.TickCount64;
            int exit=smoke?2:0;
            bool busy=false;
            void Lock(){
                shop.Dispose();
                if(view.CoreWebView2!=null)view.CoreWebView2.Reload();
            }
            using var timer=new System.Windows.Forms.Timer{Interval=1000};
            timer.Tick+=(_,_)=>{if(shop.Unlocked && Environment.TickCount64-last>300000)Lock();};
            timer.Start();
            void OnSwitch(object sender,SessionSwitchEventArgs e){
                if(e.Reason==SessionSwitchReason.SessionLock && form.IsHandleCreated)form.BeginInvoke(Lock);
            }
            SystemEvents.SessionSwitch+=OnSwitch;
            form.Shown+=async (_,_)=>{
              try{
                await view.EnsureCoreWebView2Async(await CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"webview")));
                var core=view.CoreWebView2;
                var settings=core.Settings;
                settings.AreDevToolsEnabled=false;
                settings.AreHostObjectsAllowed=false;
                settings.IsGeneralAutofillEnabled=false;
                settings.IsPasswordAutosaveEnabled=false;
                settings.AreDefaultContextMenusEnabled=false;
                core.PermissionRequested+=(_,e)=>e.State=CoreWebView2PermissionState.Deny;
                core.NewWindowRequested+=(_,e)=>e.Handled=true;
                core.NavigationStarting+=(_,e)=>e.Cancel=e.Uri!=Origin;
                core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
                core.WebResourceRequested+=(_,e)=>{
                    var asset=e.Request.Uri switch{
                        Origin=>("index.html","text/html"),
                        Origin+"style.css"=>("style.css","text/css"),
                        Origin+"app.js"=>("app.js","text/javascript"),
                        _=>("","")
                    };
                    e.Response=asset.Item1==""?core.Environment.CreateWebResourceResponse(null,404,"Denied",""):
                        core.Environment.CreateWebResourceResponse(new MemoryStream(Encoding.UTF8.GetBytes(Assets(asset.Item1))),200,"OK",
                            "Content-Type: "+asset.Item2+"; charset=utf-8\r\nCache-Control: no-store");
                };
                core.WebMessageReceived+=async (_,e)=>{
                    if(e.Source!=Origin || e.WebMessageAsJson.Length>600000)return;
                    string id="";
                    try{
                        using var msg=JsonDocument.Parse(e.WebMessageAsJson);
                        var req=msg.RootElement;
                        id=req.GetProperty("id").GetString()!;
                        var op=req.GetProperty("op").GetString()!;
                        var p=req.GetProperty("data");
                        if(smoke && op is "startView" or "stockView" or "printView"){
                            using var output=File.Create(Path.Combine(root,op+".png"));
                            await core.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,output);
                            core.PostWebMessageAsJson(JsonSerializer.Serialize(new{id,result=true}));
                            return;
                        }
                        if(smoke && op=="finish"){
                            bool printed=await core.PrintToPdfAsync(Path.Combine(root,"quote.pdf"));
                            Console.WriteLine("PDF "+Path.Combine(root,"quote.pdf"));
                            exit=printed?0:1;form.Close();return;
                        }
                        if(smoke && op=="failed"){Console.WriteLine(p.ToString());exit=3;form.Close();return;}
                        if(busy)throw new Rule("Finish the current operation first.");
                        if(shop.Unlocked && Environment.TickCount64-last>300000){Lock();return;}
                        last=Environment.TickCount64;
                        object result;
                        if(op=="mode")result=smoke;
                        else if(op=="backup"||op=="restore"){
                            if(op=="backup"&&!shop.Unlocked || op=="restore"&&shop.Exists)throw new Rule("Unavailable in this workspace.");
                            busy=true;
                            try{
                                using FileDialog picker=op=="backup"?
                                    new SaveFileDialog{FileName=$"Swarna-{DateTime.Now:yyyyMMdd-HHmmss}.swarna"}:
                                    new OpenFileDialog();
                                picker.Filter="Swarna backup|*.swarna";
                                if(picker.ShowDialog(form)!=DialogResult.OK)result=false;
                                else{
                                    if(op=="backup")shop.Backup(picker.FileName);
                                    else shop.Verify(picker.FileName,p.GetProperty("password").GetString()!);
                                    result=true;
                                }
                            }finally{busy=false;}
                        }else result=shop.Call(op,p);
                        core.PostWebMessageAsJson(JsonSerializer.Serialize(new{id,result}));
                    }catch(Exception ex){
                        string error=ex is Rule?ex.Message:"Operation failed. Check the input, file access and available storage.";
                        core.PostWebMessageAsJson(JsonSerializer.Serialize(new{id,error}));
                    }
                };
                core.Navigate(Origin);
              }catch{
                if(!smoke)MessageBox.Show("Unable to start. Check Microsoft Edge WebView2 and the local profile.");
                exit=1;form.Close();
              }
            };
            Application.Run(form);
            SystemEvents.SessionSwitch-=OnSwitch;
            return exit;
        }catch(Exception ex){
            if(smoke||test)Console.Error.WriteLine(ex);
            else MessageBox.Show("Unable to open this workspace. Close any other Swarna Local window and check local storage.");
            return 1;
        }
    }
}
