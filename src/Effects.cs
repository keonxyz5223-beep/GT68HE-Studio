using System;
using System.Linq;
using System.Windows.Controls;
partial class Hub {
 static readonly string[] wholeNames={"逐键配色","光谱","阶梯","静态","呼吸","百花","左右波浪","上下波浪","喷泉","银河","旋转","潮汐","海浪","涟漪","常亮涟漪","单点","宫格","钢琴","流光","落雨","星光","烟花","波带"};
 int fx=7,speed=2,dir;bool rainbow=true;
 void ReadFx(byte[] a){fx=a[8];speed=Math.Max(0,4-a[10]);dir=a[11];rainbow=a[12]!=0;}
 static bool HasSpeed(int id){return id!=0&&id!=2&&id!=3;}
 static bool HasDirection(int id){return id==6||id==7||id==8||id==10;}
 static string[] Directions(int id){return id==6?new[]{"向右 →","向左 ←"}:id==7?new[]{"向下 ↓","向上 ↑"}:id==8?new[]{"向外","向内"}:new[]{"逆时针","顺时针"};}
 static bool HasColor(int id){return id!=0&&id!=1&&id!=5;}
 byte[] BuildEffect(){if(fx<0||fx>=wholeNames.Length)throw new InvalidOperationException("请选择整盘灯效");var data=live.page.Skip(8).Take(9).ToArray();data[0]=(byte)fx;data[1]=(byte)level;if(HasSpeed(fx))data[2]=(byte)(4-speed);if(HasDirection(fx))data[3]=(byte)dir;if(HasColor(fx)){data[4]=(byte)(rainbow?1:0);if(!rainbow)Plan.RGB(upper).CopyTo(data,6);}else if(fx==1||fx==5)data[4]=1;return data;}
 void EffectsPanel(){Quick38();QuickEffects();var row=Row(panel);T(row,"整盘灯效",16).Foreground=mint;var choice=new ComboBox{Width=170,Height=30,ItemsSource=wholeNames.Concat(looks.Select(x=>"★ "+x.Name)).ToArray(),SelectedIndex=chosen!=""&&looks.Any(x=>x.Name==chosen)?wholeNames.Length+looks.FindIndex(x=>x.Name==chosen):fx<wholeNames.Length?fx:-1,VerticalContentAlignment=System.Windows.VerticalAlignment.Center,Margin=new System.Windows.Thickness(4)};row.Children.Add(choice);choice.SelectionChanged+=(s,e)=>{if(choice.SelectedIndex<0)return;lightEdited=true;StopReal();if(choice.SelectedIndex>=wholeNames.Length)SelectLook(looks[choice.SelectedIndex-wholeNames.Length]);else{chosen="";fx=choice.SelectedIndex;}Dispatcher.BeginInvoke(new Action(Editor));};Btn(row,"彩虹波浪",()=>{lightEdited=true;StopReal();chosen="";fx=7;rainbow=true;speed=2;if(level==0)level=60;Editor();Say("已选上下波浪 · 多彩，点击应用整盘灯效后生效。");});if(fx>=wholeNames.Length){T(row,"请选择一个灯效");return;}if(HasSpeed(fx))Range(row,"动画速度",0,4,speed,1,v=>speed=v);if(HasDirection(fx)){string[] options=Directions(fx);Choice(row,"方向",options,options[dir==1?1:0],v=>{dir=Array.IndexOf(options,v);Paint();});}var apply=Btn(actions,fx==0||chosen!=""?"应用此方案":"应用整盘灯效",()=>{if(fx==0||chosen!="")ApplyLook();else ApplyLight(8,BuildEffect());});Active(apply,true);apply.IsEnabled=CanApplyLight;var r=Row(panel);if(HasColor(fx)){Choice(r,"上灯配色",new[]{"多彩","单色"},rainbow?"多彩":"单色",v=>{rainbow=v=="多彩";Dispatcher.BeginInvoke(new Action(Editor));});if(!rainbow)ColorPick(r,"上灯",upper,v=>upper=v);}T(r,fx==0||chosen!=""?(fx==0?"将应用整套灯光及逐键颜色。":"将应用收藏中的整盘、灯位和灯带。"):"保留灯位、下灯颜色和前侧灯带。").Foreground=muted;}
}
