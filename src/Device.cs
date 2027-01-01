using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;
public class KeyPlan {
 public string Color="#47E4C5",Main="原键",Fn="保留",Mac="原键",MacFn="保留",Mode="普通",Action="",Pair="";
 public int Trigger=150,Press=20,Release=20,Top=10,Bottom=10,Hold=200;
}
public class Plan {
 public string Model="GT68HE-v1",Color="#47E4C5",Macro="";public int Effect=3,Brightness=60,Speed=2,Direction=0,Repeat=1;
 public KeyPlan[] Keys=Enumerable.Range(0,68).Select(x=>new KeyPlan()).ToArray();
 public string Json(){return new JavaScriptSerializer().Serialize(this);}
 public static Plan Parse(string s){var p=new JavaScriptSerializer().Deserialize<Plan>(s);if(p==null||p.Model!="GT68HE-v1"||p.Keys==null||p.Keys.Length!=68||p.Keys.Any(k=>k==null)||p.Macro==null||p.Macro.Length>64000||p.Brightness<0||p.Brightness>100||p.Speed<0||p.Speed>4||p.Direction<0||p.Direction>1||p.Repeat<1||p.Repeat>100)throw new InvalidDataException("配置格式无效");foreach(var k in p.Keys){RGB(k.Color);if(k.Trigger<10||k.Trigger>400||k.Press<10||k.Press>400||k.Release<10||k.Release>400||k.Top<0||k.Top>100||k.Bottom<0||k.Bottom>100||k.Hold<10||k.Hold>2000)throw new InvalidDataException("参数越界");}RGB(p.Color);return p;}
 public static byte[] RGB(string s){if(s==null||!System.Text.RegularExpressions.Regex.IsMatch(s,@"^#[0-9a-fA-F]{6}$"))throw new InvalidDataException("颜色应为 #RRGGBB");return new[]{Convert.ToByte(s.Substring(1,2),16),Convert.ToByte(s.Substring(3,2),16),Convert.ToByte(s.Substring(5,2),16)};}
}
class Device {
 public static string Dir=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","backups"));
 public int slot;public string version; public byte[] page;
 public static Device Load(Hid h){var d=new Device();d.version=BitConverter.ToUInt16(h.Read(3,0,32),0).ToString("X4");d.slot=h.Read(4,0,32)[0];if(d.slot>3)throw new InvalidDataException("槽号无效");d.page=h.Read(5,d.slot*64,64);return d;}
 public string Backup(Hid h){var regions=new Dictionary<string,byte[]>();regions.Add("5",page);foreach(int sub in new[]{7,8,10,12,160,162,164,166}){int size=sub==7||sub==8?2048:sub==10?1024:sub==12?2048:sub==164?256:sub==166?128:1024;regions.Add(sub.ToString(),h.ReadBackupRegion(sub,slot*size,size));}if(!page.SequenceEqual(h.Read(5,slot*64,64))||h.Read(4,0,32)[0]!=slot)throw new IOException("读取期间配置发生变化");Directory.CreateDirectory(Dir);string path=Path.Combine(Dir,"GT68HE-"+version+"-S"+(slot+1)+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmssfff")+".json");File.WriteAllText(path,new JavaScriptSerializer().Serialize(regions));return path;}
}
