using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
partial class Hub {
 Button repairButton;
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Locate_DevNodeW(out uint node,string id,uint flags);
 [DllImport("cfgmgr32.dll")]static extern int CM_Get_Parent(out uint parent,uint node,uint flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Get_Device_IDW(uint node,StringBuilder text,int len,uint flags);
 static string ParentOf(ref uint node){uint parent;var name=new StringBuilder(512);if(CM_Get_Parent(out parent,node,0)!=0||CM_Get_Device_IDW(parent,name,name.Capacity,0)!=0)throw new InvalidOperationException("无法核对键盘的 USB 归属");node=parent;return name.ToString().ToUpperInvariant();}
 public static string RepairTarget(){
  string path=Hid.Find();if(path==null||!path.StartsWith(@"\\?\HID#VID_19F5&PID_FB8F&MI_01#",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("未找到唯一的 GT68 HE 控制接口");
  var parts=path.Substring(4).Split('#');uint node;
  if(parts.Length!=4||CM_Locate_DevNodeW(out node,string.Join("\\",parts,0,3),0)!=0)throw new InvalidOperationException("键盘已断开");
  if(!ParentOf(ref node).StartsWith(@"USB\VID_19F5&PID_FB8F&MI_01\"))throw new InvalidOperationException("控制接口不匹配");
  string id=ParentOf(ref node);if(!System.Text.RegularExpressions.Regex.IsMatch(id,@"\AUSB\\VID_19F5&PID_FB8F\\[A-Z0-9_&.\-]+\z"))throw new InvalidOperationException("无法确认键盘，已取消");return id;
 }
 public static void RunRepairTask(string target,bool execute){
  if(target!=RepairTarget())throw new InvalidOperationException("键盘实例变化，已停止");
  dynamic svc=Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service"));svc.Connect();
  dynamic task=svc.GetFolder(@"\").GetTask("KZZI-GT68HE-Repair");
  dynamic def=task.Definition;
  if(def.Actions.Count!=1||def.Triggers.Count!=0||!task.Enabled||task.State!=3)throw new InvalidOperationException("修复任务不可用或正在执行。");
  dynamic action=def.Actions.Item(1);
  if(action.Type!=0||!string.Equals((string)action.Path,System.IO.Path.Combine(Environment.SystemDirectory,"pnputil.exe"),StringComparison.OrdinalIgnoreCase)||!string.Equals((string)action.WorkingDirectory,Environment.SystemDirectory,StringComparison.OrdinalIgnoreCase)||(string)action.Arguments!="/restart-device \""+target+"\"")throw new InvalidOperationException("修复任务不匹配，已停止。");
  if(!execute)return;
  DateTime before=task.LastRunTime;
  dynamic job=task.Run(null);
  for(int n=0;n<120;n++){
   System.Threading.Thread.Sleep(250);
   if(task.State==3&&(DateTime)task.LastRunTime!=before){int code=task.LastTaskResult;if(code!=0)throw new InvalidOperationException("设备重启失败，返回码 "+code);return;}
  }
  throw new InvalidOperationException("尚未确认重启完成，请稍后刷新。");
 }
 async void RepairConnection(){
  if(busy||scanning||readingFrame||sampling||testing||recording||listening){Say("请先停止采样、测试或录制，等待读取结束。");return;}
  busy=true;repairButton.IsEnabled=false;panel.IsEnabled=false;
  try{
   string target=await Task.Run(()=>RepairTarget());
   if(closed)return;
   Say("正在修复 GT68 HE 连接，键盘会短暂断开。");
   if(await Task.Run(()=>RepairTarget())!=target||closed)throw new InvalidOperationException("设备已变更，取消重启");
   await Task.Run(()=>RunRepairTask(target,true));
   if(!closed){attachedAgain=true;settleUsb.Stop();settleUsb.Start();Say("已请求重启，正在等待键盘回传。");}
  }catch(System.ComponentModel.Win32Exception e){Say(e.NativeErrorCode==1223?"已取消修复。":e.Message);}catch(Exception e){Say(e.Message);}finally{busy=false;repairButton.IsEnabled=true;panel.IsEnabled=true;}
 }
}
