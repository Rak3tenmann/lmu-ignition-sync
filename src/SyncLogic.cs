using System; namespace SimRig.LmuIgnition { public sealed class SyncGate {
  private bool? candidate; private long since, sentAt; private int attempts;
  public void Reset(){candidate=null;since=0;sentAt=0;attempts=0;}
  public bool Tick(bool desired,bool actual,long now,bool allowSend=true) {
   if(candidate!=desired){candidate=desired;since=now;attempts=0;sentAt=0;return false;}
   if(desired==actual){attempts=0;return false;}
   if(!allowSend || now-since<750 || (sentAt!=0 && now-sentAt<1500) || attempts>=2)return false;
   sentAt=now;attempts++;return true;
  }
 }
 public sealed class EntryDelay {
  private bool active; private long since;
  public bool Entered{get;private set;}
  public bool Tick(bool inCar,long now){
   Entered=false;
   if(!inCar){active=false;return false;}
   if(!active){active=true;since=now;Entered=true;}
   return now-since>=1000;
  }
 }
}
