using System;
using SimRig.LmuIgnition;
class EntryTests {
 static void Check(bool value,string label){if(!value)throw new Exception(label);}
 static void Main(){
  var entry=new EntryDelay();var gate=new SyncGate();
  Check(!entry.Tick(false,100),"menu must not arm");
  Check(!entry.Tick(true,1000)&&entry.Entered,"entry starts delay");
  gate.Tick(true,false,1000,false);
  Check(!entry.Tick(true,1999),"no action before one second");
  Check(!gate.Tick(true,false,1999,false),"waiting must not consume attempts");
  Check(entry.Tick(true,2000)&&!entry.Entered,"ready after exactly one second");
  Check(gate.Tick(true,false,2000),"held ON starts ignition after delay");
  Check(!gate.Tick(true,false,2100),"no rapid repeat");
  Check(!gate.Tick(true,true,2200),"acknowledged ignition must not toggle");
  Check(!entry.Tick(false,3000),"return to menu resets entry");
  Check(!entry.Tick(true,4000)&&entry.Entered,"second entry gets fresh delay");
  gate.Reset();gate.Tick(false,false,4000,false);
  Check(entry.Tick(true,5000),"second entry ready");
  Check(!gate.Tick(false,false,5000),"held OFF leaves ignition off");
  gate.Reset();gate.Tick(true,false,6000,false);
  for(long t=7000;t<12000;t+=100)Check(!gate.Tick(true,false,t,false),"no focus means no attempts");
  Check(gate.Tick(true,false,12000),"focus restoration still permits first request");
  Check(gate.Tick(true,false,13500),"bounded retry");
  Check(!gate.Tick(true,false,15000),"retry bound retained");
  gate.Reset();gate.Tick(true,false,16000,false);
  Check(gate.Tick(true,false,17000),"new entry rearms exhausted gate");
  Console.WriteLine("Entry delay and ignition synchronization checks passed.");
 }
}
