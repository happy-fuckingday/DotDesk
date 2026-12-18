using System;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Interop;
partial class Pet {
    bool MotionCheck(){
        SetMode(0);waitingForAnswer=false;pendingPush=false;FoldIfIdle(false);
        ResetOrigin();
        var desk=SystemParameters.WorkArea;
        var far=new Point(desk.Right-15,desk.Bottom-15);
        var fg=GetForegroundWindow();
        var handle=new WindowInteropHelper(this).Handle;
        int style=GetStyle(handle,-20);
        for(int n=1;n<=3;n++){
            SetActivity(n,true);
            if(!((MenuItem)rangeMenu.Items[n]).IsChecked)return false;
            var p=Bound(origin+new Vector(1500,0),desk,false);
            if(Math.Abs((p-origin).Length-radius[n])>.1)return false;
            for(int j=0;j<24;j++){
                var v=new Vector(Math.Cos(Math.PI*j/12),Math.Sin(Math.PI*j/12));
                p=Bound(origin+v*5000,desk,false);
                if((p-origin).Length>radius[n]+.001||p.X-Width/2<desk.Left-.01||p.X+Width/2>desk.Right+.01||
                  p.Y-size*208.0/192-71<desk.Top-.01||p.Y-size*208.0/192-71+Height>desk.Bottom+.01)return false;
            }
            if(!BeginMove(false,far))return false;
            var t=lastMove;
            for(int j=1;j<150&&moving;j++){
                Advance(far,t+32*j);
                if((new Point(cx,floor)-origin).Length>radius[n]+.01||Left<desk.Left||Left+Width>desk.Right+.01||
                    Top<desk.Top||Top+Height>desk.Bottom+.01)return false;
            }
            if(moving||passing||anim!=Idle)return false;
            cx=origin.X;floor=origin.Y;Layout();
        }
        SetActivity(0,false);
        if(BeginMove(false,far)||BeginMove(true,far)||followItem.IsChecked)return false;
        SetActivity(0,true);
        if(BeginMove(false,far)||!BeginMove(true,far)||nextFollow-until<90000)return false;
        if((GetStyle(handle,-20)&passFlags)!=passFlags)return false;
        Advance(far,lastMove+35);
        if(cx<=origin.X||floor<=origin.Y)return false;
        Advance(far,until+1);
        if(moving||passing||anim!=Idle||GetStyle(handle,-20)!=style||fg!=GetForegroundWindow())return false;
        SetActivity(2,false);
        if(BeginMove(true,far)||!BeginMove(false,far))return false;
        menuActive=true;Advance(far,Now+35);if(moving||CanMove())return false;menuActive=false;
        SetActivity(2,true);
        pressed=true;if(CanMove())return false;pressed=false;
        dragging=true;if(CanMove())return false;dragging=false;
        hasFile=true;if(CanMove())return false;hasFile=false;
        mode=1;if(CanMove())return false;mode=0;
        if(!BeginMove(true,far))return false;
        ShowTools();if(moving||passing||CanMove())return false;
        return true;
    }
}
