using System;
namespace EngineeringLab.StateMachines {
 public static class StateMachineChecks {
  public static int Run(){int n=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);n++;};
   var g=new StateMachineModel(0);g.Send("See intruder");g.Send("Advance",.5);g.Send("Lose sight");check(g.state=="Patrol","brief sighting");g.Send("See intruder");g.Send("Advance",1.5);check(g.state=="Chase"&&g.age==0,"confirmation boundary");g.Send("Lose sight");g.Send("Advance",2);check(g.state=="Patrol"&&g.age==.5,"search remainder");
   var d=new StateMachineModel(1);d.Send("Request open");d.Send("Advance",1.5);check(d.state=="Open","door opens");d.Send("Block sensor");d.Send("Request close");check(d.state=="Open"&&d.rejected==1,"obstruction guard");d.Send("Clear sensor");d.Send("Request close");d.Send("Advance",.5);d.Send("Block sensor");check(d.state=="Opening","reverse closure");d.Send("Advance",1.5);check(d.state=="Open","safe reopen");
   var a=new StateMachineModel(2);a.Send("Press trigger");a.Send("Advance",1.49);a.Send("Release trigger");check(a.shots==0&&a.state=="Ready","short charge");a.Send("Press trigger");a.Send("Advance",1.5);a.Send("Release trigger");check(a.shots==1&&a.state=="Cooldown","charge boundary");a.Send("Press trigger");check(a.shots==1&&a.rejected==2,"cooldown blocks");a.Send("Advance",1.5);check(a.state=="Ready","cooldown timer");a.Send("Press trigger");a.Send("Interrupt");check(a.shots==1&&a.state=="Cooldown","interrupt no shot");
   for(int k=0;k<3;k++){var x=new StateMachineModel(k);var y=new StateMachineModel(k);StateMachineModel.Stress(x,1.5);StateMachineModel.Stress(y,1.5);check(x.state==y.state&&x.time==y.time&&x.transitions==y.transitions,"repeatable stress "+k);}
   bool invalid=false;try{a.Send("Advance",-1);}catch(ArgumentOutOfRangeException){invalid=true;}check(invalid,"negative time rejected");invalid=false;try{a.Send("Advance",1,double.NaN);}catch(ArgumentOutOfRangeException){invalid=true;}check(invalid,"invalid timing rejected");return n;
  }
 }
}
