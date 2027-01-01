using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
partial class Hid : IDisposable {
 [StructLayout(LayoutKind.Sequential)] struct Item {public IntPtr handle; public uint type;}
 [DllImport("user32")] static extern uint GetRawInputDeviceList([Out] Item[] a, ref uint count,int size);
 [DllImport("user32",CharSet=CharSet.Unicode)] static extern uint GetRawInputDeviceInfo(IntPtr h,uint cmd,StringBuilder b,ref uint n);
 [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)] static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr sa,int creation,int flags,IntPtr t);
 [DllImport("hid")] static extern bool HidD_GetPreparsedData(SafeFileHandle h,out IntPtr p);
 [DllImport("hid")] static extern bool HidD_FreePreparsedData(IntPtr p);
 [DllImport("hid")] static extern int HidP_GetCaps(IntPtr p,[Out] ushort[] caps);
 [DllImport("hid")] static extern bool HidD_GetProductString(SafeFileHandle h,byte[] b,int size);
 [DllImport("kernel32")] static extern bool CancelIoEx(SafeFileHandle h,IntPtr p);
 static bool Match(SafeFileHandle h){IntPtr p;if(h.IsInvalid||!HidD_GetPreparsedData(h,out p))return false;try{var c=new ushort[32];var b=new byte[256];if(HidP_GetCaps(p,c)!=0x110000||c[0]!=0||c[1]!=1||c[2]!=65||c[3]!=65||!HidD_GetProductString(h,b,b.Length))return false;string name=Encoding.Unicode.GetString(b).TrimEnd('\0').Trim();Console.WriteLine(name+" "+string.Join(",",c.Take(5)));return name.Replace(" ","").EndsWith("GT68HE",StringComparison.OrdinalIgnoreCase)&&c[0]==0&&c[1]==1&&c[2]==65&&c[3]==65;}finally{HidD_FreePreparsedData(p);}}
 public static string Find(){if(Environment.GetCommandLineArgs().Contains("--test"))return null;uint count=0;int size=Marshal.SizeOf(typeof(Item));GetRawInputDeviceList(null,ref count,size);var a=new Item[count];if(GetRawInputDeviceList(a,ref count,size)==uint.MaxValue)return null;string found=null;foreach(var item in a){uint n=1024;var s=new StringBuilder(1024);GetRawInputDeviceInfo(item.handle,0x20000007,s,ref n);string path=s.ToString();if(!path.ToUpperInvariant().StartsWith(@"\\?\HID#VID_19F5&PID_FB8F&MI_01#"))continue;using(var h=CreateFile(path,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){if(Match(h)){if(found!=null)return null;found=path;}}}return found;}
 SafeFileHandle handle;
 static readonly System.Threading.SemaphoreSlim gate=new System.Threading.SemaphoreSlim(1,1);bool owns,leased,writeStarted,reopened60;string initial60;System.Threading.Mutex bus;
 static readonly object logLock=new object();static readonly System.Collections.Generic.Queue<string> log=new System.Collections.Generic.Queue<string>();
 static void TraceRead(string msg){lock(logLock){if(log.Count>=30)log.Dequeue();log.Enqueue(DateTime.Now.ToString("HH:mm:ss")+"  "+msg);}}
 public static string Recent(){lock(logLock)return log.Count==0?"本次运行未记录通信异常。":string.Join("\n",log.ToArray());}
 void Lease(){bus=new System.Threading.Mutex(false,@"Local\KZZI_GT68HE_IO_v1");try{leased=bus.WaitOne(900);}catch(System.Threading.AbandonedMutexException){leased=true;}if(!leased){TraceRead("其他实例正在通信");throw new IOException("其他实例正在通信，请稍后重试");}}
 public Hid():this(null){}
 private Hid(string knownPath){if(!gate.Wait(900))throw new IOException("正在读取键盘，请稍后再试");owns=true;try{Lease();var path=knownPath??Find();initial60=path;if(path==null)throw new IOException("未能识别唯一的 GT68 HE，请检查 USB 连接或关闭其他驱动。仍可离线编辑");handle=CreateFile(path,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero);if(!Match(handle)){handle.Dispose();throw new IOException("设备不可访问");}}catch{Dispose();throw;}}
 public static int PollSlot(){var path=Find();if(path==null)return -1;using(var h=new Hid(path)){int x=h.Read(4,0,32)[0];return x<3?x:-1;}}
 public void Dispose(){if(!owns)return;owns=false;try{if(handle!=null)handle.Dispose();}finally{try{if(leased)bus.ReleaseMutex();}finally{if(bus!=null)bus.Dispose();gate.Release();}}}
 [DllImport("kernel32",SetLastError=true)] static extern bool ReadFile(SafeFileHandle h,IntPtr b,int n,IntPtr got,IntPtr ov);
 [DllImport("kernel32",SetLastError=true)] static extern bool WriteFile(SafeFileHandle h,IntPtr b,int n,IntPtr got,IntPtr ov);
 [DllImport("kernel32",SetLastError=true)] static extern bool GetOverlappedResult(SafeFileHandle h,IntPtr ov,out int got,bool wait);
 int Transfer(byte[] b,bool write,int timeout=4500){using(var ev=new System.Threading.ManualResetEvent(false)){IntPtr ov=Marshal.AllocHGlobal(32),buf=Marshal.AllocHGlobal(65);try{Marshal.Copy(new byte[32],0,ov,32);Marshal.WriteIntPtr(ov,IntPtr.Size*2+8,ev.SafeWaitHandle.DangerousGetHandle());Marshal.Copy(b,0,buf,65);if(write&&b[1]==85&&(b[2]==6||b[2]==11))writeStarted=true;bool done=write?WriteFile(handle,buf,65,IntPtr.Zero,ov):ReadFile(handle,buf,65,IntPtr.Zero,ov);int got;if(!done){int error=Marshal.GetLastWin32Error();if(error!=997)throw new IOException((write?"发送":"接收")+"失败 · Windows "+error);}if(!done&&!ev.WaitOne(timeout)){CancelIoEx(handle,ov);if(!GetOverlappedResult(handle,ov,out got,true)){if(timeout==600&&!write&&Marshal.GetLastWin32Error()==995)return 0;throw new IOException(write?"发送超时":"接收超时");}}if(!GetOverlappedResult(handle,ov,out got,true)||got!=65)throw new IOException("报文长度异常");if(!write)Marshal.Copy(buf,b,0,65);return got;}finally{Marshal.FreeHGlobal(ov);Marshal.FreeHGlobal(buf);}}}
 private byte[] Packet(int sub,int addr,int len){if(len<1||len>56||addr<0||addr+len>65536||!new[]{3,4,5,7,8,10,12,160,162,164,166,222}.Contains(sub))throw new InvalidDataException();var q=new byte[65];q[1]=85;q[2]=(byte)sub;q[5]=(byte)len;q[6]=(byte)addr;q[7]=(byte)(addr>>8);q[4]=(byte)q.Skip(5).Sum(x=>(int)x);Transfer(q,true,1800);var b=new byte[65];int got=0;var clock=System.Diagnostics.Stopwatch.StartNew();
 for(int n=0;n<16;n++){
  int remain=4500-(int)clock.ElapsedMilliseconds;if(remain<=0)throw new IOException("未收到匹配回包");
  got=Transfer(b,false,remain==600?599:remain);
  if(Push51(b))continue;
  if(b[0]==0&&b[1]==170&&(b[2]!=sub||b[6]!=q[6]||b[7]!=q[7]))continue;
  break;
 }
 if(got!=65||b[0]!=0||b[1]!=170||b[2]!=sub||b[3]!=0||(b[5]!=len&&!(sub==3&&len==32&&b[5]==26))||b[6]!=q[6]||b[7]!=q[7]||b[4]!=(byte)b.Skip(5).Sum(x=>(int)x))throw new IOException("响应校验失败");return b.Skip(9).Take(len).ToArray();}
 public byte[] Read(int sub,int addr,int size){try{return ReadOnce(sub,addr,size);}catch(IOException first){TraceRead(first.Message);if(writeStarted||reopened60||sub==222||size>64||!(sub==3||sub==4||sub==5))throw;reopened60=true;TraceRead("只读重试 1/1 · 区 "+sub);handle.Dispose();System.Threading.Thread.Sleep(700);string path=Find();if(path==null||!string.Equals(path,initial60,StringComparison.OrdinalIgnoreCase))throw new IOException("键盘已断开，请检查 USB 连接。");handle=CreateFile(path,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero);if(!Match(handle))throw new IOException("无法重新连接键盘");try{return ReadOnce(sub,addr,size);}catch(IOException ex){TraceRead(ex.Message);throw new IOException("重新连接后仍失败 · "+ex.Message+"。可点「修复连接」。",ex);}}}
 int bulkCount;
 public byte[] ReadBackupRegion(int sub,int addr,int size){
  var bytes=new byte[size];
  for(int i=0;i<size;i+=280){
   if(bulkCount++>0)System.Threading.Thread.Sleep(3000);
   Read(sub,addr+i,Math.Min(280,size-i)).CopyTo(bytes,i);
  }
  return bytes;
 }
 byte[] ReadOnce(int sub,int addr,int size){var b=new byte[size];for(int i=0;i<size;i+=56){System.Threading.Thread.Sleep(35);try{Packet(sub,addr+i,Math.Min(56,size-i)).CopyTo(b,i);}catch(IOException ex){throw new IOException(ex.Message+"  ·  读取区 "+sub+" / 地址 "+(addr+i),ex);}}return b;}
}
