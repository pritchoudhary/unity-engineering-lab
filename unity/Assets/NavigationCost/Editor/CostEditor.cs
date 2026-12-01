using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace EngineeringLab.NavigationCost.Editor {
 public static class CostEditor {
  const string ScenePath="Assets/Scenes/NavigationCostLab.unity";
  [MenuItem("Tools/Engineering Lab/Open Navigation Cost Field")]
  public static void Open(){if(EditorApplication.isPlaying){Debug.LogWarning("Stop Play before opening Navigation Cost Field.");return;}if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath);}
  [MenuItem("Tools/Engineering Lab/Validate Navigation Cost Models")]
  public static void Models(){Debug.Log("COST_MODEL_PASS "+CostChecks.Run()+" checks");}
  [MenuItem("Tools/Engineering Lab/Validate Navigation Cost Scene")]
  public static void Scene(){if(EditorApplication.isPlaying)throw new Exception("Stop Play before scene validation.");if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var scene=EditorSceneManager.OpenScene(ScenePath);int controllers=0;foreach(var root in scene.GetRootGameObjects()){foreach(var component in root.GetComponentsInChildren<Component>(true))if(!component)throw new Exception("Missing saved script.");controllers+=root.GetComponentsInChildren<CostLab>(true).Length;}if(controllers!=1)throw new Exception("Expected one CostLab.");Debug.Log("COST_SCENE_PASS one controller, no missing saved scripts");}
  [MenuItem("Tools/Engineering Lab/Validate Navigation Cost Play Mode")]
  public static void Play(){if(!Application.isPlaying)throw new Exception("Enter NavigationCostLab Play mode first.");var lab=UnityEngine.Object.FindAnyObjectByType<CostLab>();if(!lab)throw new Exception("CostLab missing.");int checks=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception(why);checks++;};int original=lab.lesson;try{for(int k=0;k<3;k++){
   lab.Select(k);check(lab.dirty&&lab.result==null&&lab.solves==0,"manual start "+k);lab.LoadStress();check(!lab.stressLoaded&&lab.goalPhase==0,"cannot skip domain brief "+k);lab.Rebuild();check(lab.goalPhase==1&&lab.result.metrics.reachable,"initial field "+k);check(lab.result.metrics.cost<=lab.result.referenceMetrics.cost+1e-8,"samepolicy optimal comparison "+k);
   lab.Dispatch();check(lab.failed,"domain-specific dispatch precondition "+k);lab.Retry();lab.Rebuild();if(k==1){lab.SetMovement("carrier");lab.Rebuild();check(!lab.result.walkable[53],"wide carrier cannot enter narrow bridge");}if(k==2){lab.SetThreshold(.5);lab.Rebuild();check(!lab.result.walkable[53],"hazard hard exclusion");}lab.Pick(53,false);check(lab.DomainReady,"domain evidence ready "+k);lab.StepCourier();check(lab.routeStep==1,"single edge physical step "+k);lab.Dispatch();check(lab.goalPhase==2&&lab.dispatches==1,"domain delivery "+k);
   lab.LoadStress();check(lab.dirty&&lab.result==null,"edit invalidates field "+k);lab.RestoreCrossing();check(lab.map.cells[30].wall,"cannot skip disconnection diagnosis "+k);lab.Rebuild();check(!lab.result.metrics.reachable&&lab.goalPhase==3,"diagnose disconnected field "+k);lab.RestoreCrossing();check(lab.dirty&&lab.map.cells[30].wall==false,"explicit crossing repair "+k);lab.Rebuild();check(lab.result.metrics.reachable,"repaired connectivity "+k);lab.Dispatch();check(lab.completed&&!lab.failed,"diagnostic challenge complete "+k);
   lab.Retry();check(!lab.completed&&!lab.failed&&lab.solves==0,"retry clean "+k);lab.Rebuild();lab.SetWeight(6);lab.Dispatch();check(lab.failed,"stale policy dispatch rejected "+k);lab.Retry();lab.SetMenu(true);lab.Rebuild();check(lab.result==null,"menu blocks rebuild "+k);lab.SetMenu(false);lab.Rebuild();lab.Pick(53,true);check(lab.dirty&&lab.result==null,"cell painting invalidates field "+k);
   int cameras=0;foreach(var camera in UnityEngine.Object.FindObjectsByType<Camera>())if(camera.isActiveAndEnabled)cameras++;check(cameras==1,"one active diagnostic camera "+k);
  }Debug.Log("COST_PLAY_PASS "+checks+" scenario checks; Game="+lab.gameWidth+"x"+lab.gameHeight+"; physical and visual review separate");}finally{lab.Select(original);}}
 }
}
