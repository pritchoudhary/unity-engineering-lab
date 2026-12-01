using System;
using UnityEngine;
namespace EngineeringLab.NavigationCost {
 public sealed partial class CostLab:MonoBehaviour {
  public int lesson,selectedCell=49,brush=0,routeStep,dispatches,solves;
  public CostModel.Map map;
  public CostModel.Options policy;
  public CostModel.Result result;
  public bool dirty=true,completed,failed,stressLoaded,paintMode;
  public int goalPhase,gameWidth,gameHeight;
  public string status="";
  bool menu,inspectedRelevant;int runner;
  static readonly string[] Titles={"DEPOT / GROUND CONDITIONS","CONCOURSE / SHARED LANES","PLANT / EXPOSURE CONTROL"};
  static readonly string[] LayerNames={"Mud","Congestion","Exposure"};
  public string Goal=>completed?"Field diagnosis complete":failed?"Retry and use a fresh field":goalPhase==0?"Rebuild the field. Compare the detour with the distance-only route.":goalPhase==1?(lesson==0?"Inspect muddy C6 / R5, then deliver with less effort than the distance-only route.":lesson==1?"Choose Wide carrier and rebuild. The narrow direct bridge must be forbidden before dispatch.":"Set hard exclusion to 0.50 and rebuild. Inspect forbidden C6 / R5, then dispatch around the exposure."):goalPhase==2?"Load the sealed-gate stress case and rebuild. Diagnose the disconnected origin.":"Restore the upper crossing at C7 / R3, rebuild, then dispatch again.";
  void Start(){Select(lesson);}
  public void Select(int kind){lesson=Mathf.Clamp(kind,0,2);policy=CostModel.Defaults(lesson);ResetData();BuildStage();}
  void ResetData(){map=CostModel.Create(lesson);result=null;dirty=true;completed=failed=stressLoaded=paintMode=menu=inspectedRelevant=false;goalPhase=routeStep=dispatches=solves=brush=0;selectedCell=map.start;runner=map.start;scroll=Vector2.zero;status="Paused. The field is not built yet. You choose every edit and dispatch.";}
  public void Retry(){Select(lesson);}
  public void SetMenu(bool value){menu=value;scroll=Vector2.zero;}
  public void SetWeight(double value){if(menu||failed||completed||!Finite(value))return;policy.weight=Math.Max(0,Math.Min(8,value));Invalidate("Penalty changed. Rebuild before dispatch.");}
  public void SetMovement(string movement){if(menu||failed||completed)return;if(movement!="pedestrian"&&movement!="carrier")return;policy.movement=movement;Invalidate("Movement class changed. Narrow lanes may become illegal.");}
  public void SetThreshold(double value){if(menu||failed||completed||!Finite(value))return;policy.threshold=Math.Max(.1,Math.Min(1,value));Invalidate("Hard exclusion changed. Costs cannot override blocked cells.");}
  static bool Finite(double value)=>!double.IsNaN(value)&&!double.IsInfinity(value);
  void Invalidate(string reason){dirty=true;result=null;routeStep=0;runner=map.start;status=reason;Pose();}
  public void Pick(int id,bool paint){if(menu||failed||completed||id<0||id>=map.cells.Length)return;selectedCell=id;if(!dirty&&result!=null&&!map.cells[id].wall&&(lesson==0?map.cells[id].terrain>.5:lesson==1?map.cells[id].narrow:map.cells[id].hazard>=policy.threshold))inspectedRelevant=true;if(paint)PaintSelected();else status="Cell C"+(id%12+1)+" / R"+(id/12+1)+" selected. Inspect entry cost and the remaining journey.";}
  public void PaintSelected(){if(menu||failed||completed)return;if(selectedCell==map.start||selectedCell==map.goal){status="Origin and destination stay fixed for this controlled comparison.";return;}string layer=brush==0?"wall":lesson==0?"terrain":lesson==1?"traffic":"hazard";var cell=map.cells[selectedCell];double existing=brush==0?(cell.wall?1:0):lesson==0?cell.terrain:lesson==1?cell.traffic:cell.hazard;map=CostModel.Paint(map,selectedCell,layer,existing>.5?0:1);Invalidate("Cell edited. The previous field is invalid; rebuild it explicitly.");BuildTiles();}
  public void Rebuild(){if(menu||failed||completed)return;result=CostModel.Solve(map,policy);dirty=false;solves++;routeStep=0;runner=map.start;
   if(goalPhase==0&&result.metrics.reachable)goalPhase=1;
   if(goalPhase==2&&stressLoaded&&!result.metrics.reachable){goalPhase=3;scroll=Vector2.zero;}
   status=result.metrics.reachable?"Field rebuilt. Teal route minimizes active cost; amber route minimizes steps.":"Origin disconnected. Infinite cost means no legal route, not an expensive route.";Pose();
  }
  public void LoadStress(){if(menu||failed||completed)return;if(goalPhase<2){status="Complete the scenario delivery brief before testing the sealed gate.";return;}map=CostModel.Create(lesson,true);stressLoaded=true;goalPhase=2;selectedCell=30;Invalidate("Dividing gate sealed. Rebuild and inspect why the origin becomes unreachable.");BuildTiles();}
  public void RestoreCrossing(){if(menu||failed||completed||!stressLoaded)return;if(goalPhase!=3){status="Rebuild the sealed field first. Diagnose the disconnected origin before repairing it.";return;}selectedCell=30;map=CostModel.Paint(map,30,"wall",0);Invalidate("Upper crossing opened. The wall changed connectivity; rebuild before moving.");BuildTiles();}
  public bool DomainReady=>result!=null&&!dirty&&result.metrics.reachable&&(lesson==0?inspectedRelevant&&result.metrics.cost<result.referenceMetrics.cost-1e-8:lesson==1?policy.movement=="carrier"&&!result.walkable[53]:policy.threshold<=.5&&inspectedRelevant&&!result.walkable[53]);
  bool CanDispatch(){if(menu||failed||completed)return false;if(dirty||result==null){Fail("Dispatch rejected: field is stale. Retry and rebuild after every edit.");return false;}if(!result.metrics.reachable){Fail("No route exists. Retry, inspect the infinite field and repair the gate before dispatch.");return false;}if(goalPhase==1&&!DomainReady){Fail(lesson==0?"Delivery brief missed: inspect the muddy shortcut and find an effort saving over the distance-only route.":lesson==1?"Wrong vehicle brief: choose Wide carrier, rebuild and verify that the narrow bridge is forbidden.":"Exposure brief missed: apply hard exclusion 0.50, rebuild and inspect the forbidden direct crossing.");return false;}return true;}
  public void StepCourier(){if(!CanDispatch())return;if(routeStep<result.path.Length-1)runner=result.path[++routeStep];if(routeStep>=result.path.Length-1)Arrive();else status="Courier advanced one edge. Space steps; Complete dispatch follows the same stored route.";Pose();}
  public void Dispatch(){if(!CanDispatch())return;routeStep=result.path.Length-1;runner=map.goal;Arrive();Pose();}
  void Arrive(){dispatches++;if(goalPhase==1){goalPhase=2;scroll=Vector2.zero;status="Delivery reached the goal. Now close the gate and diagnose a failed connection.";}else if(goalPhase==3&&stressLoaded){completed=true;status="Verified: you compared costs, diagnosed disconnection and rebuilt a working field after repair.";}else status="Delivery complete. Continue the diagnostic objective.";}
  void Fail(string reason){failed=true;status=reason;}
  void Update(){FitCamera();if(Input.GetKeyDown(KeyCode.R))Rebuild();if(Input.GetKeyDown(KeyCode.Space))StepCourier();if(Input.GetKeyDown(KeyCode.P)){paintMode=!paintMode;status=paintMode?"Paint mode: click a cell or press Enter. P returns to inspection.":"Inspect mode: select a cell without changing it.";}int id=selectedCell;if(Input.GetKeyDown(KeyCode.LeftArrow))id=id/12*12+Math.Max(0,id%12-1);if(Input.GetKeyDown(KeyCode.RightArrow))id=id/12*12+Math.Min(11,id%12+1);if(Input.GetKeyDown(KeyCode.UpArrow))id=Math.Max(0,id-12);if(Input.GetKeyDown(KeyCode.DownArrow))id=Math.Min(95,id+12);if(id!=selectedCell)Pick(id,false);if(Input.GetKeyDown(KeyCode.Return))PaintSelected();}
  void OnDestroy(){ClearArt();foreach(var texture in textures)if(texture)Destroy(texture);}
 }
}
