using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace EngineeringLab.UtilityAI.Editor {
 public static class UtilityEditor {
  const string ScenePath="Assets/Scenes/UtilityLab.unity";
  [MenuItem("Tools/Engineering Lab/Open Utility AI Lab")]
  public static void Open(){if(EditorApplication.isPlaying){Debug.LogWarning("Stop Play before opening the saved Utility scene.");return;}if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath);}
  [MenuItem("Tools/Engineering Lab/Validate Utility AI Models")]
  public static void ValidateModels(){Debug.Log("UTILITY_MODEL_PASS "+UtilityChecks.Run()+" checks");}
  [MenuItem("Tools/Engineering Lab/Validate Utility AI Scene")]
  public static void ValidateScene(){if(EditorApplication.isPlaying)throw new Exception("Stop Play for saved-scene validation.");if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var scene=EditorSceneManager.OpenScene(ScenePath);int count=0;foreach(var root in scene.GetRootGameObjects()){foreach(var component in root.GetComponentsInChildren<Component>(true))if(!component)throw new Exception("Missing script in saved Utility scene.");count+=root.GetComponentsInChildren<UtilityLab>(true).Length;}if(count!=1)throw new Exception("Expected one UtilityLab controller.");Debug.Log("UTILITY_SCENE_PASS one controller, no missing saved scripts");}
  [MenuItem("Tools/Engineering Lab/Validate Utility AI Play Mode")]
  public static void ValidatePlay(){
   if(!Application.isPlaying)throw new Exception("Enter UtilityLab Play mode first.");var lab=UnityEngine.Object.FindAnyObjectByType<UtilityLab>();if(!lab)throw new Exception("UtilityLab missing.");int checks=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);checks++;};
   int originalLesson=lab.lesson;float originalBias=lab.bias,originalMargin=lab.margin;
   try{
    for(int k=0;k<3;k++){
     lab.Select(k);lab.SetPolicy(1,.15f);check(lab.decisions==0&&lab.decision==null&&!lab.completed&&!lab.failed,"manual start "+k);lab.Decide();check(lab.goalPhase==1,"baseline primary job "+k);
     for(int i=0;i<3;i++){lab.ToggleNoise();lab.Decide();}check(lab.goalPhase==2&&lab.stableNoise==3&&lab.switches==0,"near-tie stability "+k);
     lab.ToggleHazard();lab.Decide();check(lab.goalPhase==3&&lab.decision.selected==(k==0?"Retreat":k==1?"Rest":"Shelter"),"hazard reaction "+k);
     lab.ToggleUrgency();lab.Decide();check(lab.goalPhase==4,"urgent job reprioritized "+k);lab.ToggleResource();lab.Decide();check(lab.completed&&!lab.failed,"resource guard completes challenge "+k);
     foreach(var row in lab.decision.rows)if(row.name==lab.decision.selected)check(row.eligible,"chosen action eligible "+k);
     lab.Retry();check(!lab.completed&&!lab.failed&&lab.decisions==0,"retry clears challenge "+k);
     lab.SetPolicy(1,0);lab.Decide();lab.ToggleNoise();lab.Decide();check(lab.failed,"zero-margin noise failure "+k);lab.SetPolicy(1,.15f);check(!lab.failed&&lab.InputsMatchDefault(),"policy resets context "+k);
     lab.Stress();var expected=UtilityModel.Simulate(k);check(lab.switches==expected.switches&&lab.decision.selected==expected.frames[7].selected,"stress model agreement "+k);
     int cameras=0;foreach(var camera in UnityEngine.Object.FindObjectsByType<Camera>())if(camera.isActiveAndEnabled)cameras++;check(cameras==1,"one active camera "+k);
    }
    lab.Select(0);lab.SetPolicy(1,.5f);lab.Decide();for(int i=0;i<3;i++){lab.ToggleNoise();lab.Decide();}lab.ToggleHazard();lab.Decide();check(lab.failed,"overlarge margin delays useful reaction");
    lab.Retry();lab.SetMenu(true);int before=lab.decisions;lab.Decide();check(lab.decisions==before,"menu blocks decisions");lab.SetMenu(false);lab.Retry();lab.ToggleResource();check(lab.decisions==0&&lab.decision==null,"context edit does not decide automatically");
    Debug.Log("UTILITY_PLAY_PASS "+checks+" scenario checks; Game="+lab.gameWidth+"x"+lab.gameHeight+"; physical and visual review separate");
   }finally{lab.bias=originalBias;lab.margin=originalMargin;lab.Select(originalLesson);}
  }
 }
}
