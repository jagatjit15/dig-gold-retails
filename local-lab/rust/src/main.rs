use rusqlite::{Connection,OptionalExtension};
use std::{sync::Mutex,time::Instant};
use serde_json::Value;

struct Db { conn:Connection, queries:Value }
impl Db {
 fn open(path:&std::path::Path)->Self {
    let conn=Connection::open(path).unwrap();
    conn.busy_timeout(std::time::Duration::from_secs(5)).unwrap();
    conn.execute_batch(include_str!("../../schema.sql")).unwrap();
    Self{conn,queries:serde_json::from_str(include_str!("../../queries.json")).unwrap()}
 }
 fn call(&self,op:&str,a:&str,b:&str)->rusqlite::Result<String>{
    let sql=|k:&str|self.queries[k].as_str().unwrap();
    let read=|q:&str,params:&[&dyn rusqlite::ToSql]|->rusqlite::Result<String>{
       Ok(self.conn.query_row(sql(q),params,|row| row.get(0)).optional()?.unwrap_or("null".into()))
    };
    match op {
     "post" if a.len()==36 && b.len()<512 => {self.conn.execute(sql(op),[a,b])?; read("result",&[&a])},
     "save" if a.len()<=500000 => {self.conn.execute(sql(op),[a])?;Ok("true".into())},
     "lookup"|"receipt"=>read(op,&[&a]),
     "history"|"load"=>read(op,&[]),
     _=>Err(rusqlite::Error::InvalidQuery)
    }
 }
}
#[tauri::command]
fn request(state:tauri::State<'_,Mutex<Db>>,op:String,a:String,b:String)->Result<String,String>{
 let smoke=std::env::args().any(|s|s=="--smoke");
 if op=="mode"{return Ok(smoke.to_string())}
 if smoke && op=="passed"{println!("PASS desktop checkout and receipt");std::process::exit(0);}
 state.lock().map_err(|_|"busy")?.call(&op,&a,&b).map_err(|_|"Request rejected".into())
}
fn main(){
 let base=std::path::PathBuf::from(std::env::var_os("LOCALAPPDATA").unwrap()).join("SwarnaLab").join("rust");
 std::fs::create_dir_all(&base).unwrap();
 if std::env::args().any(|s|s=="--bench"){
   let path=base.join(format!("bench-{}.db",std::process::id()));
   assert!(!path.exists());
   let start=Instant::now();
   let db=Db::open(&path);
   println!("seed_ms={}",start.elapsed().as_millis());
   for (op,n) in [("lookup",1000),("post",100)] {
     let mut times=vec![];
     for j in 1..=n{
       let id=(j*47).to_string();
       let key=format!("{:036}",j);
       let payload=format!("[{}]",id);
       let a=if op=="post"{&key}else{&id};
       let now=Instant::now();
       let result=db.call(op,a,&payload).unwrap();
       times.push(now.elapsed().as_micros());
       assert_ne!(result,"null");
       if op=="post" {assert_eq!(result,db.call(op,a,&payload).unwrap());}
     }
     times.sort();
     println!("{} p95_us={}",op,times[n*95/100-1]);
   }
   drop(db);
   std::fs::remove_file(path).unwrap();
   return;
 }
 let smoke=std::env::args().any(|s|s=="--smoke");
 let file=if smoke{std::path::PathBuf::from(":memory:")}else{base.join("demo.db")};
 tauri::Builder::default().manage(Mutex::new(Db::open(&file)))
    .setup(move |app|{
        use tauri::Manager;
        if !smoke {app.get_webview_window("main").unwrap().show()?;}
        Ok(())
    })
    .invoke_handler(tauri::generate_handler![request])
    .run(tauri::generate_context!()).expect("desktop startup failed");
}