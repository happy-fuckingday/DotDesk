(()=>{
 if(window.__dotStyle)return;
 window.__dotStyle=true;
 const style=document.createElement('style');
 style.textContent=`
 html.pet-compact,html.pet-compact body { background:transparent!important; color-scheme:dark!important; }
 .pet-compact body * { visibility:hidden!important }
 .pet-compact [data-pet-shell],.pet-compact [data-pet-controls] * { transform:none!important;filter:none!important;perspective:none!important;contain:none!important;clip-path:none!important }
 .pet-compact [data-pet-editor],.pet-compact [data-pet-editor] *,
 .pet-compact [data-pet-add],.pet-compact [data-pet-send] { visibility:visible!important }
 .pet-compact [data-pet-editor] { position:fixed!important;inset:auto 51px 7px 47px!important;margin:0!important;padding:6px 1px!important;box-sizing:border-box!important;min-height:34px!important;height:var(--pet-height,34px)!important;max-height:122px!important;width:auto!important;max-width:none!important;outline:none!important;border:0!important;box-shadow:none!important;background:transparent!important;z-index:2147483645!important;overflow-y:auto!important;overflow-x:hidden!important;caret-color:white!important;font:15px/22px 'Microsoft YaHei UI',sans-serif!important;color:#fafafa!important;-webkit-text-fill-color:#fafafa!important;scrollbar-width:none!important; }
 .pet-compact [data-pet-editor] * {font:inherit!important;color:inherit!important;margin:0!important;padding:0!important;white-space:pre-wrap!important;}
 .pet-compact [data-pet-editor] ::before,.pet-compact [data-pet-editor]::before { content:none!important }
 .pet-compact [data-pet-editor]::placeholder {color:transparent!important;-webkit-text-fill-color:transparent!important}
 .pet-compact [data-pet-editor][data-empty]::before {content:'给 Dot 发消息'!important;pointer-events:none!important;color:#939393!important;-webkit-text-fill-color:#939393!important;position:fixed!important;bottom:7px!important;left:48px!important;line-height:34px!important;font-weight:400!important}
 .pet-compact [data-pet-add],.pet-compact [data-pet-send] { position:fixed!important;bottom:9px!important;top:auto!important;padding:0!important;margin:0!important;display:grid!important;place-items:center!important;width:30px!important;height:30px!important;min-width:30px!important;min-height:30px!important;border:0!important;border-radius:50%!important;z-index:2147483646!important;opacity:1!important;box-shadow:none!important }
 .pet-compact [data-pet-add] {left:9px!important;right:auto!important;background:#292929!important;}
 .pet-compact [data-pet-send] {right:9px!important;left:auto!important;background:#3478e5!important;}
 .pet-compact [data-pet-send]:disabled,.pet-compact [data-pet-send][aria-disabled=true] {background:#223759!important;color:#8192ad!important}
 .pet-compact [data-pet-add]::after,.pet-compact [data-pet-send]::after {content:''!important;display:block!important;position:absolute!important;inset:0!important;background:center/18px 18px no-repeat!important;pointer-events:none!important}
 .pet-compact [data-pet-add]::after {background-image:url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 20 20'%3E%3Cpath stroke='white' stroke-width='1.5' stroke-linecap='round' d='M2.5 10h15M10 2.5v15'/%3E%3C/svg%3E")!important}
 .pet-compact [data-pet-send]::after {background-image:url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 20 20'%3E%3Cpath stroke='white' fill='none' stroke-width='1.7' stroke-linecap='round' stroke-linejoin='round' d='M10 17V3M3.5 9.5L10 3l6.5 6.5'/%3E%3C/svg%3E")!important}
 .pet-compact [data-pet-send]:disabled::after{opacity:.42!important}
 .pet-compact [data-pet-add]:hover,.pet-compact [data-pet-send]:enabled:hover{filter:brightness(1.24)!important}
 `;
 style.textContent+=' .pet-compact [data-pet-send], .pet-compact [data-pet-add]{font-size:0!important;line-height:0!important;color:transparent!important} .pet-compact [data-pet-add] *, .pet-compact [data-pet-send] *{visibility:hidden!important}';
 style.textContent+=`
 html.pet-compact,html.pet-compact body{overflow:hidden!important;max-width:100vw!important;max-height:100vh!important}
 .pet-compact *,html.pet-compact{scrollbar-width:none!important}
 .pet-compact *::-webkit-scrollbar,html.pet-compact::-webkit-scrollbar{display:none!important}
 .pet-compact [data-pet-shell]{opacity:1!important;pointer-events:auto!important;will-change:auto!important;backdrop-filter:none!important}
 .pet-compact [data-pet-controls]{display:contents!important}
 html.pet-compact body [data-pet-editor]{display:block!important;visibility:visible!important;opacity:1!important;white-space:pre-wrap!important;overflow-wrap:anywhere!important;outline:none!important;pointer-events:auto!important;transform:none!important;resize:none!important}
 html.pet-compact body [data-pet-editor] *{visibility:visible!important;opacity:1!important;color:#fafafa!important;-webkit-text-fill-color:#fafafa!important}
 .pet-compact [data-pet-editor][data-empty]::after{content:''!important;display:none!important}
 .pet-compact [data-pet-add],.pet-compact [data-pet-send]:enabled{pointer-events:auto!important}
 html.pet-compact body [data-pet-editor]:not([data-pet-long]){overflow-y:hidden!important;scroll-padding:0!important;}
 html.pet-compact body [data-pet-editor][data-pet-long]{overflow-y:auto!important;overscroll-behavior:contain!important;}
 html.pet-compact body [data-pet-editor]{min-height:0!important;max-height:var(--pet-height,34px)!important;height:var(--pet-height,34px)!important;box-sizing:border-box!important;field-sizing:fixed!important;text-indent:0!important;transition:none!important}
 html.pet-compact body [data-pet-editor] :is(p,div){min-height:0!important;max-height:none!important;height:auto!important;overflow:visible!important;line-height:22px!important;margin:0!important;padding:0!important}
 html.pet-compact body [data-pet-editor]::after, html.pet-compact body [data-pet-editor] :is(p,div)::after{content:none!important;display:none!important}
 `;
 style.textContent+='.pet-compact [data-pet-add],.pet-compact [data-pet-add] *{visibility:hidden!important;pointer-events:none!important}';
 document.head.append(style);
 const post=x=>window.chrome.webview.postMessage(x), root=document.documentElement;
 let editor,plus,send,ready=false,compact=false;
 const label=b=>b.ariaLabel||b.title||b.innerText||'';
 const buttons=()=>Array.from(document.querySelectorAll('button')).filter(b=>b.offsetWidth>0);
 const empty=()=>{if(editor)editor.toggleAttribute('data-empty',!(editor.value??editor.textContent??'').replace(/[\u200b\u2060]/g,'').trim())};
 const mark=(el,key)=>{if(!el)return;el.setAttribute('data-pet-'+key,'');for(let a=el.parentElement;a&&a!==document.body;a=a.parentElement)a.setAttribute('data-pet-shell','')};
 const update=()=>{
   if(location.pathname!==window.__dotPath)return;
   if(ready&&editor.isConnected&&send.isConnected&&plus.isConnected)return;
   const items=buttons();
   const ed=Array.from(document.querySelectorAll('[contenteditable=true],textarea')).find(e=>e.offsetWidth>0&&e.getBoundingClientRect().bottom>innerHeight/2);
   const go=items.find(b=>/^(发送|发送消息|send|send message|send prompt)$/i.test(label(b).trim()));
   const add=items.find(b=>/添加文件|添加附件|添加照片|add files|attach|add photo|add more/i.test(label(b)));
   if(!ed||!go||!add)return;
   editor=ed;send=go;plus=add;
   let common=ed.parentElement;
   while(common&&!(common.contains(go)&&common.contains(add)))common=common.parentElement;
   if(common&&common.offsetHeight<innerHeight*.56){
     for(const el of [ed,go,add])for(let p=el.parentElement;p&&p!==common.parentElement;p=p.parentElement)p.setAttribute('data-pet-controls','');
   }
   mark(editor,'editor');mark(send,'send');mark(plus,'add');
   empty();root.classList.toggle('pet-compact',compact);
   if(!ready){ready=true;post('ready')}
 };
 window.__dotPath=location.pathname;
 let inputSize=0;
 let file=null, sending=false, previewUrl='', picker, previewPanel, uploadHint, guard, localSend;
 const home=()=>location.pathname===window.__dotPath;
 let fileCopy=null;
 function showFile(f,copy=false){
   if(!compact||!home()||sending||!f)return;
   if(started){uploadHint.textContent='请先点 × 移除已添加的附件';return}
   if(f.size>20*1024*1024||!f.size){post("sizeError");return}
   if(previewUrl)URL.revokeObjectURL(previewUrl);
   file=f;post('attached');
   // Clipboard-backed files can expire as soon as the clipboard changes.
   fileCopy=copy?f.arrayBuffer().then(bytes=>new File([bytes],f.name,{type:f.type,lastModified:f.lastModified})).catch(()=>null):Promise.resolve(f);
   const thumb=previewPanel.querySelector('img');
   thumb.hidden=!/^image\/(png|jpeg|webp|gif|bmp)$/i.test(f.type);
   if(!thumb.hidden){previewUrl=URL.createObjectURL(f);thumb.src=previewUrl}
   previewPanel.querySelector('b').textContent=f.name;
   uploadHint.textContent='仅本地预览 · '+Math.ceil(f.size/1024)+' KB';
   previewPanel.hidden=false;localSend.hidden=false;inputSize=0;resizeEditor();
 }
 function clearFile(){
   file=null;fileCopy=null;picker=null;sending=started=uncertain=confirmAgain=false;post('detached');
   if(previewUrl)URL.revokeObjectURL(previewUrl);
   previewUrl='';previewPanel.hidden=localSend.hidden=true;
   previewPanel.querySelector('img').removeAttribute('src');
   previewPanel.querySelector('button').disabled=false;
   localSend.disabled=false;inputSize=0;resizeEditor();
 }
 window.petPaste=f=>showFile(f,true);
 function previewControls(){
   guard=document.createElement('div');
   guard.style.cssText='position:fixed!important;left:0!important;right:0!important;bottom:0!important;z-index:2147483647!important;height:0!important;visibility:visible!important';
   const shadow=guard.attachShadow({mode:'closed'});
   shadow.innerHTML=`<style>
   *{box-sizing:border-box;color:#fff;font:13px "Microsoft YaHei UI",sans-serif}
   [hidden]{display:none!important}button{cursor:pointer;border:0;background:#343434;width:30px;height:30px;border-radius:50%;font-size:20px;padding:0;line-height:28px}
   button:hover{background:#505050}button:disabled{opacity:.55;cursor:default}
   #add,#send{position:absolute;bottom:9px;left:9px;display:grid;place-items:center}
   #add::before,#send::before{content:"";width:18px;height:18px;background:center/18px 18px no-repeat}
   #add::before{background-image:url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 20 20'%3E%3Cpath stroke='white' stroke-width='1.5' stroke-linecap='round' d='M2.5 10h15M10 2.5v15'/%3E%3C/svg%3E")}
   #send::before{background-image:url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 20 20'%3E%3Cpath stroke='white' fill='none' stroke-width='1.7' stroke-linecap='round' stroke-linejoin='round' d='M10 17V3M3.5 9.5L10 3l6.5 6.5'/%3E%3C/svg%3E")}
   #send{left:auto;right:9px;background:#3478e5}
   section{position:absolute;inset:auto 8px 48px;display:flex;align-items:center;gap:10px;background:#2c2c2c;border-radius:14px;height:70px;padding:7px 10px}
   img{width:64px;height:56px;object-fit:contain;border-radius:7px;background:#202020}div{min-width:0;flex:1}
   b,small{display:block;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}small{font-size:12px;color:#c0c4cb;margin-top:4px}
   </style><button id="add" aria-label="选择本地文件" title="添加文件 · Ctrl+V 粘贴截图"></button>
   <section hidden><img hidden alt="图片预览"><div><b></b><small></small></div><button title="取消附件" aria-label="取消附件">×</button></section>
   <button hidden id="send" title="发送附件及文字" aria-label="发送附件及文字"></button>`;
   previewPanel=shadow.querySelector('section');uploadHint=shadow.querySelector('small');
   localSend=shadow.querySelector('#send');
   shadow.querySelector('#add').onclick=e=>{
     if(!e.isTrusted||!home()||!compact||sending)return;
     picker=document.createElement('input');picker.type='file';
     picker.onchange=()=>showFile(picker.files[0]);picker.click();
   };
   previewPanel.querySelector('button').onclick=cancelFile;
   localSend.onclick=e=>{if(e.isTrusted)sendAttachment()};
   guard.hidden=!compact;document.body.append(guard);
   if(location.protocol==='data:'||location.href==='about:blank'){
     window.petFixture=async()=>{
       const f=new File(['sample'],'demo.txt',{type:'text/plain'});
       let received=0,submits=0,copied=false;
       const onPaste=e=>{
         received++;e.preventDefault();
         const remove=document.createElement('button');remove.setAttribute('aria-label','移除附件');
         copied=e.clipboardData.files[0].size===f.size&&e.clipboardData.files[0]!==f;
         setTimeout(()=>{document.body.append(remove);editor.textContent='修改后的草稿'},6800);
         send.addEventListener('click',()=>{submits++;remove.remove()},{once:true});
       };
       editor.addEventListener('paste',onPaste);
       showFile(f);
       const center=el=>el.getBoundingClientRect().top+el.getBoundingClientRect().height/2;
       const local=file===f&&!localSend.hidden&&!previewPanel.hidden&&inputSize===126&&
         Math.abs(center(localSend)-center(editor))<1&&Math.abs(center(shadow.querySelector('#add'))-center(editor))<1;
       previewPanel.querySelector('button').click();
       if(!local||file||received||!previewPanel.hidden){post('fixtureFail');return}
       window.petPaste(f);await sendAttachment();
       if(submits||!copied||!file||sending||localSend.disabled||received!==1||!uploadHint.textContent.includes('草稿有变化')){post('fixtureFail');return}
       await sendAttachment();
       editor.removeEventListener('paste',onPaste);
       post(!file&&received===1&&submits===1?'fixtureOk':'fixtureFail');
     };
   }
 }
 let started=false,uncertain=false,confirmAgain=false,sendingClick=false;
 const pause=ms=>new Promise(resolve=>setTimeout(resolve,ms));
 const draftText=()=>clean(editor?.value??editor?.innerText);
 function evidence(){
   const controls=Array.from(document.querySelectorAll('button,[role=button]')).filter(n=>
     !n.closest('article,[role=article],nav,aside,header,[role=dialog]')&&n!==send&&n!==plus);
   const remove=controls.filter(b=>/移除|删除附件|删除文件|删除图片|删除图像|remove|delete attachment/i.test(label(b)));
   const busy=!!document.querySelector('[data-pet-controls] [role=progressbar],[data-pet-controls] [aria-busy=true]');
   return {remove,busy};
 }
 function setBusy(value){
   sending=value;
   localSend.disabled=value;
   previewPanel.querySelector('button').disabled=value;
 }
 async function cancelFile(){
   if(sending||!file)return;
   if(!started){clearFile();editor.focus();return}
   const item=file;
   setBusy(true);
   try{
     const {remove}=evidence();
     if(remove.length===1&&home())remove[0].click();
     for(let i=0;i<12&&evidence().remove.length;i++)await pause(120);
     if(item!==file)return;
     if(evidence().remove.length){uploadHint.textContent='移除失败，请右键重连';return}
     clearFile();editor.focus();
   }finally{if(item===file)setBusy(false)}
 }
 function stageFile(item){
   const data=new DataTransfer();data.items.add(item);
   const action=new ClipboardEvent('paste',{bubbles:true,cancelable:true,clipboardData:data});
   editor.focus();editor.dispatchEvent(action);
   return {data,handled:action.defaultPrevented};
 }
 function fallbackFile(item,data){
   const input=Array.from(document.querySelectorAll('input[type=file]')).find(n=>!n.disabled&&(!n.accept||n.accept.split(',').some(part=>{
       const type=part.trim().toLowerCase();
       return type==='*/*'||type==='*'||type===item.type||type.startsWith('.')&&item.name.toLowerCase().endsWith(type)||type.endsWith('/*')&&item.type.startsWith(type.slice(0,-1));
   })));
   if(input){input.files=data.files;input.dispatchEvent(new Event('change',{bubbles:true}))}
   else editor.dispatchEvent(new DragEvent('drop',{dataTransfer:data,bubbles:true,cancelable:true}));
 }
 async function sendAttachment(){
   if(!file||sending||!compact||!home()||!ready)return;
   update();
   if(!editor?.isConnected||!send?.isConnected){uploadHint.textContent='连接未就绪，请稍后再点发送';return}
   if(uncertain&&!confirmAgain){confirmAgain=true;uploadHint.textContent='核对未送达后，再点一次重发';return}
   if(!started&&evidence().remove.length){uploadHint.textContent='有其他附件，请先核对私聊';return}
   const item=file;
   const originalDraft=draftText();
   const active=()=>file===item&&compact&&home();
   setBusy(true);confirmAgain=false;uncertain=false;
   let submitted=false;
   try{
     uploadHint.textContent='正在准备附件…';
     if(!evidence().remove.length){
       const staged=await fileCopy;
       if(!active()){uploadHint.textContent='已暂停 · 点箭头继续';return}
       if(!staged){uploadHint.textContent='图片读取失败，请重新粘贴';return}
       started=true;
       const {data,handled}=stageFile(staged);
       if(!handled&&!evidence().remove.length){
         await pause(800);
         if(!active()){uploadHint.textContent='已暂停 · 点箭头继续';return}
         if(!evidence().remove.length&&!evidence().busy)fallbackFile(staged,data);
       }
     }
     const start=Date.now();
     let stable=0,observed=false;
     while(Date.now()-start<120000){
       await pause(250);
       if(!active()){uploadHint.textContent='已暂停 · 点箭头继续';return}
       update();
       const info=evidence(),elapsed=Date.now()-start;
       if(info.remove.length>1){uploadHint.textContent='存在多个附件，请右键重连';return}
       observed=observed||info.remove.length===1;
       const enabled=send?.isConnected&&!send.disabled&&send.getAttribute('aria-disabled')!=='true';
       stable=info.remove.length===1&&!info.busy&&enabled?stable+1:0;
       uploadHint.textContent=(observed?'正在上传':'等待私聊接收')+' · '+Math.ceil(elapsed/1000)+' 秒';
       if(stable>=3)break;
       if(!info.remove.length&&!info.busy&&elapsed>(observed?12000:30000)){
         uploadHint.textContent='未添加成功 · 点箭头重试';return;
       }
     }
     if(stable<3){uploadHint.textContent='上传超时 · 点箭头重试';return}
     if(!active()||!editor.isConnected||draftText()!==originalDraft){
       uploadHint.textContent='草稿有变化 · 确认后再点发送';return;
     }
     uploadHint.textContent='正在发送…';
     const messages=()=>document.querySelectorAll('article,[role=article]');
     const before=messages(),old=before[before.length-1];
     submitted=true;sendingClick=true;
     try{send.click()}finally{sendingClick=false}
     const when=Date.now();
     while(Date.now()-when<30000){
       await pause(200);
       if(!home()||item!==file)return;
       update();
       const a=messages(),removed=!evidence().remove.length;
       const newMessage=a.length&&a[a.length-1]!==old;
       const emptied=editor?.isConnected&&!draftText();
       if(removed&&(newMessage&&(emptied||draftText()!==originalDraft)||originalDraft&&emptied&&Date.now()-when>1200)){
         clearFile();outgoing='';
         if(emptied)post('reply');
         settle=0;latest();return;
       }
       if(!removed&&Date.now()-when>5000&&draftText()===originalDraft&&send?.isConnected&&!send.disabled&&!newMessage)break;
     }
     uncertain=true;uploadHint.textContent='未收到回执，请先核对私聊';
   }catch(err){
     uncertain=submitted;
     uploadHint.textContent=submitted?'未收到回执，请先核对私聊':'未能添加 · 点箭头重试';
   }finally{
     if(item===file)setBusy(false);
   }
 }
 window.addEventListener('pointerdown',e=>{
    if(compact&&plus?.contains(e.target)){e.preventDefault();e.stopImmediatePropagation()}
 },true);
 window.addEventListener('click',e=>{
    if(compact&&plus?.contains(e.target)){e.preventDefault();e.stopImmediatePropagation()}
 },true);
 window.addEventListener('paste',e=>{
    if(!compact||!e.isTrusted||!e.clipboardData?.files.length)return;
    e.preventDefault();e.stopImmediatePropagation();window.petPaste(e.clipboardData.files[0]);
 },true);
 window.addEventListener('drop',e=>{if(compact&&e.isTrusted){e.preventDefault();e.stopImmediatePropagation();showFile(e.dataTransfer?.files[0])}},true);
 window.addEventListener('submit',e=>{
    if(file&&compact&&!sendingClick){e.preventDefault();e.stopImmediatePropagation()}
 },true);
 window.addEventListener('keydown',e=>{
    if(file&&compact&&e.key==='Enter'&&!e.shiftKey&&!e.isComposing){e.preventDefault();e.stopImmediatePropagation()}
 },true);
 window.addEventListener('click',e=>{
    if(file&&compact&&send?.contains(e.target)&&!sendingClick){e.preventDefault();e.stopImmediatePropagation()}
 },true);

 const compactProps={position:'fixed',inset:'auto 51px 7px 47px',width:'auto','max-width':'none',
   'min-width':'0',display:'block','min-height':'34px','max-height':'var(--pet-height,34px)',
   height:'var(--pet-height,34px)',overflow:'hidden auto',padding:'6px 1px',margin:'0',
   'box-sizing':'border-box','align-content':'start','white-space':'pre-wrap','overflow-wrap':'anywhere',
   'line-height':'22px','field-sizing':'fixed','content-visibility':'visible'};
 let compactOwner=null,savedStyles=new Map(),measureBox=null;
 function styleEditor(el){
   if(compactOwner!==el){
     restoreEditor();
     compactOwner=el;
     for(const k of Object.keys(compactProps))savedStyles.set(k,[el.style.getPropertyValue(k),el.style.getPropertyPriority(k)]);
   }
   for(const [k,v] of Object.entries(compactProps)){
     if(el.style.getPropertyValue(k)!==v||el.style.getPropertyPriority(k)!=='important')el.style.setProperty(k,v,'important');
   }
 }
 function restoreEditor(){
   if(compactOwner)for(const [key,[value,priority]] of savedStyles){
     if(compactOwner.style.getPropertyValue(key)===compactProps[key]){
       if(value)compactOwner.style.setProperty(key,value,priority);else compactOwner.style.removeProperty(key);
     }
   }
   savedStyles.clear();compactOwner=null;
 }
 function measureRows(el){
   if(!measureBox){
     measureBox=document.createElement('div');measureBox.setAttribute('aria-hidden','true');
     measureBox.style.cssText='position:fixed!important;inset:0 auto auto -10000px!important;visibility:hidden!important;pointer-events:none!important;display:block!important;height:auto!important;max-height:none!important;min-height:0!important;box-sizing:border-box!important;padding:6px 1px!important;margin:0!important;border:0!important;line-height:22px!important;white-space:pre-wrap!important;overflow-wrap:anywhere!important;contain:layout style paint!important;overflow:hidden!important';
     root.append(measureBox); // Outside the body observer; never measures by resizing the live input.
   }
   const style=getComputedStyle(el);
   measureBox.style.setProperty('font-family',style.fontFamily,'important');
   measureBox.style.setProperty('font-size',style.fontSize,'important');
   measureBox.style.setProperty('font-weight',style.fontWeight,'important');
   measureBox.style.setProperty('width',el.clientWidth+'px','important');
   const nodes=[];
   function copyText(n){
     if(n.nodeType===Node.TEXT_NODE){nodes.push(n.data);return;}
     if(n.nodeType!==Node.ELEMENT_NODE)return;
     if(n.nodeName==='BR'){nodes.push('\n');return;}
     const block=/^(P|DIV|LI|PRE|BLOCKQUOTE|H[1-6])$/.test(n.nodeName);
     if(block&&nodes.length&&nodes.at(-1)!=='\n')nodes.push('\n');
     n.childNodes.forEach(copyText);
     if(block&&n.nextSibling&&nodes.at(-1)!=='\n')nodes.push('\n');
   }
   if(el.isContentEditable)el.childNodes.forEach(copyText);else nodes.push(el.value??'');
   const raw=nodes.join('');
   measureBox.textContent=raw+(raw.endsWith('\n')?'\u200b':'');
   if(raw==='\n'&&el.isContentEditable&&!el.textContent)return 1;
   return Math.max(1,Math.round((measureBox.scrollHeight-12)/22));
 }
 function resizeEditor(followCaret=false){
   if(!compact||!editor?.isConnected)return;
   const top=editor.scrollTop;
   const line=22, padding=12;
   styleEditor(editor);
   const rows=measureRows(editor);
   const h=padding+line*Math.min(rows,5);
   root.style.setProperty('--pet-height',h+'px');
   editor.toggleAttribute('data-pet-long',rows>5);
   editor.scrollTop=rows<=5?0:top;
   if(followCaret===true&&rows>5){
     if(editor.isContentEditable){
       const sel=window.getSelection();
       if(sel?.isCollapsed&&sel.rangeCount&&editor.contains(sel.anchorNode)){
         const range=sel.getRangeAt(0).cloneRange();
         let end=sel.anchorOffset===(sel.anchorNode.nodeType===Node.TEXT_NODE?sel.anchorNode.length:sel.anchorNode.childNodes.length);
         for(let n=sel.anchorNode;end&&n!==editor;n=n.parentNode)end=!n.nextSibling;
         if(end){editor.scrollTop=editor.scrollHeight;}
         else {
         if(sel.anchorNode.nodeType===Node.TEXT_NODE&&sel.anchorOffset>0)range.setStart(sel.anchorNode,sel.anchorOffset-1);
         const caret=range.getBoundingClientRect();
         const box=editor.getBoundingClientRect();
         if(caret.height&&caret.bottom>box.bottom-5)editor.scrollTop+=caret.bottom-box.bottom+6;
         else if(caret.height&&caret.top<box.top+4)editor.scrollTop-=box.top+5-caret.top;
         }
       }
     }else if(editor.selectionEnd===editor.value.length){
       editor.scrollTop=editor.scrollHeight;
     }
   }
   const total=14+h+(file?78:0);
   if(previewPanel)previewPanel.style.bottom=(14+h)+'px';
   if(total!==inputSize){inputSize=total;post('height:'+total)}
 }
 window.petMode=small=>{if(small){update();if(!ready||!editor?.isConnected||!plus?.isConnected||!send?.isConnected)return false;}if(!small)restoreEditor();compact=small;if(!guard)previewControls();guard.hidden=!small;root.classList.toggle('pet-compact',compact&&ready);if(ready&&small){editor.focus({preventScroll:true});empty();inputSize=0;resizeEditor();requestAnimationFrame(resizeEditor);setTimeout(resizeEditor,200)}return root.classList.contains('pet-compact')};
 window.petWrite=s=>{
    if(!ready||!editor.isConnected||!compact||location.pathname!==window.__dotPath)return false;
    editor.focus();
    if(editor.isContentEditable){
      const sel=window.getSelection(),range=document.createRange();
      range.selectNodeContents(editor);range.collapse(false);sel.removeAllRanges();sel.addRange(range);
    }else if(editor.setSelectionRange)editor.setSelectionRange(editor.value.length,editor.value.length);
    document.execCommand('insertText',false,s);empty();resizeEditor(true);
    return (editor.value||editor.innerText||'').includes(s);
 };
 const clean=s=>(s||'').replace(/\r\n?/g,'\n').replace(/[^\S\n]+/g,' ').replace(/[\u200b\u2060]/g,'').replace(/ *\n */g,'\n').replace(/\n{3,}/g,'\n\n').trim();
 let recent='',outgoing='',lastAnswer='',lastAsk='',sentAt=0,queued=0,settle=0;
 const paint=document.createElement('canvas').getContext('2d',{willReadFrequently:true});
 const swatches=new Map();
 function rgba(s){
   if(swatches.has(s))return swatches.get(s);
   paint.clearRect(0,0,1,1);paint.fillStyle=s;paint.fillRect(0,0,1,1);
   const rgb=paint.getImageData(0,0,1,1).data;
   swatches.set(s,rgb);return rgb;
 }
 function card(a,b,state='waiting'){
   const next=JSON.stringify([clean(a)||'Dot',clean(b)||'等待回复',state]);
   if(next!==recent){recent=next;post('card:'+next)}
 }
 function latest(){
   if(!ready||location.pathname!==window.__dotPath)return;
   if(Date.now()<settle)return;
   let ask='',answer='',busy='';
   // Only the latest pair of rendered message bubbles is needed.
   const messages=document.querySelectorAll('article,[role=article]');
   let newest=null, consecutive=false, previous='',answerNode;
   for(let i=messages.length-1;i>=0;i--){
     const msg=messages[i];
     const head=msg.querySelector('h1,h2,h3,h4,h5,h6,[role=heading]');
     const who=clean(head?.textContent||msg.getAttribute('aria-label'));
     const fromBot=who===window.dotDeskName;
     if(!fromBot&&!/^(你|你说|You)$/i.test(who))continue;
     if(!newest)newest=msg;
     const copy=msg.cloneNode(true);
     copy.querySelector('h1,h2,h3,h4,h5,h6,[role=heading]')?.remove();
     copy.querySelectorAll('button,svg,time,[role=button],[aria-label="消息操作"],[aria-label="Message actions"],[aria-hidden=true]').forEach(e=>e.remove());
     copy.querySelectorAll('p,li,pre,br,tr,h1,h2,h3,h4').forEach(e=>e.after('\n'));
     const text=clean(copy.textContent).replace(/\s+(已送达|已读|Delivered|Read)$/i,"")||(msg.querySelector('img')?'[图片]':'');
     if(!text)continue;
     if(!fromBot){ask=text;break}
     if(!answer){answer=text;answerNode=msg}else{consecutive=true;previous=text;break}
   }
   if(!compact&&newest&&newest.getBoundingClientRect().bottom>innerHeight)newest.scrollIntoView({block:'end',behavior:'instant'});
   if(!ask&&!answer){
   if(compact)return;
   const all=document.querySelectorAll('div,article,section,li,[data-message-author-role]');
   const rows=[];
   let feed=null;
   for(let i=0;i<all.length;i++){
     const n=all[i];
     if(n.clientHeight<100||n.scrollHeight<=n.clientHeight+2||n.offsetWidth<innerWidth*.6)continue;
     const cs=getComputedStyle(n);
     if(!/auto|scroll/.test(cs.overflowY))continue;
     if(n.contains(editor))continue;
     feed=n;
     const y=cs.flexDirection==='column-reverse'?0:n.scrollHeight-n.clientHeight;
     if(Math.abs(n.scrollTop-y)>2){n.scrollTop=y;queueLatest()}
   }
   for(let i=all.length-1;i>=0&&i>all.length-1600;i--){
     const n=all[i];
     if(n.contains(editor)||editor.contains(n)||n.closest('button,nav,header,form,aside,[role=dialog],[role=menu]'))continue;
     if(n.offsetHeight<16||n.offsetWidth<22)continue;
     const css=getComputedStyle(n), role=n.getAttribute('data-message-author-role');
     const [r,g,b,a]=rgba(css.backgroundColor);
     if(!role&&(a<18||Math.max(parseFloat(css.borderTopLeftRadius),parseFloat(css.borderTopRightRadius))<8||n.offsetWidth>innerWidth*.91))continue;
     if(n.querySelector('textarea,[contenteditable=true]'))continue;
     const user=role==='user'||(!role&&b>r+20&&b>g+9);
     const bot=role==='assistant'||(!role&&Math.max(r,g,b)-Math.min(r,g,b)<16&&(r<68||r>195));
     if(!user&&!bot)continue;
     const t=clean(n.textContent);if(!t||/拖放文件|拖放到此处|Drop files|^(Dot|发送|添加文件等内容|发送消息|听写|更多|新聊天|今天|昨天|\d{1,2}:\d{2})$/i.test(t))continue;
     if(!role&&t.length<8&&/^[\p{Emoji_Presentation}\s\uFE0F]+$/u.test(t))continue;
     const rect=n.getBoundingClientRect();
     rows.push({y:rect.top,x:rect.left,t,user,inFeed:feed&&feed.contains(n)});
   }
   rows.sort((a,b)=>b.y-a.y);
   const inFeed=rows.filter(r=>r.inFeed);
   for(const row of inFeed.length?inFeed:rows){
     if(row.user){ask=row.t;break}
     if(!answer)answer=row.t;
   }
   }
   const states=[...document.querySelectorAll('[role=status],[aria-label="正在思考"],[aria-label="Thinking"]')].filter(e=>e.offsetHeight&&e.offsetWidth&&e.id!=='DndLiveRegion-0').map(e=>clean(e.textContent||e.ariaLabel)).filter(Boolean);
   const typing=states.find(s=>/(正在输入|^正在|^思考中|^处理中|^Thinking|^Working| is typing)/i.test(s));
   if(typing)busy=states.find(s=>s!==typing&&s.length<=32&&!/上传|加载|拖放/.test(s))||typing;
   if(outgoing&&consecutive&&answer!==lastAnswer)outgoing="";
   if(outgoing){
     if((ask===outgoing||ask.replace(/\s*(已送达|已读|Delivered|Read)$/i,"")===outgoing)&&(!answer||answer!==lastAnswer||ask!==lastAsk))outgoing='';
     else if(Date.now()-sentAt<90000){card(outgoing,busy||'等待 Dot 回复…');return}
     else outgoing='';
   }
   if(consecutive)ask='Dot';
   if(ask||answer){
     lastAsk=ask;lastAnswer=answer;
     card(ask||'Dot',busy||answer||'等待 Dot 回复…',busy||!answer?'waiting':'answer');
        if(newest&&answerNode===newest&&!busy)track(answerNode,answer,ask,previous);
     else if(newest&&ask&&!answer){baseline=true;lastSeen='';priorNode=null}
   }else if(!lastAsk&&!lastAnswer)card('Dot',busy||'已连接 · 暂无新消息',busy?'waiting':'connected');
 }
 let baseline=false,lastSeen='',priorNode,firstLoad=Date.now(),candidate='',observedAt=0;
 const seen=new Set();
 function track(node,answer,ask,prev){
   const id=node.getAttribute('data-message-id')||node.querySelector('[data-message-id]')?.getAttribute('data-message-id')||node.querySelector('time')?.dateTime;
   const key=id||JSON.stringify([ask,prev.slice(-120),answer]);
   if(key===lastSeen){priorNode=node;candidate='';return}
   const changed=priorNode!==node;
   const initial=!baseline||Date.now()-firstLoad<1800;
   if(!initial&&(changed||id)&&!seen.has(key)){
     if(candidate!==key){candidate=key;observedAt=Date.now();setTimeout(queueLatest,650);return}
     if(Date.now()-observedAt<420)return;
     post('push');
   }
   candidate='';lastSeen=key;priorNode=node;baseline=true;
   seen.add(key);
   if(seen.size>80)seen.delete(seen.values().next().value);
 }
 window.petSync=()=>{if(!home())return false;update();latest();return !!(compact&&editor?.isConnected&&plus?.isConnected&&send?.isConnected&&root.classList.contains('pet-compact'))};

 setInterval(()=>{if(document.visibilityState==='visible')window.petSync()},2000);
 function queueLatest(){
   if(!queued)queued=setTimeout(()=>{queued=0;latest()},160)
 }
 window.petLatest=()=>{
   restoreEditor();compact=false;if(guard)guard.hidden=true;root.style.removeProperty('--pet-height');root.classList.remove('pet-compact','pet-menu');menuOpen=false;
   settle=Date.now()+350;
   setTimeout(queueLatest,400);setTimeout(queueLatest,1900);
 };
 const submit=()=>{
   const s=clean(editor.value||editor.innerText);
   if(!s||send.disabled||send.getAttribute('aria-disabled')==='true')return;
   const check=()=>{
     if(clean(editor.value||editor.innerText))return false;
     outgoing=s;sentAt=Date.now();card(s,'等待 Dot 回复…');post('reply');queueLatest();return true;
   };
   setTimeout(()=>{if(!check())setTimeout(check,450)},100);
 };
 let menuOpen=false;
 function menu(on){
   menuOpen=on;
   root.classList.toggle('pet-menu',on);
   post(on?'options':'input');
 }
 style.textContent+='.pet-menu [role=menu],.pet-menu [role=menu] *,.pet-menu [role=dialog],.pet-menu [role=dialog] *,.pet-menu [data-radix-popper-content-wrapper] *{visibility:visible!important}';
 let sizeFrame=0, followInput=false;
 function refreshSize(follow=false){
   if(!compact)return;
   followInput=followInput||follow===true;
   if(sizeFrame)return;
   sizeFrame=requestAnimationFrame(()=>{
     sizeFrame=0;
     const follow=followInput;followInput=false;
     update();empty();resizeEditor(follow);
   });
 }
 document.addEventListener('input',e=>{
   if(editor?.contains(e.target))refreshSize(true);
 },true);
 document.addEventListener('click',e=>{
   if(!ready)return;
   if(plus.contains(e.target)){menu(!menuOpen);return}
   if(menuOpen)menu(false);
   if(send.contains(e.target)&&!file)submit();
 },true);
 document.addEventListener('keydown',e=>{
    if(e.key==='Escape'){if(menuOpen)menu(false);else post('esc');return}
    if(ready&&e.key==='Enter'&&!e.shiftKey&&!e.isComposing&&editor.contains(e.target))submit()
 },true);
 update();
 let pending=false;
 new MutationObserver(ms=>{
   const inside=m=>editor?.contains(m.target);
   if(ms.some(inside))refreshSize();
   if(ms.every(inside))return; // Draft edits cannot change the latest message.
   queueLatest();if(pending)return;pending=true;
   requestAnimationFrame(()=>{pending=false;update();empty()});
 }).observe(document.body,{childList:true,subtree:true,characterData:true});
 queueLatest();
})();
