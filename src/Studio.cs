using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Markup;
partial class Hub {
 readonly DispatcherTimer poll=new DispatcherTimer{Interval=TimeSpan.FromSeconds(30)};int seconds=30,system=0;bool[] fn={false,false};int layer{get{return system*2+(fn[system]?1:0);}}
 Button[] layers=new Button[3];TextBlock last,layerTitle,deviceSystem;byte[] maps,defaults;int mapSlot=-1;HashSet<int> pressed=new HashSet<int>();
 static string[] modeNames={"标准","RT","自定义"};static string[] titles={"Win","Win Fn","Mac","Mac Fn"};
 static ControlTemplate round=(ControlTemplate)XamlReader.Parse("<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'><Border Name='edge' CornerRadius='8' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center' RecognizesAccessKey='False'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='edge' Property='Opacity' Value='0.76'/></Trigger><Trigger Property='IsPressed' Value='True'><Setter TargetName='edge' Property='Opacity' Value='0.52'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
 LinearGradientBrush Grad(string a,string b,double angle){return new LinearGradientBrush(((SolidColorBrush)B(a)).Color,((SolidColorBrush)B(b)).Color,angle);}
 StackPanel Card(Panel parent){var c=new StackPanel();parent.Children.Add(new Border{Background=B(light?"#FFFFFFFF":"#FF242536"),BorderBrush=B(light?"#F5FFFFFF":"#323348"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(21),Padding=new Thickness(14,9,14,9),Margin=new Thickness(0,0,0,11),Child=c});return c;}
 void Active(Button b,bool yes){b.Background=yes?Grad("#BD416E","#AC315F",30):(Brush)Brushes.Transparent;b.BorderBrush=Brushes.Transparent;b.Foreground=yes?Brushes.White:ink;}
 TextBlock pageHeading;
 static readonly string[] pageNames={"灯光","磁轴与 RT","按键设置","宏管理","按键测试","方案与备份","灯光","设备设置"};
 void StyleRail(Button b,int index){
  string[] icons={"","\uE9D9","\uE765","\uE768","\uE73A","\uE8B7","\uE706","\uE713"};
  var line=new StackPanel{Orientation=Orientation.Horizontal,Width=134};
  line.Children.Add(new TextBlock{Text=icons[index],FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=17,Width=32,VerticalAlignment=VerticalAlignment.Center});
  line.Children.Add(new TextBlock{Text=pageNames[index],FontSize=14});b.Content=line;b.Height=49;
 }
 void QuickEffects(){
  var row=new WrapPanel();panel.Children.Add(row);SceneMenu50(row);int[] ids={7,6,10,13,20,3};
  string[] tones={"#FF85BC","#5A9FFF","#9870EE","#28BCAF","#E6A648","#E77995"};
  for(int i=0;i<ids.Length;i++){
   int id=ids[i];var b=Btn(row,EffectName(id),()=>{StopReal();lightEdited=true;chosen="";fx=id;Editor();});
   var line=new StackPanel{Orientation=Orientation.Horizontal};
   line.Children.Add(new Border{Width=14,Height=14,CornerRadius=new CornerRadius(7),Background=Grad(tones[i],tones[(i+1)%6],50),Margin=new Thickness(0,0,8,0)});
   line.Children.Add(new TextBlock{Text=EffectName(id)});b.Content=line;b.Width=151;
   b.Background=B(fx==id?(light?"#FCE4EE":"#483964"):(light?"#FCE4EE":"#303244"));b.BorderBrush=Brushes.Transparent;if(fx==id)Active(b,true);
  }

 }
 Button systemApply; StackPanel actions; ScrollViewer editorScroll; int lastPage=-1;
 StackPanel FixedSection(DockPanel host,Dock side){
  var stack=new StackPanel{Width=1010};
  var view=new Viewbox{Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,Child=stack,MaxHeight=side==Dock.Top?510:112};
  DockPanel.SetDock(view,side);host.Children.Add(view);return stack;
 }
 void Draw(){Background=Grad(light?"#FFF7F8":"#141521",light?"#FFF1F4":"#1C1C2D",28);var shell=new DockPanel{Background=Background,Margin=new Thickness(10)};Content=shell;
  var side=new StackPanel{Width=184,Margin=new Thickness(0,0,10,0)};
  var rail=new ScrollViewer{Content=side,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};DockPanel.SetDock(rail,Dock.Left);shell.Children.Add(rail);
  var nav=side;var brand=Row(nav);brand.Margin=new Thickness(0,12,0,14);
  brand.Children.Add(new Border{Width=36,Height=36,CornerRadius=new CornerRadius(12),Background=Grad("#CF5485","#AC315F",50),Child=new TextBlock{Text="\uE765",FontSize=21,Foreground=Brushes.White,FontFamily=new FontFamily("Segoe MDL2 Assets"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}});
  var brandText=new StackPanel();brand.Children.Add(brandText);T(brandText,"KZZI Hub",17).FontWeight=FontWeights.Bold;T(brandText,"GT68 HE",12).Foreground=muted;
  var main=new DockPanel();shell.Children.Add(main);var root=FixedSection(main,Dock.Top);
  var h=Row(root);h.Margin=new Thickness(4,2,4,10);pageHeading=T(h,"",24);pageHeading.FontWeight=FontWeights.Bold;pageHeading.Width=306;status=T(h,online?"● 已连接":"○ 待读取",13);status.MaxWidth=145;status.Foreground=mint;badge=T(h,"",14);badge.FontWeight=FontWeights.SemiBold;SetBadge();Btn(h,"立即刷新",()=>MonitorSlot(true));repairButton=Btn(h,"修复连接",RepairConnection);repairButton.ToolTip="点击后重启 GT68 HE 一次，键盘会短暂断开，仅重启本机已授权的键盘";Btn(h,light?"深色":"浅色",()=>{Stop();light=!light;Draw();});
 string[] labels={"离线试灯","磁轴与 RT","按键设置","宏管理","按键测试","方案与备份","灯光","设备设置"};
 foreach(int i in new[]{6,2,1,4,3,5,7}){
  int n=i;
  tabs[i]=Btn(nav,labels[i],()=>{Stop();tab=n;Editor();if(tab==6&&live==null&&!suspended)MonitorSlot(true);if(tab==7&&pref==null&&!suspended)ReadPrefs();});
  StyleRail(tabs[i],i);
 }
 tabs[0]=tabs[6];
 var board=keyboardCard=Card(root);var r=layerTools=Row(board);layers[0]=Btn(r,"Win",()=>ChangeLayer(0));layers[1]=Btn(r,"Mac",()=>ChangeLayer(1));layers[2]=Btn(r,"Fn",()=>ChangeLayer(2));layerTitle=T(r,"",14);layerTitle.Foreground=mint;Btn(r,"读取四层",ReadLayers);systemApply=Btn(new StackPanel(),"应用系统到键盘",()=>{if(live==null||maps==null||mapSlot!=active){Say("请先读取四层，再应用 Win 或 Mac 系统。Fn 仅切换查看层。");return;}ApplyLight(1,new byte[]{(byte)((live.page[1]&240)|4*active|2*system)});});((Panel)systemApply.Parent).Children.Remove(systemApply);deviceSystem=T(r,"",13);last=T(r,"按下任意键试试",14);last.Foreground=mint;last.FontWeight=FontWeights.Bold;
 CurrentBar(board);var canvas=new Canvas{Width=960,Height=265};var grad=Grad(light?"#FFAECF":"#25475A",light?"#F0AEC2":"#56364F",8);grad.GradientStops.Add(new GradientStop(((SolidColorBrush)B(light?"#EDC6F7":"#314968")).Color,.36));grad.GradientStops.Add(new GradientStop(((SolidColorBrush)B(light?"#BDB3FA":"#433C6C")).Color,.65));deckNormal=grad;board.Children.Add(deck=new Border{Background=grad,Child=canvas,CornerRadius=new CornerRadius(14),Padding=new Thickness(7),Margin=new Thickness(0,7,0,5)});for(int i=0;i<68;i++){int n=i;var b=keys[i]=Btn(canvas,names[i],()=>{selected=n;origin=n;pulse=phase;Pulse51(n);if(tab!=3)Editor();else Paint();});b.Width=pos[i*3+2]*60-5;b.Height=48;b.Padding=new Thickness(0);b.Margin=new Thickness(2.5);b.FontSize=12;b.FontWeight=FontWeights.SemiBold;b.Focusable=false;Canvas.SetLeft(b,pos[3*i]*60);Canvas.SetTop(b,pos[3*i+1]*53);}
 InitPreview(board);var footer=Card(FixedSection(main,Dock.Bottom));var footerLine=new DockPanel();footer.Children.Add(footerLine);actions=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(actions,Dock.Right);footerLine.Children.Add(actions);var feedback=new StackPanel{VerticalAlignment=VerticalAlignment.Center};footerLine.Children.Add(feedback);
 var body=new StackPanel{Width=1010};panel=Card(body);actions.SetBinding(UIElement.IsEnabledProperty,new System.Windows.Data.Binding("IsEnabled"){Source=panel});editorScroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=new Viewbox{Child=body,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,VerticalAlignment=VerticalAlignment.Top}};main.Children.Add(editorScroll);
 main.SizeChanged+=(sender,args)=>{((Viewbox)main.Children[0]).MaxHeight=Math.Min(510,main.ActualHeight*.60);};
 var f=filesRow=new StackPanel{Orientation=Orientation.Horizontal};Btn(f,"导入与对比",Open);Btn(f,"撤销载入",()=>Import38(true));Btn(f,"通信诊断",()=>System.Windows.MessageBox.Show(this,Hid.Recent(),"通信诊断"));Btn(f,"导出完整方案",()=>Save(true));Btn(f,"新方案",()=>{if(Confirm("清空当前草稿？")){Atomic38(RestoreFile,CaptureBundle().Json());SetBundle(Decode(new Plan().Json()));saved=p.Json();path=null;Editor();}});bool keep=stay!=null&&stay.IsChecked==true;stay=new CheckBox{Content="关闭到托盘",Foreground=ink,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12),IsChecked=keep};note=T(feedback,"草稿自动保存在本机 · 应用前会显示修改范围",13);note.Foreground=mint;Editor();}
 void ChangeLayer(int n){if(n==2)fn[system]=!fn[system];else system=n;if(tab==3){Paint();return;}tab=2;Editor();}
 string Draft(KeyPlan k){return layer==0?k.Main:layer==1?k.Fn:layer==2?k.Mac:k.MacFn;}
 void Draft(KeyPlan k,string v){if(layer==0)k.Main=v;else if(layer==1)k.Fn=v;else if(layer==2)k.Mac=v;else k.MacFn=v;}
 string Actual(int i){return ActualLayer(i,layer);}
 string ActualLayer(int i,int layer){if(maps==null||mapSlot!=active){if(system==1&&i==59)return "Opt";if(system==1&&i==60)return "Cmd";if(layer%2==1&&Reference(i)!=null)return Reference(i);return names[i];}int code=codes[i];for(int j=0;j<128;j++){int a=j*3;if(!(code==255?defaults[a]==240&&defaults[a+1]==255&&defaults[a+2]==1:defaults[a]==16&&defaults[a+1]==(code>=224?1<<(code-224):0)&&defaults[a+2]==(code>=224?0:code)))continue;int z=layer*512+a;int m=maps[z+1],c=maps[z+2];if(maps[z]==240&&m==255)return "Fn";if(maps[z]==240&&c==0&&Special(m)!=null)return Special(m);if(maps[z]==16){if(m==0&&Standard(c)!=null)return Standard(c);if(c==0&&m>0&&(m&(m-1))==0)c=224+(int)Math.Log(m,2);if(system==1&&c==227)return "Cmd";if(system==1&&c==226)return "Opt";int id=Array.IndexOf(codes,c);if(id>=0)return names[id];if(c>=58&&c<=69)return "F"+(c-57);if(c==53)return "~";if(c==74)return "Home";}return BitConverter.ToString(maps,z,3);}return "?";}
 void Paint(){if(layerTitle==null)return;for(int j=0;j<3;j++)Active(layers[j],j==2?fn[system]:j==system);layers[2].Content=fn[system]?"Fn  开":"Fn  关";layerTitle.Text=titles[layer]+(maps!=null&&mapSlot==active?"  ·  设备键位":"  ·  本地预览");deviceSystem.Text=live==null?"":"键盘系统  "+((live.page[1]&2)==0?"Win":"Mac");for(int i=0;i<68;i++){var b=keys[i];var k=p.Keys[i];bool down=pressed.Contains(i)&&(tab!=4||testing);var d=Draft(k);string label=tab==2?Actual(i):names[i];if(tab==2&&d!="保留"&&d!="原键"&&!string.IsNullOrWhiteSpace(d))label=d;bool mark=tab==4&&seen.Contains(i);b.Background=down?B(tab==4?"#E5A900":"#FFB33C"):mark?B("#FFF1A8"):tab==4?card:tab==0?B("#1A293D"):i==selected?B("#285DDD"):card;b.Foreground=down?B("#301E00"):mark?B("#523D00"):tab==4?ink:tab==0?B(p.Effect==0?k.Color:p.Color):i==selected?Brushes.White:ink;b.BorderThickness=new Thickness(1,1,1,3);b.BorderBrush=down?B("#B78100"):mark?B("#E7CB65"):B(light?"#B7C8DE":"#415574");b.ToolTip=names[i]+"   →   "+label;b.Content=label.Length>7?label.Substring(0,6)+"…":label;b.FontSize=label.Length>5?10:12;Legend(b,i,label);}PreviewMode();UpdateDots();}
 TextBlock tally;
 void ResetTest(){Clear50();assist41=false;indirect41=false;seen.Clear();held.Clear();pressed.Clear();last.Text="等待按键";Paint();UpdateTally();Say("按键标记已重置");}
 void UpdateTally(){Stats50();if(tally!=null)tally.Text="已检测  "+seen.Count+" / 68";}
 void Feedback(Key key,bool down){int i=Array.IndexOf(vks,KeyInterop.VirtualKeyFromKey(key));if(tab==2&&i<0&&key>=Key.F1&&key<=Key.F12&&layer%2==1)i=1+(int)key-(int)Key.F1;if(i>=0){if(!(down?pressed.Add(i):pressed.Remove(i)))return;if(down){origin=i;pulse=phase;Pulse51(i);}if(testing){if(down){seen.Add(i);Hit50(i);}UpdateTally();}Paint();}last.Text=pressed.Count>0?"按下   "+string.Join(" + ",pressed.Select(j=>names[j])):(down?"按下   ":"刚才   ")+(i<0?key.ToString():names[i]);}
 async void ReadLayers(){if(busy||scanning||readingFrame){Say("读取中，请稍候");return;}busy=true;Say("正在读取四层键位…");try{byte[] a=null,b=null;var d=await Task.Run(()=>{using(var h=new Hid()){var x=Device.Load(h);if(x.version!="0114"||x.slot>2)throw new IOException("无法识别槽位");a=h.Read(7,0,384);b=h.Read(8,x.slot*2048,2048);if(h.Read(4,0,32)[0]!=x.slot)throw new IOException("已换槽，请重新读取");return x;}});suspended=false;SyncSlot(d.slot);defaults=a;maps=b;mapSlot=d.slot;if(d.version=="0114")LoadLights(d);if(tab==6||tab==2||tab==7)Editor();else Paint();Say("已读取四层。问号表示未确认的物理键，未知功能显示原始键码。");}catch(Exception ex){Say(ex.Message);}finally{busy=false;}}
 void SyncSlot(int slot){if(active!=slot){matrix=null;currentLight=null;pref=null;rate=-1;locks=0;active=slot;StopReal();live=null;maps=null;mapSlot=-1;if(tab==6||tab==2||tab==7)Editor();else Paint();}online=slot>=0;if(online)status.ToolTip=null;status.Text=online?"● 已连接":"○ 未连接";SetBadge();}
}
