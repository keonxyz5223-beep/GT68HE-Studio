using System;
using System.Windows.Controls;
partial class Hub {
 static readonly string[] scenes50={"日常 · 蜜桃玫瑰","学习 · 暖白","游戏 · 亮粉","深夜 · 微光","熄灯"};
 void SceneMenu50(Panel row){var btn=Btn(row,"快捷场景 ▾",()=>{});var menu=new ContextMenu();for(int i=0;i<5;i++){int n=i;var item=new MenuItem{Header=scenes50[n]};item.Click+=(s,e)=>Scene50(n);menu.Items.Add(item);}btn.Click+=(s,e)=>{menu.PlacementTarget=btn;menu.Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom;menu.IsOpen=true;};}
 void Scene50(int i){var v=CaptureLook(scenes50[i]);v.Effect=3;v.Channel=2;v.Speed=2;v.Direction=0;v.Rainbow=v.LowerMulti=false;v.StripMode=2;v.Level=new[]{52,28,82,9,0}[i];v.StripLevel=new[]{28,0,32,0,0}[i];v.Top=new[]{"#FF4489","#FFF1D9","#FF2766","#FF9EB4","#000000"}[i];v.Bottom=new[]{"#FF97A2","#FFDCC6","#FF75C1","#F6BBC9","#000000"}[i];v.Front=i==2?"#BB58FF":"#FF619C";SelectLook(v);Editor();Say("预览 · "+v.Name+"   点击应用此方案才会改变灯光，回报率保持不变。");}
}
