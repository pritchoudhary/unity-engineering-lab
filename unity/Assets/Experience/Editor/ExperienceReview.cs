using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using EngineeringLab.Geometry;
using EngineeringLab.Tactical;
namespace EngineeringLab.Experience
{
 public static class ExperienceReview
 {
  public static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../validation/native-clarity-ten-2026-12-14"));
  public static void Record(string message){Debug.Log(message);Directory.CreateDirectory(Folder);File.AppendAllText(Path.Combine(Folder,"engine-results.txt"),message+"\n");}
  [MenuItem("Engineering Lab/Ten scene review/Create all ten")]
  public static void Create(){if(EditorApplication.isPlaying)throw new Exception("Stop Play first");TacticalEditor.CreateFirstPair();TacticalEditor.CreateSecondPair();TacticalEditor.CreateHex();GeometryEditor.CreateAll();Record("CLARITY_CREATED_TEN_PASS");}
  [MenuItem("Engineering Lab/Ten scene review/Validate lesson flow")]
  public static void Flow(){if(!EditorApplication.isPlaying)throw new Exception("Enter Play");var g=UnityEngine.Object.FindAnyObjectByType<GeometryLab>();var t=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();if(!g&&!t)throw new Exception("Open one of the ten scenes");int n=0;Action<bool,string> c=(b,why)=>{n++;if(!b)throw new Exception("CLARITY_FLOW "+why+" #"+n);};if(t){t.influence=null;t.cover=null;t.squad=null;t.fov=null;t.hexRoutes=null;t.SendMessage("OnEnable");c(t.kind==0?t.influence!=null:t.kind==1?t.cover!=null:t.kind==2?t.squad!=null:t.kind==3?t.fov!=null:t.hexRoutes!=null,"nonserialized model recovers after re-enable");}else{g.points.Clear();g.SendMessage("OnEnable");c(g.kind>2||g.points.Count>0,"geometry fixture recovers after re-enable");}var text=new GUIStyle(EditorStyles.label){fontSize=18,wordWrap=true};for(int j=0;j<3;j++){if(g)g.Select(j);else t.Select(j);var card=g?g.Card:t.Card;c(!string.IsNullOrWhiteSpace(card.Goal)&&!string.IsNullOrWhiteSpace(card.Do)&&!string.IsNullOrWhiteSpace(card.Watch),"goal action observation");c(card.Shortcut!=card.Reference,"named distinct rules");c(!(g?g.comparison:t.comparison),"one initial scene");c(!(g?g.running:t.running),"starts held");c(text.CalcHeight(new GUIContent("GOAL  "+card.Goal),864)<=29,"compact goal fits");c(text.CalcHeight(new GUIContent("DO  "+card.Do),864)<=43,"compact action fits");if(g){c(!g.surfaces[1].GetComponent<Renderer>().enabled,"reference hidden on first view");g.Demonstrate();g.running=false;g.CompareMethods();c(g.comparison&&g.failure,"compare opens different method");c(g.surfaces[1].GetComponent<Renderer>().enabled,"reference shown deliberately");g.Repair();c(!g.failure,"reference rule applied");c(g.evidence[0]==g.evidence[1],"matching repaired evidence");g.SetComparison(false);c(!g.comparison&&!g.surfaces[1].GetComponent<Renderer>().enabled,"focus hides reference");}
    else{t.Demonstrate();t.running=false;t.CompareMethods();c(t.comparison&&t.failure,"example compare");t.Prepare(true);c(!t.failure,"reference rule applied");c(t.Evidence(0)==t.Evidence(1),"repaired same evidence");t.SetComparison(false);c(!t.comparison,"focus returns");}
   }if(g)g.Select(0);else t.Select(0);Record("CLARITY_FLOW_PASS family="+(g?"geometry":"tactical")+" kind="+(g?g.kind:t.kind)+" checks="+n+" resolution="+(g?g.PixelWidth:t.PixelWidth)+"x"+(g?g.PixelHeight:t.PixelHeight));}
  [MenuItem("Engineering Lab/Ten scene review/Capture actual Game view")]
  public static void Capture(){if(!EditorApplication.isPlaying)throw new Exception("Enter Play");var g=UnityEngine.Object.FindAnyObjectByType<GeometryLab>();var t=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();string scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;string mode=(g?g.comparison:t.comparison)?"comparison":"focused";string path=Path.Combine(Folder,"captures");Directory.CreateDirectory(path);ScreenCapture.CaptureScreenshot(Path.Combine(path,scene+"-case"+((g?g.job:t.job)+1)+"-"+mode+"-"+(g?g.PixelWidth:t.PixelWidth)+"x"+(g?g.PixelHeight:t.PixelHeight)+"-"+DateTime.UtcNow.ToString("HHmmss")+".png"));}
 }
}
