using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Effects;
using System.Windows.Threading;
using System.Speech.Recognition;
using System.Reflection;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Wpf;
using System.Web.Script.Serialization;
using Shape=System.Windows.Shapes.Path;

partial class Pet : Window {
    static string dir=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DotDesk");
    static string liveProfile=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DotDesk","Profile");
    string place=System.IO.Path.Combine(dir,"placement.txt");
    Canvas root=new Canvas();
    Image pet=new Image();
    Border dock=new Border(),stage=new Border(),cover=new Border();
    Border card=new Border();
    TextBlock subject=new TextBlock(),detail=new TextBlock();
    Shape arrow;
    string latestTitle="Dot", latestLine="正在连接…";
    bool showCard;
    TextBlock status=new TextBlock();
    WebView2CompositionControl view=new WebView2CompositionControl();
    DispatcherTimer timer=new DispatcherTimer(DispatcherPriority.Render);
    int anim,frame,size=108,mode,attempt;
    bool pressed,ready,init,closed,loading,voiceRequested,testing,preview;
    double cx, floor;
    SpeechRecognitionEngine mic;
    string draft;
    static Brush Hex(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
    static DropShadowEffect Shadow(){return new DropShadowEffect{BlurRadius=15,ShadowDepth=3,Opacity=.23,Color=Colors.Black};}
    static Border Glyph(string path,string help,Action action){
        Border b=new Border{Background=Brushes.Transparent,Width=41,Height=40,CornerRadius=new CornerRadius(20),Cursor=Cursors.Hand,ToolTip=help};
        b.Child=new Shape{Data=Geometry.Parse(path),Width=22,Height=22,Stretch=Stretch.Uniform,Stroke=Brushes.White,StrokeThickness=1.85,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round};
        b.MouseEnter+=delegate{b.Background=Hex("#343434");};
        b.MouseLeave+=delegate{b.Background=Brushes.Transparent;};
        b.MouseLeftButtonUp+=delegate(object s,MouseButtonEventArgs e){e.Handled=true;action();};return b;
    }
    static MenuItem Option(string name,Action action){
        MenuItem item=new MenuItem{Header=name};item.Click+=delegate{action();};return item;
    }
    void Move(FrameworkElement el,double x,double y){Canvas.SetLeft(el,x);Canvas.SetTop(el,y);}
    bool compactVisible;
    void Layout(){
        Rect a=SystemParameters.WorkArea;
        bool resting=mode==0||mode==2;
        double ph=size*208.0/192, gap=11;
        double bar=Math.Min(mode==3?500:396,a.Width-32);
        double h=mode==3?Math.Min(596,a.Height-ph-56):mode==4?Math.Min(350,a.Height-ph-56):mode==1?inputHeight:48;
        double cw=Math.Min(340,a.Width-32);
        double pw=Math.Max(size,resting?(mode==2?cw:142):bar);
        MeasureCard(cw,a.Height-ph-116);
        Width=pw+32;Height=ph+gap+h+28+(mode==2?card.Height+13:0);
        Left=Math.Round(Math.Max(a.Left,Math.Min(a.Right-Width,cx-Width/2)));
        Top=Math.Round(Math.Max(a.Top,Math.Min(a.Bottom-Height,floor-ph-71)));
        pet.Width=size;pet.Height=ph;
        Move(pet,Math.Round((Width-size)/2),5);
        Move(dock,Math.Round((Width-142)/2),Math.Round(5+ph+gap));
        card.Width=cw;Move(card,Math.Round((Width-cw)/2),Math.Round(5+ph+gap+60));
        card.Visibility=mode==2&&!bodyOnly?Visibility.Visible:Visibility.Collapsed;
        arrow.RenderTransform=new RotateTransform(mode==2?0:180);
        Move(stage,Math.Round((Width-bar)/2),Math.Round(5+ph+gap));
        stage.Width=bar;stage.Height=h;
        stage.Clip=new RectangleGeometry(new Rect(0,0,bar,h),h==48?24:18,h==48?24:18);
        dock.Visibility=resting&&!bodyOnly?Visibility.Visible:Visibility.Collapsed;
        stage.Visibility=resting||bodyOnly?Visibility.Hidden:Visibility.Visible;
        // Keep the official input at its normal desktop viewport height.
        double height=mode==3?h:Math.Max(480,h+86);
        view.Width=bar;view.Height=height;Move(view,0,h-height);
        view.Visibility=mode==1&&!compactVisible?Visibility.Hidden:Visibility.Visible;
        cover.Width=bar;cover.Height=h;
        cover.Visibility=(mode!=3&&(!ready||mode==1&&!compactVisible||mic!=null||draft!=null))?Visibility.Visible:Visibility.Collapsed;
    }
    void Save(){
        try{Directory.CreateDirectory(dir);File.WriteAllLines(place,new[]{((int)(cx-size/2)).ToString(),((int)(floor-size*208/192-68)).ToString(),size.ToString()});}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void Info(string msg){status.Text=msg;Layout();}
    static bool SameTarget(string source){
        Uri u;return Uri.TryCreate(source,UriKind.Absolute,out u)&&u.GetLeftPart(UriPartial.Path).TrimEnd('/')==Chat;
    }
    bool AtHome(){
        Uri u;return view.CoreWebView2!=null && Uri.TryCreate(view.CoreWebView2.Source,UriKind.Absolute,out u) && u.GetLeftPart(UriPartial.Path).TrimEnd('/')==Chat;
    }
    async Task ApplyMode(){
        if(!ready||(!testing&&!AtHome())||mode==3||mode==4)return;
        try{
            bool composing=mode==1;
            if(composing&&IsActive)view.Focus();
            string value=await view.ExecuteScriptAsync(composing?"window.petMode?.(true)":"window.petLatest?.()");
            if(mode==1&&composing){compactVisible=value=="true";Layout();if(compactVisible&&IsActive)view.Focus();}
        }
        catch(InvalidOperationException){if(mode==1){compactVisible=false;Layout();}}
    }
    readonly DispatcherTimer syncTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(950)};
    bool checking,fixtureOk;
    async void Sync(object sender,EventArgs args){
        if(!ready||closed||checking||(!testing&&!AtHome()))return;
        checking=true;
        try{
            string state=await view.ExecuteScriptAsync("window.petSync?.()");
            if(mode==1&&compactVisible!=(state=="true")){
                compactVisible=state=="true";Layout();
                if(!compactVisible)await ApplyMode();
            }
        }
        catch(InvalidOperationException){}
        finally{checking=false;}
    }
    void SetMode(int m){
        StopMoving();
        if(m==0||m==2){voiceRequested=false;StopSpeech();showCard=m==2;}
        if(m!=1||mode!=1)compactVisible=false;
        mode=m;bodyOnly=false;Layout();ArmFold();
        if(m==0){if(ready)Dispatcher.BeginInvoke(new Action(async delegate{await ApplyMode();}));return;}
        if(m!=2)Activate();
        if(!init&&!loading)Connect();
        else if(ready){Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(async delegate{await ApplyMode();}));}
    }
    void Toggle(){SetMode(mode==0||mode==2?1:showCard?2:0);}
    void Go(){
        ready=false;compactVisible=false;attempt++;Info("正在连接 Dot…");
        SetMode(1);
        if(init){if(AtHome())view.Reload();else view.CoreWebView2.Navigate(Chat);}
    }
    void Login(){
        StopSpeech();ready=false;attempt++;bool loaded=init;SetMode(3);
        if(loaded)view.CoreWebView2.Navigate("https://chatgpt.com/");
    }
    static bool Allowed(string dest){
        Uri u;if(!Uri.TryCreate(dest,UriKind.Absolute,out u)||u.Scheme!="https"||!u.IsDefaultPort)return false;
        foreach(string domain in new[]{"chatgpt.com","openai.com","auth0.com","accounts.google.com","login.live.com","login.microsoftonline.com","appleid.apple.com","account.apple.com","idmsa.apple.com","challenges.cloudflare.com"})
            if(u.Host==domain||u.Host.EndsWith("."+domain,StringComparison.OrdinalIgnoreCase))return true;
        return false;
    }
    void Fail(string msg){
        ready=false;voiceRequested=false;StopSpeech();latestTitle="Dot";latestLine=msg;
        waitingForAnswer=false;React(Sigh);
        if(mode!=0&&mode!=2)mode=1;ShowTools();Info(msg);
    }
    async void Connect(){
        if(init||loading||closed)return;
        loading=true;
        try{
            var env=await CoreWebView2Environment.CreateAsync(null,testing?System.IO.Path.Combine(dir,"TestProfile"):liveProfile);
            if(closed)return;
            await view.EnsureCoreWebView2Async(env);
            if(closed)return;
            var c=view.CoreWebView2;
            c.Settings.AreDevToolsEnabled=false;c.Settings.AreDefaultContextMenusEnabled=false;
            c.Settings.IsStatusBarEnabled=false;c.Settings.IsPasswordAutosaveEnabled=false;
            c.Settings.IsGeneralAutofillEnabled=false;c.Settings.AreHostObjectsAllowed=false;
            c.NewWindowRequested+=(s,e)=>{e.Handled=true;if(mode==3&&e.IsUserInitiated&&Allowed(e.Uri))c.Navigate(e.Uri);};
            c.LaunchingExternalUriScheme+=(s,e)=>e.Cancel=true;
            // Catch file paste before the site's handlers, even if they listen on window.
            if(!testing)await c.AddScriptToExecuteOnDocumentCreatedAsync(
                "if(top===window && location.href==="+new JavaScriptSerializer().Serialize(Chat)+
                "){window.addEventListener('paste',function(e){if(e.isTrusted && e.clipboardData?.files.length && typeof window.petPaste==='function'){e.preventDefault();e.stopImmediatePropagation();window.petPaste?.(e.clipboardData.files[0])}},true)}");
            c.NavigationStarting+=(s,e)=>{
                if(testing&&e.Uri.StartsWith("data:text/html"))return;
                if(!Allowed(e.Uri)){e.Cancel=true;return;}
                hasFile=false;ready=false;compactVisible=false;attempt++;Info("正在连接 Dot…");
            };
            c.SourceChanged+=(s,e)=>{
                if(!testing&&!AtHome()&&mode!=3)Fail("未进入原私聊  ·  右键桌宠登录或重连");
            };
            c.NavigationCompleted+=async (s,e)=>{
                if(closed)return;
                if(!e.IsSuccess){if(e.WebErrorStatus!=CoreWebView2WebErrorStatus.OperationCanceled)Fail("连接失败  ·  点此重试");return;}
                if(!testing&&!AtHome())return;
                int token=++attempt;
                string script;
                using(var sr=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("pill.js")))script=sr.ReadToEnd();
                var serializer=new JavaScriptSerializer();
                if(testing)script="window.dotDeskName="+serializer.Serialize(botName)+";"+script;
                else script="if(location.origin==='https://chatgpt.com'&&location.pathname.replace(/[/]$/,'')==="+serializer.Serialize(new Uri(Chat).AbsolutePath)+"){window.dotDeskName="+serializer.Serialize(botName)+";"+script+"}";
                try{await view.ExecuteScriptAsync(script);}catch{Fail("连接中断  ·  点此重试");return;}
                await Task.Delay(14500);
                if(!closed&&token==attempt&&!ready)Fail("尚未连接  ·  点此重试，右键桌宠登录");
            };
            c.WebMessageReceived+=async (s,e)=>{
                if(closed||(!testing&&(!AtHome()||!SameTarget(e.Source))))return;
                string command;try{command=e.TryGetWebMessageAsString();}catch{return;}
                if(testing&&command=="fixtureOk")fixtureOk=true;
                if(command=="attached"||command=="detached"){hasFile=command=="attached";return;}
                if(command=="push"){pendingPush=true;FlushPush();return;}
                if(command=="sizeError"){Hint("请选择非空、20 MB 以内的文件");return;}
                if(testing&&command=="fixtureFail"){Application.Current.Shutdown(53);return;}
                if(command=="ready"){
                    ready=true;if(mode==3)mode=1;
                    Layout();await ApplyMode();
                    if(voiceRequested&&mode==1)StartSpeech();
                    if(testing&&!preview)await Check();
                }
                if(command.StartsWith("height:")){
                    int n;if(int.TryParse(command.Substring(7),out n)&&n>=48&&n<=250&&inputHeight!=n){
                        inputHeight=n;if(mode==1)Layout();
                    }
                }
                if(command.StartsWith("card:")){
                    try{
                        var lines=new JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Deserialize<string[]>(command.Substring(5));
                        if(lines!=null&&lines.Length==3){
                            Receive(lines[0],lines[1],lines[2]);
                        }
                    }catch(ArgumentException){}
                }
                if(command=="reply"&&mode==1){inputHeight=48;SetMode(2);React(Think);}
                if(command=="options"&&mode==1)SetMode(4);
                if(command=="input"&&mode==4)SetMode(1);
                if(command=="esc"&&mode>0)SetMode(mode==4?1:mode==1&&showCard?2:0);
            };
            init=true;
            if(testing)c.NavigateToString("<html><body><section><article><h2>你</h2>旧问题</article><article><h2>Dot</h2>旧回复</article></section><div style='position:absolute;bottom:10px'><button aria-label='添加文件等内容'>+</button><div style='width:200px;height:26px' contenteditable='true'></div><button aria-label='发送' onclick=\"document.querySelector('section').insertAdjacentHTML('beforeend','<article><h2>你</h2>新问题</article>');document.querySelector('[contenteditable]').innerText='';\">Send</button></div></body></html>");
            else if(mode==3)c.Navigate("https://chatgpt.com/");else c.Navigate(Chat);
        }catch(Exception ex){Fail("组件启动失败  ·  "+ex.GetType().Name);if(testing)Application.Current.Shutdown(7);}
        finally{loading=false;}
    }
    async Task Check(){
        await Task.Delay(300);
        if(closed)return;
        string ok=await view.ExecuteScriptAsync("document.documentElement.classList.contains('pet-compact') && document.querySelector('[data-pet-editor]').getBoundingClientRect().height===34 && document.querySelector('[data-pet-send]').getBoundingClientRect().width===30");
        await view.ExecuteScriptAsync("document.querySelector('[data-pet-editor]').textContent='新问题';document.querySelector('[data-pet-send]').click()");
        await Task.Delay(2300);
        bool waiting=mode==2&&latestTitle=="新问题"&&latestLine.Contains("等待")&&!stage.IsVisible;
        await view.ExecuteScriptAsync("document.querySelector('section').insertAdjacentHTML('beforeend','<article><h2>Dot</h2>最新回复</article>')");
        await Task.Delay(2300);
        bool open=mode==2&&card.IsVisible&&!stage.IsVisible&&card.Height<=64&&latestTitle=="新问题"&&latestLine=="最新回复";
        Receive("新问题",new string('测',56),"answer");
        await Task.Delay(140);
        bool sized=card.Height>=100&&card.Height<=140&&scroll.ScrollableHeight<1;
        await view.ExecuteScriptAsync("document.querySelector('section').lastElementChild.lastChild.textContent='换行测试。'.repeat(480)+'正文结束'");
        await Task.Delay(2300);
        bool full=latestLine.Length>2300&&detail.Text.EndsWith("正文结束")&&scroll.ScrollableHeight>100&&card.Height<=180&&rail.IsVisible;
        scroll.ScrollToEnd();await Task.Delay(150);
        bool end=scroll.VerticalOffset>0&&Math.Abs(scroll.VerticalOffset-scroll.ScrollableHeight)<1;
        FoldIfIdle(false);
        bool idleOK=bodyOnly&&!dock.IsVisible&&!stage.IsVisible&&!card.IsVisible&&pet.IsVisible;
        ShowTools();idleOK&=dock.IsVisible&&card.IsVisible;
        BeginDrag(new Point(0,0));DragTo(new Point(35,0));
        bool right=anim==Right&&dragging;
        await Task.Delay(85);DragTo(new Point(65,2));await Task.Delay(65);
        right=right&&anim==Right&&frame>0;
        DragTo(new Point(20,5));bool left=anim==Leftward;EndDrag();
        bool walking=left&&right&&!dragging&&anim==Idle;
        nextIdle=0;frame=0;Tick(this,EventArgs.Empty);
        bool auto=anim!=Idle;
        foreach(var strip in frames)foreach(var tile in strip){
            var img=new FormatConvertedBitmap(tile,PixelFormats.Bgra32,null,0);
            byte[] buf=new byte[192*208*4];img.CopyPixels(buf,192*4,0);
            int count=0;for(int k=3;k<buf.Length;k+=4)if(buf[k]>128)count++;
            if(count<2000)auto=false;
        }
        SetMode(0);bool hidden=stage.Visibility==Visibility.Hidden;
        FoldIfIdle(false);idleOK&=bodyOnly&&!dock.IsVisible&&pet.IsVisible;
        ShowTools();idleOK&=dock.IsVisible&&!card.IsVisible;
        if(Environment.GetCommandLineArgs().Contains("--idle-check")){
            // Let the preceding card-to-toolbar resize reach the compositor first.
            await Task.Delay(250);ArmFold();
            var before=pet.PointToScreen(new Point(0,0));
            await Task.Delay(4300);
            if(!dock.IsVisible||bodyOnly){Application.Current.Shutdown(24);return;}
            await Task.Delay(1050);
            if(!bodyOnly){Application.Current.Shutdown(IsMouseOver?25:foldTimer.IsEnabled?26:27);return;}
            if(!pet.IsVisible||dock.IsVisible||card.IsVisible){Application.Current.Shutdown(28);return;}
            if(pet.PointToScreen(new Point(0,0))!=before){Application.Current.Shutdown(29);return;}
            pet.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=Mouse.MouseEnterEvent});
            if(!dock.IsVisible){Application.Current.Shutdown(30);return;}
            if(pet.PointToScreen(new Point(0,0))!=before){Application.Current.Shutdown(31);return;}
        }
        if(!idleOK){Application.Current.Shutdown(23);return;}
        if(!MotionCheck()){Application.Current.Shutdown(40);return;}
        await Task.Delay(2200);FoldIfIdle(false);
        if(!bodyOnly||mode!=0){Application.Current.Shutdown(41);return;}
        await view.ExecuteScriptAsync("document.querySelector('section').insertAdjacentHTML('beforeend','<article><h2>Dot</h2>单独主动消息</article>')");
        await Task.Delay(3200);
        if(mode!=2||bodyOnly||latestTitle!="Dot"||latestLine!="单独主动消息"){
            Application.Current.Shutdown(latestLine!="单独主动消息"?44:latestTitle!="Dot"?45:pendingPush?46:mode!=2?47:48);return;}
        SetMode(0);FoldIfIdle(false);
        await view.ExecuteScriptAsync("const msg=document.querySelector('section').lastElementChild;msg.replaceWith(msg.cloneNode(true))");
        await Task.Delay(1800);
        if(!bodyOnly||mode!=0){Application.Current.Shutdown(43);return;}
        SetMode(1);await Task.Delay(200);
        if(!compactVisible||view.Visibility!=Visibility.Visible||view.DefaultBackgroundColor.A!=0){Application.Current.Shutdown(61);return;}
        bool single=stage.Height==48;
        await view.ExecuteScriptAsync("const field=document.querySelector('[data-pet-editor]');field.textContent='多行输入'.repeat(90);field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(350);
        bool multiline=stage.Height>48&&stage.Height<=136;
        React(Cross);await Task.Delay(300);
        bool face=anim==Cross&&frame==1&&pet.Source==frames[Cross][1];
        TraySetup();
        bool trayOk=tray.Visible&&tray.Icon!=null&&!ShowInTaskbar;
        TrayCleanup();
        // Mimic a rich editor with extra paragraph height, a hard break, and a single Chinese line.
        await view.ExecuteScriptAsync("field.innerHTML='<p>第一行</p><p>第二行</p>';field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(300);
        if(stage.Height!=70){Application.Current.Shutdown(51);return;}
        await view.ExecuteScriptAsync("field.innerHTML='<p style=\"min-height:34px\">输入框</p>';field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(300);
        string centered=await view.ExecuteScriptAsync("(()=>{const r=document.createRange();r.selectNodeContents(field.firstElementChild);const a=r.getBoundingClientRect(),b=document.querySelector('[data-pet-send]').getBoundingClientRect();return Math.abs((a.top+a.bottom-b.top-b.bottom)/2)<2})()");
        if(stage.Height!=48||centered!="true"){Application.Current.Shutdown(52);return;}
        string scrollInput=await view.ExecuteScriptAsync("(()=>{field.focus();field.innerHTML=Array.from({length:9},(_,i)=>'<div>Line '+i+'</div>').join('');const sel=getSelection();const r=document.createRange();r.selectNodeContents(field.lastElementChild);r.collapse(false);sel.removeAllRanges();sel.addRange(r);field.dispatchEvent(new Event('input',{bubbles:true}));return true})()");
        await Task.Delay(350);
        string endVisible=await view.ExecuteScriptAsync("(()=>{const a=field.lastElementChild.getBoundingClientRect(),b=field.getBoundingClientRect();return field.hasAttribute('data-pet-long')&&field.scrollTop>0&&a.bottom<=b.bottom+1})()");
        if(stage.Height!=136){Application.Current.Shutdown(56);return;}
        if(scrollInput!="true"||endVisible!="true"){Application.Current.Shutdown(54);return;}
        await view.ExecuteScriptAsync("field.innerHTML='<div>One</div><div>Two</div><div>Three</div>';field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(300);
        if(stage.Height!=92){Application.Current.Shutdown(55);return;}
        await view.ExecuteScriptAsync("field.className='tiptap ProseMirror';field.style.setProperty('max-height','45px','important');field.style.setProperty('align-content','end','important');");
        await view.ExecuteScriptAsync("field.innerHTML='<p>'+String.fromCharCode(27979,35797,22810,34892).repeat(95)+'</p>';field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(350);
        if(stage.Height!=136){Application.Current.Shutdown(57);return;}
        await view.ExecuteScriptAsync("field.firstElementChild.textContent=String.fromCharCode(27979,35797,22810,34892).repeat(Math.floor((field.clientWidth-2)/15/4)+1);field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(350);
        string cjk=await view.ExecuteScriptAsync("(()=>{const r=document.createRange();r.selectNodeContents(field.firstElementChild);const rects=Array.from(r.getClientRects());const box=field.getBoundingClientRect();return rects.length===2&&field.scrollTop===0&&Math.abs(rects[0].top-box.top-7)<5&&box.bottom-rects.at(-1).bottom<13})()");
        if(stage.Height!=70||cjk!="true"){Application.Current.Shutdown(58);return;}
        await view.ExecuteScriptAsync("field.innerHTML='<p style=\"min-height:34px\">输入框</p>';field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(300);
        await view.ExecuteScriptAsync("(()=>{field.focus();field.textContent='x'.repeat(500);const r=document.createRange();r.selectNodeContents(field);r.collapse(false);const z=getSelection();z.removeAllRanges();z.addRange(r);for(let i=0;i<20;i++)document.execCommand('delete');})()");
        await Task.Delay(300);
        string backspaces=await view.ExecuteScriptAsync("field.textContent.length===480");
        if(stage.Height!=136||backspaces!="true"){Application.Current.Shutdown(59);return;}
        await view.ExecuteScriptAsync("(()=>{const r=document.createRange();r.selectNodeContents(field);const z=getSelection();z.removeAllRanges();z.addRange(r);document.execCommand('delete')})()");
        await Task.Delay(300);
        string cleared=await view.ExecuteScriptAsync("field.hasAttribute('data-empty')&&field.scrollTop===0");
        if(stage.Height!=48||cleared!="true"){Application.Current.Shutdown(60);return;}
        await view.ExecuteScriptAsync("field.innerHTML='<p style=\"min-height:34px\">输入框</p>';field.dispatchEvent(new Event('input',{bubbles:true}))");
        await Task.Delay(300);
        await view.ExecuteScriptAsync("window.petFixture?.();void 0");
        for(int i=0;i<125&&!fixtureOk;i++)await Task.Delay(100);
        if(!fixtureOk){Application.Current.Shutdown(50);return;}
        Application.Current.Shutdown(!face?20:!trayOk?21:!waiting?12:!open?13:!full?14:!end?15:!walking?16:!auto?17:!multiline?18:!sized?19:ok=="true"&&hidden&&single?0:8);
    }
    void StopSpeech(){
        var old=mic;mic=null;voiceRequested=false;
        if(old!=null){try{old.RecognizeAsyncCancel();old.Dispose();}catch{}}
    }
    void FinishSpeech(){
        if(mic==null)return;
        status.Text="正在转写…";
        try{mic.RecognizeAsyncStop();}catch(InvalidOperationException){StopSpeech();Layout();}
    }
    async void StartSpeech(){
        if(mic!=null){FinishSpeech();return;}
        voiceRequested=true;SetMode(1);if(!ready)return;
        voiceRequested=false;
        await ApplyMode();
        if(closed||mode!=1||mic!=null)return;
        try{
            var lang=SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault(r=>r.Culture.Name=="zh-CN");
            if(lang==null){Hint("这台电脑尚未安装简体中文语音识别");return;}
            var rec=new SpeechRecognitionEngine(lang);mic=rec;
            rec.LoadGrammar(new DictationGrammar());
            rec.InitialSilenceTimeout=TimeSpan.FromSeconds(8);
            rec.EndSilenceTimeout=TimeSpan.FromMilliseconds(950);
            rec.EndSilenceTimeoutAmbiguous=TimeSpan.FromMilliseconds(1400);
            if(testing){StopSpeech();return;}
            rec.SetInputToDefaultAudioDevice();
            long lastMeter=-200;
            rec.AudioLevelUpdated+=(s,e)=>{
                if(Now-lastMeter<120)return;
                lastMeter=Now;
                Dispatcher.BeginInvoke(new Action(delegate{
                    if(mic==rec)status.Text="正在听  "+new string('▮',Math.Max(1,Math.Min(9,1+e.AudioLevel/6)))+"   ·   点此结束";
                }));
            };
            rec.RecognizeCompleted+=(s,e)=>Dispatcher.BeginInvoke(new Action(async delegate{
                if(mic!=rec)return;
                string result=e.Error!=null||e.Cancelled||e.Result==null?null:e.Result.Text;
                StopSpeech();Layout();
                if(!String.IsNullOrEmpty(result)&&(AtHome()||testing)&&mode==1&&ready){
                    try{
                        view.Focus();
                        string inserted=await view.ExecuteScriptAsync("window.petWrite?.("+new JavaScriptSerializer().Serialize(result)+")");
                        if(inserted!="true")Hint("未能写入草稿，请检查连接后重试");
                    }catch(InvalidOperationException){if(!closed)Hint("未能写入草稿，请重连");}
                }else Hint(e.Error!=null?"听写出错，请检查默认录音设备":"没听清，请再试一次");
            }));
            Info("正在听…   ·   点此结束");React(Listen);rec.RecognizeAsync(RecognizeMode.Single);
        }catch{StopSpeech();Hint("未能启用中文听写，请检查麦克风");}
    }
    async void Hint(string msg){
        draft=msg;Info(msg);await Task.Delay(2400);if(draft==msg&&!closed){draft=null;Layout();}
    }
    Pet(bool test,bool show){
        testing=test;preview=show;
        Title="DotDesk";
        WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;
        Background=null;ShowActivated=false;ShowInTaskbar=Environment.GetCommandLineArgs().Contains("--inspect");Topmost=true;
        WindowStartupLocation=WindowStartupLocation.Manual;UseLayoutRounding=true;
        FontFamily=new FontFamily("Microsoft YaHei UI");
        var area=SystemParameters.WorkArea;cx=area.Right-105;floor=area.Bottom-28;
        try{
            if(File.Exists(place)){
                var p=File.ReadAllLines(place);int x,y,w;
                if(p.Length==3&&int.TryParse(p[0],out x)&&int.TryParse(p[1],out y)&&int.TryParse(p[2],out w)&&(w==78||w==108||w==150)){
                    size=w;cx=x+w/2;floor=y+w*208/192+68;
                }
            }
        }catch{}
        CreateAvatar();
        if(testing&&!preview){cx=area.Left+245;floor=area.Top+220;}
        Content=root;root.Children.Add(pet);
        RenderOptions.SetBitmapScalingMode(pet,BitmapScalingMode.HighQuality);pet.Cursor=Cursors.Hand;
        pet.ToolTip="DotDesk  ·  单击展开或收起，拖动换位置，右键设置";
        var menu=new ContextMenu();pet.ContextMenu=menu;
        menu.Items.Add(Option("给 Dot 发消息",()=>SetMode(1)));
        menu.Items.Add(Option("显示或收起最近一条",()=>SetMode(mode==2?0:2)));
        menu.Items.Add(Option("中文听写",StartSpeech));
        menu.Items.Add(Option("× 眼睛",()=>React(Cross)));
        menu.Items.Add(new Separator());
        menu.Items.Add(Option("连接原私聊",Go));
        menu.Items.Add(Option("登录或切换账号",Login));
        if(!testing)menu.Items.Add(Option("更改连接目标",EditTarget));
        var sizes=new MenuItem{Header="桌宠大小"};
        foreach(var w in new[]{78,108,150}){int saved=w;sizes.Items.Add(Option(w==78?"小":w==108?"中":"大",()=>{size=saved;Layout();ResetOrigin();Save();}));}
        menu.Items.Add(sizes);SetupActivity(menu);menu.Items.Add(new Separator());
        if(!testing)menu.Items.Add(Option("隐藏到托盘",ToggleTray));
        menu.Items.Add(Option("退出桌宠",Close));
        AttachMotion();
        dock.Width=142;dock.Height=48;dock.Background=Hex("#191919");dock.CornerRadius=new CornerRadius(24);dock.Effect=Shadow();
        var icons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        icons.Children.Add(Glyph("M12 4 H7 Q3 4 3 8 V17 Q3 21 7 21 H16 Q20 21 20 17 V13 M9 15 L10 11 L18 3 Q20 1 22 3 Q24 5 22 7 L14 15 L9 16 Z","给 Dot 发消息",()=>SetMode(1)));
        icons.Children.Add(new Border{Width=1,Height=23,Background=Hex("#383838"),Margin=new Thickness(2,0,2,0)});
        icons.Children.Add(Glyph("M3 10 V14 M7 4 V20 M11 7 V17 M15 2 V22 M19 8 V16 M23 11 V13","中文听写 · 确认后发送",StartSpeech));
        icons.Children.Add(new Border{Width=1,Height=23,Background=Hex("#383838"),Margin=new Thickness(2,0,2,0)});
        var fold=Glyph("M1 1 L9 9 L17 1","显示或收起最近一条",()=>SetMode(mode==2?0:2));
        arrow=(Shape)fold.Child;arrow.Width=15;arrow.Height=9;arrow.RenderTransformOrigin=new Point(.5,.5);icons.Children.Add(fold);
        dock.Child=icons;root.Children.Add(dock);
        card.Height=60;card.Background=Hex("#343434");card.CornerRadius=new CornerRadius(30);
        card.BorderBrush=Hex("#505050");card.BorderThickness=new Thickness(1);card.Effect=Shadow();
        BuildCard();
        var inside=new Canvas{Background=Hex("#191919")};stage.Child=inside;root.Children.Add(stage);
        view.DefaultBackgroundColor=System.Drawing.Color.Transparent;
        inside.Children.Add(view);
        status.Foreground=Hex("#EAEAEA");status.FontSize=14;status.VerticalAlignment=VerticalAlignment.Center;
        status.HorizontalAlignment=HorizontalAlignment.Center;status.Text="正在连接 Dot…";
        cover.Child=status;cover.Background=Hex("#191919");cover.Cursor=Cursors.Hand;inside.Children.Add(cover);
        cover.MouseLeftButtonUp+=async delegate{if(mic!=null){FinishSpeech();}else if(draft!=null){draft=null;Layout();}else if(!ready)Go();else if(!compactVisible)await ApplyMode();};
        timer.Tick+=Tick;Play(Idle);Layout();AttachFold();
        PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape&&mode>0&&mode!=4){SetMode(mode==1&&showCard?2:0);e.Handled=true;}};
        Closed+=delegate{closed=true;syncTimer.Stop();locomotion.Stop();StopMoving();foldTimer.Stop();timer.Stop();StopSpeech();TrayCleanup();view.Dispose();};
        Loaded+=async delegate{
            syncTimer.Tick+=Sync;syncTimer.Start();
            if(!testing){TraySetup();if(setupNeeded)Login();else Connect();}
            if(testing||Environment.GetCommandLineArgs().Contains("--compose"))SetMode(1);
            else if(Environment.GetCommandLineArgs().Contains("--latest"))SetMode(2);
            if(testing&&!preview){await Task.Delay(58000);if(!closed)Application.Current.Shutdown(11);}
            if(!testing&&Environment.GetCommandLineArgs().Contains("--cross")){await Task.Delay(1300);if(!closed&&!dragging)React(Cross);}
        };
    }
    [STAThread] static int Main(string[] args){
        bool test=args.Contains("--check");
        bool show=false;
        bool first;
        using(var guard=new Mutex(true,@"Local\DotDeskSingle"+(test?"Test":""),out first))
        {
            if(!first)return 0;
            if(test){botName="Dot";Chat="https://chatgpt.com/dots/offline-example";}
            else if(!Configure(false))return 0;
            var app=new Application();var w=new Pet(test,show);
            return app.Run(w);
        }
    }
}
