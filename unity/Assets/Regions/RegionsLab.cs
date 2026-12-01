using System;
using UnityEngine;
namespace EngineeringLab.Regions {
 public sealed partial class RegionsLab:MonoBehaviour {
  public int lesson,selectedCell=68,reveal,applies,gameWidth,gameHeight;
  public RegionModel.Options options;
  public RegionModel.Result result,reference;
  public bool dirty=true,completed,failed,inspected,paintMode;
  public string status=""; bool menu;
  public readonly System.Collections.Generic.List<int> surveyed=new System.Collections.Generic.List<int>();
  static readonly string[] Titles={"PIGMENT / PRECISION BUCKET","FLOORPLAN / REPAIR THE CONNECTION","HABITAT / KEEP USEFUL PATCHES"};
  void Start(){Select(lesson);}
  bool Editable=>!menu&&!completed&&!failed;
  public void Select(int kind){lesson=Mathf.Clamp(kind,0,2);options=RegionModel.Defaults(lesson);result=reference=null;dirty=true;completed=failed=inspected=menu=paintMode=false;selectedCell=options.seedCell;reveal=applies=0;surveyed.Clear();scroll=Vector2.zero;status="Paused. Choose controls, evaluate, then inspect the evidence.";BuildStage();}
  public void Retry(){Select(lesson);}
  public void SetMenu(bool value){menu=value;scroll=Vector2.zero;}
  void Invalidate(string message){result=reference=null;dirty=true;inspected=false;reveal=0;surveyed.Clear();status=message;Pose();}
  public void Tune(string key,double value){if(!Editable||double.IsNaN(value)||double.IsInfinity(value))return;switch(key){case "tolerance":options.tolerance=Math.Max(0,Math.Min(1,value));break;case "threshold":options.threshold=Math.Max(0,Math.Min(1,value));break;case "minimum":options.minSize=Math.Max(1,Math.Min(192,(int)value));break;case "diagonal":options.diagonal=value!=0;break;case "seed":options.seedCell=Math.Max(0,Math.Min(191,(int)value));break;default:return;}Invalidate("Input changed. Evaluate before trusting the old region.");}
  public void ToggleCell(int id){if(!Editable||id<0||id>=192)return;var edits=new System.Collections.Generic.List<int>(options.edits);if(edits.Contains(id))edits.Remove(id);else edits.Add(id);options.edits=edits.ToArray();Invalidate("Cell toggled. Evaluate the changed connectivity before acting.");BuildStage();}
  public void LoadStress(){if(!Editable)return;options=RegionModel.Stress(lesson);Invalidate("Repeatable stress loaded. Evaluate and explain the failed constraint.");BuildStage();}
  public void Apply(){if(!Editable)return;result=RegionModel.Evaluate(lesson,options);var baseline=RegionModel.Defaults(lesson);baseline.seedCell=options.seedCell;baseline.edits=new int[0];reference=RegionModel.Evaluate(lesson,baseline);dirty=false;inspected=false;reveal=0;surveyed.Clear();applies++;status="Evaluated. Reference keeps this seed and the original unedited fixture.";BuildStage();}
  public void Pick(int id){if(!Editable||id<0||id>=192)return;selectedCell=id;inspected=result!=null&&!dirty;status="Inspect C"+(id%16+1)+" / R"+(id/16+1)+". Read membership before committing.";Pose();}
  public void Step(){if(!Fresh())return;reveal=Math.Min(result.order.Length,reveal+8);status="Manual reveal "+reveal+" / "+result.order.Length+" visits. The solver is complete; reveal order is inspection, not runtime timing.";Pose();}
  bool Fresh(){if(!Editable)return false;if(dirty||result==null){Reject("Region is stale. Evaluate after every policy or cell edit before acting.");return false;}return true;}
  public bool PaintReady=>result!=null&&!dirty&&inspected&&options.seedCell==68&&result.reached[selectedCell]&&result.metrics.reachedCount>=48&&result.metrics.leakCount==0;
  public bool RoomsReady=>result!=null&&!dirty&&inspected&&!options.diagonal&&result.metrics.targetReached&&result.reached[selectedCell];
  public bool HabitatReady=>result!=null&&!dirty&&inspected&&options.minSize>=8&&result.retained[selectedCell]&&result.metrics.retainedRegions>=2&&result.metrics.removedCount>0;
  public void Commit(){if(!Fresh())return;if(lesson==0&&!PaintReady){Reject("Bucket rejected. Keep the authored seed C5/R5, include all 48 intended samples and no protected leakage. Inspect a reached sample.");return;}if(lesson==1&&!RoomsReady){Reject("Connection rejected. Repair the door, use cardinal room movement and inspect floor reached from the entry. The exit must be reachable.");return;}if(lesson==2&&!HabitatReady){Reject("Survey rejected. Keep at least two useful components, remove small noise with minimum size ≥ 8, then inspect a retained sample.");return;}if(lesson==2){int label=result.labels[selectedCell];if(!surveyed.Contains(label))surveyed.Add(label);if(surveyed.Count<2){status="Useful patch 1 / 2 recorded. Inspect a different retained component, then commit again.";Pose();return;}}completed=true;reveal=result.order.Length;status=lesson==0?"Bucket committed. Connected pigment reached the target without leaking into protected material.":lesson==1?"Access verified. Entry and exit share a cardinal-connected floor component after the door repair.":"Habitat survey accepted. Useful components remain while smaller isolated patches are filtered.";Pose();}
  void Reject(string message){failed=true;status=message;}
  void Update(){FitCamera();if(!Editable)return;if(Input.GetKeyDown(KeyCode.R))Apply();if(Input.GetKeyDown(KeyCode.Space))Commit();if(Input.GetKeyDown(KeyCode.N))Step();if(Input.GetKeyDown(KeyCode.P))paintMode=!paintMode;if(Input.GetKeyDown(KeyCode.Return)){if(lesson==0)Tune("seed",selectedCell);else ToggleCell(selectedCell);}int next=selectedCell;if(Input.GetKeyDown(KeyCode.LeftArrow))next=next/16*16+Math.Max(0,next%16-1);if(Input.GetKeyDown(KeyCode.RightArrow))next=next/16*16+Math.Min(15,next%16+1);if(Input.GetKeyDown(KeyCode.UpArrow))next=Math.Max(0,next-16);if(Input.GetKeyDown(KeyCode.DownArrow))next=Math.Min(191,next+16);if(next!=selectedCell)Pick(next);}
  void OnDestroy(){ClearArt();foreach(var texture in textures)if(texture)Destroy(texture);}
 }
}
