using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
partial class Hub {
 StackPanel layerTools,filesRow,keyboardCard;int lightingPage;Device pref;int rate=-1,locks,pendingRate=-1;
 void SetPrefs(Device d){pref=d;rate=pendingRate>0?pendingRate:d.page[4]&15;locks=stagedLocks>=0?stagedLocks:d.page[6]&7;RememberLight(d);}
 static readonly int[] hz={0,8000,4000,2000,1000};
 static byte NextSetting(int index,byte before,int value){if(index==4&&value>=1&&value<=4)return (byte)((before&240)|value);if(index==6&&value>=0&&value<=7)return (byte)((before&248)|value);throw new InvalidDataException("无效的设备设置");}
 void LayoutForPage(){
  layerTools.Visibility=tab==2?Visibility.Visible:Visibility.Collapsed;
  keyboardCard.Parent.SetValue(UIElement.VisibilityProperty,tab==7?Visibility.Collapsed:Visibility.Visible);
  if(lastPage!=tab)editorScroll.ScrollToTop();lastPage=tab;
  actions.Children.Clear();
  if(tab==5){T(panel,"本地方案",17).Foreground=mint;panel.Children.Add(filesRow);}
  if(tab<4||tab==5)Btn(actions,"保存方案到电脑",()=>Save(false));
  if(tab==2)actions.Children.Add(systemApply);
 }
 void Settings(){var h=Row(panel);T(h,"设备设置",21).FontWeight=FontWeights.Bold;Btn(h,"读取当前槽",ReadPrefs);T(h,pref==null?"等待连接 · 可查看档位，读取成功后才能应用":"槽 "+(pref.slot+1)+"   /   固件 0x"+pref.version,13).Foreground=muted;
 var box=Card(panel);T(box,"USB 回报率",17).FontWeight=FontWeights.SemiBold;T(box,"回报率与防误触写入待实机验证。未连接或选项没有变化时无法应用。",13).Foreground=muted;var row=Row(box);foreach(int v in new[]{4,3,2,1}){int n=v;var b=Btn(row,hz[v]+" Hz\n"+(1000.0/hz[v]).ToString("0.###")+" ms",()=>{pendingRate=rate=n;Editor();});b.Width=139;b.Height=61;Active(b,(pendingRate>0?pendingRate:rate)==v);}var apply=Btn(actions,"应用回报率",()=>WritePref(4,rate));apply.IsEnabled=!suspended&&pref!=null&&rate>=1&&rate<=4&&rate!=(pref.page[4]&15);T(box,pref==null?(pendingRate>0?"预选 "+hz[pendingRate]+" Hz · ":"")+"尚未读取当前值，请先修复连接或读取当前槽":(pref.page[4]&15)>4||(pref.page[4]&15)==0?"当前档位未知":"当前配置   "+hz[pref.page[4]&15]+" Hz"+(pendingRate>0&&rate!=(pref.page[4]&15)?"  ·  待应用 "+hz[rate]+" Hz":"  ·  选择其他档位后可应用"),13).Foreground=mint;
 var guard=Card(panel);T(guard,"游戏防误触",17).FontWeight=FontWeights.SemiBold;var g=Row(guard);string[] keys2={"Win","Alt + Tab","Alt + F4"};for(int i=0;i<3;i++){int mask=1<<i;var c=new CheckBox{Content="禁用 "+keys2[i],Foreground=ink,IsChecked=(locks&mask)!=0,IsEnabled=pref!=null,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(10)};c.Click+=(s,e)=>{locks^=mask;stagedLocks=locks;Editor();};g.Children.Add(c);}var btn=Btn(actions,"应用防误触",()=>WritePref(6,locks));btn.IsEnabled=!suspended&&pref!=null&&locks!=(pref.page[6]&7);
 var general=Card(panel);T(general,"应用偏好",17).FontWeight=FontWeights.SemiBold;var f=Row(general);Choice(f,"自动读取",new[]{"15 秒","30 秒","60 秒","手动"},seconds==0?"手动":seconds+" 秒",v=>{seconds=v=="手动"?0:int.Parse(v.Split(' ')[0]);poll.Stop();if(seconds>0){poll.Interval=TimeSpan.FromSeconds(seconds);poll.Start();}});if(stay.Parent!=null)((Panel)stay.Parent).Children.Remove(stay);f.Children.Add(stay);Btn(f,"退出程序",Quit);T(general,"修改设备设置前会自动备份功能页。回报率切换可能让键盘短暂重新连接。",12).Foreground=muted;}
 async void ReadPrefs(){if(busy||scanning||readingFrame){Say("正在通信，请稍后重试");return;}busy=true;Say("正在读取设备设置…");try{var d=await Task.Run(()=>{using(var h=new Hid()){var x=Device.Load(h);if(x.version!="0114"||x.slot>2||h.Read(4,0,32)[0]!=x.slot)throw new IOException("固件或配置槽不匹配");return x;}});suspended=false;SyncSlot(d.slot);SetPrefs(d);Say("当前槽读取成功");}catch(Exception ex){pref=null;PauseReads(ex.Message);}finally{busy=false;if(tab==7||tab==6)Editor();}}
 async void WritePref(int index,int value){var prior=pref;if(prior==null||busy||scanning||readingFrame||suspended)return;byte next=NextSetting(index,prior.page[index],value);if(!Confirm("确认修改槽 "+(prior.slot+1)+(index==4?" 的回报率为 "+hz[value]+" Hz？键盘可能短暂断开。":" 的防误触设置？")))return;if(prior!=pref||scanning||busy)return;busy=true;panel.IsEnabled=false;try{await Task.Run(()=>{using(var h=new Hid()){var d=Device.Load(h);if(d.version!="0114"||d.slot!=prior.slot||!d.page.SequenceEqual(prior.page)||!d.page.SequenceEqual(h.Read(5,d.slot*64,64)))throw new IOException("当前配置已变化，请重新读取");Directory.CreateDirectory(Device.Dir);File.WriteAllBytes(Path.Combine(Device.Dir,"settings-S"+(d.slot+1)+"-"+Guid.NewGuid().ToString("N")+".bin"),d.page);if(h.Read(4,0,32)[0]!=d.slot)throw new IOException("槽位变化");if(index==4){try{h.WriteLights(d.slot,index,new[]{next});}catch(IOException){/* USB may re-enumerate. Read back only. */}}else{h.WriteLights(d.slot,index,new[]{next});d.page[index]=next;if(!d.page.SequenceEqual(h.Read(5,d.slot*64,64)))throw new IOException("设置回读不一致");}}if(index==4){System.Threading.Thread.Sleep(1800);using(var fresh=new Hid()){var after=Device.Load(fresh);var expected=prior.page.ToArray();expected[4]=next;if(after.version!="0114"||after.slot!=prior.slot||!after.page.SequenceEqual(expected)||fresh.Read(4,0,32)[0]!=prior.slot)throw new IOException("重连后回报率或配置不符，未重复写入");}}});if(index==4)pendingRate=-1;else stagedLocks=-1;prior.page[index]=next;RememberLight(prior);if(live!=null&&live.slot==prior.slot)live.page[index]=next;Say("设置已应用，功能页回读一致");}catch(Exception e){pref=null;live=null;suspended=true;status.Text="待刷新核对";Say("未确认写入结果，请重读后核对。"+e.Message);}finally{panel.IsEnabled=true;busy=false;if(tab==7||tab==6)Editor();}}
 void LightNav(){
  var r=new System.Windows.Controls.WrapPanel();panel.Children.Add(r);string[] labels={"整盘灯效","上下灯位","前侧灯带","逐键配色","★ 我的灯效"};
  foreach(int i in new[]{0,4,1,2,3}){
   int n=i;var b=Btn(r,labels[i],()=>{
    lightingPage=n;tab=6;editorScroll.ScrollToTop();Editor();
    
   });Active(b,tab==6&&i==lightingPage);
  }
  Btn(r,"撤销上次应用",Undo42);Btn(r,"历史记录",History50);Btn(r,"实测色样",Samples52);if(CanApplyLight)Btn(r,"载入实机设置",()=>{if(lightEdited&&!Confirm("用实机灯光替换当前编辑？"))return;lightEdited=false;RefreshLights();});
  
 }
}
