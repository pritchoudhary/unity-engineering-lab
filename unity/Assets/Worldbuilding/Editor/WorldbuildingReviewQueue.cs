using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.Worldbuilding
{
 // This opt-in development queue only operates inside its own project and five new scenes.
 [InitializeOnLoad] public static class WorldbuildingReviewQueue
 {
  static string pending;static double captureStarted;static int scene,job,phase,wait;static bool reviewing;static double last;
  static string Temp=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Temp"));
  static WorldbuildingReviewQueue(){reviewing=SessionState.GetBool("WorldbuildingReview",false);EditorApplication.update+=Update;}
  static bool Written(){if(File.Exists(pending)&&new FileInfo(pending).Length>24)return true;if(EditorApplication.timeSinceStartup-captureStarted>20)throw new Exception("Game capture was not written: "+pending);return false;}
  static void Update(){if(File.Exists(Path.Combine(Temp,"worldbuilding-stop.request"))){File.Delete(Path.Combine(Temp,"worldbuilding-stop.request"));reviewing=false;SessionState.SetBool("WorldbuildingReview",false);if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();return;}if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
   if(!reviewing&&File.Exists(Path.Combine(Temp,"worldbuilding-create.request"))&&!EditorApplication.isPlaying){File.Delete(Path.Combine(Temp,"worldbuilding-create.request"));try{WorldbuildingEditor.CreateAll();WorldbuildingEditor.Saved();WorldbuildingEditor.Record("WORLD_INTERACTIVE_IMPORT_PASS");}catch(Exception e){WorldbuildingEditor.Record("WORLD_REVIEW_FAIL "+e);}return;}
   if(!reviewing&&File.Exists(Path.Combine(Temp,"worldbuilding-play.request"))&&!EditorApplication.isPlaying){File.Delete(Path.Combine(Temp,"worldbuilding-play.request"));scene=job=phase=wait=0;reviewing=true;SessionState.SetBool("WorldbuildingReview",true);EditorSceneManager.OpenScene("Assets/Scenes/"+WorldLessons.Scenes[0]+".unity");EditorApplication.EnterPlaymode();return;}
   if(reviewing&&EditorApplication.isPlaying){Application.runInBackground=true;EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();}if(!reviewing||!EditorApplication.isPlaying||EditorApplication.timeSinceStartup-last<.4)return;last=EditorApplication.timeSinceStartup;
   try{var lab=UnityEngine.Object.FindAnyObjectByType<WorldbuildingLab>();if(!lab)return;if(lab.kind!=scene)throw new Exception("Review scene mismatch: expected "+scene+" actual "+lab.kind);if(wait++<3)return;wait=0;
    if(phase==0){WorldbuildingEditor.Play();lab.Select(job);lab.Fault();phase=1;return;}
    string captures=Path.Combine(WorldbuildingEditor.Folder,"captures");Directory.CreateDirectory(captures);
    if(phase==1){WorldbuildingEditor.CaptureWorld(lab,Path.Combine(captures,WorldLessons.Scenes[scene]+"-case"+(job+1)+"-shortcut-world.png"));pending=Path.Combine(captures,WorldLessons.Scenes[scene]+"-case"+(job+1)+"-shortcut-"+lab.renderedWidth+"x"+lab.renderedHeight+".png");captureStarted=EditorApplication.timeSinceStartup;ScreenCapture.CaptureScreenshot(pending);WorldbuildingEditor.Record("WORLD_ACTUAL_SCREEN_REQUEST "+WorldLessons.Scenes[scene]+" case="+job+" shortcut size="+lab.renderedWidth+"x"+lab.renderedHeight);phase=2;return;}
    if(phase==2){if(!Written())return;lab.Repair();phase=3;return;}
    if(phase==3){WorldbuildingEditor.CaptureWorld(lab,Path.Combine(captures,WorldLessons.Scenes[scene]+"-case"+(job+1)+"-reference-world.png"));pending=Path.Combine(captures,WorldLessons.Scenes[scene]+"-case"+(job+1)+"-reference-"+lab.renderedWidth+"x"+lab.renderedHeight+".png");captureStarted=EditorApplication.timeSinceStartup;ScreenCapture.CaptureScreenshot(pending);WorldbuildingEditor.Record("WORLD_ACTUAL_SCREEN_REQUEST "+WorldLessons.Scenes[scene]+" case="+job+" reference size="+lab.renderedWidth+"x"+lab.renderedHeight);phase=4;return;}
    if(!Written())return;job++;if(job<3){lab.Select(job);lab.Fault();phase=1;return;}job=0;scene++;if(scene==5){reviewing=false;SessionState.SetBool("WorldbuildingReview",false);EditorApplication.ExitPlaymode();WorldbuildingEditor.Record("WORLD_SCRIPTED_PLAY_COMPLETE scenes=5 cases=15 physical_input_not_tested");return;}SceneManager.LoadScene(WorldLessons.Scenes[scene]);phase=0;
   }catch(Exception e){reviewing=false;SessionState.SetBool("WorldbuildingReview",false);WorldbuildingEditor.Record("WORLD_REVIEW_FAIL "+e);EditorApplication.ExitPlaymode();}
  }
 }
}
