using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

partial class Pet {
    readonly DispatcherTimer foldTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(5)};
    bool bodyOnly;
    void ArmFold(){
        foldTimer.Stop();
        if(!closed&&!bodyOnly&&IsVisible&&(mode==0||mode==2||mode==1&&!IsActive))
            foldTimer.Start();
    }
    void ShowTools(){
        StopMoving();
        if(bodyOnly){bodyOnly=false;Layout();}
        ArmFold();
    }
    void FoldIfIdle(bool checkPointer){
        foldTimer.Stop();
        if(closed||bodyOnly||!IsVisible||mode==3||mode==4||mode==1&&(IsActive||!ready))return;
        if(pressed||dragging||sliding||mic!=null||voiceRequested||draft!=null||
           pet.ContextMenu.IsOpen||checkPointer&&IsMouseOver){ArmFold();return;}
        bodyOnly=true;
        // Preserve the original window coordinates and the live editor, but
        // remove the controls from hit testing so the desktop is usable.
        dock.Visibility=Visibility.Collapsed;
        card.Visibility=Visibility.Collapsed;
        stage.Visibility=Visibility.Hidden;
    }
    void AttachFold(){
        foldTimer.Tick+=delegate{FoldIfIdle(true);};
        MouseEnter+=delegate{ShowTools();};
        MouseLeave+=delegate{ArmFold();};
        pet.MouseEnter+=delegate{ShowTools();};
        pet.ContextMenu.Opened+=delegate{ShowTools();foldTimer.Stop();};
        pet.ContextMenu.Closed+=delegate{ArmFold();};
        Deactivated+=delegate{ArmFold();};
        Activated+=delegate{ShowTools();};
        IsVisibleChanged+=delegate{if(IsVisible)ShowTools();else foldTimer.Stop();};
        Loaded+=delegate{ArmFold();};
    }
    const int Idle=0,Right=1,Leftward=2,Wave=3,Jump=4,Sigh=5,Listen=6,Busy=7,Think=8,Look=9,Cross=10;
    readonly BitmapSource[][] frames=new BitmapSource[11][];
    readonly int[][] speed={
        new[]{300,110,110,150,150,460},new[]{95,88,88,96,95,88,88,96},new[]{95,88,88,96,95,88,88,96},
        new[]{140,155,155,220},new[]{135,110,150,115,165},new[]{150,150,150,170,210,160,145,220},
        new[]{150,150,175,200,160,250},new[]{140,140,165,165,140,230},new[]{170,200,180,200,190,260},
        new[]{90,90,90,90,90,90,90,90,90,90,90,90,90,90,90,90},
        new[]{100,2100,110}
    };
    readonly Random rng=new Random();
    readonly System.Diagnostics.Stopwatch watch=System.Diagnostics.Stopwatch.StartNew();
    long Now{get{return watch.ElapsedMilliseconds;}}
    long nextIdle,lastWave=-10000,lastStep,lastReply=-9000,turnTime;
    bool dragging,waitingForAnswer,receivedOnce;
    int[] lookSequence={4,3,2,3,4,5,6,5,4};
    int stepIndex,walkDir=Right,walkDelay=85,lastIdle=-1,nextAction=-1;
    Point down,previous;
    double homeX,homeY;
    long IdleDelay(){return waitingForAnswer?rng.Next(2400,4800):rng.Next(9600,19400);}
    void Play(int row){
        anim=row;stepIndex=0;
        if(row==Look){
            int d=rng.Next(2)==0?1:-1;
            lookSequence=new[]{0,d,2*d,3*d,4*d,4*d,4*d,3*d,2*d,d,0};
            for(int i=0;i<lookSequence.Length;i++)lookSequence[i]=(lookSequence[i]+16)%16;
        }
        frame=row==Look?lookSequence[0]:0;
        RenderFrame();
    }
    void RenderFrame(){
        timer.Stop();
        pet.Source=frames[anim][frame];
        int delay=anim==Leftward||anim==Right?walkDelay:speed[anim][frame];
        if(anim==Idle&&frame==5)delay+=rng.Next(100,660);
        timer.Interval=TimeSpan.FromMilliseconds(delay);timer.Start();
    }
    void React(int row){
        if(dragging){nextAction=row;return;}
        Play(row);nextIdle=Now+IdleDelay();
    }
    void Greet(){
        if(!dragging&&anim==Idle&&Now-lastWave>6000){
            lastWave=Now;React(Wave);
        }
    }
    void Tick(object sender,EventArgs e){
        if(dragging||moving){
            if(Now-lastStep>165){if(anim!=Idle)Play(Idle);else{frame=(frame+1)%6;RenderFrame();}return;}
            if(anim!=walkDir){Play(walkDir);return;}
            frame=(frame+1)%8;RenderFrame();return;
        }
        if(anim==Idle&&Now>=nextIdle){
            int[] choices=waitingForAnswer?new[]{Think,Listen,Busy}:new[]{Look,Listen,Busy,Think,Wave,Look,Jump,Cross};
            int row=choices[rng.Next(choices.Length)];
            if(row==lastIdle)row=row==Look?Listen:Look;
            lastIdle=row;React(row);return;
        }
        if(anim==Look){
            if(++stepIndex>=lookSequence.Length){Play(Idle);return;}
            frame=lookSequence[stepIndex];
        }else if(++frame==frames[anim].Length){Play(Idle);return;}
        RenderFrame();
    }
    Point ScreenPoint(MouseEventArgs e){
        Point screen=PointToScreen(e.GetPosition(this));
        return PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice.Transform(screen);
    }
    void Step(Vector motion){
        if(motion.Length<.5)return;
        long t=Now;
        int dir=Math.Abs(motion.X)>=.8?motion.X>0?Right:Leftward:walkDir;
        if(dir!=walkDir&&(t-turnTime>65||Math.Abs(motion.X)>5)){walkDir=dir;turnTime=t;}
        double pace=motion.Length/Math.Max(1,t-lastStep);
        walkDelay=(int)Math.Max(62,Math.Min(118,118-pace*50));
        lastStep=t;
        if(anim!=walkDir)Play(walkDir);
    }
    void BeginDrag(Point p){
        StopMoving();down=previous=p;homeX=Left;homeY=Top;
        dragging=false;walkDir=Right;turnTime=Now-120;lastStep=Now;
    }
    void DragTo(Point current){
        Vector delta=current-down;
        if(!dragging&&delta.Length<4)return;
        dragging=true;
        Step(current-previous);previous=current;
        var a=SystemParameters.WorkArea;
        Left=Math.Round(Math.Max(a.Left,Math.Min(a.Right-Width,homeX+delta.X)));
        Top=Math.Round(Math.Max(a.Top,Math.Min(a.Bottom-Height,homeY+delta.Y)));
    }
    void EndDrag(){
        pressed=false;
        if(!dragging)return;
        dragging=false;
        cx=Left+Width/2;floor=Top+size*208.0/192+71;
        Layout();ResetOrigin();ArmFold();if(!testing)Save();
        int row=nextAction;nextAction=-1;
        React(row<0?Idle:row);
    }
    void AttachMotion(){
        nextIdle=Now+IdleDelay();
        pet.MouseEnter+=delegate{Greet();};
        pet.MouseLeftButtonDown+=(s,e)=>{
            BeginDrag(ScreenPoint(e));pressed=pet.CaptureMouse();e.Handled=true;
        };
        pet.MouseMove+=(s,e)=>{
            if(!pressed)return;
            if(e.LeftButton!=MouseButtonState.Pressed){EndDrag();pet.ReleaseMouseCapture();return;}
            DragTo(ScreenPoint(e));
        };
        pet.LostMouseCapture+=delegate{if(pressed)EndDrag();};
        pet.MouseLeftButtonUp+=(s,e)=>{
            if(!pressed)return;
            bool moved=dragging;EndDrag();pet.ReleaseMouseCapture();e.Handled=true;
            if(moved)return;
            if(mode==3)Go();else Toggle();
        };
    }
    readonly ScrollViewer scroll=new ScrollViewer();
    readonly StackPanel contentLines=new StackPanel();
    readonly Border rail=new Border(),thumb=new Border();
    int inputHeight=48;
    double grabY,grabOffset;
    bool sliding;
    void BuildCard(){
        card.Cursor=Cursors.Hand;
        foreach(var line in new[]{subject,detail}){
            line.TextWrapping=TextWrapping.Wrap;line.TextTrimming=TextTrimming.None;
            line.FontSize=13.5;line.LineHeight=20;line.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
            contentLines.Children.Add(line);
        }
        subject.FontWeight=FontWeights.Bold;subject.Foreground=Brushes.White;detail.Foreground=Hex("#D3D3D3");
        scroll.VerticalScrollBarVisibility=ScrollBarVisibility.Hidden;
        scroll.HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled;
        scroll.CanContentScroll=false;scroll.PanningMode=PanningMode.VerticalOnly;
        scroll.Content=contentLines;
        scroll.Margin=new Thickness(18,9,18,9);
        var pane=new Grid();pane.Children.Add(scroll);
        rail.Width=13;rail.HorizontalAlignment=HorizontalAlignment.Right;rail.Margin=new Thickness(0,16,3,16);
        rail.Background=Brushes.Transparent;rail.Cursor=Cursors.Arrow;
        thumb.Width=4;thumb.Background=Hex("#9A9A9A");thumb.CornerRadius=new CornerRadius(2);
        thumb.VerticalAlignment=VerticalAlignment.Top;thumb.IsHitTestVisible=false;
        rail.Child=thumb;pane.Children.Add(rail);
        rail.MouseLeftButtonDown+=(s,e)=>{
            e.Handled=true;
            double y=e.GetPosition(rail).Y;
            double range=Math.Max(1,rail.ActualHeight-thumb.Height);
            if(y<thumb.Margin.Top||y>thumb.Margin.Top+thumb.Height)
                scroll.ScrollToVerticalOffset(Math.Max(0,Math.Min(1,(y-thumb.Height/2)/range))*scroll.ScrollableHeight);
            grabOffset=scroll.VerticalOffset;grabY=y;
            sliding=rail.CaptureMouse();
        };
        rail.MouseMove+=(s,e)=>{
            if(sliding)scroll.ScrollToVerticalOffset(grabOffset+(e.GetPosition(rail).Y-grabY)*scroll.ScrollableHeight/Math.Max(1,rail.ActualHeight-thumb.Height));
        };
        rail.MouseLeftButtonUp+=(s,e)=>{sliding=false;rail.ReleaseMouseCapture();e.Handled=true;};
        rail.LostMouseCapture+=delegate{sliding=false;};
        card.PreviewMouseWheel+=(s,e)=>{
            if(scroll.ScrollableHeight<=0)return;
            scroll.ScrollToVerticalOffset(scroll.VerticalOffset-e.Delta/120.0*60);e.Handled=true;
        };
        card.MouseLeftButtonUp+=(s,e)=>{if(!sliding&&!rail.IsMouseOver)SetMode(1);};
        card.Child=pane;root.Children.Add(card);
        scroll.ScrollChanged+=delegate{UpdateThumb();};
        rail.SizeChanged+=delegate{UpdateThumb();};
    }
    void UpdateThumb(){
        if(scroll.ScrollableHeight<.5||scroll.ExtentHeight<1){rail.Visibility=Visibility.Hidden;return;}
        rail.Visibility=Visibility.Visible;
        double h=rail.ActualHeight;if(h<1)return;
        thumb.Height=Math.Max(19,Math.Round(h*scroll.ViewportHeight/scroll.ExtentHeight));
        thumb.Margin=new Thickness(0,Math.Round((h-thumb.Height)*scroll.VerticalOffset/scroll.ScrollableHeight),0,0);
    }
    void MeasureCard(double width,double available){
        subject.Text=latestTitle;detail.Text=latestLine;
        contentLines.Width=Math.Floor(width-38);
        var constraint=new Size(contentLines.Width,double.PositiveInfinity);
        subject.InvalidateMeasure();detail.InvalidateMeasure();
        subject.Measure(constraint);detail.Measure(constraint);
        contentLines.InvalidateMeasure();
        double maximum=Math.Max(2,Math.Min(8,Math.Floor((available-20)/20)))*20+20;
        double textHeight=Math.Ceiling(subject.DesiredSize.Height+detail.DesiredSize.Height);
        card.Height=Math.Max(60,Math.Min(maximum,textHeight+20));
        card.CornerRadius=new CornerRadius(card.Height<=61?30:21);
    }
    void Receive(string question,string answer,string state){
        bool different=latestTitle!=question, wasWaiting=waitingForAnswer;
        waitingForAnswer=state=="waiting";
        if(waitingForAnswer&&!wasWaiting)React(Think);
        bool fresh=state=="answer"&&receivedOnce&&(wasWaiting||different||latestLine!=answer);
        if(fresh&&!moving&&mode==2&&!bodyOnly&&Now-lastReply>3200){
            lastReply=Now;React(Jump);
        }
        receivedOnce=state!="connected";
        latestTitle=question;latestLine=answer;
        if(different||wasWaiting!=waitingForAnswer)scroll.ScrollToTop();
        if(!dragging){
            if(mode==2&&fresh&&IsVisible&&!bodyOnly)ArmFold();
            if(!bodyOnly)Layout();
        }
    }
}
