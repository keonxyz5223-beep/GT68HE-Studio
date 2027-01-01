using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;
partial class Hub {
 Dictionary<string,byte[]> snapshot;
 string sourceName;
 void LoadSnapshot(string file){
 if(new FileInfo(file).Length>1000000)throw new InvalidDataException("文件过大");
 var raw=new JavaScriptSerializer().Deserialize<Dictionary<string,byte[]>>(File.ReadAllText(file));
 string[] ids={"5","7","8","10","12","160","162","164","166"};int[] sizes={64,2048,2048,512,2048,1024,1024,256,128};
 for(int i=0;i<ids.Length;i++)if(raw==null||!raw.ContainsKey(ids[i])||raw[ids[i]]==null||(raw[ids[i]].Length!=sizes[i]&&!(ids[i]=="10"&&raw[ids[i]].Length==1024)))throw new InvalidDataException("请选择包含九个区域的设备备份");
 snapshot=raw;sourceName=Path.GetFileName(file);Stop();tab=5;Editor();
 }
 int Matrix(int key){int code=codes[key];var a=snapshot["7"];int result=-1;for(int i=0;i<128;i++){int j=i*3;bool ok=code==255?a[j]==240&&a[j+1]==255&&a[j+2]==1+(snapshot["5"][1]&12):a[j]==16&&a[j+1]==(code>=224?1<<(code-224):0)&&a[j+2]==(code>=224?0:code);if(ok){if(result!=-1)return -1;result=i;}}return result;}
 string Travel(int key){int i=Matrix(key);if(i<0)return "默认层没有唯一匹配，暂不显示此键的行程。";int j=i*8;var a=snapshot["160"];if((a[j]&240)!=160)return "无法识别此键的行程记录";Func<int,string> mm=n=>(n/100.0).ToString("0.00")+" mm";Func<int,string> depth=n=>mm(1+a[j+n]+256*(a[j+n+1]&1));return "矩阵编号 "+i+"    ·    触发 "+depth(2)+"    ·    模式码 "+(a[j+1]&15)+"    ·    RT 参数（按下 / 抬起）  "+depth(4)+" / "+depth(6)+"\n上 / 下死区   "+mm(a[j+5]>>1)+" / "+mm(a[j+7]>>1)+"    ·    主层 / Fn 原始键码   "+BitConverter.ToString(snapshot["8"],i*3,3)+" / "+BitConverter.ToString(snapshot["8"],512+i*3,3);}
 void InspectPage(){var r=Row(panel);Btn(r,"打开设备备份",()=>{var dlg=new Microsoft.Win32.OpenFileDialog{InitialDirectory=Device.Dir,Filter="设备备份|*.json"};if(dlg.ShowDialog()==true)LoadSnapshot(dlg.FileName);});if(snapshot==null){T(panel,"点击「备份当前槽」读取键盘，或打开已保存的设备备份。不会覆盖本地草稿。");return;}T(r,sourceName).Foreground=muted;var page=snapshot["5"];T(panel,"灯效编号 "+page[8]+"    ·    亮度 "+page[9]+"%    ·    RGB #"+BitConverter.ToString(page,14,3).Replace("-","")+"    ·    只读快照").Foreground=mint;T(panel,Travel(selected),15);var row=Row(panel);Btn(row,"载入此键行程",()=>Import51(false));Btn(row,"载入全键行程",()=>Import51(true));T(row,"仅更新普通与 RT 草稿，不改变设备。",13);}
}
