'use strict';
const $=id=>document.getElementById(id);
const cash=p=>(p/100).toLocaleString('en-IN',{style:'currency',currency:'INR'});
const tag=id=>'SG-'+String(id).padStart(5,'0');
const grams=i=>(i.mg/1000).toFixed(3)+' g';
const pending=new Map();
const bridge=window.chrome?.webview;
bridge?.addEventListener('message',({data:[id,text]})=>pending.get(id)?.(text));
async function send(op,a='',b=''){
  if(window.__TAURI__)return JSON.parse(await window.__TAURI__.core.invoke('request',{op,a:String(a),b}));
  if(!bridge)throw Error('Launch from the desktop app.');
  const id=crypto.randomUUID();
  const result=await new Promise((resolve,reject)=>{
    const timer=setTimeout(()=>{pending.delete(id);reject(Error('Check receipts before retrying.'))},10000);
    pending.set(id,text=>{clearTimeout(timer);pending.delete(id);resolve(text)});
    bridge.postMessage([id,op,String(a),b]);
  });
  return JSON.parse(result);
}
const notice=(text,error=false)=>{$('notice').textContent=text;$('notice').className=error?'error':''};
function el(kind,text='',cls=''){
  const node=document.createElement(kind);node.className=cls;node.textContent=text;return node;
}
function button(label,action){
  const n=el('button',label);n.onclick=action;return n;
}
let cart=[],page=1,receipt=null,image='',busy=false,request='';
function changeCart(next){
  if(busy)return;
  cart=next;request=crypto.randomUUID();draw();
}
function draw(){
  const target=$('lines');target.replaceChildren();
  if(!cart.length)target.append(el('p','Scan a tag or select a piece to begin.'));
  for(const item of cart){
    const row=el('div','','row line'),name=el('div',item.name);
    name.append(el('small',tag(item.id)+' · '+grams(item)));
    const remove=button('×',()=>changeCart(cart.filter(i=>i.id!==item.id)));
    remove.setAttribute('aria-label','Remove '+tag(item.id));
    row.append(name,el('b',cash(item.price)),remove);target.append(row);
  }
  $('total').textContent=cash(cart.reduce((sum,i)=>sum+i.price,0));
  $('sell').disabled=busy||!cart.length;
}
async function add(id){
  if(!Number.isInteger(id)||id<1||id>50000)return notice('Enter a valid tag from SG-00001 to SG-50000.',true);
  const i=await send('lookup',id);
  if(!i || i.sold)return notice('This piece is unavailable. Check receipts.',true);
  if(cart.some(p=>p.id===id))return notice('That tag is already in this sale.',true);
  if(cart.length>=40)return notice('Demo limit reached. Review this sale.',true);
  changeCart([...cart,i]);notice('Added '+tag(id));$('tag').focus();
}
async function shelf(){
  const start=page,items=await Promise.all(Array.from({length:6},(_,i)=>send('lookup',start+i)));
  if(start!==page)return;
  $('pieces').replaceChildren();
  for(const i of items){
    const piece=button('',()=>add(i.id));piece.disabled=!!i.sold;
    piece.append(el('small',tag(i.id)),el('b',i.name),el('span',grams(i)+' · 22K'),el('strong',i.sold?'Sold':cash(i.price)));
    $('pieces').append(piece);
  }
}
$('scan').onsubmit=e=>{e.preventDefault();const input=$('tag');const code=input.value.trim().replace(/^SG-?/i,'');input.value='';add(/^\d+$/.test(code)?Number(code):0)};
$('more').onclick=()=>{page=page>=49995?1:Math.min(page+6,49995);shelf()};
$('clear').onclick=()=>changeCart([]);
$('sell').onclick=()=>{
  $('question').textContent=cart.length+' piece(s) · '+$('total').textContent+'. This marks the sample stock sold.';
  $('confirm').showModal();
};
$('cancel').onclick=()=>$('confirm').close();
$('commit').onclick=async()=>{
  if(busy||!cart.length)return;
  busy=true;$('commit').disabled=true;
  try{
    receipt=await send('post',request,JSON.stringify(cart.map(i=>i.id)));
    cart=[];show('studio');notice('Demo receipt '+receipt.no+' saved. Review before printing.');
  }catch{notice('Sale unconfirmed. Check receipts before retrying. Your selection is preserved.',true)}
  finally{busy=false;$('commit').disabled=false;$('confirm').close();draw();shelf()}
};
async function historyList(){
  const list=await send('history');$('history').replaceChildren();
  if(!list.length)$('history').append(el('p','Your first demo receipt will appear here.'));
  for(const r of list){
    const row=el('div','','row line');
    row.append(el('div','#'+r.no+' · '+r.issued+' UTC'),el('b',cash(r.total)),button('Preview copy',()=>{receipt=r;show('studio')}));
    $('history').append(row);
  }
}
$('find').onsubmit=async e=>{
  e.preventDefault();const r=await send('receipt',$('number').value.trim());
  if(!r)return notice('Receipt not found.',true);
  receipt=r;show('studio');
};
const fields=['shop','layout','paper','accent','footer','weight','sign'];
const defaults={shop:'Aavya Jewels',layout:'Heritage',paper:'A4',accent:'#18574c',footer:'Thank you for choosing us.',weight:true,sign:true};
const sample={no:'Preview',lines:[{id:1,name:'Lotus pendant',mg:10000,price:6100000}],total:6100000};
const pageStyle=el('style');document.head.append(pageStyle);
function preview(){
  const sheet=$('sheet'),r=receipt||sample,narrow=$('paper').value==='80 mm';
  sheet.replaceChildren();sheet.className=$('layout').value+(narrow?' narrow':'');
  sheet.style.setProperty('--ink',$('accent').value);
  pageStyle.textContent=narrow?'@page{size:auto;margin:3mm}':'@page{size:'+($('paper').value==='A5'?'A5':'A4')+';margin:12mm}';
  $('previewTitle').textContent=receipt?'Receipt copy #'+r.no:'Sample preview';
  const brand=el('div','','brand');
  if(image){const logo=el('img');logo.src=image;logo.alt='Shop logo';brand.append(logo)}
  brand.append(el('h2',$('shop').value),el('small','SAMPLE · NOT A TAX INVOICE'));
  sheet.append(brand,el('p',receipt?'COPY #'+r.no+' · '+r.issued+' UTC':'Demo receipt'));
  for(const i of r.lines){
    const row=el('div','','row'),left=el('div',i.name);
    left.append(el('div',tag(i.id)+($('weight').checked?' · '+grams(i):'')));
    row.append(left,el('b',cash(i.price)));sheet.append(row);
  }
  const sum=el('div','','row');sum.append(el('strong','Cash total'),el('strong',cash(r.total)));sheet.append(sum);
  if($('sign').checked)sheet.append(el('p','Signature __________________'));
  sheet.append(el('p',$('footer').value));
}
$('logo').onchange=async e=>{
  const file=e.target.files[0];if(!file)return;
  try{
    if(!['image/jpeg','image/png'].includes(file.type)||file.size>1000000)throw Error();
    const bytes=new DataView(await file.arrayBuffer());
    let width=0,height=0;
    if(bytes.getUint32(0)===0x89504e47 && bytes.getUint32(4)===0x0d0a1a0a){
      width=bytes.getUint32(16);height=bytes.getUint32(20);
    }else if(bytes.getUint16(0)===0xffd8){
      for(let p=2;p+9<bytes.byteLength;){
        if(bytes.getUint8(p)!==255)break;
        const marker=bytes.getUint8(p+1),length=bytes.getUint16(p+2);
        if([192,193,194].includes(marker)){
          height=bytes.getUint16(p+5);width=bytes.getUint16(p+7);break;
        }
        if(length<2)break;
        p+=2+length;
      }
    }
    if(!width||!height||width>4096||height>4096||width*height>8000000)throw Error();
    const bitmap=await createImageBitmap(file);
    const scale=Math.min(1,480/bitmap.width,240/bitmap.height);
    const canvas=el('canvas');canvas.width=Math.max(1,Math.round(bitmap.width*scale));canvas.height=Math.max(1,Math.round(bitmap.height*scale));
    canvas.getContext('2d').drawImage(bitmap,0,0,canvas.width,canvas.height);bitmap.close();
    const encoded=canvas.toDataURL('image/png');
    if(encoded.length>450000)throw Error();
    image=encoded;preview();
  }catch{notice('Choose a smaller valid PNG or JPEG up to 1 MB.',true)}
};
$('remove').onclick=()=>{image='';$('logo').value='';preview()};
$('sample').onclick=()=>{receipt=null;preview()};
$('print').onclick=()=>window.print();
$('save').onclick=async()=>{
  const data={image};for(const k of fields)data[k]=$(k).type==='checkbox'?$(k).checked:$(k).value;
  await send('save',JSON.stringify(data));notice('Design saved locally.');
};
function show(id){
  for(const s of document.querySelectorAll('section'))s.hidden=s.id!==id;
  for(const n of document.querySelectorAll('nav button'))n.classList.toggle('active',n.dataset.tab===id);
  if(id==='studio')preview();
  if(id==='sales')historyList();
  if(id==='counter')$('tag').focus();
  window.scrollTo(0,0);
}
for(const n of document.querySelectorAll('nav button'))n.onclick=()=>show(n.dataset.tab);
window.addEventListener('unhandledrejection',()=>notice('Local request failed. Check receipts and restart the lab if necessary.',true));
async function init(){
  const data=await send('load')||defaults;
  for(const k of fields){
    const node=$(k);node[node.type==='checkbox'?'checked':'value']=data[k]??defaults[k];node.oninput=preview;
  }
  if(/^data:image\/png;base64,/.test(data.image))image=data.image;
  draw();await shelf();preview();
}
init().then(async()=>{
  if(!await send("mode"))return;
  await add(1);await add(1);
  if(cart.length!==1)throw Error();
  $("sell").click();
  await $("commit").onclick();
  if(receipt?.total!==6100000 || receipt.no!==100001 || !(await send("lookup",1)).sold)throw Error();
  $("shop").value="Lotus Demo";
  const badge=el("canvas");badge.width=160;badge.height=64;
  const ink=badge.getContext("2d");ink.fillStyle="#18574c";ink.fillRect(0,0,160,64);
  ink.fillStyle="#efd398";ink.font="bold 31px Georgia";ink.fillText("L   D",44,43);
  const logoFile=await new Promise(resolve=>badge.toBlob(resolve));
  await $("logo").onchange({target:{files:[logoFile]}});
  if(!image)throw Error();
  await $("save").onclick();
  if((await send("load")).shop!=="Lotus Demo")throw Error();
  receipt=await send("receipt",100001);
  preview();
  if(!$("sheet").textContent.includes("Lotus Demo") || (await send("history")).length!==1)throw Error();
  await $("sheet").querySelector("img").decode();
  await send("passed");
});