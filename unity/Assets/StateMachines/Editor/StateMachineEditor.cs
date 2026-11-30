using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace EngineeringLab.StateMachines.Editor {
 public static class StateMachineEditor {
  [MenuItem("Tools/Engineering Lab/Open State Machine Workbench")]
  public static void Open(){if(EditorApplication.isPlaying){Debug.LogWarning("Stop Play before opening a saved scene.");return;}if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene("Assets/Scenes/StateMachineLab.unity");}
  [MenuItem("Tools/Engineering Lab/Validate State Machine Models")]
  public static void Validate(){Debug.Log("STATE_MACHINE_MODEL_PASS "+StateMachineChecks.Run()+" checks");}
  [MenuItem("Tools/Engineering Lab/Validate State Machine Play Mode")]
  public static void ValidatePlay(){if(!Application.isPlaying)throw new InvalidOperationException("Enter StateMachineLab Play mode first.");var lab=UnityEngine.Object.FindAnyObjectByType<StateMachineLab>();if(!lab)throw new Exception("StateMachineLab missing");int n=0;for(int k=0;k<3;k++){lab.Select(k);if(lab.model.time!=0)throw new Exception("Must start paused");n++;lab.Stress();if(lab.model.transitions<1)throw new Exception("Stress did not transition");n++;}lab.Select(0);Debug.Log("STATE_MACHINE_PLAY_PASS "+n+" scripted checks; physical and visual review separate");}
 }
}
