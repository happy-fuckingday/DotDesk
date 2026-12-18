using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Text.RegularExpressions;
using System.Linq;

partial class Pet {
    static string Chat, botName;
    static bool setupNeeded;
    static string ConfigPath { get{return System.IO.Path.Combine(dir,"target.txt");} }
    static bool ParseTarget(string url,string name){
        Uri u;
        if(!Uri.TryCreate(url.Trim(),UriKind.Absolute,out u)||u.Scheme!="https"||u.Host!="chatgpt.com"||!u.IsDefaultPort||u.UserInfo.Length>0||
            !Regex.IsMatch(u.AbsolutePath,@"^/dots/[A-Za-z0-9_~-]+/?$")||String.IsNullOrWhiteSpace(name)||name.Trim().Length>64||name.Contains("\n")||name.Contains("\r"))return false;
        Chat=u.GetLeftPart(UriPartial.Path).TrimEnd('/');
        botName=name.Trim();return true;
    }
    static bool Configure(bool prompt){
        try{
            if(File.Exists(ConfigPath)){
                string[] lines=File.ReadAllLines(ConfigPath);
                if(lines.Length==2&&ParseTarget(lines[0],lines[1])&&!prompt)return true;
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
        var w=new Window{Title="DotDesk 连接设置",Width=520,SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=Brushes.White,FontFamily=new FontFamily("Microsoft YaHei UI")};
        var box=new StackPanel{Margin=new Thickness(26)};
        w.Content=box;
        var addr=new TextBox{Text=Chat??"",Padding=new Thickness(8),Margin=new Thickness(0,6,0,13)};
        var name=new TextBox{Text=botName??"",Padding=new Thickness(8),Margin=new Thickness(0,6,0,13),MaxLength=64};
        box.Children.Add(new TextBlock{Text="连接自己的 Dot",FontSize=21,FontWeight=FontWeights.Bold,Margin=new Thickness(0,0,0,14)});
        box.Children.Add(new TextBlock{Text="个人对话地址（https://chatgpt.com/dots/…）"});box.Children.Add(addr);
        box.Children.Add(new TextBlock{Text="Dot 昵称（与对话页顶部一致）"});box.Children.Add(name);
        var note=new TextBlock{Text="本机保存地址和昵称。请勿填写密码或验证码。首次登录后，右键桌宠选择“连接原私聊”。",TextWrapping=TextWrapping.Wrap,Foreground=Brushes.DimGray};
        box.Children.Add(note);
        var go=new Button{Content="保存并启动",Padding=new Thickness(19,8,19,8),HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,18,0,0),IsDefault=true};
        go.Click+=delegate{
            if(!ParseTarget(addr.Text,name.Text)){note.Text="请填写个人对话的完整地址和昵称。仅支持 chatgpt.com/dots/ 后带一个会话标识的地址。";return;}
            try{Directory.CreateDirectory(dir);File.WriteAllLines(ConfigPath,new[]{Chat,botName});}
            catch(Exception){note.Text="无法写入本地配置，请检查当前用户的本地应用数据目录权限。";return;}
            w.DialogResult=true;
        };
        box.Children.Add(go);setupNeeded=true;
        return w.ShowDialog()==true;
    }
    void EditTarget(){
        var old=Chat;var name=botName;
        if(Configure(true)){
            StopSpeech();receivedOnce=false;latestTitle="Dot";latestLine="正在连接…";Go();
        }else{Chat=old;botName=name;}
    }
    // Custom local atlas first; then bundled Lab Dot art; finally a vector fallback.
    void CreateAvatar(){
        BitmapSource custom=null;
        var skin=System.IO.Path.Combine(dir,"pet.png");
        if(!testing&&File.Exists(skin))try{
            using(var stream=File.OpenRead(skin)){
                var img=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
                if(img.PixelWidth==1536&&img.PixelHeight==2288)custom=img;
            }
        }catch(Exception){custom=null;}
        bool bundled=custom==null;
        BitmapSource cross=null;
        if(bundled)using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("lab-dot-atlas.png")){
            if(stream!=null){
                var img=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
                if(img.PixelWidth==1536&&img.PixelHeight==2288)custom=img;
            }
        }
        if(bundled&&custom!=null)using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("lab-dot-cross.png")){
            if(stream!=null){
                var sprite=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
                var art=new DrawingVisual();
                RenderOptions.SetBitmapScalingMode(art,BitmapScalingMode.HighQuality);
                using(var paint=art.RenderOpen())paint.DrawImage(sprite,new Rect(3,3,186,198));
                var tile=new RenderTargetBitmap(192,208,96,96,PixelFormats.Pbgra32);
                tile.Render(art);tile.Freeze();cross=tile;
            }
        }
        if(testing&&(custom==null||cross==null))throw new InvalidDataException("Missing bundled Lab Dot artwork");
        for(int r=0;r<frames.Length;r++){
            frames[r]=new BitmapSource[speed[r].Length];
            for(int i=0;i<frames[r].Length;i++){
                if(custom!=null&&r<Cross){
                    var tile=new CroppedBitmap(custom,new Int32Rect(i%8*192,(r+i/8)*208,192,208));tile.Freeze();frames[r][i]=tile;
                    continue;
                }
                if(custom!=null){frames[r][i]=i==1&&cross!=null?cross:frames[Idle][i==1?2:0];continue;}
                double cycle=Math.PI*2*i/speed[r].Length;
                bool run=r==Right||r==Leftward;
                double bob=run?7*Math.Abs(Math.Sin(cycle)):r==Jump?33*Math.Sin(i*Math.PI/4):3*(1-Math.Cos(cycle));
                double dx=run?(r==Right?10:-10):r==Look?12*Math.Sin(cycle):0;
                double dy=r==Look?-9*Math.Cos(cycle):r==Think?6:r==Listen?-5:0;
                var visual=new DrawingVisual();
                using(var d=visual.RenderOpen()){
                    Brush rim=Hex("#123245"),shell=Hex("#64DDC8"),screen=Hex("#112736"),light=Hex("#F4FFFF"),accent=Hex("#FFB64A");
                    Pen edge=new Pen(rim,4),glow=new Pen(light,7){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
                    d.PushTransform(new TranslateTransform(0,-bob));
                    d.DrawLine(new Pen(rim,6),new Point(96,77),new Point(96+dx,52));
                    d.DrawEllipse(accent,edge,new Point(96+dx,48),10,10);
                    foreach(int k in new[]{-1,1}){
                        double step=run?k*15*Math.Sin(cycle):0;
                        d.DrawEllipse(shell,edge,new Point(96+k*36+step,175-Math.Max(0,step)),20,13);
                        double arm=k==1&&r==Wave?45*Math.Sin(Math.PI*i/3):r==Busy?14*(1+k*Math.Sin(cycle)):r==Listen&&k==1?22:0;
                        d.DrawEllipse(shell,edge,new Point(96+k*75,136-arm),13,19);
                    }
                    d.DrawRoundedRectangle(shell,edge,new Rect(25,64,142,107),43,43);
                    d.DrawRoundedRectangle(screen,null,new Rect(36,77,120,80),32,32);
                    foreach(int k in new[]{-1,1}){
                        var pt=new Point(96+k*25+dx,115+dy);
                        if(r==Cross&&i==1){
                            d.DrawLine(glow,new Point(pt.X-8,pt.Y-8),new Point(pt.X+8,pt.Y+8));
                            d.DrawLine(glow,new Point(pt.X+8,pt.Y-8),new Point(pt.X-8,pt.Y+8));
                        }else{
                            bool blink=(r==Idle&&i==2)||(r==Sigh&&i>1&&i<6);
                            d.DrawEllipse(light,null,pt,blink?11:8,blink?2:14);
                        }
                    }
                    d.Pop();
                }
                var bmp=new RenderTargetBitmap(192,208,96,96,PixelFormats.Pbgra32);bmp.Render(visual);bmp.Freeze();frames[r][i]=bmp;
            }
        }
    }
}
