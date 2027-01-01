using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Controls;
partial class Hub {
 bool assist41,indirect41;TextBlock fnNote41;string fnInfo41="等待层切换报告";
 void FnNote41(string text){fnInfo41=text;if(fnNote41!=null)fnNote41.Text=text;}
 void InstallTest41(){SourceInitialized+=(s,e)=>ComponentDispatcher.ThreadFilterMessage+=Tab41;Closed+=(s,e)=>ComponentDispatcher.ThreadFilterMessage-=Tab41;Activated+=(s,e)=>{if(testing&&tab==4){Focus();Say("测试继续 · 按键记录已保留");}};}
 void Tab41(ref MSG m,ref bool handled){if(handled||!testing||tab!=4||!IsActive||m.wParam.ToInt64()!=9||(m.message!=256&&m.message!=257))return;handled=true;Feedback(Key.Tab,m.message==256);Say("Tab  "+(m.message==256?"按下":"释放")+" · 继续按下一个键");}
 bool Assist41(Key k,bool down){if(!assist41||!down)return false;assist41=false;if(k!=Key.F1){FnNote41("未收到 F1 · 可重新验证，或检查 Fn 层映射");return false;}if(!seen.Contains(64)){indirect41=true;}Paint();UpdateTally();FnNote41(indirect41?"收到 F1 · 组合输出已收到，Fn 单按待确认":"Fn 已通过层报告检测");Say(fnInfo41);return true;}
 void TestPanel41(){BuildStats50();var r=Row(panel);var b=Btn(r,"辅助验证 Fn + 1",()=>{assist41=true;FnNote41("请在 GT68 HE 上按住 Fn 再按 1 · 仅凭 F1 输出无法识别来源");Focus();});b.IsEnabled=testing&&Shortcut(1)=="F1";fnNote41=T(r,!testing?"开始测试后监听 Fn":indirect41?"组合输出已收到，Fn 单按待确认":fnInfo41,13);var a=currentLight!=null&&currentLight.slot==active?currentLight.page:null;int n=a==null?0:a[4]&15;var row=Row(panel);T(row,a==null?"设备参数待读取":"上次读取   键盘亮度 "+a[9]+"%    ·    前灯带亮度 "+a[25]+"%    ·    回报率 "+(n>=1&&n<=4?hz[n]+" Hz":"未知"),14);Btn(row,"去灯光页调节",()=>{Stop();pressed.Clear();tab=6;lightingPage=0;Editor();editorScroll.ScrollToTop();if(live==null&&!suspended)MonitorSlot(true);});}
}
