using System;
using System.Collections.Generic;
using UnityEngine;
namespace EngineeringLab.NoiseField {
 public sealed partial class FieldLab:MonoBehaviour {
  public int lesson,selectedCell,trialFrame,applies,gameWidth,gameHeight;
  public FieldModel.Options options;
  public FieldModel.Result result,reference;
  public bool dirty=true,completed,failed,stressLoaded,inspected;
  public readonly List<int> stamps=new List<int>();
  public string status="";bool menu;
  static readonly string[] Titles={"RIDGE / FOUNDATION SURVEY","WIND TUNNEL / DRONE DELIVERY","COATING / MATERIAL DEPOSITION"};
  public string Goal=>completed?"Practical brief verified":failed?"Retry and use the measured field":dirty?"Apply the seeded field. Nothing runs until you choose.":lesson==0?"Inspect a foundation site with slope at most 0.25, then commit its survey.":lesson==1?"Aim into the wind, apply, then launch. Reach the 0.60-unit dock with wind strength at least 0.80.":"Tune coverage to 20–45%, apply, then stamp three active areas at least three sample cells apart.";
  void Start(){Select(lesson);}
  public void Select(int kind){lesson=Mathf.Clamp(kind,0,2);options=FieldModel.Defaults(lesson);ResetState();BuildStage();}
  void ResetState(){result=reference=null;dirty=true;completed=failed=stressLoaded=inspected=menu=false;trialFrame=applies=0;selectedCell=15;stamps.Clear();scroll=Vector2.zero;status="Paused. Inspect, tune and apply deliberately.";}
  public void Retry(){Select(lesson);}
  public void SetMenu(bool value){menu=value;scroll=Vector2.zero;}
  bool Editable=>!menu&&!completed&&!failed;
  static bool Finite(double n)=>!double.IsNaN(n)&&!double.IsInfinity(n);
  public void SetFrequency(double value){if(!Editable||!Finite(value))return;options.frequency=Math.Max(.25,Math.Min(4,value));Invalidate("Scale changed. Apply before interpreting the result.");}
  public void SetGain(double value){if(!Editable||!Finite(value))return;options.gain=Math.Max(0,Math.Min(2,value));Invalidate("Relief gain changed. Reapply before committing a foundation.");}
  public void SetOctaves(int value){if(!Editable)return;options.octaves=Math.Max(1,Math.Min(5,value));Invalidate("Detail count changed. Apply the same seed for a fair comparison.");}
  public void SetPersistence(double value){if(!Editable||!Finite(value))return;options.persistence=Math.Max(0,Math.Min(.8,value));Invalidate("Fine-detail contribution changed. Apply to measure the change.");}
  public void SetHeading(double value){if(!Editable||!Finite(value))return;options.heading=Math.Max(-60,Math.Min(60,value));Invalidate("Heading changed. Apply to recompute the full wind trial.");}
  public void SetStrength(double value){if(!Editable||!Finite(value))return;options.strength=Math.Max(0,Math.Min(2,value));Invalidate("Wind strength changed. Apply to compare under the new field.");}
  public void SetThreshold(double value){if(!Editable||!Finite(value))return;options.threshold=Math.Max(0,Math.Min(1,value));Invalidate("Threshold changed. Apply before stamping the material mask.");}
  public void SetSeed(int value){if(!Editable)return;options.seed=Math.Max(0,Math.Min(65535,value));Invalidate("Seed changed. Reference will use this same seed.");}
  void Invalidate(string message){dirty=true;result=reference=null;inspected=false;trialFrame=0;stamps.Clear();status=message;Pose();}
  public void Apply(){if(!Editable)return;result=FieldModel.Evaluate(lesson,options);var baseline=FieldModel.Defaults(lesson);baseline.seed=options.seed;reference=FieldModel.Evaluate(lesson,baseline);dirty=false;applies++;trialFrame=0;stamps.Clear();inspected=false;status="Applied. The amber reference keeps the same seed with the original settings.";BuildStage();}
  public void LoadStress(){if(!Editable)return;options=FieldModel.Stress(lesson);Invalidate("Repeatable high-detail stress preset. Apply, inspect and compare before attempting the brief.");stressLoaded=true;}
  public void Pick(int id){if(!Editable||id<0||id>=384)return;selectedCell=id;inspected=!dirty&&result!=null;status="Sample C"+(id%24+1)+" / R"+(id/24+1)+" selected. Inspect the measured field before committing.";Pose();}
  public bool SiteReady=>result!=null&&!dirty&&inspected&&options.gain>=.5&&result.slopes[selectedCell]<=.25;
  public bool MaskReady=>result!=null&&!dirty&&result.metrics.coverage>=.20&&result.metrics.coverage<=.45;
  public bool WindReady=>result!=null&&!dirty&&options.strength>=.8&&result.metrics.dockError<=.60;
  bool Fresh(){if(!Editable)return false;if(dirty||result==null){Fail("Stale field: apply after every setting change before acting.");return false;}return true;}
  public void Commit(){if(!Fresh())return;if(lesson==0){if(!SiteReady){Fail("Foundation rejected. Inspect a site with slope ≤ 0.25 and relief gain ≥ 0.50; changing gain to zero hides the terrain problem.");return;}completed=true;status="Foundation verified. You chose a measured gentle site on the authored relief; this is not a geotechnical survey.";Pose();}
   else if(lesson==1)Launch();else{if(!MaskReady){Fail("Coating rejected: coverage must be 20–45%. Tune threshold and apply before stamping.");return;}if(!result.mask[selectedCell]){Fail("Stamp rejected: this sample is outside the active material mask. Inspect a visible coated area.");return;}foreach(int id in stamps)if(Math.Abs(id%24-selectedCell%24)+Math.Abs(id/24-selectedCell/24)<3){status="Choose another active area at least three sample cells away. Repeated stamps do not cover a new site.";return;}stamps.Add(selectedCell);completed=stamps.Count==3;status=completed?"Coating verified: target coverage and three separated active sample areas.":"Stamp "+stamps.Count+" / 3 placed. Choose a different active patch.";Pose();}}
  public void Step(){if(!Fresh()||lesson!=1)return;trialFrame=Math.Min(result.trail.Length-1,trialFrame+30);if(trialFrame==result.trail.Length-1)JudgeFlight();else status="Advanced 0.25 model seconds. Each step uses the stored fixed-step trajectory.";Pose();}
  public void Launch(){if(!Fresh()||lesson!=1)return;trialFrame=result.trail.Length-1;JudgeFlight();Pose();}
  void JudgeFlight(){if(WindReady){completed=true;status="Dock reached. Heading compensation improved the seeded wind trial; this field is not a weather or flight model.";}else Fail("Dock missed by "+result.metrics.dockError.ToString("F2")+" units. Retry, aim into the crosswind and compare against the amber reference. Wind strength must remain at least 0.80.");}
  void Fail(string message){failed=true;status=message;}
  void Update(){FitCamera();if(!Editable)return;if(Input.GetKeyDown(KeyCode.R))Apply();if(Input.GetKeyDown(KeyCode.Space)){if(lesson==1)Step();else Commit();}if(lesson==1){if(Input.GetKeyDown(KeyCode.A))SetHeading(options.heading-5);if(Input.GetKeyDown(KeyCode.D))SetHeading(options.heading+5);}else{int next=selectedCell;if(Input.GetKeyDown(KeyCode.LeftArrow))next=next/24*24+Math.Max(0,next%24-1);if(Input.GetKeyDown(KeyCode.RightArrow))next=next/24*24+Math.Min(23,next%24+1);if(Input.GetKeyDown(KeyCode.UpArrow))next=Math.Max(0,next-24);if(Input.GetKeyDown(KeyCode.DownArrow))next=Math.Min(383,next+24);if(next!=selectedCell)Pick(next);}}
  void OnDestroy(){ClearArt();foreach(var texture in textures)if(texture)Destroy(texture);}
 }
}
