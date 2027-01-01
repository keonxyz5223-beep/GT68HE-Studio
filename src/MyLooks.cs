using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
partial class Hub {
 int lookFilter;
 static int KindOfLook(int id){return id==3||id==0?1:(id>=13&&id<=17||id==21)?3:2;}
 void MyLooks(){
  LookSaveBar();
  var filters=new WrapPanel();panel.Children.Add(filters);string[] names={"全部","常亮与逐键","动态","按键触发"};
  for(int i=0;i<4;i++){int n=i;var b=Btn(filters,names[i],()=>{lookFilter=n;editorScroll.ScrollToTop();Editor();});Active(b,n==lookFilter);}
  T(filters,looks.Count==0?"输入灯效名称，点「保存灯效」收藏当前编辑。":"点击预览 · 右键管理收藏  ·  共 "+looks.Count+" 款",12).Foreground=muted;
  var grid=new WrapPanel();Search50(filters,grid);panel.Children.Add(grid);
  foreach(var entry in looks.AsEnumerable().Reverse().OrderByDescending(x=>x.Pinned)){if(lookFilter!=0&&KindOfLook(entry.Effect)!=lookFilter)continue;
   var v=entry;
   var b=Btn(grid,v.Name,()=>{SelectLook(v);Editor();Say("正在预览「"+v.Name+"」，键盘尚未改变。");});
   Card50(b,v);var menu=new ContextMenu();string[] ops={"重命名","复制",v.Pinned?"取消置顶":"置顶","移除收藏"};for(int op=0;op<4;op++){int k=op;var mi=new MenuItem{Header=ops[k]};mi.Click+=(s,e)=>{try{Manage40(v,k);}catch(System.Exception ex){Say(ex.Message);}};menu.Items.Add(mi);}Extra50(menu,v);b.ContextMenu=menu;b.Width=311;b.Height=63;b.Padding=new Thickness(8,4,8,4);b.BorderBrush=v.Name==chosen?mint:Brushes.Transparent;b.Background=B(light?(chosen==v.Name?"#FBE1EA":"#FFF4F7"):"#393346");
   var line=new StackPanel{Orientation=Orientation.Horizontal,Width=280};var icon=new StackPanel{Width=60,VerticalAlignment=VerticalAlignment.Center};line.Children.Add(icon);
   icon.Children.Add(Swatch50(v));
   icon.Children.Add(new Border{Height=4,Margin=new Thickness(2,4,2,0),CornerRadius=new CornerRadius(2),Background=B(v.StripLevel==0?"#9C969D":v.Front)});
   var text=new StackPanel{Width=214,Margin=new Thickness(7,0,0,0)};line.Children.Add(text);
   var name=T(text,(Match50(v)?"参数相符 · ":"")+(v.Pinned?"★ ":"")+(chosen==v.Name?"✓  ":"")+v.Name,14);name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;name.Margin=new Thickness(5,2,0,2);
   var detail=T(text,EffectName(v.Effect)+"  "+v.Level+"%   ·   灯带 "+(v.StripLevel==0?"关闭":v.StripLevel+"%"),12);detail.Foreground=muted;detail.Margin=new Thickness(5,1,0,2);b.Content=line;b.ToolTip=v.Name+"\n上灯 "+v.Top+"   下灯 "+v.Bottom+"   灯带 "+v.Front;
  }
 }
}
