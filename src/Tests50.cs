using System;
using System.Linq;
using System.Windows.Controls;
partial class Hub {
 int[] hits50=new int[68];long[] last50=new long[68];int peak50;string rapid50="";TextBlock missing50,summary50,counts50;
 void Clear50(){Array.Clear(hits50,0,68);Array.Clear(last50,0,68);peak50=0;rapid50="";}
 void Hit50(int i){long now=elapsed.ElapsedMilliseconds;if(hits50[i]>0&&now-last50[i]<35)rapid50=names[i]+" 两次按下间隔低于 35 ms，建议复测";last50[i]=now;hits50[i]++;peak50=Math.Max(peak50,pressed.Count);}
 void BuildStats50(){summary50=T(panel,"",15);summary50.Foreground=mint;missing50=T(panel,"",13);counts50=T(panel,"",13);counts50.Foreground=muted;Stats50();}
 void Stats50(){if(summary50==null)return;summary50.Text=(seen.Count==68?"68 键均收到信号  ·  ":"")+"当前按住 "+pressed.Count+"    同时按下峰值 "+peak50+"    累计触发 "+hits50.Sum()+"    "+rapid50;missing50.Text=seen.Count==68?"全部已检测，Windows 可能合并多个键盘的输入。":"未检测   "+string.Join("  ",Enumerable.Range(0,68).Where(i=>!seen.Contains(i)).Select(i=>names[i]));counts50.Text=hits50.Sum()==0?"每个键松开后再次按下才会累计，长按不重复计数。":"次数   "+string.Join("   ",Enumerable.Range(0,68).Where(i=>hits50[i]>0).Select(i=>names[i]+" ×"+hits50[i]));}
}
