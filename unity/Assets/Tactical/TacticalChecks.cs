using System;
using System.Collections.Generic;

namespace EngineeringLab.Tactical
{
    public static class TacticalChecks
    {
        static int count;
        static void Check(bool ok,string why){count++;if(!ok)throw new Exception("TACTICAL_MODEL "+count+": "+why);}
        static double BellmanFord(int start,int goal,double[] field,double weight)
        {
            var d=new double[99];for(int i=0;i<99;i++)d[i]=double.PositiveInfinity;d[start]=0;
            // Independent relaxation oracle; no priority selection or predecessor reuse.
            for(int pass=0;pass<98;pass++)for(int a=0;a<99;a++)foreach(int b in BoardSearch.Four(a,11,9))d[b]=Math.Min(d[b],d[a]+1+weight*field[b]);
            return d[goal];
        }
        public static int Run()
        {
            count=0;
            Check(!CoverModel.Clear(new Point(0,0),new Point(4,0),new[]{new Wall(2,0,1,1)}),"straight opaque obstruction");
            Check(CoverModel.Clear(new Point(0,2),new Point(4,2),new[]{new Wall(2,0,1,1)}),"clear segment");
            Check(!CoverModel.Clear(new Point(0,.5),new Point(4,.5),new[]{new Wall(2,0,1,1)}),"touching edge blocks conservatively");
            for(int job=0;job<3;job++)
            {
                var user=InfluenceModel.Evaluate(job,new Point(5,4),5,true);var reference=InfluenceModel.Evaluate(job,new Point(5,4),5);
                Check(user.route.found&&reference.route.found,"all default paths exist");
                if(job==1)Check(user.destination==47&&reference.destination!=47,"authoritative empty stock excluded");
                else Check(user.peak>reference.peak,"risk-aware path reduces peak for authored recipe");
                foreach(int cell in reference.route.cells)Check(!InfluenceModel.Blocked(job,cell,false),"path stays passable");
                var cover=CoverModel.Evaluate(job,new Point(6,8),4);var tempting=CoverModel.Evaluate(job,new Point(6,8),4,true);
                Check(cover.chosen>=0,"a usable candidate exists");
                if(job==0)Check(cover.exposed[cover.chosen]<tempting.exposed[tempting.chosen],"side-angle exposure matters");
                if(job==1)Check(!tempting.peek[tempting.chosen]&&cover.peek[cover.chosen],"shelter and firing peek differ");
                if(job==2)Check(!tempting.reachable[tempting.chosen]&&cover.reachable[cover.chosen],"sealed nearest pad cannot be reached");
                Check(cover.reachable[cover.chosen],"selected reference cover reachable");
            }
            foreach(double weight in new[]{0.0,1,4,8})foreach(var emitter in new[]{new Point(2,1),new Point(5,4),new Point(8,7)})
            {var r=InfluenceModel.Evaluate(0,emitter,weight);Check(Math.Abs(r.route.cost-BellmanFord(44,54,r.field,weight))<1e-8,"Dijkstra agrees with independent relaxation");}
            var leader=new Point(3,5);
            foreach(double angle in new[]{0.0,45,90,180,270})for(int i=0;i<3;i++)
            {var p=SquadModel.Slot(leader,i,angle,1.2);Check(Math.Abs(Point.Distance(p,leader)-Math.Sqrt((i-1)*(i-1)+1)*1.2)<1e-8,"rigid formation preserves slot radius");}
            for(int job=0;job<3;job++)
            {
                var good=new SquadState();var bad=new SquadState();good.heading=bad.heading=90;
                if(job==2){good.members=bad.members=new[]{new Point(7,6),new Point(8,5),new Point(2,3)};good.members=(Point[])good.members.Clone();bad.members=(Point[])bad.members.Clone();}
                bool premature=false;
                for(int tick=0;tick<60;tick++){SquadModel.Step(good,job,job==0?1.2:1.1);SquadModel.Step(bad,job,job==0?1.2:1.1,true);if(job==2&&bad.phase==2&&SquadModel.Ready(bad,1.1)<3)premature=true;Check(!good.unsafeAttempt,"reference never commands before barrier");}
                if(job==0)Check(SquadModel.FormationError(good,1.2)<1e-8&&SquadModel.FormationError(bad,1.2)>1,"leader-local frame vs world offsets");
                if(job==1)Check(good.carrierPassed&&bad.unsafeAttempt,"readiness dependency");
                if(job==2)Check(premature&&good.phase==2&&SquadModel.Ready(good,1.1)==3,"all-member regroup vs centroid");
            }
            var fog=new FovState{enemy=48};FovModel.Scan(fog,2,6,0);Check(fog.lastEnemy==48,"initial observation stored");fog.enemy=84;FovModel.Scan(fog,2,6,0);Check(!fog.current[84]&&fog.lastEnemy==48,"hidden movement cannot update report");
            var leak=new FovState{enemy=48};FovModel.Scan(leak,2,6,0,true);leak.enemy=84;FovModel.Scan(leak,2,6,0,true);Check(leak.lastEnemy==84,"failure intentionally leaks truth");
            int remembered=Array.FindAll(fog.known,a=>a).Length;fog.observer=0;FovModel.Scan(fog,2,3,0);Check(Array.FindAll(fog.known,a=>a).Length>=remembered,"explored memory monotone until reset");
            Check(!FovModel.Visible(45,51,1,7,.4),"accumulated smoke exceeds opacity budget");Check(FovModel.Visible(45,51,1,7,.4,true),"binary failure ignores smoke");
            for(int a=0;a<99;a+=3)for(int b=0;b<99;b+=5)Check(FovModel.Visible(a,b,0,8,0)==FovModel.Visible(b,a,0,8,0),"opaque grid visibility symmetric under same touched-corner rule");
            var cells=HexModel.Cells();Check(cells.Count==61,"radius4 axial disk count");
            foreach(var h in cells)
            {
                var round=HexModel.Round(h.World());Check(round.q==h.q&&round.r==h.r,"world/axial center roundtrip");
                foreach(int neighbor in HexModel.Neighbors(cells,HexModel.Index(cells,h)))Check(Hex.Distance(h,cells[neighbor])==1,"six-neighbor distance");
                var route=BoardSearch.Solve(61,HexModel.Index(cells,new Hex(0,0)),HexModel.Index(cells,h),i=>HexModel.Neighbors(cells,i),(a,b)=>1);
                Check(route.cells.Count-1==Hex.Distance(new Hex(0,0),h),"cube distance agrees with independent graph traversal");
            }
            for(int x=-30;x<=30;x++)for(int z=-25;z<=25;z++)
            {
                var p=new Point(x*.17,z*.17);var chosen=HexModel.Round(p);double best=double.PositiveInfinity;foreach(var h in HexModel.Cells(6))best=Math.Min(best,Point.Distance(p,h.World()));
                Check(Point.Distance(p,chosen.World())<=best+1e-8,"cube repair gives a Euclidean-nearest center");
            }
            Check(Hex.Distance(new Hex(0,0),new Hex(-3,3))==3,"axial opposite components cancel");
            var u=HexModel.Path(new Hex(-4,0),new Hex(4,0),true);var r2=HexModel.Path(new Hex(-4,0),new Hex(4,0));Check(HexModel.ActualCost(u)==19&&HexModel.ActualCost(r2)==16,"fewest steps differs from terrain effort");
            var flooded=HexModel.Path(new Hex(-4,0),new Hex(4,0),false,true);Check(flooded.found,"bounded flooded strip has a legal detour");foreach(int i in flooded.cells)Check(HexModel.Terrain(cells[i],true)<99,"never crosses flooded cells");
            return count;
        }
    }
}
