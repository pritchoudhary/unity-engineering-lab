using System;
using System.Collections.Generic;
namespace EngineeringLab.BehaviorTree {
 public sealed class BTNode {public string id,kind;public BTNode[] children;public BTNode(string i,string k,params BTNode[] c){id=i;kind=k;children=c;}}
 [Serializable] public sealed class BTSettings {public bool reactive=true;public int confirmTicks=1,treatTicks=2,maxAttempts=3,faults=2;public BTSettings Copy(){return (BTSettings)MemberwiseClone();}}
 public sealed class BTState {
  public string kind,root="IDLE",active="Ready";public BTSettings settings;public BTNode tree;public int tick,threatAge,alarmTick=-1,attempts,faultsLeft,blocked,aborts;public double x;
  public bool threat,alarm,hasKit,kitStock=true,treated,powerLive=true,repaired,done;
  public Dictionary<string,int> memory=new Dictionary<string,int>(),progress=new Dictionary<string,int>();public Dictionary<string,string> trace=new Dictionary<string,string>();public List<string> running=new List<string>(),events=new List<string>();
 }
 public static class BehaviorModel {
  static BTNode N(string i,string k,params BTNode[] c){return new BTNode(i,k,c);}
  public static BTNode Tree(string kind){
   if(kind=="patrol")return N("priority","selector",N("alarm-branch","sequence",N("threat","condition"),N("beacon","action"),N("alarm","action")),N("patrol","action"));
   if(kind=="rescue")return N("rescue","sequence",N("kit","action"),N("patient","action"),N("treat","action"));
   if(kind=="repair")return N("repair","sequence",N("isolate","action"),N("retry","retry",N("calibrate","action")));
   throw new ArgumentException("Unknown application");
  }
  public static BTState Create(string kind="patrol",BTSettings settings=null){var p=(settings??new BTSettings()).Copy();if(p.confirmTicks<1||p.confirmTicks>4||p.treatTicks<1||p.treatTicks>4||p.maxAttempts<1||p.maxAttempts>5||p.faults<0||p.faults>5)throw new ArgumentException("Settings out of range");return new BTState{kind=kind,tree=Tree(kind),settings=p,faultsLeft=p.faults};}
  static void Trim(BTState s){while(s.events.Count>12)s.events.RemoveAt(0);}
  public static void Input(BTState s,string e){switch(e){case "threat":s.threat=true;s.threatAge=0;s.events.Add("Alarm sensor activated");break;case "clear-threat":s.threat=false;s.threatAge=0;s.alarm=false;s.events.Add("Alarm sensor cleared");break;case "lose-kit":s.hasKit=false;s.events.Add("Medical kit removed");break;case "restock":s.kitStock=!s.kitStock;s.events.Add(s.kitStock?"Supply restocked":"Supply empty");break;case "power":s.powerLive=!s.powerLive;s.events.Add(s.powerLive?"Power restored":"Power isolated");break;default:throw new ArgumentException("Unknown input");}Trim(s);}
  static int Get(Dictionary<string,int> d,string k){int v;return d.TryGetValue(k,out v)?v:0;}
  static bool Move(BTState s,double target){s.x+=Math.Max(-2,Math.Min(2,target-s.x));return Math.Abs(s.x-target)<1e-9;}
  static string Act(BTState s,string id){s.active=id;
   switch(id){
    case "patrol":s.x=(s.x+1)%7;return "RUNNING";
    case "beacon":return Move(s,6)?"SUCCESS":"RUNNING";
    case "alarm":if(!s.alarm)s.alarmTick=s.tick;s.alarm=true;return "SUCCESS";
    case "kit":if(s.hasKit)return "SUCCESS";if(!s.kitStock)return "FAILURE";if(!Move(s,0))return "RUNNING";s.hasKit=true;return "SUCCESS";
    case "patient":return Move(s,6)?"SUCCESS":"RUNNING";
    case "treat":if(!s.hasKit){s.blocked++;s.events.Add("Treatment blocked: kit missing");return "FAILURE";}s.progress[id]=Get(s.progress,id)+1;if(s.progress[id]<s.settings.treatTicks)return "RUNNING";s.treated=true;return "SUCCESS";
    case "isolate":s.powerLive=false;return "SUCCESS";
    case "calibrate":if(s.powerLive){s.blocked++;s.events.Add("Calibration blocked: live power");return "FAILURE";}s.progress[id]=Get(s.progress,id)+1;if(s.progress[id]<2)return "RUNNING";s.progress[id]=0;s.attempts++;if(s.faultsLeft>0){s.faultsLeft--;s.events.Add("Calibration attempt "+s.attempts+" failed");return "FAILURE";}s.repaired=true;s.events.Add("Calibration passed on attempt "+s.attempts);return "SUCCESS";
   }throw new Exception("Unknown action");
  }
  static string Visit(BTState s,BTNode n,List<string> active){string result;
   if(n.kind=="condition")result=s.threat&&s.threatAge>=s.settings.confirmTicks?"SUCCESS":"FAILURE";
   else if(n.kind=="action"){result=Act(s,n.id);if(result=="RUNNING")active.Add(n.id);}
   else if(n.kind=="retry"){result=Visit(s,n.children[0],active);if(result=="FAILURE"){int failures=Get(s.memory,n.id)+1;s.memory[n.id]=failures;result=failures<s.settings.maxAttempts?"RUNNING":"FAILURE";}}
   else{bool seq=n.kind=="sequence";int i=s.settings.reactive?0:Get(s.memory,n.id);result=seq?"SUCCESS":"FAILURE";for(;i<n.children.Length;i++){string c=Visit(s,n.children[i],active);if(c=="RUNNING"){s.memory[n.id]=i;result=c;break;}if(c==(seq?"FAILURE":"SUCCESS")){result=c;s.memory.Remove(n.id);break;}}if(result!="RUNNING")s.memory.Remove(n.id);}
   s.trace[n.id]=result;return result;
  }
  static void ClearIdle(BTState s,BTNode n){if(!s.trace.ContainsKey(n.id))s.memory.Remove(n.id);foreach(var c in n.children)ClearIdle(s,c);}
  public static void Step(BTState s,int count=1){if(count<0||count>200)throw new ArgumentException("Tick count");for(int i=0;i<count;i++){s.tick++;if(s.done)continue;if(s.threat)s.threatAge++;s.trace.Clear();var next=new List<string>();s.root=Visit(s,s.tree,next);foreach(var id in s.running)if(!next.Contains(id)&&!s.trace.ContainsKey(id)){s.progress[id]=0;s.aborts++;s.trace[id]="ABORTED";s.events.Add("Aborted "+id);}ClearIdle(s,s.tree);s.running=next;if(s.kind!="patrol"&&s.root!="RUNNING"){s.done=true;s.active=s.root=="SUCCESS"?"Complete":"Stopped: retry/reset required";}Trim(s);}}
  public static int Checks(){int n=0;Action<bool,string> C=(ok,m)=>{if(!ok)throw new Exception(m);n++;};foreach(bool reactive in new[]{true,false}){var s=Create("patrol",new BTSettings{reactive=reactive});Step(s);Input(s,"threat");Step(s,4);C(s.alarm==reactive,"priority interrupt");C(s.aborts==(reactive?1:0),"priority abort");s=Create("rescue",new BTSettings{reactive=reactive});Step(s,2);Input(s,"lose-kit");Step(s,8);C(s.treated==reactive,"rescue dependency");C(s.blocked==(reactive?0:1),"leaf guard");s=Create("repair",new BTSettings{reactive=reactive});Step(s);Input(s,"power");Step(s);C(s.blocked==(reactive?0:1),"power guard");}foreach(int budget in new[]{1,3,5}){var s=Create("repair",new BTSettings{maxAttempts=budget});Step(s,200);C(s.repaired==(budget>=3),"retry result");C(s.attempts==Math.Min(3,budget),"bounded attempts");C(s.tick==200,"shared clock");}foreach(string k in new[]{"patrol","rescue","repair"})for(int faults=0;faults<=5;faults++){var s=Create(k,new BTSettings{faults=faults});Step(s,200);C(!double.IsNaN(s.x)&&s.events.Count<=12,"finite bounded history");}return n;}
 }
}
