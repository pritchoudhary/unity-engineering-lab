using System;
using System.Collections.Generic;

namespace EngineeringLab.Tactical
{
    public struct Point
    {
        public double x, z;
        public Point(double x, double z) { this.x = x; this.z = z; }
        public static double Distance(Point a, Point b) { return Math.Sqrt((a.x-b.x)*(a.x-b.x)+(a.z-b.z)*(a.z-b.z)); }
    }
    public struct Wall
    {
        public double x, z, w, d;
        public Wall(double x, double z, double w, double d) { this.x=x; this.z=z; this.w=w; this.d=d; }
    }
    public sealed class Route
    {
        public List<int> cells = new List<int>();
        public double cost;
        public bool found;
    }
    public static class BoardSearch
    {
        // Nonnegative edge cost, deterministic ties. Deliberately small teaching boards.
        public static Route Solve(int count, int start, int goal, Func<int,IEnumerable<int>> neighbors, Func<int,int,double> cost)
        {
            var result=new Route();
            if(start<0 || goal<0 || start>=count || goal>=count) return result;
            var dist=new double[count]; var prev=new int[count]; var done=new bool[count];
            for(int i=0;i<count;i++){ dist[i]=double.PositiveInfinity; prev[i]=-1; }
            dist[start]=0;
            for(int step=0;step<count;step++)
            {
                int a=-1;
                for(int i=0;i<count;i++) if(!done[i] && (a<0 || dist[i]<dist[a])) a=i;
                if(a<0 || double.IsPositiveInfinity(dist[a])) break;
                done[a]=true; if(a==goal) break;
                foreach(int b in neighbors(a))
                {
                    double edge=cost(a,b);
                    if(edge<0 || double.IsNaN(edge)) throw new ArgumentException("Edges must be nonnegative");
                    if(!done[b] && dist[a]+edge<dist[b]){ dist[b]=dist[a]+edge; prev[b]=a; }
                }
            }
            if(double.IsPositiveInfinity(dist[goal])) return result;
            result.found=true; result.cost=dist[goal];
            for(int at=goal;at>=0;at=prev[at]) { result.cells.Add(at); if(at==start) break; }
            result.cells.Reverse(); return result;
        }
        public static IEnumerable<int> Four(int a, int width, int height)
        {
            int x=a%width,z=a/width;
            if(x>0) yield return a-1; if(x<width-1) yield return a+1;
            if(z>0) yield return a-width; if(z<height-1) yield return a+width;
        }
    }
    public sealed class InfluenceResult
    {
        public Route route; public int destination; public double peak, utility; public double[] field;
    }
    public static class InfluenceModel
    {
        public const int Width=11, Height=9, Count=99;
        public static Point Position(int i) { return new Point(i%Width,i/Width); }
        public static double Field(int cell, Point emitter, double radius)
        { return Math.Max(0,1-Point.Distance(Position(cell),emitter)/Math.Max(.25,radius)); }
        public static bool Blocked(int job,int cell,bool door)
        { int x=cell%Width,z=cell/Width; return job==2 && x==5 && z>0 && z<7 && (door || z!=4); }
        public static InfluenceResult Evaluate(int job, Point emitter, double weight, bool failure=false, bool door=false)
        {
            var r=new InfluenceResult {field=new double[Count]};
            int start=job==2?4*Width+2:4*Width;
            for(int i=0;i<Count;i++) r.field[i]=Field(i,emitter,3.8);
            if(job==1)
            {
                // Stale attractive marker at station0 has no authoritative stock.
                int[] sites={4*Width+3,1*Width+8,7*Width+8}; int[] stock={0,5,3};
                r.utility=double.NegativeInfinity; r.destination=-1;
                for(int i=0;i<sites.Length;i++)
                {
                    if(!failure && stock[i]==0) continue;
                    double amount=failure && i==0?9:stock[i];
                    double score=amount-Point.Distance(Position(start),Position(sites[i]))*.35-weight*r.field[sites[i]];
                    if(score>r.utility){r.utility=score;r.destination=sites[i];}
                }
            }
            else r.destination=job==2?4*Width+10:4*Width+10;
            int goal=r.destination;
            r.route=BoardSearch.Solve(Count,start,goal,a=>BoardSearch.Four(a,Width,Height),(a,b)=>Blocked(job,b,door)?double.PositiveInfinity:1+(failure?0:weight)*r.field[b]);
            foreach(int c in r.route.cells) r.peak=Math.Max(r.peak,r.field[c]);
            return r;
        }
    }
    public sealed class CoverResult
    {
        public int chosen=-1; public int[] exposed; public bool[] peek, reachable; public double[] scores; public Route[] paths;
    }
    public static class CoverModel
    {
        public static readonly Point[] Pads={new Point(2,2),new Point(4,3),new Point(7,2),new Point(8,6)};
        public static Wall[] Walls(int job)
        {
            if(job==0) return new[]{new Wall(2,3,.9,.32),new Wall(4,4,1.7,.35),new Wall(7,3,2,.35),new Wall(8,7,1.5,.35)};
            if(job==1) return new[]{new Wall(2,3,1.5,.4),new Wall(4,4,1.7,.4),new Wall(7,3,1.2,.4),new Wall(8,7,1.5,.4),new Wall(6,5,.4,2)};
            return new[]{new Wall(2,3,1.5,.4),new Wall(4,4,1.7,.4),new Wall(7,3,1.5,.4),new Wall(8,7,1.5,.4),new Wall(5,4,.4,7.5),new Wall(1.2,2,.25,2.4),new Wall(2.8,2,.25,2.4),new Wall(2,.8,1.8,.25)};
        }
        // Segment/slab intersection including touching. Matches opaque axis-aligned game walls.
        public static bool Clear(Point a, Point b, Wall[] walls, double inflate=0)
        {
            foreach(var w in walls)
            {
                double lo=0,hi=1; bool hit=true;
                for(int axis=0;axis<2;axis++)
                {
                    double origin=axis==0?a.x:a.z, delta=axis==0?b.x-a.x:b.z-a.z;
                    double middle=axis==0?w.x:w.z, extent=(axis==0?w.w:w.d)/2+inflate;
                    if(Math.Abs(delta)<1e-12) {if(origin<middle-extent || origin>middle+extent){hit=false;break;}}
                    else {double t0=(middle-extent-origin)/delta,t1=(middle+extent-origin)/delta;if(t0>t1){double t=t0;t0=t1;t1=t;}lo=Math.Max(lo,t0);hi=Math.Min(hi,t1);if(lo>hi){hit=false;break;}}
                }
                if(hit) return false;
            }
            return true;
        }
        public static Point[] Threats(int job,Point primary) {return job==0?new[]{primary,new Point(9,5)}:new[]{primary};}
        public static CoverResult Evaluate(int job,Point primary,double exposureWeight,bool failure=false)
        {
            var walls=Walls(job);var threats=Threats(job,primary);
            var r=new CoverResult {exposed=new int[4],peek=new bool[4],reachable=new bool[4],scores=new double[4],paths=new Route[4]};
            Point start=job==2?new Point(0,0):new Point(1,1);
            for(int i=0;i<4;i++)
            {
                Point p=Pads[i];
                foreach(var enemy in threats) for(int sample=-1;sample<=1;sample++) if(Clear(enemy,new Point(p.x+sample*.32,p.z),walls))r.exposed[i]++;
                r.peek[i]=Clear(new Point(p.x+.95,p.z+.65),primary,walls) || Clear(new Point(p.x-.95,p.z+.65),primary,walls);
                int goal=(int)p.z*11+(int)p.x;
                r.paths[i]=BoardSearch.Solve(99,job==2?0:12,goal,a=>BoardSearch.Four(a,11,9),(a,b)=>Clear(new Point(a%11,a/11),new Point(b%11,b/11),walls,.22)?1:double.PositiveInfinity);
                r.reachable[i]=r.paths[i].found;
                bool valid=failure || (r.reachable[i] && (job!=1 || r.peek[i]));
                // Failure is the tempting nearest-labelled-cover heuristic; geometry is still reported.
                r.scores[i]=valid?Point.Distance(start,p)+(failure?0:exposureWeight*r.exposed[i]):double.PositiveInfinity;
                if(valid && (r.chosen<0 || r.scores[i]<r.scores[r.chosen]))r.chosen=i;
            }
            return r;
        }
    }
    public sealed class SquadState
    {
        public Point leader=new Point(5,4); public Point destination=new Point(8,6); public Point[] members;
        public double heading,spacing=1.2; public int tick,phase; public bool scoutReady=true,engineerReady,carrierPassed,unsafeAttempt;
        public SquadState(){members=new[]{new Point(3,3),new Point(5,2),new Point(7,3)};}
    }
    public static class SquadModel
    {
        public static Point Slot(Point leader,int i,double heading,double spacing,bool wrongFrame=false)
        {
            double x=(i-1)*spacing,z=-spacing,angle=wrongFrame?0:heading*Math.PI/180;
            return new Point(leader.x+x*Math.Cos(angle)-z*Math.Sin(angle),leader.z+x*Math.Sin(angle)+z*Math.Cos(angle));
        }
        public static Point Toward(Point a,Point b,double speed)
        {double d=Point.Distance(a,b);if(d<=speed)return b;return new Point(a.x+(b.x-a.x)/d*speed,a.z+(b.z-a.z)/d*speed);}
        public static void Step(SquadState s,int job,double setting,bool failure=false)
        {
            s.tick++;
            if(job==0)for(int i=0;i<3;i++)s.members[i]=Toward(s.members[i],Slot(s.leader,i,s.heading,setting,failure),.55);
            else if(job==1)
            {
                // Scout establishes a condition; engineer prepares the gate. Carrier must wait for both.
                if(s.scoutReady && s.tick>=3)s.engineerReady=true;
                bool command=failure?s.tick>=2:s.scoutReady&&s.engineerReady;
                if(command){if(s.scoutReady&&s.engineerReady){s.carrierPassed=true;s.phase=2;}else{s.unsafeAttempt=true;s.phase=1;}}
            }
            else
            {
                for(int i=0;i<3;i++) s.members[i]=Toward(s.members[i],s.destination,i==2?.18:.7);
                int ready=Ready(s,setting);Point centroid=new Point((s.members[0].x+s.members[1].x+s.members[2].x)/3,(s.members[0].z+s.members[1].z+s.members[2].z)/3);
                if(failure?Point.Distance(centroid,s.destination)<=setting:ready==3)s.phase=2;
            }
        }
        public static int Ready(SquadState s,double radius){int n=0;foreach(var p in s.members)if(Point.Distance(p,s.destination)<=radius)n++;return n;}
        public static double FormationError(SquadState s,double spacing){double max=0;for(int i=0;i<3;i++)max=Math.Max(max,Point.Distance(s.members[i],Slot(s.leader,i,s.heading,spacing)));return max;}
    }
    public sealed class FovState
    {
        public bool[] current=new bool[99],known=new bool[99]; public int observer=45,enemy=51,lastEnemy=-1; public int queries;
    }
    public static class FovModel
    {
        public static bool Wall(int cell,bool door=false){int x=cell%11,z=cell/11;return (x==5 && z>=1&&z<=7&&(z!=4||door)) || (z==6&&x>=7&&x<=9);}
        public static bool Smoke(int cell){return cell%11>=3&&cell%11<=7&&cell/11==4;}
        public static bool Visible(int from,int to,int job,int range,double density,bool failure=false,bool door=false)
        {
            Point a=new Point(from%11,from/11),b=new Point(to%11,to/11);
            if(Point.Distance(a,b)>range+.00001) return false;
            double opacity=0;
            // Exact segment/cell rectangle traversal: touching corners blocks, authored conservative policy.
            for(int c=0;c<99;c++)
            {
                if(c==from||c==to)continue;
                var p=new Point(c%11,c/11); bool crosses;
                if(failure && job==0)crosses=DistanceToSegment(p,a,b)<.15;
                else crosses=!CoverModel.Clear(a,b,new[]{new Wall(p.x,p.z,1,1)});
                if(!crosses)continue;
                if(Wall(c,door))return false;
                if(job==1&&Smoke(c)&&!failure)opacity+=density;
            }
            return opacity<1;
        }
        public static double DistanceToSegment(Point p,Point a,Point b)
        {double dx=b.x-a.x,dz=b.z-a.z,den=dx*dx+dz*dz,t=den==0?0:Math.Max(0,Math.Min(1,((p.x-a.x)*dx+(p.z-a.z)*dz)/den));return Point.Distance(p,new Point(a.x+t*dx,a.z+t*dz));}
        public static void Scan(FovState s,int job,int range,double density,bool failure=false,bool door=false)
        {
            s.queries=0;
            for(int i=0;i<99;i++){s.current[i]=Visible(s.observer,i,job,range,density,failure,door);s.known[i]|=s.current[i];s.queries++;}
            if(s.current[s.enemy])s.lastEnemy=s.enemy;
            else if(failure&&job==2)s.lastEnemy=s.enemy; // Wrong: omniscient memory update, explicitly exposed.
        }
    }
    public struct Hex
    {
        public int q,r;public Hex(int q,int r){this.q=q;this.r=r;}
        public static int Distance(Hex a,Hex b){int dq=a.q-b.q,dr=a.r-b.r;return (Math.Abs(dq)+Math.Abs(dr)+Math.Abs(dq+dr))/2;}
        public Point World(){return new Point(Math.Sqrt(3)*(q+r*.5),1.5*r);}
    }
    public static class HexModel
    {
        public static readonly Hex[] Directions={new Hex(1,0),new Hex(1,-1),new Hex(0,-1),new Hex(-1,0),new Hex(-1,1),new Hex(0,1)};
        public static List<Hex> Cells(int radius=4){var cells=new List<Hex>();for(int q=-radius;q<=radius;q++)for(int r=Math.Max(-radius,-q-radius);r<=Math.Min(radius,-q+radius);r++)cells.Add(new Hex(q,r));return cells;}
        public static Hex Round(Point world,bool wrong=false)
        {
            double q=world.x/Math.Sqrt(3)-world.z/3,r=world.z*2/3,ss=-q-r;
            int qi=(int)Math.Round(q,MidpointRounding.AwayFromZero),ri=(int)Math.Round(r,MidpointRounding.AwayFromZero),si=(int)Math.Round(ss,MidpointRounding.AwayFromZero);
            if(!wrong){double qe=Math.Abs(qi-q),re=Math.Abs(ri-r),se=Math.Abs(si-ss);if(qe>re&&qe>se)qi=-ri-si;else if(re>se)ri=-qi-si;}
            return new Hex(qi,ri);
        }
        public static int Terrain(Hex h,bool stress=false)
        {if(h.q==0&&h.r>=-2&&h.r<=2)return stress?99:5;if(h.r==-3)return 1;return 2;}
        public static Route Path(Hex start,Hex goal,bool fewest=false,bool stress=false)
        {
            var cells=Cells();int a=Index(cells,start),g=Index(cells,goal);
            return BoardSearch.Solve(cells.Count,a,g,i=>Neighbors(cells,i),(i,j)=>Terrain(cells[j],stress)>=99?double.PositiveInfinity:fewest?1:Terrain(cells[j],stress));
        }
        public static int Index(List<Hex> cells,Hex h){return cells.FindIndex(c=>c.q==h.q&&c.r==h.r);}
        public static IEnumerable<int> Neighbors(List<Hex> cells,int i){foreach(var d in Directions){int j=Index(cells,new Hex(cells[i].q+d.q,cells[i].r+d.r));if(j>=0)yield return j;}}
        public static double ActualCost(Route route,bool stress=false){double n=0;var cells=Cells();for(int i=1;i<route.cells.Count;i++)n+=Terrain(cells[route.cells[i]],stress);return n;}
    }
}
