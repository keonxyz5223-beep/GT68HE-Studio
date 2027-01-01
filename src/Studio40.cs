using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using System.Collections.Generic;
class Local40 {public bool Light,Tray,Edited;public int Page,Group,Filter,Seconds;public string Name,Choice,Bundle;}
partial class Hub {
 static bool sandbox40=Environment.GetCommandLineArgs().Contains("--test");
 string StatePath{get{return Path.Combine(Device.Dir,"Studio40.local.json");}}
 string lastPersisted;bool noPersist;
 void Persist40(){if(noPersist||sandbox40||recording||testing)return;try{
 var x=new Local40{Light=light,Tray=stay.IsChecked==true,Edited=lightEdited,Page=tab,Group=lightingPage,Filter=lookFilter,Name=lookName,Choice=chosen,Seconds=seconds};
 var b=CaptureBundle();b.Rate=pendingRate;b.Locks=stagedLocks;x.Bundle=b.Json();var json=new JavaScriptSerializer().Serialize(x);if(json==lastPersisted)return;Directory.CreateDirectory(Device.Dir);string tmp=StatePath+".tmp";File.WriteAllText(tmp,json);if(File.Exists(StatePath))File.Replace(tmp,StatePath,null);else File.Move(tmp,StatePath);lastPersisted=json;
 }catch(Exception ex){Say("草稿暂未保存 · "+ex.Message);}}
 void Init40(){if(sandbox40)return;try{if(File.Exists(StatePath)){
 var x=new JavaScriptSerializer().Deserialize<Local40>(File.ReadAllText(StatePath));var b=Decode(x.Bundle);if(x.Page<1||x.Page>7||x.Group<0||x.Group>4||x.Filter<0||x.Filter>3||!new[]{0,15,30,60}.Contains(x.Seconds))throw new InvalidDataException();
 light=x.Light;stay.IsChecked=x.Tray;SetBundle(b);lightEdited=x.Edited;lookName=x.Name??"";chosen=x.Choice??"";tab=x.Page;lightingPage=x.Group;lookFilter=x.Filter;seconds=x.Seconds;poll.Stop();if(seconds>0){poll.Interval=TimeSpan.FromSeconds(seconds);poll.Start();}Draw();saved=p.Json();checkpoint=CaptureBundle().Json();Say("已恢复本地工作区 · 未应用到设备");}}
 catch{noPersist=true;Say("上次草稿异常，已保留原文件并暂停自动保存。");}
 var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(4)};timer.Tick+=(s,e)=>Persist40();timer.Start();Closed+=(s,e)=>timer.Stop();}
 void Manage40(Look item,int op){
  var js=new JavaScriptSerializer();var list=js.Deserialize<List<Look>>(js.Serialize(looks));var v=list.Single(a=>a.Name==item.Name);string old=v.Name;
  if(op==0){var box=new TextBox{Text=old,MaxLength=30,Padding=new Thickness(7),Margin=new Thickness(12)};var body=new StackPanel();body.Children.Add(box);var dlg=new Window{Title="重命名灯效",Owner=this,Content=body,Width=340,SizeToContent=SizeToContent.Height,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=card};var ok=Btn(body,"保存名称",()=>dlg.DialogResult=true);ok.IsDefault=true;dlg.Loaded+=(s,e)=>{box.Focus();box.SelectAll();};if(dlg.ShowDialog()!=true)return;v.Name=box.Text.Trim();if(list.Any(a=>a!=v&&string.Equals(a.Name,v.Name,StringComparison.OrdinalIgnoreCase)))throw new IOException("名称已存在");}
  if(op==1){var copy=js.Deserialize<Look>(js.Serialize(v));int n=1;do{copy.Name=old.Substring(0,Math.Min(20,old.Length))+" · 副本 "+n++;}while(list.Any(a=>a.Name==copy.Name));list.Add(copy);}
  if(op==2)v.Pinned=!v.Pinned;
  if(op==3){if(!Confirm("移除本地收藏「"+old+"」？当前键盘不受影响。"))return;list.Remove(v);}
  foreach(var a in list)a.Check();string temp=LibraryFile+Guid.NewGuid().ToString("N");File.WriteAllText(temp,js.Serialize(list));File.Replace(temp,LibraryFile,LibraryFile+"."+Guid.NewGuid().ToString("N")+".bak");looks=list;if(chosen==old&&(op==0||op==3))chosen=lookName=op==3?"":v.Name;Editor();Say("收藏已更新，未修改键盘。");
 }
 void Rate40(Panel row){var options=new[]{"选择档位","1000 Hz","2000 Hz","4000 Hz","8000 Hz"};int n=pendingRate>0?pendingRate:pref==null?-1:pref.page[4]&15;
 var menu=new ComboBox{ItemsSource=options,SelectedIndex=n>0&&n<=4?5-n:0,Width=104,Height=30,Margin=new Thickness(4),VerticalContentAlignment=VerticalAlignment.Center};row.Children.Add(menu);var apply=Btn(row,"应用回报率",()=>WritePref(4,pendingRate));Action refresh=()=>{apply.IsEnabled=!suspended&&pref!=null&&pendingRate>0&&pendingRate!=(pref.page[4]&15);apply.ToolTip=pref==null?"请先连接并读取设备":"仅在选择新档位后启用，写入前需确认";ToolTipService.SetShowOnDisabled(apply,true);};menu.SelectionChanged+=(s,e)=>{pendingRate=menu.SelectedIndex>0?5-menu.SelectedIndex:-1;rate=pendingRate>0?pendingRate:pref==null?-1:pref.page[4]&15;refresh();};refresh();}
}
