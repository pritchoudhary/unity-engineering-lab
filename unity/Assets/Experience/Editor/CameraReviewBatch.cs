using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using EngineeringLab.Geometry;
using EngineeringLab.Tactical;
namespace EngineeringLab.Experience
{
 // Runs in the real Editor and stops on the first failure. Captures are evidence,
 // not an assertion that a human has accepted the visual direction.
 [InitializeOnLoad] public static class CameraReviewBatch
 {
  const string Key="EngineeringLab.CameraReview";
  static readonly string[] Scenes={"InfluenceMapLab","TacticalCoverLab","SquadCoordinationLab","GridSightLab","HexGridLab","GeometricQueryLab","HullBoundsLab","PolygonTriangulationLab","MeshDeformationLab","SignedDistanceLab"};
  static double next;static int phase{get=>SessionState.GetInt(Key+".phase",0);set=>SessionState.SetInt(Key+".phase",value);}static int job{get=>SessionState.GetInt(Key+".job",0);set=>SessionState.SetInt(Key+".job",value);}
  static CameraReviewBatch(){EditorApplication.update+=Update;}
  [MenuItem("Engineering Lab/Ten scene review/Run camera checks and captures")]
  public static void Start(){if(EditorApplication.isPlaying)throw new Exception("Stop Play before batch");SessionState.SetInt(Key,0);phase=0;next=0;}
  static void Check(bool ok,string why){if(!ok)throw new Exception("CAMERA_REVIEW_FAIL "+why);}
  static void Update(){int index=SessionState.GetInt(Key,-1);if(index<0||EditorApplication.isCompiling||EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.8;
   try{
    if(!EditorApplication.isPlaying){if(EditorApplication.isPlayingOrWillChangePlaymode)return;if(phase==4){index++;SessionState.SetInt(Key,index);phase=0;}
     if(index>=Scenes.Length){SessionState.SetInt(Key,-1);ExperienceReview.Record("CAMERA_BATCH_PASS scenes=10 applications=30 scope=Editor_controls_models_capture_not_owner_visual_acceptance");return;}
     EditorSceneManager.OpenScene("Assets/Scenes/"+Scenes[index]+".unity");if(index<5)TacticalEditor.Saved();else GeometryEditor.Saved();EditorApplication.isPlaying=true;return;}
    var g=UnityEngine.Object.FindAnyObjectByType<GeometryLab>();var t=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();if(!g&&!t)return;
    if(phase==0){ExperienceReview.Flow();if(g)GeometryEditor.Play();else{TacticalEditor.Play();TacticalEditor.Framing();}job=0;phase=1;return;}
    if(phase==1){if(g){g.Select(job);g.DetailView();g.Frame();Check(g.view.orthographicSize<2.3f,"detail zoom");g.ResetView();g.PlanView();g.AngledView();g.ResetView();g.Frame();}else{t.Select(job);t.DetailView();t.FrameScene();Check(t.view.orthographicSize<2.3f,"detail zoom");t.ResetView();t.PlanView();t.AngledView();t.ResetView();t.FrameScene();}
     var area=g?g.WorldRect:t.SceneRect;float side=g?g.Sidebar:t.Sidebar;int width=g?g.renderedWidth:t.renderedWidth,height=g?g.renderedHeight:t.renderedHeight;Check(!area.Overlaps(new Rect(0,0,width,190)),"header outside scene");Check(!area.Overlaps(new Rect(0,0,side,height)),"task panel outside scene");Check(!area.Overlaps(new Rect(0,height-104,width,104)),"actions outside scene");var camera=g?g.view:t.view;Check(camera.orthographicSize>0&&camera.rect.height>0,"finite camera viewport");Check((g?g.UiScale:t.UiScale)>=1,"readable UI scale");
     if(g){var point=camera.WorldToViewportPoint(g.World(g.input,0,.35f));Check(point.x>0&&point.x<1&&point.y>0&&point.y<1,"editable input in focused view "+Scenes[index]+" job="+job);}
     ExperienceReview.Record("CAMERA_CASE_PASS scene="+Scenes[index]+" case="+(job+1)+" pixels="+(g?g.PixelWidth:t.PixelWidth)+"x"+(g?g.PixelHeight:t.PixelHeight)+" ui_scale="+(g?g.UiScale:t.UiScale));phase=2;return;}
    if(phase==2){ExperienceReview.Capture();phase=3;return;}
    if(phase==3){job++;if(job<3){phase=1;return;}phase=4;EditorApplication.isPlaying=false;}
   }catch(Exception e){SessionState.SetInt(Key,-1);Debug.LogException(e);ExperienceReview.Record("CAMERA_BATCH_STOP "+e.Message);if(EditorApplication.isPlaying)EditorApplication.isPlaying=false;}
  }
 }
}
