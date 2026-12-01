using System;
using System.Collections.Generic;
using UnityEngine;
namespace EngineeringLab.UtilityAI {
 public sealed partial class UtilityLab:MonoBehaviour {
  public int lesson;
  public float bias=1,margin=.15f;
  public UtilityModel.Inputs input;
  public UtilityModel.Decision decision,reference;
  public int decisions,switches,referenceSwitches,goalPhase,stableNoise;
  public bool completed,failed;
  public string status="";
  public int gameWidth,gameHeight;
  bool noisy,hazard,urgent,menu;int noiseVersion,lastNoiseVersion;
  string selected,referenceSelected;
  readonly List<string> evidence=new List<string>();
  static readonly string[] Titles={"COMBAT TRIAGE","MAINTENANCE DISPATCH","EXPEDITION NEEDS"};
  static readonly string[] Weighted={"Heal","Repair","Drink"},HazardActions={"Retreat","Rest","Shelter"};
  static readonly string[][] Goals={
   new[]{"Decide from the current combat context.","Alternate small health noise and decide 3 times. Keep the action stable.","Raise incoming threat. Decide when retreat becomes worth switching.","Make recovery urgent. Decide to use the medical kit.","Remove the kit. Decide again: an unavailable action cannot win."},
   new[]{"Dispatch the first maintenance job.","Alternate small damage noise and decide 3 times. Avoid job flicker.","Exhaust the worker. Decide when rest outweighs the current job.","Report critical damage. Decide to repair with the spare part.","Remove the part. Decide again: another eligible job must take over."},
   new[]{"Choose the expedition's next need.","Alternate small thirst noise and decide 3 times. Keep the action stable.","Raise weather exposure. Decide when shelter should take priority.","Make thirst urgent in mild weather. Decide to drink.","Remove water access. Decide again: choose a feasible alternative."}
  };
  public string Goal=>completed?"All decision objectives verified":failed?"Attempt ended — change one policy and retry":Goals[lesson][Mathf.Min(goalPhase,4)];
  void Start(){Select(lesson);}
  public void Select(int kind){lesson=Mathf.Clamp(kind,0,2);ResetData();BuildStage();}
  void ResetData(){input=Copy(UtilityModel.DefaultInputs(lesson));decision=reference=null;selected=referenceSelected=null;decisions=switches=referenceSwitches=goalPhase=stableNoise=noiseVersion=lastNoiseVersion=0;completed=failed=noisy=hazard=urgent=false;menu=false;scroll=Vector2.zero;evidence.Clear();status="Paused decision world. Edit context, then decide explicitly.";}
  public void Retry(){Select(lesson);}
  public bool InputsMatchDefault(){var other=UtilityModel.DefaultInputs(lesson);return input.resource==other.resource&&(lesson==0?input.health==other.health&&input.threat==other.threat&&input.distance==other.distance:lesson==1?input.damage==other.damage&&input.backlog==other.backlog&&input.fatigue==other.fatigue:input.thirst==other.thirst&&input.hunger==other.hunger&&input.exposure==other.exposure);}
  static UtilityModel.Inputs Copy(UtilityModel.Inputs s){return new UtilityModel.Inputs{health=s.health,threat=s.threat,distance=s.distance,damage=s.damage,backlog=s.backlog,fatigue=s.fatigue,thirst=s.thirst,hunger=s.hunger,exposure=s.exposure,resource=s.resource};}
  public void SetPolicy(float preference,float switchMargin){if(float.IsNaN(preference)||float.IsInfinity(preference)||float.IsNaN(switchMargin)||float.IsInfinity(switchMargin))return;bias=Mathf.Clamp(preference,.5f,2);margin=Mathf.Clamp(switchMargin,0,.5f);Retry();status="Policy changed. Inputs and decision memory reset for a fair retry.";}
  bool Editable=>!completed&&!failed&&!menu;
  public void ToggleNoise(){if(!Editable)return;noisy=!noisy;noiseVersion++;if(lesson==0)input.health=noisy?.54:.52;else if(lesson==1)input.damage=noisy?.49:.51;else input.thirst=noisy?.49:.51;status="Small context change staged. Decide to see whether the action should switch.";Pose();}
  public void ToggleHazard(){if(!Editable)return;hazard=!hazard;urgent=false;if(lesson==0){input.threat=hazard?.95:.2;input.health=.52;}else if(lesson==1){input.fatigue=hazard?.95:.4;input.damage=.5;}else{input.exposure=hazard?.95:.4;input.thirst=.5;}status=hazard?"Hazard raised. A higher score may justify switching.":"Hazard returned to its baseline.";Pose();}
  public void ToggleUrgency(){if(!Editable)return;urgent=!urgent;hazard=false;if(lesson==0){input.health=urgent?.18:.52;input.threat=.25;}else if(lesson==1){input.damage=urgent?.95:.5;input.fatigue=.3;}else{input.thirst=urgent?.95:.5;input.exposure=.3;}status=urgent?"Primary need made urgent. Eligibility still applies.":"Urgency returned to baseline.";Pose();}
  public void ToggleResource(){if(!Editable)return;input.resource=input.resource>=.5?0:1;status=input.resource<.5?"Resource unavailable. Its action is excluded even with a high score.":"Resource restored. Decide again to include its action.";Pose();}
  public void Decide(){if(!Editable)return;
   var d=UtilityModel.Evaluate(lesson,input,bias,selected,margin);var r=UtilityModel.Evaluate(lesson,input,1,referenceSelected,.15);
   if(selected!=null&&selected!=d.selected)switches++;if(referenceSelected!=null&&referenceSelected!=r.selected)referenceSwitches++;
   selected=d.selected;referenceSelected=r.selected;decision=d;reference=r;decisions++;
   evidence.Add("#"+decisions+" → "+d.selected+(d.retained?" (held by margin; best score "+d.best+")":"")+" / reference "+r.selected);if(evidence.Count>128)evidence.RemoveAt(0);
   if(goalPhase==0){if(d.selected==Weighted[lesson])goalPhase=1;else Fail("The starting policy favors another job. Retry with the reference policy, then compare your alternative separately.");}
   else if(goalPhase==1&&noiseVersion>lastNoiseVersion){lastNoiseVersion=noiseVersion;if(d.selected!=Weighted[lesson])Fail("A small input change flipped the action. Retry with a useful switch margin.");else if(++stableNoise>=3)goalPhase=2;}
   else if(goalPhase==2&&hazard){if(d.selected==HazardActions[lesson])goalPhase=3;else Fail("The current action held through a meaningful hazard. Reduce the switch margin and retry.");}
   else if(goalPhase==3&&urgent){if(d.selected==Weighted[lesson])goalPhase=4;else Fail("The urgent primary job lost under this policy. Inspect the score trade-off, then retry.");}
   else if(goalPhase==4&&input.resource<.5){if(d.selected!=Weighted[lesson]){completed=true;status="Challenge complete: stable choices, useful reactions and enforced eligibility.";}else Fail("An unavailable action was selected.");}
   if(!failed&&!completed)status=d.retained?"Kept "+d.selected+": the challenger advantage is within the switch margin.":"Selected "+d.selected+" from eligible actions.";
   Pose();
  }
  void Fail(string reason){failed=true;status=reason;}
  public void Stress(){Retry();var a=UtilityModel.Simulate(lesson,null,bias,margin);var b=UtilityModel.Simulate(lesson,null,1,.15);decision=a.frames[a.frames.Length-1];reference=b.frames[b.frames.Length-1];selected=decision.selected;referenceSelected=reference.selected;switches=a.switches;referenceSwitches=b.switches;decisions=a.frames.Length;input=Copy(UtilityModel.StressInputs(lesson)[a.frames.Length-1]);status="Fixed 8-frame analytical comparison. Retry for the interactive challenge.";for(int i=0;i<a.frames.Length;i++)evidence.Add("Frame "+i+" → "+a.frames[i].selected+" / reference "+b.frames[i].selected);Pose();}
  public void SetMenu(bool value){menu=value;scroll=Vector2.zero;}
  void Update(){FitCamera();if(Input.GetKeyDown(KeyCode.Space))Decide();if(Input.GetKeyDown(KeyCode.N))ToggleNoise();}
  void OnDestroy(){ClearArt();foreach(var t in textures)if(t)Destroy(t);}
 }
}
