using System;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Web.Script.Serialization;
using Microsoft.Win32;
class Bundle38 {
 public string Format="GT68HE-Studio-2"; public Plan Draft; public Look Lights; public int Rate=-1,Locks=-1;
 public string Json(){return new JavaScriptSerializer().Serialize(this);}
}
partial class Hub {
 string checkpoint;int stagedLocks=-1;TextBlock quickRate;
 Bundle38 CaptureBundle(){var copy=Plan.Parse(p.Json());var l=CaptureLook(string.IsNullOrWhiteSpace(lookName)?"当前灯光":lookName);if(l.Effect==255){l.Effect=3;l.Level=0;}l.Check();return new Bundle38{Draft=copy,Lights=l,Rate=pendingRate>0?pendingRate:rate>=1&&rate<=4?rate:-1,Locks=stagedLocks>=0?stagedLocks:pref==null?-1:locks};}
 static Bundle38 Decode(string json){
  if(json.Length>1000000)throw new InvalidDataException("方案过大");var js=new JavaScriptSerializer();var fields=js.Deserialize<System.Collections.Generic.Dictionary<string,object>>(json);
  if(fields==null)throw new InvalidDataException("空文件");Bundle38 b;
  if(fields.ContainsKey("Format")){
   b=js.Deserialize<Bundle38>(json);if(b.Format!="GT68HE-Studio-2"||b.Lights==null||b.Draft==null||b.Rate< -1||b.Rate==0||b.Rate>4||b.Locks< -1||b.Locks>7)throw new InvalidDataException("方案版本或设备参数不支持");b.Lights.Check();Plan.Parse(b.Draft.Json());
  }else{
   if(!fields.ContainsKey("Model")||!fields.ContainsKey("Keys"))throw new InvalidDataException("无法识别的方案");var q=Plan.Parse(json);if(q.Effect==255){q.Effect=3;q.Brightness=0;}
   b=new Bundle38{Draft=q,Lights=new Look{Name="旧版导入",Top=q.Color,Bottom=q.Color,Front=q.Color,Level=q.Brightness,Speed=q.Speed,Direction=q.Direction,Effect=q.Effect,Channel=0,StripMode=2,StripLevel=0,Rainbow=q.Effect!=0&&q.Effect!=3&&q.Effect!=4,Upper=q.Keys.Select(k=>k.Color).ToArray(),Lower=q.Keys.Select(k=>k.Color).ToArray()}};b.Lights.Check();
  }
  if(!effects.Contains(b.Draft.Effect)||b.Draft.Keys.Any(k=>!modes.Contains(k.Mode)))throw new InvalidDataException("键位或模式无效");return b;
 }
 string Diff38(Bundle38 a,Bundle38 b){var x=a.Lights;var y=b.Lights;var js=new JavaScriptSerializer();int keysChanged=Enumerable.Range(0,68).Count(i=>js.Serialize(a.Draft.Keys[i])!=js.Serialize(b.Draft.Keys[i]));Func<int,string> rateName=n=>n<1?"未指定":hz[n]+" Hz";
 return string.Join("\n",new[]{"当前编辑 → 导入方案（仅载入草稿）", "上灯多彩 "+x.Rainbow+" → "+y.Rainbow+"　下灯多彩 "+x.LowerMulti+" → "+y.LowerMulti,EffectName(x.Effect)+" → "+EffectName(y.Effect)+"　亮度 "+x.Level+"% → "+y.Level+"%","速度 "+x.Speed+" → "+y.Speed+"　方向码 "+x.Direction+" → "+y.Direction+"　灯位码 "+x.Channel+" → "+y.Channel,"上灯 "+x.Top+" → "+y.Top+"　下灯 "+x.Bottom+" → "+y.Bottom,"灯带 "+x.StripMode+" / "+x.StripLevel+"% / "+x.Front+" → "+y.StripMode+" / "+y.StripLevel+"% / "+y.Front,"逐键色变化 "+Enumerable.Range(0,68).Count(i=>x.Upper[i]!=y.Upper[i]||x.Lower[i]!=y.Lower[i])+" 键　键位草稿变化 "+keysChanged+" 键","宏 "+(a.Draft.Macro==b.Draft.Macro&&a.Draft.Repeat==b.Draft.Repeat?"不变":"变化"),"回报率 "+rateName(a.Rate)+" → "+rateName(b.Rate)+"　防误触位 "+a.Locks+" → "+b.Locks,"不会写入键盘。旧方案缺失的下灯、灯带使用默认值。是否载入？"});}
 static void Atomic38(string dest,string text){Decode(text);Directory.CreateDirectory(Path.GetDirectoryName(dest));var tmp=dest+Guid.NewGuid().ToString("N")+".tmp";File.WriteAllText(tmp,text);if(File.ReadAllText(tmp)!=text)throw new IOException("保存校验失败");if(File.Exists(dest))File.Replace(tmp,dest,null);else File.Move(tmp,dest);}
 string RestoreFile{get{return Path.Combine(Device.Dir,"上次载入前.kzzix");}}
 void SetBundle(Bundle38 b){StopReal();p=b.Draft;SelectLook(b.Lights);pendingRate=b.Rate;stagedLocks=b.Locks;chosen="";rate=pendingRate>0?pendingRate:pref==null?-1:pref.page[4]&15;locks=stagedLocks>=0?stagedLocks:pref==null?0:pref.page[6]&7;lightingPage=0;tab=6;Editor();}
 void Import38(bool undo){if(busy||scanning||readingFrame||recording||testing){Say("请等待读取结束并停止录制或测试");return;}string src=RestoreFile;if(!undo){var d=new OpenFileDialog{Filter="键盘方案|*.kzzix;*.kzzi"};if(d.ShowDialog()!=true)return;src=d.FileName;}if(!File.Exists(src)){Say("还没有载入前快照");return;}if(new FileInfo(src).Length>1000000)throw new InvalidDataException("文件过大");var b=Decode(File.ReadAllText(src));var prior=CaptureBundle();if(!Confirm(Diff38(prior,b)))return;Atomic38(RestoreFile,prior.Json());SetBundle(b);path=null;saved=p.Json();checkpoint=CaptureBundle().Json();Say("已载入草稿，未写入设备。可从方案页撤销载入。");}
 void Export38(bool copy){Stop();var text=CaptureBundle().Json();string dest=path;if(copy||dest==null||!dest.EndsWith(".kzzix")){Directory.CreateDirectory(Device.Dir);var d=new SaveFileDialog{Filter="完整本地方案|*.kzzix",DefaultExt=".kzzix",InitialDirectory=Device.Dir,FileName="GT68HE-"+DateTime.Now.ToString("MMdd-HHmmss")};if(d.ShowDialog()!=true)return;dest=d.FileName;}if(string.Equals(dest,RestoreFile,StringComparison.OrdinalIgnoreCase))throw new IOException("请选择其他文件名");Atomic38(dest,text);path=dest;saved=p.Json();checkpoint=text;Success(saveAction);Say("完整方案已保存 · "+Path.GetFileName(dest));}
 void Quick38(){var r=Row(panel);Range(r,"键盘亮度 %",0,100,level,1,v=>level=v);Range(r,"前灯带亮度 %",0,100,stripLevel,1,v=>stripLevel=v);quickRate=T(r,"",13);RefreshRateLabel();Rate40(r);Btn(actions,"导入方案",()=>Import38(false));var tools=r;Btn(tools,"应用键盘亮度",()=>ApplyLight(9,new[]{(byte)level})).IsEnabled=CanApplyLight;Btn(tools,"应用灯带亮度",()=>{if(!CanApplyLight)return;var bytes=live.page.Skip(24).Take(8).ToArray();bytes[1]=(byte)stripLevel;ApplyLight(24,bytes);}).IsEnabled=CanApplyLight;}
 void RefreshRateLabel(){if(quickRate==null)return;int n=currentLight==null?-1:currentLight.page[4]&15;quickRate.Text=n>0&&n<=4?(suspended?"上次 ":"回报率 ")+hz[n]+" Hz":"回报率待读取";}
}
