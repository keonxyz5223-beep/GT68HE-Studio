using System;
using System.Linq;
using System.IO;
partial class Hub {
 static void Assert60(bool ok){if(!ok)throw new Exception("Offline assertion failed");}
 internal static void Run60(){
  var old=new byte[]{160,1,119,20,29,14,29,16};var k=new KeyPlan{Mode="RT",Trigger=300,Press=15,Release=270};var data=Encode60(old,k);
  Assert60(data.SequenceEqual(new byte[]{160,1,43,21,14,14,13,17}));Assert60(old[2]==119);
  k.Mode="普通";Assert60(Encode60(old,k).Skip(4).SequenceEqual(old.Skip(4)));
  foreach(var mode in new[]{"DKS","MT","TGL","SOCD"}){k.Mode=mode;try{Encode60(old,k);throw new Exception();}catch(InvalidDataException){}}
  k.Mode="RT";k.Trigger=400;try{Encode60(old,k);throw new Exception();}catch(InvalidDataException){}
  for(int slot=0;slot<3;slot++)for(int i=0;i<76;i++){var q=Hid.TravelPacket(slot,i,data);Assert60(q.Length==65&&q[1]==85&&q[2]==161&&q[5]==8&&q[6]+256*q[7]==slot*1024+i*8&&q[4]==(byte)q.Skip(5).Sum(x=>(int)x)&&q.Skip(9).Take(8).SequenceEqual(data));}
  int calls=0;var answer=Hid.Wait51(ms=>{var a=new byte[65];a[1]=(byte)(calls++<2?161:170);return a;});Assert60(calls==3&&answer[1]==170);
  calls=0;try{Hid.Wait51(ms=>{calls++;var a=new byte[65];a[1]=160;return a;});throw new Exception();}catch(IOException){Assert60(calls==16);}
  Assert60(samples52.Length==90&&samples52.Select(r=>r[0]).Distinct().Count()==22);Assert60(Hid.Find()==null);Console.WriteLine("PASS RT preservation, bounds, 228 addresses, push filtering, timeout cap, samples");
 }
}
class Offline {static void Main(string[] args){if(!args.Contains("--test"))throw new Exception("--test required");Hub.Run60();}}
