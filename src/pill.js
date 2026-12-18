(()=>{
 if(window.__dotStyle)return;
 window.__dotStyle=true;
 const style=document.createElement('style');
 style.textContent=`
 html.pet-compact,html.pet-compact body { background:#191919!important; color-scheme:dark!important; }
 .pet-compact body * { visibility:hidden!important }
 .pet-compact [data-pet-shell],.pet-compact [data-pet-controls] * { transform:none!important;filter:none!important;perspective:none!important;contain:none!important;clip-path:none!important }
 .pet-compact [data-pet-editor],.pet-compact [data-pet-editor] *,
 .pet-compact [data-pet-add],.pet-compact [data-pet-send] { visibility:visible!important }
 .pet-compact [data-pet-editor] { position:fixed!important;inset:auto 51px 7px 47px!important;margin:0!important;padding:0 1px!important;box-sizing:border-box!important;min-height:34px!important;height:34px!important;max-height:34px!important;width:auto!important;max-width:none!important;outline:none!important;border:0!important;box-shadow:none!important;background:transparent!important;z-index:2147483645!important;overflow-y:auto!important;overflow-x:hidden!important;caret-color:white!important;font:15px/34px 'Microsoft YaHei UI',sans-serif!important;color:#fafafa!important;-webkit-text-fill-color:#fafafa!important;scrollbar-width:none!important; }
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
 html.pet-compact body [data-pet-editor]{box-sizing:border-box!important;padding:6px 1px!important;line-height:22px!important;max-height:122px!important;}
 html.pet-compact body [data-pet-editor] *{line-height:22px!important}
 `;
 document.head.append(style);
 const post=x=>window.chrome.webview.postMessage(x), root=document.documentElement;
 let editor,plus,send,ready=false,compact=false;
 const label=b=>b.ariaLabel||b.title||b.innerText||'';
 const buttons=()=>Array.from(document.querySelectorAll('button')).filter(b=>b.offsetWidth>0);
 const empty=()=>{if(editor)editor.toggleAttribute('data-empty',!(editor.value||editor.innerText||'').trim())};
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
 function resizeEditor(){
   if(!compact||!editor?.isConnected)return;
   const top=editor.scrollTop;
   editor.style.setProperty('height','34px','important');
   const h=Math.min(122,Math.max(34,editor.scrollHeight));
   editor.style.setProperty('height',h+'px','important');
   editor.scrollTop=top;
   if(h!==inputSize){inputSize=h;post('height:'+(14+h))}
 }
 window.petMode=small=>{compact=small;root.classList.toggle('pet-compact',compact&&ready);if(ready&&small){editor.focus({preventScroll:true});empty();inputSize=0;requestAnimationFrame(resizeEditor)}};
 window.petWrite=s=>{
    if(!ready||!editor.isConnected||!compact||location.pathname!==window.__dotPath)return false;
    editor.focus();
    if(editor.isContentEditable){
      const sel=window.getSelection(),range=document.createRange();
      range.selectNodeContents(editor);range.collapse(false);sel.removeAllRanges();sel.addRange(range);
    }else if(editor.setSelectionRange)editor.setSelectionRange(editor.value.length,editor.value.length);
    document.execCommand('insertText',false,s);empty();resizeEditor();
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
   if(compact||Date.now()<settle)return;
   let ask='',answer='',busy='';
   // Only the latest pair of rendered message bubbles is needed.
   const messages=document.querySelectorAll('article,[role=article]');
   let newest=null;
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
     const text=clean(copy.textContent)||(msg.querySelector('img')?'[图片]':'');
     if(!text)continue;
     if(!fromBot){ask=text;break}
     if(!answer)answer=text;
   }
   if(newest&&newest.getBoundingClientRect().bottom>innerHeight)newest.scrollIntoView({block:'end',behavior:'instant'});
   if(!ask&&!answer){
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
   const typing=states.find(s=>/(正在输入|^正在|思考中|处理中|^Thinking|^Working| is typing)/i.test(s));
   if(typing)busy=states.find(s=>s!==typing&&s.length<=32&&!/上传|加载|拖放/.test(s))||typing;
   if(outgoing){
     if(ask===outgoing&&(!answer||answer!==lastAnswer||ask!==lastAsk))outgoing='';
     else if(Date.now()-sentAt<90000){card(outgoing,busy||'等待 Dot 回复…');return}
     else outgoing='';
   }
   if(ask||answer){
     lastAsk=ask;lastAnswer=answer;
     card(ask||'Dot',busy||answer||'等待 Dot 回复…',busy||!answer?'waiting':'answer');
   }else if(!lastAsk&&!lastAnswer)card('Dot',busy||'已连接 · 暂无新消息',busy?'waiting':'connected');
 }
 function queueLatest(){
   if(!queued)queued=setTimeout(()=>{queued=0;latest()},160)
 }
 window.petLatest=()=>{
   compact=false;editor?.style.removeProperty('height');root.classList.remove('pet-compact','pet-menu');menuOpen=false;
   settle=Date.now()+1100;
   setTimeout(queueLatest,1150);setTimeout(queueLatest,2500);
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
 document.addEventListener('input',()=>{empty();requestAnimationFrame(()=>{update();resizeEditor()})},true);
 document.addEventListener('click',e=>{
   if(!ready)return;
   if(plus.contains(e.target)){menu(!menuOpen);return}
   if(menuOpen)menu(false);
   if(send.contains(e.target))submit();
 },true);
 document.addEventListener('keydown',e=>{
    if(e.key==='Escape'){if(menuOpen)menu(false);else post('esc');return}
    if(ready&&e.key==='Enter'&&!e.shiftKey&&!e.isComposing&&editor.contains(e.target))submit()
 },true);
 update();
 let pending=false;
 new MutationObserver(()=>{queueLatest();if(pending)return;pending=true;requestAnimationFrame(()=>{pending=false;update();empty()})}).observe(document.body,{childList:true,subtree:true,characterData:true});
 queueLatest();
})();
