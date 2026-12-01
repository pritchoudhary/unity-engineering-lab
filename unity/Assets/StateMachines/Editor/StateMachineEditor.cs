using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace EngineeringLab.StateMachines.Editor {
 public static class StateMachineEditor {
  const string ScenePath="Assets/Scenes/StateMachineLab.unity";
  [MenuItem("Tools/Engineering Lab/Open State Machine Workbench")]
  public static void Open(){if(EditorApplication.isPlaying){Debug.LogWarning("Stop Play before opening a saved scene.");return;}if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath);}
  [MenuItem("Tools/Engineering Lab/Validate State Machine Models")]
  public static void Validate(){Debug.Log("STATE_MACHINE_MODEL_PASS "+StateMachineChecks.Run()+" checks");}
  [MenuItem("Tools/Engineering Lab/Validate State Machine Scene")]
  public static void ValidateScene(){if(EditorApplication.isPlaying)throw new Exception("Stop Play for saved-scene validation.");if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var scene=EditorSceneManager.OpenScene(ScenePath);int count=0;foreach(var root in scene.GetRootGameObjects()){foreach(var c in root.GetComponentsInChildren<Component>(true))if(!c)throw new Exception("Missing script in saved FSM scene.");count+=root.GetComponentsInChildren<StateMachineLab>(true).Length;}if(count!=1)throw new Exception("Expected one FSM controller.");Debug.Log("STATE_MACHINE_SCENE_PASS one controller, no missing saved scripts");}
  [MenuItem("Tools/Engineering Lab/Validate State Machine Play Mode")]
  public static void ValidatePlay(){
   if(!Application.isPlaying)throw new InvalidOperationException("Enter StateMachineLab Play mode first.");var lab=UnityEngine.Object.FindAnyObjectByType<StateMachineLab>();if(!lab)throw new Exception("StateMachineLab missing");int n=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);n++;};
   float original=lab.timing;
   try{
    lab.Select(0);lab.SetTiming(1.5f);check(!lab.running&&lab.model.time==0,"starts paused");
    lab.Send("See intruder");lab.Advance(.25);lab.Send("Lose sight");check(lab.goalPhase==1&&!lab.failed,"brief sight cancelled");
    lab.Send("See intruder");lab.Advance(1.5);check(lab.goalPhase==2&&lab.model.state=="Chase","sustained sight confirmed");lab.Send("Lose sight");lab.Advance(1.5);check(lab.completed&&!lab.running,"guard challenge complete");
    lab.Retry();lab.Send("See intruder");lab.Advance(2);check(lab.failed&&!lab.running,"false-alarm challenge failure");lab.Retry();check(!lab.failed&&lab.goalPhase==0,"retry clears failure");
    lab.Select(1);lab.Send("Request open");lab.Advance(1.5);check(lab.goalPhase==1,"door opens");lab.Send("Request close");lab.Advance(.25);lab.Send("Block sensor");check(lab.goalPhase==3&&lab.model.state=="Opening","closing obstruction reverses");lab.Advance(1.5);lab.Send("Request close");check(lab.model.state=="Open"&&lab.model.rejected==1,"blocked close rejected");lab.Send("Clear sensor");lab.Send("Request close");lab.Advance(1.5);check(lab.completed,"door challenge complete");
    lab.Retry();lab.Send("Request open");lab.Advance(1.5);lab.Send("Request close");lab.Advance(1.5);check(lab.failed,"missed intervention fails");
    lab.Select(2);check(lab.BeginCharge(),"direct charge begins");lab.Advance(.25);lab.EndCharge();check(lab.failed&&lab.model.shots==0,"early direct release fails without shot");
    lab.Retry();check(lab.BeginCharge(),"retry charge begins");lab.Advance(1.5);lab.EndCharge();check(lab.model.shots==1&&lab.goalPhase==1,"charged release fires once");lab.Advance(1.5);lab.BeginCharge();lab.Send("Interrupt");lab.Advance(1.5);check(lab.completed&&lab.model.shots==1,"interruption challenge complete");
    lab.Select(2);lab.ToggleClock();lab.SetMenu(true);check(!lab.running,"selector pauses clock");lab.SetMenu(false);check(!lab.running,"selector close stays paused");
    lab.SetTiming(.5f);check(lab.model.time==0&&!lab.completed&&!lab.running&&lab.InputCount==0,"tuning resets cleanly");lab.BeginCharge();lab.Advance(.5);lab.EndCharge();check(lab.model.shots==1&&lab.reference.shots==0,"same input fixed reference differs");
    for(int k=0;k<3;k++){lab.Select(k);lab.Stress();check(lab.model.transitions>0&&!lab.running,"repeatable stress "+k);int cameras=0;foreach(var c in UnityEngine.Object.FindObjectsByType<Camera>())if(c.isActiveAndEnabled)cameras++;check(cameras==1,"exactly one active scenario camera "+k);}
    Debug.Log("STATE_MACHINE_PLAY_PASS "+n+" scenario checks; Game="+lab.gameWidth+"x"+lab.gameHeight+"; physical/visual review separate");
   }finally{lab.timing=original;lab.Select(0);}
  }
 }
}
