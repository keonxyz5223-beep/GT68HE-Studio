using System;
using System.IO;
using System.Threading.Tasks;
partial class Hid {
 public static bool LayerEvent(byte[] b,out bool down){down=false;if(b.Length!=65||b[0]!=0||b[1]!=0xA1||b[3]>2||b[2]>11)return false;down=(b[2]&1)!=0;return true;}
 public void ListenLayers(Func<bool> run,Action<bool> notify){while(run()){var b=new byte[65];if(Transfer(b,false,600)==0)continue;bool down;if(LayerEvent(b,out down))notify(down);}}
}
partial class Hub {
 volatile bool listen,closed;bool listening;
 void FnState(bool down){if(!IsActive||!testing||tab!=4)return;MarkFn(down);}
 void MarkFn(bool down){if(down){indirect41=false;assist41=false;FnNote41("已收到 Fn 层切换报告");if(pressed.Add(64))Hit50(64);seen.Add(64);}else pressed.Remove(64);Paint();UpdateTally();last.Text=down?"按下   Fn":"刚才   Fn";Say("Fn  "+(down?"按下":"释放")+"    ·    已检测 "+seen.Count+" / 68");}
 async void WatchFn(){listen=testing&&tab==4&&!closed;if(!listen||listening||Array.IndexOf(Environment.GetCommandLineArgs(),"--test")>=0)return;listening=true;try{await Task.Run(()=>{using(var h=new Hid()){Dispatcher.BeginInvoke(new Action(()=>FnNote41("正在监听 · 请按下并松开 Fn")));h.ListenLayers(()=>listen&&!closed,d=>Dispatcher.BeginInvoke(new Action(()=>FnState(d))));}});}catch(Exception e){if(listen&&!closed)FnNote41("Fn 监听中断，停止后重新开始测试。"+e.Message);}finally{listening=false;}}
}
