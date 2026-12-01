using System;
using UnityEngine;
namespace EngineeringLab.Rotation {
 public sealed partial class RotationLab:MonoBehaviour {
  public int lesson,gameWidth,gameHeight,steps;public bool dirty=true,completed,failed;
  [NonSerialized] public RotationModel.Options options;
  [NonSerialized] public RotationModel.Result result;
  public string status="";public RotationModel.Q pose;[NonSerialized]public double currentGateHeading,currentBlendWeight;
  bool menu;float elapsed;
  static readonly string[] Titles={"TRACK / TAKE THE SHORT ARC","FLIGHT / BANK IN THE CRAFT FRAME","HANDOFF / BLEND THE SAME ROTATION"};
  static readonly string[] Jobs={"Rotate the tracking station toward its beacon within the declared turn budget. Step the motion deliberately, then lock alignment.","Carry the craft through three orientation gates. Keep the nose aligned while rolling about the craft's own forward axis.","Hand an inspection view between two authored poses. Validate quarter, half and three-quarter orientations without changing the represented destination."};
  public bool Editable=>!menu&&!completed&&!failed;
  void Start(){Select(lesson);}
  public void Select(int kind){lesson=Mathf.Clamp(kind,0,2);options=RotationModel.Defaults(lesson);result=null;dirty=true;completed=failed=menu=false;steps=0;elapsed=0;scroll=Vector2.zero;currentGateHeading=options.heading;currentBlendWeight=options.weight;pose=lesson==1?RotationModel.Evaluate(1,options).actual:RotationModel.Orientation(options.startYaw,options.startElevation,options.startRoll);status="Paused. Choose a rule, apply it, then exercise each stage deliberately.";BuildStage();}
  public void Retry()=>Select(lesson);
  public void SetMenu(bool value){menu=value;scroll=Vector2.zero;}
  void Invalidate(string why){result=null;dirty=true;steps=0;elapsed=0;currentGateHeading=options.heading;currentBlendWeight=options.weight;pose=lesson==1?RotationModel.Evaluate(1,options).actual:RotationModel.Orientation(options.startYaw,options.startElevation,options.startRoll);status=why;BuildStage();}
  public void Method(string method){if(!Editable)return;options.method=method;Invalidate("Rotation rule changed. Apply before trusting the preview.");}
  public void Tune(string key,double value){if(!Editable||double.IsNaN(value)||double.IsInfinity(value))return;switch(key){case "speed":options.speed=value;break;case "duration":options.duration=value;break;case "targetYaw":options.targetYaw=value;break;case "targetElevation":options.targetElevation=value;break;case "heading":options.heading=value;break;case "elevation":options.elevation=value;break;case "bank":options.bank=value;break;case "weight":options.weight=value;break;default:return;}Invalidate("One value changed. Prior result and task progress are cleared.");}
  public void ToggleSign(){if(!Editable||lesson!=2)return;options.negateTarget=!options.negateTarget;Invalidate("The quaternion sign changed; the represented destination rotation did not. Reapply the interpolation.");}
  public void Stress(){if(!Editable)return;options=RotationModel.Stress(lesson);Invalidate("Repeatable failure loaded. Apply and inspect the orientation before retrying.");}
  public void Apply(){if(!Editable)return;result=RotationModel.Evaluate(lesson,options);dirty=false;steps=0;elapsed=0;currentGateHeading=options.heading;currentBlendWeight=options.weight;pose=lesson==0?result.start:result.actual;status=result.valid?"Rule applied. No motion starts automatically. Exercise the task with F.":"Cannot evaluate: "+result.error;BuildStage();}
  RotationModel.Options Gate(int index){var o=options.Copy();o.heading+=index==0?0:index==1?45:-35;return o;}
  public void Act(){if(!Editable||dirty||result==null)return;if(lesson==0){if(!result.valid){failed=true;status=result.error;return;}steps=Math.Min(10,steps+1);int index=Math.Min(result.trace.Length-1,(int)Math.Round((result.trace.Length-1)*steps/10d));pose=result.trace[index].q;elapsed=(float)result.trace[index].time;status="Manual turn "+steps+" / 10; elapsed "+elapsed.ToString("F2")+" s. Alignment gap "+RotationModel.Angle(pose,result.target).ToString("F2")+"°. "+(steps==10?"Inspect the final lock.":"Press F for the next turn increment.");Pose();return;}
   if(steps>=3)return;var test=lesson==1?Gate(steps):options.Copy();if(lesson==2)test.weight=new[]{.25,.5,.75}[steps];currentGateHeading=test.heading;currentBlendWeight=test.weight;result=RotationModel.Evaluate(lesson,test);if(result.valid)pose=result.actual;
   if(!result.valid||!result.accepted){failed=true;status=!result.valid?"Rotation rejected: "+result.error:lesson==1?"Gate missed. Coincident roots do not prove a correct bank: compare the nose and up arrows.":"Handoff sample diverged from the shortest rotation. Equivalent quaternion signs must not change the visible path.";BuildStage();return;}
   steps++;status=lesson==1?"Orientation gate "+steps+" / 3 passed. "+(steps==3?"All gates exercised; inspect the flight task.":"Press F to enter the next gate."):"Blend sample "+steps+" / 3 passed at "+test.weight.ToString("F2")+". "+(steps==3?"Inspect the handoff.":"Press F for the next sample.");BuildStage();
  }
  public void Commit(){if(!Editable)return;bool exercised=lesson==0?steps==10:steps==3;bool ok=!dirty&&result!=null&&result.valid&&result.accepted&&exercised;if(ok){completed=true;status="Task accepted. The exercised orientations meet the declared angular tolerances.";}else{failed=true;status=lesson==0?"Lock rejected. Exercise all ten increments and reach the target within 1° while respecting the turn rate.":lesson==1?"Flight rejected. Pass all three orientation gates within 1° of their required pose.":"Handoff rejected. Exercise all three interior blend samples with a valid quaternion and within 1° of the shortest-arc reference.";}Pose();}
  public void NudgeTarget(double delta){if(!Editable||lesson!=0)return;Tune("targetYaw",Math.Max(-180,Math.Min(180,options.targetYaw+delta)));}
  void Update(){FitCamera();if(!Editable)return;if(Input.GetKeyDown(KeyCode.R))Apply();if(Input.GetKeyDown(KeyCode.F))Act();if(Input.GetKeyDown(KeyCode.Space))Commit();if(Input.GetKeyDown(KeyCode.LeftArrow))NudgeTarget(-5);if(Input.GetKeyDown(KeyCode.RightArrow))NudgeTarget(5);if(Input.GetKeyDown(KeyCode.S))ToggleSign();}
  void OnDestroy(){ClearArt();if(white)Destroy(white);}
 }
}
