using System;
namespace EngineeringLab.RopeCable {
 public static class RopeChecks {
  public static int Run(){int checks=0;Action<bool,string> check=(ok,why)=>{if(!ok)throw new Exception("Rope: "+why);checks++;};
   for(int k=0;k<3;k++){
    var a=RopeModel.Create(k);var b=RopeModel.Create(k);check(a.steps==0,"manual initial state");int pins=0;foreach(var p in a.nodes)if(p.inv==0)pins++;check(pins==(k==0?1:k==1?3:2),"application boundary conditions");
    RopeModel.Kick(a);RopeModel.Kick(b);RopeModel.Step(a,480);for(int i=0;i<480;i++)RopeModel.Step(b);for(int i=0;i<17;i++)check(a.nodes[i].x==b.nodes[i].x&&a.nodes[i].y==b.nodes[i].y,"deterministic fixed step");check(a.nodes[0].y==(k==0?4.3:k==1?3.5:2.8),"pinned anchor survives stress");
    var coarse=RopeModel.Create(k,1,1.12,8);var fine=RopeModel.Create(k,24,1.12,8);RopeModel.Step(coarse,480);RopeModel.Step(fine,480);check(RopeModel.Measure(fine).residual<RopeModel.Measure(coarse).residual,"passes reduce residual");
    foreach(int pass in new[]{1,8,24}){var stress=RopeModel.Create(k,pass,1.5,8);RopeModel.Kick(stress);RopeModel.Step(stress,1200);foreach(var p in stress.nodes)check(!double.IsNaN(p.x)&&!double.IsInfinity(p.y)&&Math.Abs(p.x)<100&&Math.Abs(p.y)<100,"bounded ten-second stress");}
   }
   var shortRope=RopeModel.Create(0,8,1);var longRope=RopeModel.Create(0,8,1.45);RopeModel.Step(shortRope,480);RopeModel.Step(longRope,480);check(RopeModel.Measure(shortRope).cargoY>RopeModel.Measure(longRope).cargoY,"winch lift");
   var supported=RopeModel.Create(1);var unsupported=RopeModel.Create(1,8,1.12,3,false);RopeModel.Step(supported,480);RopeModel.Step(unsupported,480);check(RopeModel.Measure(supported).minY>RopeModel.Measure(unsupported).minY,"central support improves clearance");
   var tight=RopeModel.Create(2,8,1.05);var slack=RopeModel.Create(2,8,1.4);RopeModel.Step(tight,480);RopeModel.Step(slack,480);check(RopeModel.Measure(slack).sag>RopeModel.Measure(tight).sag,"bridge slack increases sag");
   for(int kind=0;kind<3;kind++){var failure=RopeModel.Create(kind,1,1.4,8,false);var repair=RopeModel.Create(kind,8,kind==0?1:kind==2?1.05:1.12,3,true);RopeModel.Step(failure,480);RopeModel.Step(repair,480);check(RopeModel.Measure(failure).clearance<0,"failure crosses envelope");check(RopeModel.Measure(repair).clearance>0,"repair restores clearance");}
   var anchor=RopeModel.Create();double cargoX=anchor.nodes[16].x;RopeModel.MoveAnchor(anchor,12);check(anchor.nodes[0].x==3&&anchor.nodes[16].x==cargoX,"trolley clamp without cargo teleport");
   check(RopeModel.Create(1,8,1.12,3,false).nodes[8].inv>0,"support release");return checks;
  }
 }
}
