using Microsoft.Data.Sqlite;
using System.Security.Cryptography;

namespace Swarna;
sealed partial class Shop
{
    const int MaxBytes=256*1024*1024;
    static readonly byte[] Magic="SWARNA01"u8.ToArray();

    public void Backup(string path){
        if(db==null||macKey==null)throw new Rule("Unlock your shop.");
        // The desktop dispatcher serializes writes. Also take a SQLite reserved lock.
        if(Scalar("PRAGMA quick_check")!="ok")throw new Rule("Integrity check failed.");
        Write("BEGIN IMMEDIATE");
        try{
            var salt=File.ReadAllBytes(Path.Combine(Data,"key.salt"));
            using var source=new FileStream(Path.Combine(Data,"ledger.db"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
            if(source.Length>MaxBytes)throw new Rule("Backup exceeds this release's size limit.");
            using var dest=new FileStream(path,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None);
            dest.Write(Magic);dest.Write(salt);source.CopyTo(dest);
            dest.Position=0;
            var signature=HMACSHA256.HashData(macKey,dest);
            dest.Write(signature);dest.Flush(true);
        }finally{Rollback();}
        Verify(path,null);
    }

    public void Verify(string path,string? passphrase){
        bool adopt=passphrase!=null;
        if(adopt && (Exists||Unlocked))throw new Rule("Restore requires an empty workspace.");
        if(!adopt && macKey==null)throw new Rule("Unlock your shop.");
        using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(input.Length<584 || input.Length>MaxBytes+72)throw new Rule("Invalid backup size.");
        var data=new byte[input.Length];input.ReadExactly(data);
        if(!data.AsSpan(0,8).SequenceEqual(Magic))throw new Rule("Unknown backup format.");
        var salt=data[8..40];
        var key=adopt?Derive(passphrase!,salt):null;
        try{
            var expected=HMACSHA256.HashData(key==null?macKey!:key[32..],data.AsSpan(0,data.Length-32));
            if(!CryptographicOperations.FixedTimeEquals(expected,data.AsSpan(data.Length-32)))
                throw new Rule("Backup verification failed. Check the file and passphrase.");
            if(!adopt)return;
            var tmp=Temp(root);
            try{
                File.WriteAllBytes(Path.Combine(tmp,"key.salt"),salt);
                using(var f=File.Create(Path.Combine(tmp,"ledger.db"))){f.Write(data.AsSpan(40,data.Length-72));f.Flush(true);}
                using(var c=Open(tmp,key!)){
                    using var cmd=c.CreateCommand();cmd.CommandText="PRAGMA integrity_check";
                    if((string?)cmd.ExecuteScalar()!="ok")throw new Rule("Backup database failed verification.");
                }
                Directory.Move(tmp,Data);
            }finally{if(Directory.Exists(tmp))Discard(tmp);}
        }finally{if(key!=null)CryptographicOperations.ZeroMemory(key);}
    }
}