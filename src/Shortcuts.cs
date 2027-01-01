using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Threading;
using System.Runtime.InteropServices;
partial class Hub {
 static EventWaitHandle wake;static RegisteredWaitHandle watcher;
 static bool FirstWindow(){bool first;wake=new EventWaitHandle(false,EventResetMode.AutoReset,"Local\\KZZI_Hub_GT68HE_Studio_Wake",out first);if(!first){wake.Set();if(System.Diagnostics.Process.GetProcessesByName("KZZI-Hub-6.0").Length==1)MessageBox.Show("已唤回运行中的旧版。请从托盘退出旧版后再打开 6.0。","KZZI Hub");}return first;}
 void BringBack(){if(wake!=null){watcher=ThreadPool.RegisterWaitForSingleObject(wake,(o,t)=>Dispatcher.BeginInvoke(new Action(Restore)),null,Timeout.Infinite,false);Closed+=(s,e)=>watcher.Unregister(null);}}
 static string Special(int m){switch(m){case 50:return "亮度+";case 51:return "亮度−";case 54:return "加速";case 55:return "减速";case 53:return "灯光开关";case 160:return "切换灯带";case 46:return "上一灯效";case 47:return "下一灯效";case 21:return "灯带亮+";case 22:return "灯带亮−";default:return null;}}
 static string Standard(int c){switch(c){case 70:return "截屏";case 71:return "滚动锁定";case 72:return "暂停键";case 73:return "Insert";case 77:return "End";case 53:return "` / ~";}return null;}
 string Reference(int i){if(i>=1&&i<=12)return "F"+i;switch(i){case 0:return "` / ~";case 13:return "灯光开关";case 14:return system==0?"截屏":null;case 27:return "End";case 29:return "Insert";case 43:return "暂停键";case 53:return "切换灯带";case 56:return "亮度+";case 57:return "滚动锁定";case 65:return "减速";case 66:return "亮度−";case 67:return "加速";}return null;}
 string Shortcut(int i){if(i==64)return null;if(maps==null||mapSlot!=active)return Reference(i);string plain=ActualLayer(i,system*2),alt=ActualLayer(i,system*2+1);if(plain==alt||alt=="?")return null;return alt;}
 string Guide(int i){string s=Shortcut(i);if(s==null)return i==64?"按住 Fn 再按带标记的键":"";string text=s.StartsWith("F0-")?"厂商功能，含义待确认（"+s+"）":s=="加速"?"加快按键灯效速度":s=="减速"?"减慢按键灯效速度":s=="亮度+"?"提高按键背光亮度":s=="亮度−"?"降低按键背光亮度":s=="切换灯带"?"切换前侧灯带模式":s=="灯光开关"?"打开或关闭按键背光":s=="截屏"?"Print Screen 截屏":s=="End"?"End 行尾":s=="Insert"?"Insert 插入键":s;return "Fn + "+names[i]+"   →   "+text;}
 void Legend(Button b,int i,string label){if(tab!=2)return;string alt=Shortcut(i);string hint=Guide(i);if(hint!="")b.ToolTip=hint+(maps==null?"（槽 1 备份参考）":"（当前槽）");if(alt==null||alt.StartsWith("F0-")||alt.Length>6)return;var stack=new StackPanel();stack.Children.Add(new TextBlock{Text=layer%2==1?label:names[i]==label?names[i]:label,TextAlignment=TextAlignment.Center,FontSize=12});stack.Children.Add(new TextBlock{Text=layer%2==1?names[i]:alt,FontSize=10,TextAlignment=TextAlignment.Center,Foreground=pressed.Contains(i)?Brushes.Black:i==selected?Brushes.White:mint});b.Content=stack;}
 void FnGuide(Panel holder){var r=Row(holder);T(r,maps!=null&&mapSlot==active?"Fn 组合 · 当前槽":"Fn 组合 · 槽 1 备份参考",13).Foreground=muted;var hint=Guide(selected);T(r,hint==""?"点击带小字的键查看用途，或悬停查看。":hint,13).Foreground=mint;Btn(r,"同步键位",ReadLayers);}
}
