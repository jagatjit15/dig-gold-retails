using System.Security.Cryptography;
namespace Swarna;

static class Checks
{
    static void Require(bool value){if(!value)throw new Exception("Assertion failed.");}
    static void Denied(Action action){
        try{action();}catch(Rule){return;}
        throw new Exception("Expected request rejection.");
    }
    public static void Run(string root){
        using var shop=new Shop(root);
        object Call(string op,object payload)=>shop.Call(op,JsonSerializer.SerializeToElement(payload));
        var pass=Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        var piece=new{tag="A1",name="Lotus",purity="22K",gross="12.500",stone="2.500"};
        Denied(()=>Call("add",piece));
        shop.Setup("Test Shop","Owner",pass);
        Call("add",piece);
        Denied(()=>Call("add",piece));
        Denied(()=>Call("add",piece with {tag="A2",gross="1.000"}));
        Denied(()=>Call("add",piece with {tag="A2",gross="10.1234"}));
        Call("add",piece with {tag="B1",purity="18K"});
        var q=new{tags=new[]{"A1"},rate="6000",making="100",request=Guid.NewGuid().ToString()};
        Denied(()=>Call("save",q with {tags=new[]{"A1","B1"}}));
        var saved=(JsonElement)Call("save",q);
        Require(saved.GetProperty("quote").GetProperty("total").GetInt64()==6100000);
        Require(saved.ToString()==Call("save",q).ToString());
        Denied(()=>Call("save",q with {rate="8000"}));
        var archive=Path.Combine(root,"check.swarna");
        shop.Backup(archive);
        shop.Dispose();
        Denied(()=>Call("list",new{search=""}));
        using(var test=new Shop(root)){Denied(()=>test.Unlock(pass+"X"));}
        shop.Unlock(pass);
        Require(saved.ToString()==Call("read",new{no="1"}).ToString());
        var second=Directory.CreateDirectory(Path.Combine(root,"spare")).FullName;
        using var spare=new Shop(second);
        Denied(()=>spare.Verify(archive,"incorrect password"));
        var bytes=File.ReadAllBytes(archive);
        bytes[100]^=1;
        var corrupt=archive+".bad";
        File.WriteAllBytes(corrupt,bytes);
        Denied(()=>spare.Verify(corrupt,pass));
        Require(!spare.Exists);
        spare.Verify(archive,pass);
        Denied(()=>spare.Verify(archive,pass));
        spare.Unlock(pass);
        Require(saved.ToString()==spare.Call("read",JsonSerializer.SerializeToElement(new{no="1"})).ToString());
    }
}