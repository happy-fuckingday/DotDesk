using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Forms=System.Windows.Forms;
using System.Threading.Tasks;
partial class Pet {
    Forms.NotifyIcon tray;
    Forms.ContextMenuStrip trayMenu;
    System.Drawing.Icon trayIcon;
    void RestorePet(){
        if(closed)return;
        if(!IsVisible)Show();
        WindowState=WindowState.Normal;
        ShowTools();Layout();
        Topmost=true;
    }
    void ToggleTray(){
        if(!IsVisible){RestorePet();Greet();return;}
        StopSpeech();Layout();Hide();
    }
    void TraySetup(){
        if(tray!=null)return;
        trayMenu=new Forms.ContextMenuStrip();
        var toggle=trayMenu.Items.Add("隐藏桌宠",null,(s,e)=>ToggleTray());
        trayMenu.Opening+=(s,e)=>{StopMoving();menuActive=true;toggle.Text=IsVisible?"隐藏桌宠":"显示桌宠";};
        trayMenu.Closed+=delegate{menuActive=false;};
        trayMenu.Items.Add("给 Dot 发消息",null,(s,e)=>{RestorePet();SetMode(1);});
        trayMenu.Items.Add("× 眼睛",null,(s,e)=>{RestorePet();React(Cross);});
        trayMenu.Items.Add(new Forms.ToolStripSeparator());
        trayMenu.Items.Add("退出桌宠",null,(s,e)=>Dispatcher.BeginInvoke(new Action(Close)));
        trayIcon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        tray=new Forms.NotifyIcon{Icon=trayIcon,Text="DotDesk",ContextMenuStrip=trayMenu};
        tray.MouseClick+=(s,e)=>{if(e.Button==Forms.MouseButtons.Left)ToggleTray();};
        tray.Visible=true;
    }
    void TrayCleanup(){
        if(tray!=null){tray.Visible=false;tray.Dispose();tray=null;}
        if(trayMenu!=null){trayMenu.Dispose();trayMenu=null;}
        if(trayIcon!=null){trayIcon.Dispose();trayIcon=null;}
    }
}
