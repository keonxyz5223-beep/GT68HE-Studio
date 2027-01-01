using System;
using System.IO;
partial class Hid {
 internal static bool Push51(byte[] data){return data!=null&&data.Length==65&&data[0]==0&&(data[1]==160||data[1]==161);}
 internal static byte[] Wait51(Func<int,byte[]> receive){var timer=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<16;i++){int left=4500-(int)timer.ElapsedMilliseconds;if(left<=0)break;var b=receive(left==600?599:left);if(b==null||b.Length!=65)throw new IOException("应答长度异常");if(!Push51(b))return b;}throw new IOException("未收到写入应答，请先刷新核对");}
 byte[] Ack51(){try{return Wait51(ms=>{var b=new byte[65];Transfer(b,false,ms);return b;});}catch(IOException e){TraceRead("写入应答 · "+e.Message);throw;}}
}
