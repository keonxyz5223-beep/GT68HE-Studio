using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Threading;
partial class Hub {
 [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr RegisterDeviceNotification(IntPtr hwnd,IntPtr filter,int flags);
 [DllImport("user32.dll")] static extern bool UnregisterDeviceNotification(IntPtr token);
 readonly DispatcherTimer settleUsb=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(1250)};
 bool attachedAgain;
 void ObserveKeyboard(){
  if(Array.IndexOf(Environment.GetCommandLineArgs(),"--test")>=0)return;
  var hwnd=new WindowInteropHelper(this).Handle;
  var source=HwndSource.FromHwnd(hwnd);var ptr=Marshal.AllocHGlobal(32);IntPtr token;
  try{Marshal.Copy(new byte[32],0,ptr,32);Marshal.WriteInt32(ptr,32);Marshal.WriteInt32(ptr,4,5);Marshal.Copy(new Guid("4d1e55b2-f16f-11cf-88cb-001111000030").ToByteArray(),0,IntPtr.Add(ptr,12),16);token=RegisterDeviceNotification(hwnd,ptr,0);}finally{Marshal.FreeHGlobal(ptr);}
  if(token==IntPtr.Zero){Say("无法监听键盘插拔，请用立即刷新。");return;}
  source.AddHook(OnUsbMessage);
  settleUsb.Tick+=(s,e)=>{
   if(closed||!IsVisible){settleUsb.Stop();return;}
   if(busy||scanning||readingFrame||testing||recording)return;
   settleUsb.Stop();attachedAgain=false;MonitorSlot(true);
  };
  IsVisibleChanged+=(s,e)=>{if(IsVisible&&attachedAgain&&!closed)settleUsb.Start();};
  Closed+=(s,e)=>{settleUsb.Stop();UnregisterDeviceNotification(token);};
 }
 IntPtr OnUsbMessage(IntPtr hwnd,int msg,IntPtr type,IntPtr data,ref bool handled){
  if(msg!=0x219||data==IntPtr.Zero||(type.ToInt64()!=0x8000&&type.ToInt64()!=0x8004))return IntPtr.Zero;
  int size=Marshal.ReadInt32(data);if(size<32||size>8192||Marshal.ReadInt32(data,4)!=5)return IntPtr.Zero;
  string path=Marshal.PtrToStringUni(IntPtr.Add(data,28),(size-28)/2);
  if(!path.StartsWith(@"\\?\HID#VID_19F5&PID_FB8F&MI_01#",StringComparison.OrdinalIgnoreCase))return IntPtr.Zero;
  bool arrival=type.ToInt64()==0x8000;
  Dispatcher.BeginInvoke(new Action(()=>{
   if(closed)return;settleUsb.Stop();attachedAgain=arrival;
   PauseReads(arrival?"检测到键盘重新接入。":"键盘已拔出。");
   status.Text=arrival?"正在重新连接…":"等待键盘插入";
   Say(arrival?"正在等待 USB 接口就绪…":"重新插入后会自动检查连接，编辑内容已保留。");
   if(arrival)settleUsb.Start();
  }));return IntPtr.Zero;
 }
}
