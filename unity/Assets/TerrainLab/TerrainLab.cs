using System;
using UnityEngine;
namespace EngineeringLab.TerrainLab {
 public sealed partial class TerrainLab:MonoBehaviour {
  public int lesson,selectedCell=204,roadStep,applies,gameWidth,gameHeight;
  public TerrainModel.Options options;
  public TerrainModel.Result result,reference;
  public bool dirty=true,completed,failed,inspected;
  public string status="";
  bool menu;
  static readonly string[] Titles={"TIDELINE / COASTAL SETTLEMENT","CUT & FILL / ACCESS ROAD","CATCHMENT / RESERVOIR INTAKE"};
  void Start(){Select(lesson);}
  public void Select(int kind){lesson=Mathf.Clamp(kind,0,2);options=TerrainModel.Defaults(lesson);result=reference=null;dirty=true;completed=failed=inspected=menu=false;selectedCell=204;roadStep=applies=0;scroll=Vector2.zero;status="Survey paused. Choose settings, then rebuild the terrain.";BuildStage();}
  public void Retry(){Select(lesson);}
  public void SetMenu(bool value){menu=value;scroll=Vector2.zero;}
  bool Editable=>!menu&&!completed&&!failed;
  static bool Finite(double value)=>!double.IsNaN(value)&&!double.IsInfinity(value);
  public void Tune(string key,double value){if(!Editable||!Finite(value))return;switch(key){case "water":options.waterLevel=Math.Max(-2,Math.Min(6,value));break;case "amplitude":options.amplitude=Math.Max(.5,Math.Min(4,value));break;case "falloff":options.falloff=Math.Max(0,Math.Min(4,value));break;case "frequency":options.frequency=Math.Max(.25,Math.Min(2,value));break;case "level":options.roadLevel=Math.Max(0,Math.Min(5,value));break;case "grade":options.roadGrade=Math.Max(-.2,Math.Min(.2,value));break;case "width":options.roadWidth=Math.Max(1,Math.Min(5,(int)value));break;case "seed":options.seed=Math.Max(0,Math.Min(65535,(int)value));break;default:return;}Invalidate("Setting changed. Rebuild before using the measurements.");}
  void Invalidate(string message){result=reference=null;dirty=true;inspected=false;roadStep=0;status=message;Pose();}
  public void LoadStress(){if(!Editable)return;options=TerrainModel.Stress(lesson);Invalidate("Repeatable stress loaded. Rebuild and inspect the constraint failure.");}
  public void Apply(){if(!Editable)return;result=TerrainModel.Evaluate(lesson,options);var baseline=TerrainModel.Defaults(lesson);baseline.seed=options.seed;reference=TerrainModel.Evaluate(lesson,baseline);dirty=false;inspected=false;roadStep=0;applies++;status="Terrain rebuilt. Amber section is the original surface; reference metrics keep this seed.";BuildStage();}
  public void Pick(int id){if(!Editable||id<0||id>=384)return;selectedCell=id;inspected=!dirty&&result!=null;status="Survey C"+(id%24+1)+" / R"+(id/24+1)+". Read height and slope before acting.";Pose();}
  public bool SiteReady=>result!=null&&!dirty&&inspected&&options.falloff>=1&&result.metrics.dryFraction>=.2&&result.dry[selectedCell]&&result.slopes[selectedCell]<=.35;
  public bool RoadReady=>result!=null&&!dirty&&inspected&&result.road[selectedCell]&&options.roadWidth>=2&&options.amplitude>=2&&result.metrics.roadMaxGrade<=.10&&result.metrics.cut+result.metrics.fill<=25;
  public bool ReservoirReady=>result!=null&&!dirty&&inspected&&result.flooded[selectedCell]&&result.metrics.storage>=50&&result.metrics.storage<=80&&result.metrics.floodedFraction<=.3;
  bool Fresh(){if(!Editable)return false;if(dirty||result==null){Reject("Terrain is stale. Rebuild after each setting change before executing a plan.");return false;}return true;}
  public void Commit(){if(!Fresh())return;if(lesson==0){if(!SiteReady){Reject("Pad rejected. Inspect dry land, sampled slope ≤ 0.35, dry land ≥ 20% and shoreline falloff ≥ 1.");return;}completed=true;status="Settlement pad approved. This sampled dry site meets the authored slope rule; subsurface stability is outside this model.";}
   else if(lesson==1){if(!RoadReady){Reject("Route rejected. Inspect a graded road cell: width ≥ 2, along-road grade ≤ 0.10 and cut + fill ≤ 25 unit³, relief amplitude ≥ 2.");return;}roadStep=Math.Min(23,roadStep+4);if(roadStep==23){completed=true;status="Survey rover reached the far marker. Road width, longitudinal grade and earthwork budget meet the authored brief.";}else status="Survey rover advanced to column "+(roadStep+1)+" / 24. Step again to inspect the graded corridor.";}
   else{if(!ReservoirReady){Reject("Intake rejected. Inspect water connected to the center source: storage 50–80 unit³ and flooded area ≤ 30%.");return;}completed=true;status="Reservoir plan verified. Only the connected flooded component contributes to storage; isolated low pockets are excluded.";}Pose();}
  void Reject(string message){failed=true;status=message;}
  void Update(){FitCamera();if(!Editable)return;if(Input.GetKeyDown(KeyCode.R))Apply();if(Input.GetKeyDown(KeyCode.Space))Commit();int next=selectedCell;if(Input.GetKeyDown(KeyCode.LeftArrow))next=next/24*24+Math.Max(0,next%24-1);if(Input.GetKeyDown(KeyCode.RightArrow))next=next/24*24+Math.Min(23,next%24+1);if(Input.GetKeyDown(KeyCode.UpArrow))next=Math.Max(0,next-24);if(Input.GetKeyDown(KeyCode.DownArrow))next=Math.Min(383,next+24);if(next!=selectedCell)Pick(next);}
  void OnDestroy(){ClearArt();foreach(var texture in textures)if(texture)Destroy(texture);}
 }
}
