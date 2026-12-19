global using System.IO;
global using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Konscious.Security.Cryptography;

namespace Swarna;

sealed class Rule(string message) : Exception(message);
sealed partial class Shop(string root) : IDisposable
{
    SqliteConnection? db;
    string Data => Path.Combine(root,"shop");
    public bool Exists => Directory.Exists(Data);
    public bool Unlocked => db != null;
    int failures;
    long retryAfter;
    byte[]? macKey;
    public void Dispose()
    {
        db?.Dispose();
        db=null;
        if(macKey!=null) CryptographicOperations.ZeroMemory(macKey);
        macKey=null;
    }

    static byte[] Derive(string password,byte[] salt)
    {
        if(password.Length<14 || password.Length>128 || password.Trim().Length<14)
            throw new Rule("Use a passphrase of 14 to 128 characters.");
        byte[] bytes=Encoding.UTF8.GetBytes(password);
        try {
            using var argon=new Argon2id(bytes){Salt=salt,MemorySize=65536,Iterations=3,DegreeOfParallelism=2};
            return argon.GetBytes(64);
        } finally {CryptographicOperations.ZeroMemory(bytes);}
    }

    static SqliteConnection Open(string dir,byte[] key,bool create=false)
    {
        var conn=new SqliteConnection(new SqliteConnectionStringBuilder{
            DataSource=Path.Combine(dir,"ledger.db"),Password=Convert.ToHexString(key.AsSpan(0,32)),
            Pooling=false,Mode=create?SqliteOpenMode.ReadWriteCreate:SqliteOpenMode.ReadWrite
        }.ToString());
        try{
            conn.Open();
            using var cmd=conn.CreateCommand();
            cmd.CommandText="PRAGMA temp_store=MEMORY;PRAGMA foreign_keys=ON;PRAGMA synchronous=FULL;PRAGMA journal_mode=DELETE;PRAGMA trusted_schema=OFF;";
            cmd.ExecuteNonQuery();
            if(!create){
                cmd.CommandText="SELECT version FROM shop";
                if((long?)cmd.ExecuteScalar()!=1)throw new Rule("Incompatible shop version.");
            }
            return conn;
        }catch{conn.Dispose();throw;}
    }

    static string Temp(string root) => Directory.CreateDirectory(Path.Combine(root,"staging-"+Guid.NewGuid().ToString("N"))).FullName;
    static void Discard(string path){
        foreach(string name in new[]{"ledger.db","ledger.db-journal","key.salt"})
            File.Delete(Path.Combine(path,name));
        Directory.Delete(path);
    }
    public void Setup(string name,string owner,string password)
    {
        if(Exists || Unlocked)throw new Rule("Shop already exists.");
        name=Clean(name,60);owner=Clean(owner,40);
        var salt=RandomNumberGenerator.GetBytes(32);
        var key=Derive(password,salt);
        var tmp=Temp(root);
        try{
            File.WriteAllBytes(Path.Combine(tmp,"key.salt"),salt);
            using(var c=Open(tmp,key,true)){
                using var cmd=c.CreateCommand();
                cmd.CommandText="""
                    CREATE TABLE shop(version INTEGER, name TEXT, owner TEXT, design TEXT);
                    INSERT INTO shop VALUES(1,$name,$owner,'{}');
                    CREATE TABLE piece(tag TEXT PRIMARY KEY, name TEXT NOT NULL, purity TEXT, gross INTEGER, stone INTEGER,
                      CHECK(gross>stone AND stone>=0));
                    CREATE TABLE event(seq INTEGER PRIMARY KEY, kind TEXT, subject TEXT, at TEXT DEFAULT CURRENT_TIMESTAMP);
                    CREATE TABLE quote(no INTEGER PRIMARY KEY, request TEXT UNIQUE, intent TEXT, snapshot TEXT, at TEXT DEFAULT CURRENT_TIMESTAMP);
                    INSERT INTO event(kind,subject) VALUES('created','shop');
                    """;
                cmd.Parameters.AddWithValue("$name",name);
                cmd.Parameters.AddWithValue("$owner",owner);
                cmd.ExecuteNonQuery();
            }
            // Refuse to adopt a plaintext SQLite file even if the provider silently ignores Password.
            using(var f=File.OpenRead(Path.Combine(tmp,"ledger.db"))){
                Span<byte> header=stackalloc byte[16];f.ReadExactly(header);
                if(header.SequenceEqual("SQLite format 3\0"u8))throw new Rule("Encrypted storage unavailable.");
            }
            using(var check=Open(tmp,key)){}
            Directory.Move(tmp,Data);
            db=Open(Data,key);
            macKey=key[32..];
        }finally{
            CryptographicOperations.ZeroMemory(key);
            if(Directory.Exists(tmp))Discard(tmp);
        }
    }

