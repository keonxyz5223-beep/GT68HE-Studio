using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Collections.Generic;
partial class Hid {
 internal static byte[] TravelPacket(int slot,int matrix,byte[] bytes){
  if(slot<0||slot>2||matrix<0||matrix>=76||bytes==null||bytes.Length!=8||(bytes[0]&240)!=160||bytes[1]>1)throw new InvalidDataException("行程记录异常");
  int addr=slot*1024+matrix*8;var q=new byte[65];q[1]=85;q[2]=161;q[5]=8;q[6]=(byte)addr;q[7]=(byte)(addr>>8);bytes.CopyTo(q,9);q[4]=(byte)q.Skip(5).Sum(x=>(int)x);return q;
 }
 internal void WriteTravel(int slot,int matrix,byte[] bytes){var q=TravelPacket(slot,matrix,bytes);writeStarted=true;Transfer(q,true);var b=Ack51();if(b[0]!=0||b[1]!=170||b[2]!=161||b[3]!=0||b[5]!=8||b[6]!=q[6]||b[7]!=q[7]||b[4]!=(byte)b.Skip(5).Sum(x=>(int)x))throw new IOException("行程应答未确认，禁止重复写入");}
}
partial class Hub {
 static byte[] Encode60(byte[] old,KeyPlan k){
  if(old==null||old.Length!=8||(old[0]&240)!=160||old[1]>1||k==null||(k.Mode!="普通"&&k.Mode!="RT"))throw new InvalidDataException("仅支持普通、RT，不覆盖高级模式和优先级");
  var data=old.ToArray();data[1]=(byte)(k.Mode=="RT"?1:0);int top=old[5]>>1,bottom=old[7]>>1;
  if(k.Trigger<=top||k.Trigger>400-bottom||data[1]==1&&Math.Max(k.Press,k.Release)>400-top-bottom)throw new InvalidDataException("超出设备原有死区限定范围");
  int[] values={k.Trigger,k.Press,k.Release};for(int j=0;j<(data[1]==1?3:1);j++){int v=values[j];if(v<10||v>400)throw new InvalidDataException("行程超出 0.10–4.00 mm");int i=2+2*j;data[i]=(byte)(v-1);data[i+1]=(byte)((old[i+1]&254)|((v-1)>>8));}return data;
 }
 static string Detail60(byte[] b){Func<int,string> mm=i=>((1+b[i]+256*(b[i+1]&1))/100.0).ToString("F2");return (b[1]==0?"普通":"RT")+"  触发 "+mm(2)+" mm   按下 / 抬起 "+mm(4)+" / "+mm(6)+" mm";}
 static void Current60(Hid h,Device d,int m,byte[] old){var x=Device.Load(h);if(x.version!="0114"||x.slot!=d.slot||!x.page.SequenceEqual(d.page)||!h.Read(160,d.slot*1024+m*8,8).SequenceEqual(old)||h.Read(4,0,32)[0]!=d.slot)throw new IOException("模式、参数或槽位已变，请重新读取");}
 static Dictionary<string,byte[]> Backup60(Hid h,Device d){string f=d.Backup(h);var a=new JavaScriptSerializer().Deserialize<Dictionary<string,byte[]>>(File.ReadAllText(f));int[] ids={5,7,8,10,12,160,162,164,166},sizes={64,2048,2048,1024,2048,1024,1024,256,128};if(a.Count!=9||ids.Where((id,i)=>a[id.ToString()].Length!=sizes[i]).Any())throw new IOException("完整备份缺失");return a;}
 async void Axis60(bool apply){if(busy||scanning||readingFrame||testing||recording||sampling){Say("请等待读取结束");return;}int key=selected;if(key==64){Say("保留 Fn 键，不修改其行程");return;}var draft=Plan.Parse(p.Json()).Keys[key];busy=true;panel.IsEnabled=false;bool attempted=false;try{
  Device d=null;int m=-1;byte[] old=null;Say("核对设备和默认矩阵…");await Task.Run(()=>{using(var h=new Hid()){d=Device.Load(h);if(d.version!="0114"||d.slot>2)throw new IOException("仅支持 GT68 HE 0114");m=ResolveMatrix(h.Read(7,0,384))[key];old=h.Read(160,d.slot*1024+m*8,8);Current60(h,d,m,old);}});
  if((old[0]&240)!=160||old[1]>1)throw new InvalidDataException("当前键含高级设置，保留原值");if(!apply){System.Windows.MessageBox.Show(this,Detail60(old)+"\n上下死区 "+((old[5]>>1)/100.0).ToString("F2")+" / "+((old[7]>>1)/100.0).ToString("F2")+" mm",names[key]+" · 实机槽 "+(d.slot+1));Say("已查看实机参数，未覆盖草稿");return;}
  var next=Encode60(old,draft);if(old.SequenceEqual(next)){Say("可写参数与实机一致，死区未修改");return;}if(!Confirm("实验功能 · 尚未实机验收\n槽 "+(d.slot+1)+"   仅修改 "+names[key]+"\n原值  "+Detail60(old)+"\n目标  "+Detail60(next)+"\n保留死区、精度和轴体类型。先做两份完整备份，约 4 分钟。请勿拔线、退出或切换模式。继续？"))return;
  Say("正在读取两份完整备份，校验前不会写入…");await Task.Run(()=>{Dictionary<string,byte[]> first=null;for(int round=0;round<2;round++)using(var h=new Hid()){Current60(h,d,m,old);var a=Backup60(h,d);if(!a["160"].Skip(m*8).Take(8).SequenceEqual(old))throw new IOException("备份行程已变化");if(round==0){first=a;continue;}if(first.Any(k=>!a[k.Key].SequenceEqual(k.Value)))throw new IOException("两份备份不一致");if(ResolveMatrix(h.Read(7,0,384))[key]!=m)throw new IOException("键位矩阵变化");Current60(h,d,m,old);if(closed)throw new IOException("窗口已关闭");attempted=true;h.WriteTravel(d.slot,m,next);System.Threading.Thread.Sleep(300);Current60(h,d,m,next);}});Say(names[key]+" 行程已应用 · 8 字节和槽位回读一致");
 }catch(Exception e){Say((attempted?"写入结果未确认，请先查看实机，勿重复写入 · ":"未写入 · ")+e.Message);if(e is IOException)suspended=true;}finally{panel.IsEnabled=true;busy=false;}}
}
