using System;
using System.Collections.Generic;
namespace EngineeringLab.UtilityAI {
 public static class UtilityModel {
  public sealed class Inputs {public double health,threat,distance,damage,backlog,fatigue,thirst,hunger,exposure;public double resource=1;}
  public sealed class Row {public string name,reason;public double score;public bool eligible;}
  public sealed class Decision {public List<Row> rows;public string selected,best;public bool retained;public double gap;}
  public sealed class Simulation {public Decision[] frames;public int switches;}
  static double Clamp(double value){return Math.Max(0,Math.Min(1,value));}
  static void Normalized(double value,string key){if(double.IsNaN(value)||double.IsInfinity(value)||value<0||value>1)throw new ArgumentOutOfRangeException(key,"Expected a finite normalized value from 0 to 1.");}
  static Row Make(string name,double score,bool eligible,string why,string blocked){return new Row{name=name,score=Clamp(score),eligible=eligible,reason=eligible?why:blocked};}
  public static Decision Evaluate(int kind,Inputs input,double bias=1,string current=null,double margin=.15){
   if(kind<0||kind>2)throw new ArgumentOutOfRangeException(nameof(kind));if(input==null)throw new ArgumentNullException(nameof(input));
   if(double.IsNaN(bias)||double.IsInfinity(bias)||bias<.5||bias>2)throw new ArgumentOutOfRangeException(nameof(bias));
   if(double.IsNaN(margin)||double.IsInfinity(margin)||margin<0||margin>.5)throw new ArgumentOutOfRangeException(nameof(margin));
   Normalized(input.resource,"resource");bool resource=input.resource>=.5;var rows=new List<Row>();
   if(kind==0){Normalized(input.health,"health");Normalized(input.threat,"threat");Normalized(input.distance,"distance");
    rows.Add(Make("Attack",.55*(1-input.distance)+.45*input.health-.2*input.threat,input.distance<=.8&&input.health>.1,"Close target and healthy operator support attacking.",input.distance>.8?"Target outside attack range.":"Health too low to attack."));
    rows.Add(Make("Heal",(1-input.health)*bias,resource&&input.health<.95,"Missing health weighted by recovery policy.",!resource?"No medical kit.":"Health already near full."));
    rows.Add(Make("Retreat",.65*input.threat+.35*(1-input.health),true,"Threat and missing health support withdrawal.",""));
   }else if(kind==1){Normalized(input.damage,"damage");Normalized(input.backlog,"backlog");Normalized(input.fatigue,"fatigue");
    rows.Add(Make("Repair",input.damage*bias,resource&&input.damage>.02,"Damage urgency weighted by repair policy.",!resource?"No repair part.":"No meaningful damage."));
    rows.Add(Make("Haul",input.backlog*(1-.35*input.fatigue),input.backlog>.02,"Backlog value discounted by fatigue.","No haul backlog."));
    rows.Add(Make("Rest",input.fatigue,true,"Fatigue supports resting.",""));
   }else{Normalized(input.thirst,"thirst");Normalized(input.hunger,"hunger");Normalized(input.exposure,"exposure");
    rows.Add(Make("Drink",input.thirst*bias,resource&&input.thirst>.02,"Thirst weighted by hydration policy.",!resource?"No water available.":"No meaningful thirst."));
    rows.Add(Make("Forage",input.hunger*(1-.35*input.exposure),input.exposure<.9,"Hunger value discounted by exposure.","Exposure too severe to forage."));
    rows.Add(Make("Shelter",input.exposure,true,"Exposure supports seeking shelter.",""));
   }
   Row best=null,runner=null,previous=null;foreach(var row in rows){if(!row.eligible)continue;if(row.name==current)previous=row;if(best==null||row.score>best.score){runner=best;best=row;}else if(runner==null||row.score>runner.score)runner=row;}
   double gap=best.score-(previous!=null?previous.score:runner!=null?runner.score:0);bool retained=previous!=null&&previous.name!=best.name&&gap<=margin;
   return new Decision{rows=rows,selected=retained?previous.name:best.name,best=best.name,retained=retained,gap=gap};
  }
  static Inputs Combat(double health,double threat,double distance,double resource=1){return new Inputs{health=health,threat=threat,distance=distance,resource=resource};}
  static Inputs Worker(double damage,double backlog,double fatigue,double resource=1){return new Inputs{damage=damage,backlog=backlog,fatigue=fatigue,resource=resource};}
  static Inputs Survival(double thirst,double hunger,double exposure,double resource=1){return new Inputs{thirst=thirst,hunger=hunger,exposure=exposure,resource=resource};}
  public static Inputs DefaultInputs(int kind){return StressInputs(kind)[0];}
  public static Inputs[] StressInputs(int kind){
   if(kind==0)return new[]{Combat(.52,.2,.5),Combat(.54,.2,.5),Combat(.52,.2,.5),Combat(.54,.2,.5),Combat(.52,.95,.5),Combat(.18,.25,.5),Combat(.18,.25,.5,0),Combat(.9,.1,.1)};
   if(kind==1)return new[]{Worker(.5,.58,.4),Worker(.49,.58,.4),Worker(.51,.58,.4),Worker(.49,.58,.4),Worker(.5,.58,.95),Worker(.95,.58,.3),Worker(.95,.58,.3,0),Worker(.8,.2,.2)};
   if(kind==2)return new[]{Survival(.5,.58,.4),Survival(.49,.58,.4),Survival(.51,.58,.4),Survival(.49,.58,.4),Survival(.5,.58,.95),Survival(.95,.58,.3),Survival(.95,.58,.3,0),Survival(.8,.2,.2)};
   throw new ArgumentOutOfRangeException(nameof(kind));
  }
  public static Simulation Simulate(int kind,Inputs[] sequence=null,double bias=1,double margin=.15){
   if(sequence==null)sequence=StressInputs(kind);if(sequence.Length>512)throw new ArgumentOutOfRangeException(nameof(sequence));
   var frames=new Decision[sequence.Length];int switches=0;string current=null;
   for(int i=0;i<sequence.Length;i++){var decision=Evaluate(kind,sequence[i],bias,current,margin);if(current!=null&&current!=decision.selected)switches++;current=decision.selected;frames[i]=decision;}
   return new Simulation{frames=frames,switches=switches};
  }
 }
}
