using System;
using System.Linq;
using System.IO;
using System.Text.RegularExpressions;
partial class Hub {
 static void Save421(string file,byte[] data){using(var s=new FileStream(file,FileMode.CreateNew,FileAccess.Write)){s.Write(data,0,data.Length);s.Flush(true);}if(!File.ReadAllBytes(file).SequenceEqual(data))throw new IOException("备份校验失败");if(!Path.GetFileName(file).StartsWith("system-"))Trim421(Device.Dir);}
 internal static void Trim421(string folder){var dir=new DirectoryInfo(folder);if((dir.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("备份目录为链接，已停止清理");var files=dir.GetFiles("*.bin").Where(x=>Regex.IsMatch(x.Name,@"^(look|light)-S[123]-[0-9]{8}-[0-9]{9}\.bin\z")&&(x.Attributes&FileAttributes.ReparsePoint)==0&&x.Length==(x.Name.StartsWith("look-")?1088:64)).OrderByDescending(x=>x.Name.Substring(x.Name.Length-22),StringComparer.Ordinal).ThenByDescending(x=>x.LastWriteTimeUtc).ToArray();foreach(var file in files.Skip(10)){if(file.DirectoryName!=dir.FullName)throw new IOException("备份路径异常");file.Delete();}}
}