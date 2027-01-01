using System;
using System.IO;using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
partial class Hub {
 bool sampleLost;bool resumeBreath=Environment.GetCommandLineArgs().Contains("--resume-breath");StackPanel nowBar;TextBlock nowText,editText;Button compare;DateTime checkedAt;Device currentLight;
 static string EffectName(int id){return id==255?"关闭":id>=0&&id<wholeNames.Length?wholeNames[id]:"灯效 "+id;}
 static string LightSummary(int id,int power,int zone,int bar,int bp){string[] z={"仅上灯","仅下灯","上下双开","已关闭"},s={"随波逐流","呼吸","常亮","霓虹","模式 4"};return EffectName(id)+"  "+power+"%   ·   "+(zone>=0&&zone<4?z[zone]:"未知灯区")+"   ·   前灯带 "+(bar>=0&&bar<5?s[bar]:"未知")+"  "+bp+"%";}
 void CurrentBar(Panel board){nowBar=Row(board);var labels=new StackPanel{Width=716,Orientation=Orientation.Horizontal};nowBar.Children.Add(labels);nowText=T(labels,"",15);nowText.Width=346;nowText.FontWeight=FontWeights.SemiBold;nowText.Foreground=mint;editText=T(labels,"",13);editText.Width=346;editText.Foreground=muted;compare=Btn(nowBar,"当前效果预览",()=>{if(sampleLost){sampleLost=false;StopReal();}else if(sampling)StopReal();else{if(!CanApplyLight){MonitorSlot(true);return;}sampling=true;colors=null;frozen=false;pause.Content="暂停预览";nextFrame=0;}Paint();});}
 void RememberLight(Device d){currentLight=new Device{slot=d.slot,version=d.version,page=(byte[])d.page.Clone()};checkedAt=DateTime.Now;ShowCurrent();}
 void ShowCurrent(){RefreshRateLabel();if(nowBar==null)return;nowBar.Visibility=tab==6||tab==0?Visibility.Visible:Visibility.Collapsed;compare.Visibility=tab==6?Visibility.Visible:Visibility.Collapsed;if(tab!=6&&tab!=0)return;bool ok=currentLight!=null&&currentLight.slot==active;var a=ok?currentLight.page:null;nowText.Text=ok?(suspended?"上次读取  ":"实机读取  ")+LightSummary(a[8],a[9],a[17],a[24],a[25])+(HasDirection(a[8])&&a[11]<2?" · "+Directions(a[8])[a[11]]:"")+"   ·   "+checkedAt.ToString("HH:mm:ss"):"键盘当前   ·   等待读取";if(tab==0){editText.Text="离线试灯 · 不会写入键盘";if(!ok)nowText.Text=suspended?"实机读取暂停 · 未知灯效":"实机灯效未读取 · 点立即刷新";else nowText.Text=nowText.Text.Replace("键盘当前","上次读取");return;}editText.Text=!CanApplyLight?"离线草稿 · "+EffectName(fx)+" · "+level+"% · 未读到设备，写入已禁用":(sampling?"实机采样中   ·   保留的草稿  ":"正在编辑  ")+LightSummary(fx,level,channel,stripMode,stripLevel)+(HasDirection(fx)&&dir<2?" · "+Directions(fx)[dir]:"");compare.Content=sampling||sampleLost?"返回编辑预览":CanApplyLight?"当前效果预览":"重试读取灯光";compare.IsEnabled=true;}
 async Task<Device> CheckCurrent(){return await Task.Run(()=>{using(var h=new Hid()){var d=Device.Load(h);if(d.version!="0114"||d.slot>2||h.Read(4,0,32)[0]!=d.slot)throw new IOException("当前槽不稳定，请重试");return d;}});}
}
