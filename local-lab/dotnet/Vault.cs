using System.Security.Cryptography;
using Microsoft.Data.Sqlite;

static class Vault {
    const int Limit=64*1024*1024;
    static byte[] Transform(byte[] input,string password,bool seal){
        if(password.Length<14 || input.Length>Limit+44 || (!seal && input.Length<44)) throw new ArgumentException();
        byte[] result=new byte[seal?input.Length+44:input.Length-44];
        byte[] frame=seal?result:input;
        if(seal)RandomNumberGenerator.Fill(frame.AsSpan(0,28));
        byte[] key=Rfc2898DeriveBytes.Pbkdf2(password,frame.AsSpan(0,16),600000,HashAlgorithmName.SHA256,32);
        try{
            using var aes=new AesGcm(key,16);
            var nonce=frame.AsSpan(16,12);
            var tag=frame.AsSpan(28,16);
            if(seal)aes.Encrypt(nonce,input,result.AsSpan(44),tag);
            else aes.Decrypt(nonce,input.AsSpan(44),tag,result);
            return result;
        }finally{CryptographicOperations.ZeroMemory(key);}
    }
    static byte[] Read(string path,bool seal){
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None);
        if(file.Length>Limit+(seal?0:44))throw new IOException();
        if(seal && new[]{ "-wal","-journal" }.Any(s=>File.Exists(path+s)))throw new IOException("Close the lab and checkpoint first.");
        byte[] bytes=new byte[file.Length];
        file.ReadExactly(bytes);
        if(seal && !bytes.AsSpan().StartsWith("SQLite format 3\0"u8))throw new InvalidDataException();
        return bytes;
    }
    static void Write(string path,byte[] bytes){
        using var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);
        file.Write(bytes);file.Flush(true);
    }
    static string Secret(){
        var pass="";
        for(;;){
            var k=Console.ReadKey(true);
            if(k.Key==ConsoleKey.Enter)return pass;
            if(k.Key==ConsoleKey.Backspace){if(pass.Length>0)pass=pass[..^1];}
            else if(!char.IsControl(k.KeyChar))pass+=k.KeyChar;
        }
    }
    public static void Run(){
        Console.WriteLine("Closed lab only. B to back up, R to restore into a NEW isolated file");
        var action=Console.ReadLine();
        if(action!="B" && action!="R")return;
        bool seal=action=="B";
        Console.WriteLine("Source full path");var src=Console.ReadLine()!;
        Console.WriteLine("New destination full path");var dest=Console.ReadLine()!;
        Console.WriteLine("Recovery passphrase (14+ characters, hidden)");var pass=Secret();
        if(seal){Console.WriteLine("Repeat passphrase");if(pass!=Secret())return;}
        try{
            var bytes=Read(src,seal);
            var result=Transform(bytes,pass,seal);
            Write(dest,result);
            if(seal && !Transform(Read(dest,false),pass,false).SequenceEqual(bytes))throw new IOException();
            Console.WriteLine("Written. Reconcile the restored copy before use.");
        }catch(Exception){Console.WriteLine("Failed. Check key, closed database, file size and unused destination. Preserve the original.");Environment.ExitCode=1;}
    }
    public static void Test(){
        var dir=Directory.CreateTempSubdirectory();
        var src=Path.Combine(dir.FullName,"test.db");
        var key=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        using(var db=new SqliteConnection($"Data Source={src};Pooling=False")){
            db.Open();using var cmd=db.CreateCommand();cmd.CommandText="CREATE TABLE test(n); INSERT INTO test VALUES(93)";cmd.ExecuteNonQuery();
        }
        var bytes=Read(src,true);
        var frame=Transform(bytes,key,true);
        Write(src+".backup",frame);
        Write(src+".copy",Transform(Read(src+".backup",false),key,false));
        using(var db=new SqliteConnection($"Data Source={src}.copy;Pooling=False;Mode=ReadOnly")){
            db.Open();using var cmd=db.CreateCommand();cmd.CommandText="SELECT n FROM test";if((long)cmd.ExecuteScalar()! !=93)throw new Exception();
        }
        try{Transform(frame,key+"!",false);throw new Exception();}catch(AuthenticationTagMismatchException){}
        frame[^1]^=1;
        try{Transform(frame,key,false);throw new Exception();}catch(AuthenticationTagMismatchException){}
        foreach(var suffix in new[]{"",".backup",".copy"})File.Delete(src+suffix);
        dir.Delete();
        Console.WriteLine("PASS encrypted restore, wrong key, tamper");
    }
}