using System;
namespace EngineeringLab.UtilityAI {
 public static class UtilityChecks {
  public static int Run(){int n=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);n++;};
   var combat=UtilityModel.Evaluate(0,new UtilityModel.Inputs{health=.15,threat=.8,distance=.9,resource=0},2,"Heal",.5);
   check(combat.selected=="Retreat"&&!combat.retained,"combat guards override preferences");check(!combat.rows[0].eligible&&!combat.rows[1].eligible,"range and kit guards");
   var worker=UtilityModel.Evaluate(1,new UtilityModel.Inputs{damage=1,backlog=.8,fatigue=.2,resource=0},2,"Repair",.5);check(worker.selected=="Haul"&&!worker.rows[0].eligible,"missing repair part");
   worker=UtilityModel.Evaluate(1,new UtilityModel.Inputs{damage=0,backlog=.8,fatigue=.2},2,"Repair",.5);check(worker.selected=="Haul"&&!worker.rows[0].eligible,"no damage guard");
   var needs=UtilityModel.Evaluate(2,new UtilityModel.Inputs{thirst=1,hunger=1,exposure=.95,resource=0},2,"Forage",.5);check(needs.selected=="Shelter"&&!needs.rows[0].eligible&&!needs.rows[1].eligible,"exposure and water guards");
   var tie=new UtilityModel.Inputs{damage=.5,backlog=0,fatigue=.5};check(UtilityModel.Evaluate(1,tie).best=="Repair","listed-order tie");tie.fatigue=.625;var held=UtilityModel.Evaluate(1,tie,1,"Repair",.125);check(held.selected=="Repair"&&held.retained&&held.gap==.125,"inclusive switch margin");tie.fatigue=.625001;check(UtilityModel.Evaluate(1,tie,1,"Repair",.125).selected=="Rest","switch beyond margin");
   for(int k=0;k<3;k++){
    var unstable=UtilityModel.Simulate(k,null,1,0);var stable=UtilityModel.Simulate(k);check(stable.switches<unstable.switches,"hysteresis reduces switches "+k);
    check(stable.frames[4].selected==(k==0?"Retreat":k==1?"Rest":"Shelter"),"threat spike switches "+k);
    check(stable.frames[6].selected!=(k==0?"Heal":k==1?"Repair":"Drink"),"resource loss forces eligibility "+k);
    var again=UtilityModel.Simulate(k);check(again.switches==stable.switches&&again.frames[7].selected==stable.frames[7].selected,"repeatable input stream "+k);
    var low=UtilityModel.Evaluate(k,UtilityModel.DefaultInputs(k),.5);var high=UtilityModel.Evaluate(k,UtilityModel.DefaultInputs(k),2);string weighted=k==0?"Heal":k==1?"Repair":"Drink";
    for(int i=0;i<3;i++)check(low.rows[i].name==weighted?high.rows[i].score>low.rows[i].score:high.rows[i].score==low.rows[i].score,"one biased consideration "+k+" "+i);
    for(int mask=0;mask<16;mask++)foreach(double bias in new[]{.5,2}){
     var input=new UtilityModel.Inputs{resource=(mask>>3)&1};double a=mask&1,b=(mask>>1)&1,c=(mask>>2)&1;
     if(k==0){input.health=a;input.threat=b;input.distance=c;}else if(k==1){input.damage=a;input.backlog=b;input.fatigue=c;}else{input.thirst=a;input.hunger=b;input.exposure=c;}
     var d=UtilityModel.Evaluate(k,input,bias);bool eligible=false,bounded=true;foreach(var row in d.rows){if(row.name==d.selected)eligible=row.eligible;bounded&=!double.IsNaN(row.score)&&!double.IsInfinity(row.score)&&row.score>=0&&row.score<=1;}check(eligible&&bounded,"bounded corner "+k+" "+mask+" "+bias);
    }
   }
   foreach(double bad in new[]{-.1,1.1,double.NaN,double.PositiveInfinity}){bool rejected=false;try{UtilityModel.Evaluate(1,new UtilityModel.Inputs{damage=bad});}catch(ArgumentOutOfRangeException){rejected=true;}check(rejected,"invalid normalized input "+bad);}
   bool invalid=false;try{UtilityModel.Evaluate(0,UtilityModel.DefaultInputs(0),.4);}catch(ArgumentOutOfRangeException){invalid=true;}check(invalid,"invalid policy bias");invalid=false;try{UtilityModel.Evaluate(0,UtilityModel.DefaultInputs(0),1,null,.6);}catch(ArgumentOutOfRangeException){invalid=true;}check(invalid,"invalid margin");
   return n;
  }
 }
}
