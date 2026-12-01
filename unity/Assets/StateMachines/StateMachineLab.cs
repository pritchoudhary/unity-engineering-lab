using System;
using System.Collections.Generic;
using UnityEngine;
namespace EngineeringLab.StateMachines {
 // Runtime scenario shell. The pure event model is the authority; scene art never drives legal states.
 public sealed partial class StateMachineLab:MonoBehaviour {
  public int lesson;
  public float timing=1.5f;
  public StateMachineModel model,reference;
  public bool running,completed,failed;
  public int goalPhase;
  public int gameWidth,gameHeight;
  public string status="";
  readonly List<string> inputs=new List<string>();readonly List<double> durations=new List<double>();
  public int InputCount=>inputs.Count;
  bool sight,holding;float gateOrigin,gateFraction;string lastDoorState="Closed";
  const int MaxInputs=2048;
  static readonly string[] Titles={"WAREHOUSE WATCH","BAY 04 / INTERLOCK","PULSE RANGE"};
  static readonly string[][] Goals={
   new[]{"Reveal briefly, advance 0.25 s, then hide before confirmation.","Reveal again. Confirm the sighting to enter Chase.","Hide the intruder to enter Search.","Let the search timer expire. Return to Patrol."},
   new[]{"Request an opening. Wait for Open.","Request closure.","Block the sensor before closure finishes.","Wait for the safety reversal to reopen the bay.","Clear the obstruction.","Request closure and reach Closed."},
   new[]{"Hold the launcher until charged, then release one pulse.","Wait for cooldown to return Ready.","Start another charge, then interrupt it.","Recover to Ready without firing another pulse."}
  };
  void Start(){Select(lesson);}
  public void Select(int k){ReleaseCapture();running=false;scroll=Vector2.zero;lesson=Mathf.Clamp(k,0,2);ResetModel();BuildStage();}
  void ResetModel(){inputs.Clear();durations.Clear();model=new StateMachineModel(lesson);reference=new StateMachineModel(lesson);completed=failed=false;goalPhase=0;sight=false;gateOrigin=gateFraction=0;lastDoorState="Closed";status="Paused. You control every event and the clock.";}
  public void Retry(){Select(lesson);}
  public void SetMenu(bool value){if(value){running=false;if(model!=null&&lesson==2&&model.state=="Charging"){holding=false;Send("Interrupt");}}menu=value;scroll=Vector2.zero;ReleaseCapture();}
  public void SetTiming(float value){if(float.IsNaN(value)||float.IsInfinity(value))return;timing=Mathf.Clamp(Mathf.Round(value*4)/4,.25f,4);Retry();status="Timing changed. Same challenge, reset to a clean start.";}
  public void ToggleClock(){if(completed||failed||menu)return;running=!running;status=running?"Clock running. Space pauses; events still belong to you.":"Paused. Advance time or inspect the evidence.";}
  public void Send(string input,double dt=0){
   if(model==null||completed||failed||menu)return;
   if(input=="Advance"){Advance(dt);return;}
   if(inputs.Count>=MaxInputs){running=false;status="Input limit reached. Retry for a clean recording.";return;}
   var before=model.state;var previousAge=model.age;int previousShots=model.shots;
   inputs.Add(input);durations.Add(0);model.Send(input,0,timing);reference.Send(input,0,1.5);
   if(input=="See intruder")sight=true;if(input=="Lose sight")sight=false;
   if(lesson==1&&model.state!=before){gateOrigin=gateFraction;lastDoorState=model.state;}
   if(lesson==0){
    if(goalPhase==0&&input=="Lose sight"&&before=="Alert"&&previousAge>0&&model.state=="Patrol")goalPhase=1;
    else if(goalPhase==2&&model.state=="Search")goalPhase=3;
   }
   if(lesson==1){if(goalPhase==1&&model.state=="Closing")goalPhase=2;else if(goalPhase==2&&input=="Block sensor"&&before=="Closing"&&model.state=="Opening")goalPhase=3;else if(goalPhase==4&&input=="Clear sensor"&&!model.blocked)goalPhase=5;}
   if(lesson==2){if(input=="Release trigger"&&before=="Charging"&&model.shots==previousShots)Fail("Released early. No pulse fired. Retry and hold until charge reaches 100%.");else if(goalPhase==0&&model.shots==1)goalPhase=1;else if(goalPhase==2&&input=="Interrupt"&&before=="Charging")goalPhase=3;else if(model.shots>1)Fail("The second charge must be interrupted, not fired. Retry the sequence.");}
   if(!failed)status=model.log.Count>0?model.log[model.log.Count-1]:"Input received.";
   Evaluate();Pose();
  }
  public void Advance(double dt){
   if(model==null||completed||failed||menu)return;
   if(double.IsNaN(dt)||double.IsInfinity(dt)||dt<0||dt>10)throw new ArgumentOutOfRangeException(nameof(dt));
   if(dt==0)return;
   // Merge adjacent clock ticks to bound history and preserve a useful replay recipe.
   if(inputs.Count>0&&inputs[inputs.Count-1]=="Advance"&&durations[durations.Count-1]+dt<=10)durations[durations.Count-1]+=dt;
   else {if(inputs.Count>=MaxInputs){running=false;return;}inputs.Add("Advance");durations.Add(dt);}
   model.Send("Advance",dt,timing);reference.Send("Advance",dt,1.5);Evaluate();Pose();
  }
  void Evaluate(){
   if(failed||completed)return;
   if(lesson==0){if(goalPhase==0&&model.state=="Chase")Fail("The brief sighting was confirmed. Retry and hide it before the timer expires.");else if(goalPhase==1&&model.state=="Chase")goalPhase=2;else if(goalPhase==3&&model.state=="Patrol")Complete();}
   if(lesson==1){if(goalPhase==0&&model.state=="Open")goalPhase=1;else if(goalPhase==2&&model.state=="Closed")Fail("Closure finished before you blocked the sensor. Retry and intervene during Closing.");else if(goalPhase==3&&model.state=="Open")goalPhase=4;else if(goalPhase==5&&model.state=="Closed")Complete();}
   if(lesson==2){if(goalPhase==1&&model.state=="Ready")goalPhase=2;else if(goalPhase==3&&model.state=="Ready"&&model.shots==1)Complete();}
  }
  void Fail(string reason){failed=true;running=false;holding=false;status=reason;}
  void Complete(){completed=true;running=false;holding=false;status="Challenge complete. Inspect the transitions, then change one timing policy and retry.";}
  public void Stress(){Retry();StateMachineModel.Stress(model,timing);StateMachineModel.Stress(reference,1.5);running=false;status="Fixed analytical stress run. Retry to return to the playable challenge.";Pose();}
  public void ContextAction(){if(lesson==0)Send(sight?"Lose sight":"See intruder");if(lesson==1)Send(model.blocked?"Clear sensor":"Block sensor");}
  public bool BeginCharge(){if(lesson!=2||menu||failed||completed||model.state!="Ready")return false;holding=true;Send("Press trigger");return true;}
  public void EndCharge(){if(!holding)return;holding=false;Send("Release trigger");}
  void ReleaseCapture(){holding=false;if(GUIUtility.hotControl==pointerControl)GUIUtility.hotControl=0;}
  void OnApplicationFocus(bool focus){if(!focus){running=false;holding=false;if(model!=null&&lesson==2&&model.state=="Charging")Send("Interrupt");}}
  void Update(){
   FitCamera();
   if(menu||model==null)return;
   if(Input.GetKeyDown(KeyCode.Space))ToggleClock();
   if(Input.GetKeyDown(KeyCode.E))ContextAction();
   if(Input.GetKeyDown(KeyCode.F))BeginCharge();if(Input.GetKeyUp(KeyCode.F))EndCharge();
   if(Input.GetKeyDown(KeyCode.X)&&lesson==2){holding=false;Send("Interrupt");}
   if(running)Advance(Math.Min(.1,Math.Max(0,Time.unscaledDeltaTime)));
  }
  void OnDestroy(){ReleaseCapture();ClearArt();foreach(var t in uiTextures)if(t)Destroy(t);}
 }
}
