'use strict';
const $=id=>document.getElementById(id);
const bridge=window.chrome.webview;
const pending=new Map();
bridge.addEventListener('message',({data:{id,result,error}})=>{
  const task=pending.get(id);if(!task)return;
  pending.delete(id);
  if(error)task.reject(Error(error));else task.resolve(result);
});
function send(op,data={}){
  const id=crypto.randomUUID();
  return new Promise((resolve,reject)=>{
    pending.set(id,{resolve,reject});
    bridge.postMessage({id,op,data});
  });
}
function el(kind,text='',cls=''){
  const n=document.createElement(kind);n.className=cls;n.textContent=text;return n;
}
function button(text,action){
  const b=el('button',text);b.type='button';b.onclick=action;return b;
}
const grams=mg=>(mg/1000).toFixed(3)+' g';
const cash=p=>(p/100).toLocaleString('en-IN',{style:'currency',currency:'INR'});
const notice=(text,error=false)=>{$('notice').textContent=text;$('notice').className=error?'error':''};
const values=keys=>Object.fromEntries(keys.map(k=>[k,$(k).value]));
let info,restore=false,cart=[],quote=null,image='',request=crypto.randomUUID(),revision=0,saving=false;
const fields=['layout','paper','accent','footer'];
const defaults={layout:'Heritage',paper:'A4',accent:'#18574c',footer:'Thank you for visiting.',sign:true,logo:''};
const pageStyle=el('style');document.head.append(pageStyle);
window.addEventListener('unhandledrejection',e=>notice(e.reason.message||'Request interrupted.',true));
function welcome(){
  const create=!info.exists&&!restore;
  $('entry').hidden=false;
  $('setup').hidden=$('repeat').hidden=!create;
  $('shop').required=$('owner').required=$('again').required=create;
  $('recover').hidden=info.exists;
  $('recover').textContent=restore?'Back to setup':'Restore an existing shop';
  $('welcome').textContent=create?'Set up your shop':restore?'Restore a backup':'Welcome back';
  $('eyebrow').textContent='SWARNA LOCAL  /  EARLY ACCESS';
  $('hint').textContent=create?'Use at least 14 characters. Keep your passphrase separately. It cannot be reset. Use test data only during early access.':restore?'Enter the original passphrase, then choose a .swarna backup. Restore only on the intended replacement computer.':'Your shop locks after five minutes without a command.';
  $('enter').textContent=create?'Create encrypted workspace':restore?'Choose backup':'Unlock shop';
  $('password').value=$('again').value=$('accessError').textContent='';
  $(create?'shop':'password').focus();
}
$('recover').onclick=()=>{restore=!restore;welcome()};
$('access').onsubmit=async e=>{
  e.preventDefault();
  if($('enter').disabled)return;
  $('enter').disabled=true;$('accessError').textContent='';
  try{
    const password=$('password').value;
    if(restore){
      if(await send('restore',{password})){
        restore=false;info=await send('status');welcome();
        $('hint').textContent='Backup verified. Unlock and reconcile before using this copy.';
      }
      return;
    }
    if(!info.exists && password!==$('again').value)throw Error('Passphrases do not match.');
    await send(info.exists?'unlock':'setup',{...values(['shop','owner']),password});
    $('access').reset();
    await refresh();
    const design={...defaults,...info.design};
    for(const k of fields)$(k).value=design[k];
    $('sign').checked=design.sign;image=design.logo;
    $('entry').hidden=true;$('workspace').hidden=false;
    notice('Early access · Test data only. Quotations do not issue invoices or sell stock.');
    show('stock');await list();await draw();
  }catch(err){$('accessError').textContent=err.message}
  finally{$('password').value=$('again').value='';$('enter').disabled=false}
};
$('lock').onclick=async()=>{await send('lock');location.reload()};
$('backup').onclick=async()=>{
  if(await send('backup'))notice('Encrypted backup written and verified. Keep it on a separate drive.');
};
async function refresh(){
  info=await send('home');
  $('identity').textContent=info.shop+'   /   '+info.owner;
  $('stats').textContent=info.count+(info.count==='1'?' PIECE':' PIECES')+' · '+grams(Number(info.net))+' NET';
}
function show(id){
  for(const s of document.querySelectorAll('section'))s.hidden=s.id!==id;
  for(const n of document.querySelectorAll('nav button'))n.classList.toggle('active',n.dataset.tab===id);
  document.body.classList.toggle('printable',id==='studio'&&!!quote);
  if(id==='studio')preview();
  if(id==='quotes')historyList();
  if(id==='stock')$('search').focus();
  window.scrollTo(0,0);
}
for(const n of document.querySelectorAll('nav button'))n.onclick=()=>show(n.dataset.tab);
$('new').onclick=()=>{$('intakeError').textContent='';$('intake').showModal()};
$('cancel').onclick=()=>$('intake').close();
$('add').onsubmit=async e=>{
  e.preventDefault();$('receive').disabled=true;
  try{
    await send('add',values(['tag','name','purity','gross','stone']));
    $('add').reset();$('intake').close();$('search').value='';
    await refresh();await list();notice('Piece received and recorded in inventory.');
  }catch(err){$('intakeError').textContent=err.message}
  finally{$('receive').disabled=false}
};
function row(item,action){
  const r=el('div','','line row'),name=el('div',item.name);
  name.append(el('small',item.tag+' · '+item.purity+' · '+grams(item.gross-item.stone)+' net'));
  r.append(name,action);return r;
}
function pick(item){
  if(cart.some(i=>i.tag===item.tag))return notice('Already in the quote.',true);
  if(cart.length && cart[0].purity!==item.purity)return notice('Start a separate quote for this purity.',true);
  if(cart.length===30)return notice('Up to 30 pieces per quote.',true);
  cart.push(item);draw();
}
async function list(scan=false){
  const search=$('search').value.trim();
  const items=await send('list',{search});
  $('items').replaceChildren();$('found').textContent=items.length+' SHOWN · NEWEST FIRST';
  if(!items.length)$('items').append(el('p',search?'No matching tags or pieces.':'Receive your first piece to start a quotation.'));
  for(const i of items)$('items').append(row(i,button('+ Quote',()=>pick(i))));
  if(scan){
    const exact=items.find(i=>i.tag===search.toUpperCase());
    if(exact){pick(exact);$('search').select()}
  }
}
$('searchForm').onsubmit=e=>{e.preventDefault();list(true)};
$('reset').onclick=()=>{$('search').value='';list()};
function payload(){return {...values(['rate','making']),request,tags:cart.map(i=>i.tag)}}
async function recalculate(){
  request=crypto.randomUUID();const current=++revision;
  $('total').textContent='—';$('saveQuote').disabled=true;
  if(!cart.length||!$('rate').value)return;
  try{
    const result=await send('preview',payload());
    if(current!==revision)return;
    $('total').textContent=cash(result.total);$('saveQuote').disabled=saving;
  }catch(err){if(current===revision)notice(err.message,true)}
}
function draw(){
  $('selection').replaceChildren();
  if(!cart.length)$('selection').append(el('p','Add a piece to calculate its price.'));
  $('basis').textContent=(cart[0]?.purity||'Gold')+' rate / g (₹)';
  for(const i of cart)$('selection').append(row(i,button('Remove',()=>{
    cart=cart.filter(x=>x!==i);if(!cart.length)$('rate').value='';draw();
  })));
  return recalculate();
}
$('rate').oninput=$('making').oninput=recalculate;
$('clear').onclick=()=>{cart=[];$('rate').value='';draw()};
$('saveQuote').onclick=async()=>{
  if(saving)return;
  saving=true;$('stock').inert=true;
  try{
    quote=await send('save',payload());
    cart=[];$('rate').value='';await draw();
    await refresh();show('studio');notice('Quotation saved. Review the design before printing.');
  }finally{saving=false;$('stock').inert=false}
};
async function read(no){
  quote=await send('read',{no:String(no)});show('studio');
}
function historyList(){
  $('history').replaceChildren();
  if(!info.recent.length)$('history').append(el('p','Saved quotations will appear here.'));
  for(const r of info.recent){
    const line=el('div','','line row');
    line.append(el('div','Q-'+r.no+' · '+r.date+' UTC'),el('b',cash(r.total)),button('Open',()=>read(r.no)));
    $('history').append(line);
  }
}
$('find').onsubmit=e=>{e.preventDefault();read($('number').value)};
function preview(){
  const sheet=$('sheet'),narrow=$('paper').value==='80 mm';
  sheet.replaceChildren();sheet.className=$('layout').value+(narrow?' narrow':'');
  sheet.style.setProperty('--ink',$('accent').value);
  pageStyle.textContent=narrow?'@page{size:auto;margin:3mm}':'@page{size:'+($('paper').value==='A5'?'A5':'A4')+';margin:12mm}';
  $('print').disabled=!quote;
  const brand=el('div','','brand');
  if(image){const logo=el('img');logo.src=image;logo.alt='Shop logo';brand.append(logo)}
  brand.append(el('h2',info.shop),el('small','QUOTATION · NOT A TAX INVOICE'));
  sheet.append(brand);
  if(quote){
    const q=quote.quote;
    sheet.append(el('p','Q-'+quote.no+' · '+quote.date+' UTC'));
    sheet.append(el('p',q.lines[0].purity+' · '+cash(q.rate)+'/g + making '+cash(q.making)+'/g'));
    for(const i of q.lines){
      const r=el('div','','row'),left=el('div',i.name);
      left.append(el('div',i.tag+' · '+grams(i.mg)+' net'));
      r.append(left,el('b',cash(i.amount)));sheet.append(r);
    }
    const total=el('div','','row');total.append(el('strong','Estimate'),el('strong',cash(q.total)));sheet.append(total);
    sheet.append(el('p','Stone charges and tax excluded. No payment taken.'));
  }else sheet.append(el('p','Save or open a quotation to print it here.'));
  if($('sign').checked)sheet.append(el('p','Signature __________________'));
  sheet.append(el('p',$('footer').value));
}
for(const k of [...fields,'sign'])$(k).oninput=preview;
$('save').onclick=async()=>{
  await send('design',{...values(fields),logo:image,sign:$('sign').checked});
  notice('Print design saved locally.');
};
$('print').onclick=()=>{if(quote)window.print()};
$('remove').onclick=()=>{image='';$('logo').value='';preview()};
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
async function start(){
  info=await send('status');if(info.open)await send('lock');welcome();
  if(!await send('mode'))return;
  try{
    const capture=async op=>{await new Promise(resolve=>setTimeout(resolve,220));await send(op)};
    await capture('startView');
    $('shop').value='Lotus Workshop';$('owner').value='Test Owner';
    const password=crypto.randomUUID();
    $('password').value=$('again').value=password;
    await $('access').onsubmit({preventDefault(){}});
    if($('workspace').hidden)throw Error('setup '+$('accessError').textContent);
    $('new').click();$('tag').value='SG-01';$('name').value='Pendant';
    $('gross').value='12.500';$('stone').value='2.500';
    await $('add').onsubmit({preventDefault(){}});
    if($('intake').open)throw Error('intake '+$('intakeError').textContent);
    $('search').value='SG-01';await list(true);
    $('rate').value='6000';$('making').value='100';await recalculate();
    await capture('stockView');
    await $('saveQuote').onclick();
    const c=el('canvas');c.width=110;c.height=56;
    const ctx=c.getContext('2d');
    ctx.fillStyle='#18574c';ctx.fillRect(0,0,110,56);
    ctx.fillStyle='#efd398';ctx.font='bold 28px Georgia';ctx.fillText('LW',28,37);
    const file=await new Promise(resolve=>c.toBlob(resolve));
    await $('logo').onchange({target:{files:[file]}});
    $('footer').value='Synthetic quotation';
    await $('save').onclick();
    await read(1);
    await $('sheet').querySelector('img').decode();
    await capture('printView');
    if(quote.quote.total!==6100000||!$('sheet').textContent.includes('Synthetic quotation'))throw Error('preview');
    await send('finish');
  }catch(err){await send('failed',{message:err.message})}
}
start();