    public void Unlock(string password){
        if(Unlocked || !Exists)throw new Rule("Check shop status.");
        if(Environment.TickCount64<retryAfter)throw new Rule("Please wait before trying again.");
        var key=Derive(password,File.ReadAllBytes(Path.Combine(Data,"key.salt")));
        try{
            db=Open(Data,key);
            macKey=key[32..];
            failures=0;
        }catch(SqliteException){
            retryAfter=Environment.TickCount64+Math.Min(60000,1000L<<Math.Min(6,failures++));
            throw new Rule("Unable to unlock. Check your passphrase and shop files.");
        }finally{CryptographicOperations.ZeroMemory(key);}
    }

    SqliteCommand Command(string sql,params object[] values){
        var c=(db??throw new Rule("Unlock your shop.")).CreateCommand();
        c.CommandText=sql;
        for(int i=0;i<values.Length;i++)c.Parameters.AddWithValue("$"+i,values[i]);
        return c;
    }
    string Scalar(string sql,params object[] values){
        using var c=Command(sql,values);
        return c.ExecuteScalar()?.ToString()??"";
    }
    void Write(string sql,params object[] values){
        using var c=Command(sql,values);c.ExecuteNonQuery();
    }
    static string Clean(string s,int length){
        s=s.Trim();
        if(s.Length<1 || s.Length>length || s.Any(char.IsControl))throw new Rule("Check the required text fields.");
        return s;
    }
    static long Units(string raw,int digits,long max){
        if(!Regex.IsMatch(raw,@"^[0-9]{1,8}(\.[0-9]{1,"+digits+@"})?\z",RegexOptions.CultureInvariant))
            throw new Rule($"Enter a positive number with at most {digits} decimal places.");
        decimal scaled=decimal.Parse(raw,CultureInfo.InvariantCulture)*(digits==3?1000:100);
        if(scaled>max)throw new Rule("Amount is outside the accepted range.");
        return (long)scaled;
    }
    static string Tag(string raw){
        var tag=raw.Trim().ToUpperInvariant();
        if(!Regex.IsMatch(tag,@"^[A-Z0-9][A-Z0-9_-]{0,31}\z"))throw new Rule("Use letters, numbers, hyphens or underscores in a tag.");
        return tag;
    }
    static string Field(JsonElement p,string k)=>p.GetProperty(k).GetString()??"";
    public object Call(string op,JsonElement p){
        string Get(string k)=>Field(p,k);
        if(op=="status")return new{exists=Exists,open=Unlocked};
        if(op=="lock"){Dispose();return true;}
        if(op=="setup"){Setup(Get("shop"),Get("owner"),Get("password"));return true;}
        if(op=="unlock"){Unlock(Get("password"));return true;}
        if(!Unlocked)throw new Rule("Unlock your shop.");
        switch(op){
            case "home":
                return new{
                    shop=Scalar("SELECT name FROM shop"),owner=Scalar("SELECT owner FROM shop"),
                    count=Scalar("SELECT count(*) FROM piece"),net=Scalar("SELECT coalesce(sum(gross-stone),0) FROM piece"),
                    design=JsonSerializer.Deserialize<JsonElement>(Scalar("SELECT design FROM shop")),
                    recent=JsonSerializer.Deserialize<JsonElement>(Scalar("""
                        SELECT json_group_array(json_object('no',no,'date',at,'total',json_extract(snapshot,'$.total')))
                        FROM (SELECT * FROM quote ORDER BY no DESC LIMIT 25)
                        """))
                };
            case "list":
                return JsonSerializer.Deserialize<JsonElement>(Scalar("""
                    SELECT json_group_array(json_object('tag',tag,'name',name,'purity',purity,'gross',gross,'stone',stone))
                    FROM (SELECT * FROM piece WHERE instr(upper(tag),upper($0)) OR instr(upper(name),upper($0))
                    ORDER BY tag=upper($0) DESC,rowid DESC LIMIT 60)
                    """,Get("search").Trim()));
            case "add":{
                var tag=Tag(Get("tag"));var name=Clean(Get("name"),70);
                var purity=Get("purity");
                if(purity is not ("22K" or "18K" or "24K"))throw new Rule("Select a supported purity.");
                long gross=Units(Get("gross"),3,10000000),stone=Units(Get("stone"),3,10000000);
                if(gross<=stone)throw new Rule("Gross weight must exceed stone weight.");
                try{
                    Write("BEGIN IMMEDIATE");
                    Write("INSERT INTO piece VALUES($0,$1,$2,$3,$4)",tag,name,purity,gross,stone);
                    Write("INSERT INTO event(kind,subject) VALUES('intake',$0)",tag);
                    Write("COMMIT");return true;
                }catch(SqliteException e) when(e.SqliteErrorCode==19){
                    Write("ROLLBACK");throw new Rule("This tag is already in stock.");
                }catch{Rollback();throw;}
            }
            case "design":{
                var layout=Get("layout");var paper=Get("paper");var accent=Get("accent");var logo=Get("logo");
                if(layout is not ("Heritage" or "Minimal" or "Classic") || paper is not ("A4" or "A5" or "80 mm")
                    || !Regex.IsMatch(accent,@"^#[a-fA-F0-9]{6}\z") || Get("footer").Length>110 ||
                    logo.Length>450000 || logo!="" && !logo.StartsWith("data:image/png;base64,iVBORw0KGgo",StringComparison.Ordinal))
                    throw new Rule("Check logo and design options.");
                var design=new{layout,paper,accent,logo,footer=Get("footer"),sign=p.GetProperty("sign").GetBoolean()};
                Write("UPDATE shop SET design=$0",JsonSerializer.Serialize(design));return design;
            }
            case "preview":case "save":return Quote(p,op=="save");
            case "read":return Read(Get("no"));
            default:throw new Rule("Unsupported command.");
        }
    }
    void Rollback(){try{Write("ROLLBACK");}catch(SqliteException){}}
    object Read(string no){
        var json=Scalar("SELECT json_object('no',no,'date',at,'quote',json(snapshot)) FROM quote WHERE no=$0",no);
        if(json=="")throw new Rule("Quote not found.");
        return JsonSerializer.Deserialize<JsonElement>(json);
    }
    object Quote(JsonElement p,bool save){
        string[] tags=p.GetProperty("tags").EnumerateArray().Select(x=>Tag(x.GetString()!)).ToArray();
        if(tags.Length is <1 or >30 || tags.Distinct().Count()!=tags.Length)throw new Rule("Choose 1 to 30 different tags.");
        long rate=Units(Field(p,"rate"),2,100000000),making=Units(Field(p,"making"),2,100000000);
        if(rate==0)throw new Rule("Enter a rate per gram.");
        var request=Guid.Parse(Field(p,"request")).ToString();
        var intent=JsonSerializer.Serialize(new{tags,rate,making});
        var lines=new List<object>();long total=0;string? basis=null;
        if(save)Write("BEGIN IMMEDIATE");
        try{
            if(save && Scalar("SELECT intent FROM quote WHERE request=$0",request) is {Length:>0} existing){
                if(intent!=existing)throw new Rule("Quote request changed. Start again.");
                var result=Read(Scalar("SELECT no FROM quote WHERE request=$0",request));
                Write("COMMIT");return result;
            }
            foreach(var tag in tags){
                using var cmd=Command("SELECT name,purity,gross-stone FROM piece WHERE tag=$0",tag);
                using var r=cmd.ExecuteReader();
                if(!r.Read())throw new Rule("Unknown tag.");
                var name=r.GetString(0);var purity=r.GetString(1);var mg=r.GetInt64(2);
                basis??=purity;
                if(basis!=purity)throw new Rule("Use a separate quote for each purity.");
                long metal=checked((mg*rate+500)/1000),labour=checked((mg*making+500)/1000);
                long amount=checked(metal+labour);total=checked(total+amount);
                lines.Add(new{tag,name,purity,mg,metal,labour,amount});
            }
            var quote=new{lines,rate,making,total};
            if(!save)return quote;
            Write("INSERT INTO quote(request,intent,snapshot) VALUES($0,$1,$2)",request,intent,JsonSerializer.Serialize(quote));
            var no=Scalar("SELECT last_insert_rowid()");
            Write("INSERT INTO event(kind,subject) VALUES('quote',$0)",no);
            var saved=Read(no);Write("COMMIT");return saved;
        }catch{if(save)Rollback();throw;}
    }
}
