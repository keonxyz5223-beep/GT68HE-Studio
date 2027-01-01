using System;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
partial class Hub {
 void Open42(){try{Directory.CreateDirectory(Device.Dir);System.Diagnostics.Process.Start("explorer.exe","\""+Device.Dir+"\"");}catch(Exception e){Say(e.Message);}}
 static string Last42(int slot){return Directory.GetFiles(Device.Dir,"*-S"+(slot+1)+"-*.bin").Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^(look|light)-S[123]-[0-9]{8}-[0-9]{9}\.bin$")).OrderByDescending(p=>Path.GetFileName(p).Substring(Path.GetFileName(p).IndexOf("-S")+4),StringComparer.Ordinal).FirstOrDefault();}
 static readonly int[] offsets42={44,24,17,8};
 static int Size42(int i){return i==44?5:i==24?8:i==17?1:9;}
 static byte[] Target42(int slot,byte[] current,byte[] backup){if(current.Length!=64||(backup.Length!=64&&backup.Length!=1088))throw new InvalidDataException("备份长度异常");var result=current.ToArray();foreach(int i in offsets42){var bytes=backup.Skip(i).Take(Size42(i)).ToArray();if(bytes.SequenceEqual(current.Skip(i).Take(bytes.Length)))continue;Hid.Check42(slot,i,bytes);bytes.CopyTo(result,i);}return result;}
 static string Describe42(byte[] a){return LightSummary(a[8],a[9],a[17],a[24],a[25])+"\n上灯 "+(a[12]!=0?"多彩":RGBAt(a,14))+"   下灯 "+(a[44]!=0?"多彩":RGBAt(a,46))+"   灯带 "+RGBAt(a,29);}
 void Undo42(){Restore50(null);}
 async void Restore50(string pick){if(!CanApplyLight||live==null||busy||scanning||readingFrame||sampling||testing||recording){Say("请停止采样，等待读取完成后再撤销。离线时请先刷新。");return;}var old=live;bool started=false;try{
 var file=pick??Last42(old.slot);if(pick!=null&&!Files50(old.slot).Contains(pick))throw new IOException("备份或模式已变化");if(file==null){Say("此模式还没有灯光备份");return;}bool full=Path.GetFileName(file).StartsWith("look-");if(new FileInfo(file).Length!=(full?1088:64))throw new InvalidDataException("备份不完整");var savedBytes=File.ReadAllBytes(file);var baseline=old.page.ToArray();var next=Target42(old.slot,baseline,savedBytes);if(!full&&next.SequenceEqual(baseline)){Say("已与所选备份一致，无需写入");return;}
 if(!Confirm("恢复灯光备份 · 槽 "+(old.slot+1)+"\n备份时间 "+File.GetLastWriteTime(file).ToString("yyyy-MM-dd HH:mm:ss")+"\n当前："+Describe42(baseline)+"\n恢复为："+Describe42(next)+(full?"\n包含上下逐键颜色。":"\n不改逐键颜色。")+"\n会先备份当前灯光，可再次撤销。保留未应用的电脑草稿。\n不改回报率、键位或 RT。请勿切换模式或拔线。"))return;
 if(old!=live||active!=old.slot||busy||scanning||readingFrame||sampling||!CanApplyLight||!baseline.SequenceEqual(old.page))throw new IOException("状态变化，请刷新");busy=true;started=true;panel.IsEnabled=false;Say("正在核对当前灯光和备份…");
 var restored=await Task.Run(()=>{using(var h=new Hid()){var d=Device.Load(h);if(d.version!="0114"||d.slot!=old.slot||!d.page.SequenceEqual(baseline)||(pick==null?Last42(d.slot)!=file:!Files50(d.slot).Contains(file))||!File.ReadAllBytes(file).SequenceEqual(savedBytes))throw new IOException("当前设备或备份已变化");var orig=full?h.Read(10,d.slot*1024,1024):new byte[0];var palette=savedBytes.Skip(64).ToArray();bool diff=!palette.SequenceEqual(orig);if(diff){var map=ResolveMatrix(h.Read(7,0,384));var target=orig.ToArray();foreach(int k in map)foreach(int side in new[]{0,512})Array.Copy(palette,side+k*3,target,side+k*3,3);if(!target.SequenceEqual(palette))throw new IOException("逐键备份含未识别区域，已取消");}
 if(!diff&&baseline.SequenceEqual(next))return false;
 if((full&&!orig.SequenceEqual(h.Read(10,d.slot*1024,1024)))||!baseline.SequenceEqual(h.Read(5,d.slot*64,64))||h.Read(4,0,32)[0]!=d.slot)throw new IOException("两次读取不一致");var path=Path.Combine(Device.Dir,(full?"look":"light")+"-S"+(d.slot+1)+"-"+DateTime.Now.ToString("yyyyMMdd-"+"HHmmssfff")+".bin");var copy=baseline.Concat(orig).ToArray();using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write)){stream.Write(copy,0,copy.Length);stream.Flush(true);}if(!File.ReadAllBytes(path).SequenceEqual(copy)||!String.Equals(Last42(d.slot),path,StringComparison.OrdinalIgnoreCase))throw new IOException("备份校验失败");
 Trim421(Device.Dir);if(diff)h.WritePalette(d.slot,orig,palette);foreach(int i in offsets42){var bytes=next.Skip(i).Take(Size42(i)).ToArray();if(bytes.SequenceEqual(d.page.Skip(i).Take(bytes.Length)))continue;if(h.Read(4,0,32)[0]!=d.slot)throw new IOException("模式变化");h.WriteLights(d.slot,i,bytes);bytes.CopyTo(d.page,i);if(!d.page.SequenceEqual(h.Read(5,d.slot*64,64)))throw new IOException("回读不符");}if(h.Read(4,0,32)[0]!=d.slot||!next.SequenceEqual(h.Read(5,d.slot*64,64)))throw new IOException("最终核对失败");return true;}});
 if(restored){old.page=next;LoadLights(old);if(tab==6)Editor();Paint();Say("已恢复并回读核对 · 再点一次可换回。电脑草稿独立保留。");}else Say("已与所选备份一致，无需写入");
 }catch(Exception e){if(started){live=null;PauseReads("撤销未确认，可能部分生效，请刷新核对 · "+e.Message);}else Say("未写入 · "+e.Message);}finally{if(started){panel.IsEnabled=true;busy=false;}}}
}
