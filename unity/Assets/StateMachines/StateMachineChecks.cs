using System;
namespace EngineeringLab.StateMachines {
 public static class StateMachineChecks {
  public static int Run(){int n=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);n++;};
   var g=new StateMachineModel(0);g.Send("See intruder");g.Send("Advance",.5);g.Send("Lose sight");check(g.state=="Patrol","brief sighting");g.Send("See intruder");g.Send("Advance",1.5);check(g.state=="Chase"&&g.age==0,"confirmation boundary");g.Send("Lose sight");g.Send("Advance",2);check(g.state=="Patrol"&&g.age==.5,"search remainder");
   var d=new StateMachineModel(1);d.Send("Request open");d.Send("Advance",1.5);check(d.state=="Open","door opens");d.Send("Block sensor");d.Send("Request close");check(d.state=="Open"&&d.rejected==1,"obstruction guard");d.Send("Clear sensor");d.Send("Request close");d.Send("Advance",.5);d.Send("Block sensor");check(d.state=="Opening","reverse closure");d.Send("Advance",1.5);check(d.state=="Open","safe reopen");
   var a=new StateMachineModel(2);a.Send("Press trigger");a.Send("Advance",1.49);a.Send("Release trigger");check(a.shots==0&&a.state=="Ready","short charge");a.Send("Press trigger");a.Send("Advance",1.5);a.Send("Release trigger");check(a.shots==1&&a.state=="Cooldown","charge boundary");a.Send("Press trigger");check(a.shots==1&&a.rejected==2,"cooldown blocks");a.Send("Advance",1.5);check(a.state=="Ready","cooldown timer");a.Send("Press trigger");a.Send("Interrupt");check(a.shots==1&&a.state=="Cooldown","interrupt no shot");
   for(int k=0;k<3;k++){var x=new StateMachineModel(k);var y=new StateMachineModel(k);StateMachineModel.Stress(x,1.5);StateMachineModel.Stress(y,1.5);check(x.state==y.state&&x.time==y.time&&x.transitions==y.transitions,"repeatable stress "+k);}
   bool invalid=false;try{a.Send("Advance",-1);}catch(ArgumentOutOfRangeException){invalid=true;}check(invalid,"negative time rejected");invalid=false;try{a.Send("Advance",1,double.NaN);}catch(ArgumentOutOfRangeException){invalid=true;}check(invalid,"invalid timing rejected");
   // Exercise each timing extreme and named policy, including a value within the
   // old epsilon window: a timer may not fire before its actual boundary.
   foreach(double t in new[]{.25,.5,1.5,3,4}){
    const double epsilon=1e-10;
    var guard=new StateMachineModel(0);guard.Send("See intruder",0,t);guard.Send("Advance",t-epsilon,t);
    check(guard.state=="Alert","guard not early "+t);guard.Send("Advance",epsilon,t);
    check(guard.state=="Chase"&&Math.Abs(guard.age)<1e-12,"guard exact boundary "+t);
    var door=new StateMachineModel(1);door.Send("Request open",0,t);door.Send("Advance",t-epsilon,t);
    check(door.state=="Opening","door not early "+t);door.Send("Advance",epsilon,t);
    check(door.state=="Open"&&Math.Abs(door.age)<1e-12,"door exact boundary "+t);
    var charge=new StateMachineModel(2);charge.Send("Press trigger",0,t);charge.Send("Advance",t-epsilon,t);charge.Send("Release trigger",0,t);
    check(charge.shots==0&&charge.state=="Ready","charge rejects before boundary "+t);
    charge.Send("Press trigger",0,t);charge.Send("Advance",t,t);charge.Send("Release trigger",0,t);
    check(charge.shots==1&&charge.state=="Cooldown","charge accepts boundary "+t);
    charge.Send("Advance",t-epsilon,t);check(charge.state=="Cooldown","cooldown not early "+t);
    charge.Send("Advance",epsilon,t);check(charge.state=="Ready","cooldown exact boundary "+t);
    charge.Send("Press trigger",0,t);charge.Send("Advance",t/2,t);charge.Send("Interrupt",0,t);
    check(charge.state=="Cooldown"&&charge.shots==1&&charge.age==0,"interrupt resets without firing "+t);
    for(int k=0;k<3;k++){
     var whole=TimedModel(k,t);var split=TimedModel(k,t);
     whole.Send("Advance",t+.125,t);split.Send("Advance",t/2,t);split.Send("Advance",t/2,t);split.Send("Advance",.125,t);
     check(whole.state==split.state&&whole.transitions==split.transitions&&whole.shots==split.shots&&Math.Abs(whole.time-split.time)<1e-12&&Math.Abs(whole.age-split.age)<1e-12,"partition equivalence "+k+" "+t);
    }
   }
   for(int k=0;k<3;k++){
    var same=TimedModel(k,1.5);same.Send("Advance",.25);double before=same.age;string beforeState=same.state;int beforeTransitions=same.transitions;
    string illegal=k==0?"Reach last position":k==1?"Request close":"Press trigger";
    same.Send(illegal);same.Send(illegal);
    check(same.state==beforeState&&same.age==before&&same.transitions==beforeTransitions&&same.rejected==2,"repeated rejection preserves state age "+k);
   }
   return n;
  }
  static StateMachineModel TimedModel(int kind,double threshold){
   var model=new StateMachineModel(kind);model.Send(kind==0?"See intruder":kind==1?"Request open":"Press trigger",0,threshold);
   if(kind==2){model.Send("Advance",threshold,threshold);model.Send("Release trigger",0,threshold);}return model;
  }
 }
}
