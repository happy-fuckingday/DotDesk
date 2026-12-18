using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using Forms=System.Windows.Forms;

partial class Pet {
    readonly DispatcherTimer locomotion=new DispatcherTimer();
    readonly int[] radius={0,64,150,300};
    int areaLevel=2,pushCount;
    bool followEnabled=true, moving, following, menuActive, pendingPush, hasFile;
    long nextWalk,nextFollow,until,lastMove,quietUntil;
    Point origin,goal,lastCursor;
    MenuItem rangeMenu,followItem;
    string settingsFile=System.IO.Path.Combine(dir,"activity.txt");
    [StructLayout(LayoutKind.Sequential)]
    struct LastInput { public uint cbSize,time; }
    [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInput input);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")] static extern int GetStyle(IntPtr hwnd,int index);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")] static extern int SetStyle(IntPtr hwnd,int index,int style);
    uint inputStamp;
    const int passFlags=0x08000020; // WS_EX_NOACTIVATE | WS_EX_TRANSPARENT on our layered window
    int savedFlags;
    bool passing;
    bool PassThrough(bool on){
        if(on==passing)return true;
        var hwnd=new WindowInteropHelper(this).Handle;
        if(hwnd==IntPtr.Zero)return false;
        int style=GetStyle(hwnd,-20);
        if(on)savedFlags=style&passFlags;
        int target=on?passFlags:savedFlags;
        SetStyle(hwnd,-20,(style&~passFlags)|target);
        if((GetStyle(hwnd,-20)&passFlags)!=target)return false;
        passing=on;return true;
    }
    void SaveActivity(){
        if(testing)return;
        try{Directory.CreateDirectory(dir);File.WriteAllLines(settingsFile,new[]{areaLevel.ToString(),followEnabled.ToString()});}
        catch(IOException){Hint("活动设置暂时无法保存");}catch(UnauthorizedAccessException){Hint("活动设置暂时无法保存");}
    }
    void SetActivity(int level,bool follow){
        StopMoving();areaLevel=level;followEnabled=follow;
        if(level>0){
            var p=Bound(new Point(cx,floor),SystemParameters.WorkArea,false);
            cx=p.X;floor=p.Y;Layout();
        }
        for(int i=0;i<4;i++)((MenuItem)rangeMenu.Items[i]).IsChecked=i==areaLevel;
        followItem.IsChecked=followEnabled;
        SaveActivity();
    }
    void SetupActivity(ContextMenu menu){
        rangeMenu=new MenuItem{Header="空闲走动范围"};
        for(int i=0;i<4;i++){
            int level=i;
            var it=Option(new[]{"关闭","小","中","大"}[i],()=>SetActivity(level,followEnabled));
            rangeMenu.Items.Add(it);
        }
        followItem=Option("偶尔跟随鼠标",()=>SetActivity(areaLevel,!followEnabled));
        menu.Items.Add(rangeMenu);menu.Items.Add(followItem);
        try{
            if(!testing&&File.Exists(settingsFile)){
                var p=File.ReadAllLines(settingsFile);int n;bool f;
                if(p.Length==2&&int.TryParse(p[0],out n)&&n>=0&&n<=3&&bool.TryParse(p[1],out f)){areaLevel=n;followEnabled=f;}
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
        for(int i=0;i<4;i++)((MenuItem)rangeMenu.Items[i]).IsChecked=i==areaLevel;
        followItem.IsChecked=followEnabled;
        menu.Opened+=delegate{StopMoving();};
        Loaded+=delegate{ResetOrigin();if(!testing)locomotion.Start();};
        locomotion.Interval=TimeSpan.FromMilliseconds(350);
        locomotion.Tick+=delegate{
            if(closed)return;
            if(passing&&!moving)PassThrough(false);
            FlushPush();
            var ps=PresentationSource.FromVisual(this);
            if(ps==null||ps.CompositionTarget==null||!IsVisible){StopMoving();return;}
            var pt=Forms.Cursor.Position;
            var cursor=ps.CompositionTarget.TransformFromDevice.Transform(new Point(pt.X,pt.Y));
            LastInput info=new LastInput{cbSize=8};
            bool input=GetLastInputInfo(ref info)&&info.time!=inputStamp;inputStamp=info.time;
            // Only activity timestamps and pointer position, no keyboard hooks.
            if((input&&cursor==lastCursor)||Forms.Control.MouseButtons!=Forms.MouseButtons.None)quietUntil=Now+2800;
            lastCursor=cursor;
            if(!CanMove()||Now<quietUntil){StopMoving();return;}
            if(moving){Advance(cursor,Now);return;}
            if(anim!=Idle)return;
            if(followEnabled&&Now>=nextFollow){
                nextFollow=Now+rng.Next(26000,44000);
                if(rng.Next(3)==0&&BeginMove(true,cursor))return;
            }
            if(areaLevel!=0&&Now>=nextWalk){
                nextWalk=Now+rng.Next(14000,31000);
                BeginMove(false,cursor);
            }
        };
    }
    void ResetOrigin(){
        origin=new Point(Left+Width/2,Top+size*208.0/192+71);
        cx=origin.X;floor=origin.Y;
        nextWalk=Now+rng.Next(10000,19000);
        nextFollow=Math.Max(nextFollow,Now+rng.Next(42000,84000));
    }
    bool Blocked(){
        return pressed||dragging||sliding||voiceRequested||mic!=null||draft!=null||menuActive||
            pet.ContextMenu.IsOpen||mode>=1&&mode!=2||hasFile||!IsVisible||closed;
    }
    bool CanMove(){
        return bodyOnly&&!Blocked()&&!waitingForAnswer&&!pendingPush&&!IsMouseOver;
    }
    void StopMoving(){
        if(!moving)return;
        moving=following=false;PassThrough(false);
        locomotion.Interval=TimeSpan.FromMilliseconds(350);
        nextWalk=Now+rng.Next(14000,31000);
        if(!dragging&&!closed){Play(Idle);nextIdle=Now+IdleDelay();}
    }
    static double Limit(double n,double lo,double hi){return Math.Max(lo,Math.Min(hi,n));}
    Point Bound(Point p,Rect a,bool follow){
        double up=size*208.0/192+71;
        var center=new Point(Limit(origin.X,a.Left+Width/2,a.Right-Width/2),
            Limit(origin.Y,a.Top+up,a.Bottom-Height+up));
        // Follow remains independently available when ordinary roaming is disabled.
        int r=radius[follow&&areaLevel==0?2:areaLevel];
        Vector d=p-center;
        if(d.Length>r){d.Normalize();p=center+d*r;}
        return new Point(Limit(p.X,a.Left+Width/2,a.Right-Width/2),Limit(p.Y,a.Top+up,a.Bottom-Height+up));
    }
    Point Toward(Point cursor){
        var v=cursor-new Point(cx,floor-size*208.0/384-66);
        double gap=size*.64+46;
        if(v.Length<=gap)return new Point(cx,floor);
        return new Point(cx,floor)+v*(1-gap/v.Length);
    }
    bool BeginMove(bool follow,Point cursor){
        if(!CanMove()||moving||(follow?!followEnabled:areaLevel==0))return false;
        var a=SystemParameters.WorkArea;
        var current=new Point(cx,floor);
        for(int i=0;i<6;i++){
            double angle=rng.NextDouble()*Math.PI*2;
            goal=Bound(follow?Toward(cursor):origin+new Vector(Math.Cos(angle),Math.Sin(angle)*.65)*(radius[areaLevel]*(.5+.5*rng.NextDouble())),a,follow);
            if((goal-current).Length>20)break;
        }
        if((goal-current).Length<=20||(follow&&!PassThrough(true)))return false;
        moving=true;following=follow;
        lastMove=Now;until=Now+(follow?rng.Next(1500,2550):rng.Next(2400,4200));
        if(follow)nextFollow=until+rng.Next(90000,155000);
        locomotion.Interval=TimeSpan.FromMilliseconds(32);
        return true;
    }
    void Advance(Point cursor,long t){
        if(!moving)return;
        if(!CanMove()||t>=until){StopMoving();return;}
        var a=SystemParameters.WorkArea;
        if(following)goal=Bound(Toward(cursor),a,true);
        Point p=new Point(cx,floor);
        Vector d=goal-p;
        if(d.Length<2){StopMoving();return;}
        double step=Math.Min(d.Length,Math.Max(0,Math.Min(65,t-lastMove))*(following?.112:.062));
        lastMove=t;d.Normalize();
        var target=Bound(p+d*step,a,following);
        if(!following&&(cursor-new Point(target.X,target.Y-size*208.0/384-66)).Length<size*.7+38){StopMoving();return;}
        Step(target-p);
        cx=target.X;floor=target.Y;
        Left=Math.Round(cx-Width/2);Top=Math.Round(floor-size*208.0/192-71);
    }
    void FlushPush(){
        if(!pendingPush)return;
        if(bodyOnly&&mode==1&&!IsActive&&!hasFile&&!pressed&&!dragging&&mic==null&&draft==null&&
            !menuActive&&!pet.ContextMenu.IsOpen&&IsVisible)mode=0;
        if(Blocked())return;
        pendingPush=false;SetMode(2);scroll.ScrollToTop();React(Jump);
        if(ShowInTaskbar)Title="DotDesk · 新消息 "+DateTime.Now.ToString("HH:mm:ss")+" · "+(++pushCount);
    }
}
