using System;
using System.Collections.Generic;
namespace EngineeringLab.StateMachines {
 public sealed class StateMachineModel {
  public readonly int kind;
  public string state; public double time,age; public bool blocked; public int shots,rejected,transitions;
  public readonly List<string> log=new List<string>();
  public static readonly string[][] States={new[]{"Patrol","Alert","Chase","Search"},new[]{"Closed","Opening","Open","Closing"},new[]{"Ready","Charging","Cooldown"}};
  public static readonly string[][] Events={new[]{"See intruder","Lose sight","Reach last position"},new[]{"Request open","Request close","Block sensor","Clear sensor"},new[]{"Press trigger","Release trigger","Interrupt"}};
  public StateMachineModel(int kind){if(kind<0||kind>2)throw new ArgumentOutOfRangeException(nameof(kind));this.kind=kind;state=States[kind][0];}
  public void Send(string input,double seconds=0,double threshold=1.5){
   if(double.IsNaN(threshold)||double.IsInfinity(threshold)||threshold<.25||threshold>4)throw new ArgumentOutOfRangeException(nameof(threshold));
   if(input!="Advance"&&Array.IndexOf(Events[kind],input)<0)throw new ArgumentException("Unknown event");
   if(input=="Advance"){
    if(double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<0||seconds>10)throw new ArgumentOutOfRangeException(nameof(seconds));
    double remaining=seconds;
    while(remaining>0){bool timed=kind==0&&(state=="Alert"||state=="Search")||kind==1&&(state=="Opening"||state=="Closing")||kind==2&&state=="Cooldown";
     double amount=timed?Math.Min(remaining,Math.Max(0,threshold-age)):remaining;age+=amount;time+=amount;remaining-=amount;
     if(timed&&age>=threshold-1e-9){string old=state;state=kind==0?(old=="Alert"?"Chase":"Patrol"):kind==1?(old=="Opening"?"Open":"Closed"):"Ready";age=0;transitions++;Record(old,"Timer","Timing threshold reached");}else break;
    }return;
   }
   string from=state,to=state,reason="";
   if(kind==0){
    if(input=="See intruder"&&(from=="Patrol"||from=="Search")){to="Alert";reason="Sighting starts confirmation";}
    if(input=="Lose sight"&&from=="Alert"){to="Patrol";reason="Brief sighting not confirmed";}
    if(input=="Lose sight"&&from=="Chase"){to="Search";reason="Search remembered location";}
    if(input=="Reach last position"&&from=="Search"){to="Patrol";reason="Search complete";}
   }else if(kind==1){
    if(input=="Block sensor"){blocked=true;if(from=="Closing"){to="Opening";reason="Obstruction reverses closure";}else reason="Obstruction latched";}
    if(input=="Clear sensor"){blocked=false;reason="Sensor cleared";}
    if(input=="Request open"&&(from=="Closed"||from=="Closing")){to="Opening";reason="Opening requested";}
    if(input=="Request close"&&from=="Open"&&!blocked){to="Closing";reason="Sensor permits closure";}
   }else{
    if(input=="Press trigger"&&from=="Ready"){to="Charging";reason="Charge started";}
    if(input=="Release trigger"&&from=="Charging"){bool ready=age>=threshold;to=ready?"Cooldown":"Ready";reason=ready?"Pulse fired":"Released before charge completed";if(ready)shots++;else rejected++;}
    if(input=="Interrupt"&&from=="Charging"){to="Cooldown";reason="Interrupted: cooldown, no shot";}
   }
   if(to!=from){state=to;age=0;transitions++;}else if(reason==""){rejected++;reason=kind==1&&input=="Request close"&&blocked?"Rejected: obstruction sensor active":"Rejected: input illegal in current state";}
   Record(from,input,reason);
  }
  void Record(string from,string input,string reason){log.Add(time.ToString("F2")+"s · "+from+" → "+state+" · "+input+": "+reason);}
  public static void Stress(StateMachineModel s,double t){
   if(s.kind==0){s.Send("See intruder",0,t);s.Send("Advance",.5,t);s.Send("Lose sight",0,t);s.Send("See intruder",0,t);s.Send("Advance",2,t);s.Send("Lose sight",0,t);s.Send("Advance",2,t);}
   if(s.kind==1){s.Send("Request open",0,t);s.Send("Advance",2,t);s.Send("Request close",0,t);s.Send("Advance",.5,t);s.Send("Block sensor",0,t);s.Send("Advance",2,t);s.Send("Request close",0,t);s.Send("Clear sensor",0,t);s.Send("Request close",0,t);s.Send("Advance",2,t);}
   if(s.kind==2){s.Send("Press trigger",0,t);s.Send("Advance",.5,t);s.Send("Release trigger",0,t);s.Send("Press trigger",0,t);s.Send("Advance",2,t);s.Send("Release trigger",0,t);s.Send("Press trigger",0,t);s.Send("Advance",2,t);s.Send("Press trigger",0,t);s.Send("Interrupt",0,t);s.Send("Advance",2,t);}
  }
 }
}
