using System;
using System.Collections.Generic;
namespace EngineeringLab.Worldbuilding
{
 public struct P{public double x,z;public P(double x,double z){this.x=x;this.z=z;}public static P operator+(P a,P b)=>new P(a.x+b.x,a.z+b.z);public static P operator-(P a,P b)=>new P(a.x-b.x,a.z-b.z);public static P operator*(P a,double f)=>new P(a.x*f,a.z*f);public double Length=>Math.Sqrt(x*x+z*z);public P Unit=>Length>1e-10?this*(1/Length):new P();}
 public static class Grid
 {
  public const int N=11,Count=121;public static P Pos(int c)=>new P(c%N-5,c/N-5);
  public static int Cell(P p)=>Math.Max(0,Math.Min(10,(int)Math.Round(p.z+5)))*N+Math.Max(0,Math.Min(10,(int)Math.Round(p.x+5)));
  public static List<int> Neighbors(int c){var a=new List<int>();int x=c%N,z=c/N;if(x>0)a.Add(c-1);if(x<10)a.Add(c+1);if(z>0)a.Add(c-N);if(z<10)a.Add(c+N);return a;}
  public static void Require(int job,P input,double setting=0){if(job<0||job>2||double.IsNaN(input.x)||double.IsInfinity(input.x)||double.IsNaN(input.z)||double.IsInfinity(input.z)||double.IsNaN(setting)||double.IsInfinity(setting))throw new ArgumentOutOfRangeException("Finite controls and application 0..2 are required");}
  public static double Sum(double[] a){double s=0;foreach(double x in a)s+=x;return s;}
  public static double Clamp(double a,double lo,double hi)=>Math.Max(lo,Math.Min(hi,a));
 }
 // Closed-boundary teaching transport. Bed + suspended sediment is conserved by the reference.
 public sealed class Soil
 {
  public double[] h=new double[Grid.Count],water=new double[Grid.Count],sediment=new double[Grid.Count];public int tick;public double InitialSolid;
  public Soil(int job,P brush,bool stress){Grid.Require(job,brush);for(int c=0;c<Grid.Count;c++){P p=Grid.Pos(c);h[c]=job==0?.2+2.5*Math.Exp(-((p-brush).Length*(p-brush).Length)/5):job==1?2.5-.17*(p.z+5)+.18*Math.Cos(p.x*1.3):.25;
    if(job==2){water[c]=1;sediment[c]=(stress?1.2:.4)*Math.Exp(-Math.Pow((p-brush).Length/2,2));}}InitialSolid=Solid;}
  public double Solid=>Grid.Sum(h)+Grid.Sum(sediment);public double Water=>Grid.Sum(water);public double Suspended=>Grid.Sum(sediment);
  public double MaxSlope{get{double v=0;for(int c=0;c<Grid.Count;c++)foreach(int n in Grid.Neighbors(c))v=Math.Max(v,Math.Abs(h[c]-h[n]));return v;}}
  public void Step(int job,double amount,P brush,bool wrong){Grid.Require(job,brush,amount);amount=Grid.Clamp(amount,.05,1);var dh=new double[Grid.Count];var dw=new double[Grid.Count];var ds=new double[Grid.Count];
   if(job==0){for(int c=0;c<Grid.Count;c++){int low=c;foreach(int n in Grid.Neighbors(c))if(h[n]<h[low])low=n;double move=Math.Min(h[c],Math.Max(0,h[c]-h[low]-.3)*.24*amount);dh[c]-=move;if(!wrong)dh[low]+=move;}}
   if(job==1){water[Grid.Cell(brush)]+=.6;for(int c=0;c<Grid.Count;c++){int low=c;foreach(int n in Grid.Neighbors(c))if(h[n]+water[n]<h[low]+water[low])low=n;
     if(low==c)continue;double flow=Math.Min(water[c]*.45,Math.Max(0,h[c]+water[c]-h[low]-water[low])*.2)*amount;
     double carry=water[c]>1e-10?sediment[c]*flow/water[c]:0;double erode=Math.Min(h[c],flow*.12);dh[c]-=erode;ds[c]+=erode-carry;if(!wrong)ds[low]+=carry;dw[c]-=flow;dw[low]+=flow;}}
   if(job==2){for(int c=0;c<Grid.Count;c++){double deposit=sediment[c]*.25*amount;ds[c]-=deposit;if(!wrong)dh[c]+=deposit;}}
   for(int c=0;c<Grid.Count;c++){h[c]+=dh[c];water[c]+=dw[c];sediment[c]+=ds[c];if(h[c]<-1e-9||water[c]<-1e-9||sediment[c]<-1e-9)throw new Exception("Negative transported quantity");}tick++;
  }
 }
 public sealed class RoadResult{public List<int[]> paths=new List<int[]>();public double cost;public int components,illegal,steps;public bool found;}
 public static class Roads
 {
  public static double Height(int c){P p=Grid.Pos(c);return 1.7*Math.Exp(-p.x*p.x/1.8)*(1-.82*Math.Exp(-Math.Pow((p.z+3)/1.5,2)))+.05*(p.z+5);}
  public static int[] Path(int start,int end,double weight,double grade,bool enforce){var d=new double[121];var prev=new int[121];var done=new bool[121];for(int i=0;i<121;i++){d[i]=double.PositiveInfinity;prev[i]=-1;}d[start]=0;
   for(int iter=0;iter<121;iter++){int a=-1;for(int i=0;i<121;i++)if(!done[i]&&(a<0||d[i]<d[a]))a=i;if(a<0||double.IsInfinity(d[a]))break;done[a]=true;if(a==end)break;
    foreach(int b in Grid.Neighbors(a)){double slope=Math.Abs(Height(a)-Height(b));if(enforce&&slope>grade)continue;double cost=1+weight*slope;if(d[a]+cost<d[b]){d[b]=d[a]+cost;prev[b]=a;}}}
   if(double.IsInfinity(d[end]))return new int[0];var list=new List<int>();for(int c=end;c!=-1;c=prev[c]){list.Add(c);if(c==start)break;}list.Reverse();return list.ToArray();}
  static int[] Direct(int start,int end){var a=new List<int>{start};int c=start;while(c%11!=end%11){c+=c%11<end%11?1:-1;a.Add(c);}while(c/11!=end/11){c+=c/11<end/11?11:-11;a.Add(c);}return a.ToArray();}
  public static RoadResult Build(int job,P input,double setting,bool wrong,bool stress){Grid.Require(job,input,setting);var r=new RoadResult();int end=Grid.Cell(input),start=Grid.Cell(new P(-4,0));
   if(job!=1){int[] p=job==0&&wrong?Direct(start,end):Path(start,end,job==0?(wrong?0:setting*5):1,setting*(stress?.45:.8),job==2&&!wrong);r.paths.Add(p);r.found=p.Length>0;r.components=r.found?1:2;}
   else{int[] sites={12,14,106,108};int[] parent={0,1,2,3};Func<int,int> root=null;root=i=>parent[i]==i?i:parent[i]=root(parent[i]);
    if(wrong){for(int i=0;i<4;i++){int b=i^1;r.paths.Add(Path(sites[i],sites[b],setting*5,2,false));}r.components=2;}
    else{for(int edges=0;edges<3;edges++){int bi=-1,bj=-1;double best=double.PositiveInfinity;int[] bp=null;for(int i=0;i<4;i++)for(int j=i+1;j<4;j++)if(root(i)!=root(j)){int[] p=Path(sites[i],sites[j],setting*5,2,false);double c=Cost(p,setting*5);if(c<best){best=c;bi=i;bj=j;bp=p;}}parent[root(bi)]=root(bj);r.paths.Add(bp);}r.components=1;}r.found=true;}
   foreach(var p in r.paths){r.steps+=Math.Max(0,p.Length-1);r.cost+=Cost(p,job==0||job==1?setting*5:1);for(int i=1;i<p.Length;i++)if(Math.Abs(Height(p[i])-Height(p[i-1]))>setting*(stress?.45:.8))r.illegal++;}return r;
  }
  public static double Cost(int[] p,double w){double c=0;for(int i=1;i<p.Length;i++)c+=1+w*Math.Abs(Height(p[i])-Height(p[i-1]));return c;}
 }
 public struct Box{public double x,z,w,h;public Box(double x,double z,double w,double h){this.x=x;this.z=z;this.w=w;this.h=h;}public bool Touch(Box b,double gap)=>Math.Abs(x-b.x)<(w+b.w)/2+gap-1e-9&&Math.Abs(z-b.z)<(h+b.h)/2+gap-1e-9;public bool Fits=>Math.Abs(x)+w/2<=4.001&&Math.Abs(z)+h/2<=3.001;}
 public sealed class LayoutResult{public Box[] boxes;public bool found;public int conflicts;public double displacement;}
 public static class Layouts
 {
  public static Box Obstacle(int job,bool stress)=>job==0?new Box(0,-2.4,stress?5:2.2,1.2):job==1?new Box(0,0,stress?4:2,2):new Box(0,2.5,8,1);
  public static LayoutResult Solve(int job,P input,double gap,bool wrong,bool stress){Grid.Require(job,input,gap);gap=Grid.Clamp(gap,0,1);Box obstacle=Obstacle(job,stress);Box[] dims=job==0?new[]{new Box(input.x,input.z,2,1),new Box(0,0,1,2),new Box(0,0,1.4,1.4)}:job==1?new[]{new Box(input.x,input.z,2,1),new Box(0,0,2,1),new Box(0,0,2,1)}:new[]{new Box(input.x,input.z,2.5,1.2),new Box(0,0,2.5,1.2),new Box(0,0,1.5,2)};
   var r=new LayoutResult{boxes=new Box[3]};var candidates=new List<Box>[3];
   for(int i=0;i<3;i++){candidates[i]=new List<Box>();for(int z=-2;z<=2;z++)for(int x=-3;x<=3;x++){var b=new Box(x,z,dims[i].w,dims[i].h);if(b.Fits&&(wrong||!b.Touch(obstacle,gap)))candidates[i].Add(b);}int n=i;candidates[i].Sort((a,b)=>Score(a,dims[n],n).CompareTo(Score(b,dims[n],n)));}
   if(wrong){for(int i=0;i<3;i++)r.boxes[i]=candidates[i][0];r.found=true;}
   else{Func<int,bool> place=null;place=i=>{if(i==3)return true;foreach(var b in candidates[i]){bool clear=true;for(int j=0;j<i;j++)if(b.Touch(r.boxes[j],gap)){clear=false;break;}if(!clear)continue;r.boxes[i]=b;if(place(i+1))return true;}return false;};r.found=place(0);}
   if(!r.found){r.boxes=new Box[0];return r;}for(int i=0;i<3;i++){if(!r.boxes[i].Fits||r.boxes[i].Touch(obstacle,gap))r.conflicts++;for(int j=0;j<i;j++)if(r.boxes[i].Touch(r.boxes[j],gap))r.conflicts++;r.displacement+=Score(r.boxes[i],dims[i],i);}return r;
  }
  static double Score(Box b,Box desired,int i){double x=desired.x,z=desired.z;return (b.x-x)*(b.x-x)+(b.z-z)*(b.z-z)+i*.001*(b.x+4);}
 }
 public sealed class GrowthResult{public List<P> starts=new List<P>(),ends=new List<P>(),plants=new List<P>();public int rejected,violations;public double maxLength;}
 public static class Plants
 {
  static P Rock=new P(0,.3);public static double RockRadius(bool stress)=>stress?1.25:.8;
  public static GrowthResult Build(int job,P input,double setting,bool wrong,bool stress){Grid.Require(job,input,setting);var r=new GrowthResult();var rng=new Random(stress?120:84);
   if(job==0){int max=stress?7:5;Action<P,double,double,int> branch=null;branch=(p,angle,len,depth)=>{if(depth==0||r.ends.Count>=(wrong?255:63))return;P end=p+new P(Math.Cos(angle),Math.Sin(angle))*len;r.starts.Add(p);r.ends.Add(end);r.maxLength=Math.Max(r.maxLength,(end-input).Length);double spread=(.25+setting*.7);branch(end,angle-spread,len*.7,depth-1);branch(end,angle+spread,len*.7,depth-1);};branch(input,Math.PI/2,1.5,max);if(r.ends.Count>63)r.violations=r.ends.Count-63;}
   if(job==1){double spacing=.6+setting*1.8;for(int i=0;i<(stress?70:35);i++){P p=new P(-3.5+7*rng.NextDouble(),-2+4*rng.NextDouble());if((p-input).Length<.7)continue;bool clear=true;foreach(P q in r.plants)if((p-q).Length<spacing)clear=false;if(!clear&&!wrong){r.rejected++;continue;}r.plants.Add(p);}for(int i=0;i<r.plants.Count;i++)for(int j=0;j<i;j++)if((r.plants[i]-r.plants[j]).Length<spacing)r.violations++;}
   if(job==2){P p=new P(-3,-2),goal=input;for(int i=0;i<35&&(goal-p).Length>.1;i++){P dir=(goal-p).Unit;P end=p+dir*.22;double radius=RockRadius(stress)+setting*.5;if(!wrong&&SegmentGap(p,end,Rock)<radius){bool got=false;foreach(double a in new[]{.6,-.6,1.1,-1.1,1.57,-1.57}){P d=new P(dir.x*Math.Cos(a)-dir.z*Math.Sin(a),dir.x*Math.Sin(a)+dir.z*Math.Cos(a));P e=p+d*.22;if(SegmentGap(p,e,Rock)>=radius){end=e;got=true;break;}}if(!got){r.rejected++;break;}}
     if(SegmentGap(p,end,Rock)<radius-1e-8)r.violations++;r.starts.Add(p);r.ends.Add(end);p=end;}}
   return r;
  }
  public static double SegmentGap(P a,P b,P p){P d=b-a;double n=d.x*d.x+d.z*d.z,t=n<1e-12?0:Grid.Clamp(((p-a).x*d.x+(p-a).z*d.z)/n,0,1);return (p-(a+d*t)).Length;}
 }
 public sealed class TileResult{public bool[] on;public int[] mask;public int mismatches,cornerErrors;}
 public static class Tiles
 {
  static int[] delta={11,1,-11,-1};public static bool Adj(int a,int b,int dir)=>b>=0&&b<121&&(dir%2==0||a/11==b/11);
  public static TileResult Build(int job,P input,bool wrong,bool stress){Grid.Require(job,input);var r=new TileResult{on=new bool[121],mask=new int[121]};
   for(int c=0;c<121;c++){P p=Grid.Pos(c);r.on[c]=job==0?(Math.Abs(p.x)<=2&&Math.Abs(p.z)<=2&&!(p.x>0&&p.z>0)):job==1?(p.Length<3.5&&!(p.x>1&&p.z>0)):(p.z==0&&Math.Abs(p.x)<4||p.x==0&&Math.Abs(p.z)<4);}
   int edit=Grid.Cell(input);r.on[edit]=!r.on[edit];if(stress)for(int i=0;i<11;i++)r.on[i*11]=true;
   for(int c=0;c<121;c++){if(!r.on[c])continue;for(int d=0;d<4;d++){int n=c+delta[d];if(Adj(c,n,d)&&r.on[n])r.mask[c]|=1<<d;}if(wrong)r.mask[c]=job==2?5:0;
    if(job==1){for(int d=0;d<4;d++){int e=(d+1)%4;int n=c+delta[d]+delta[e];bool diag=n>=0&&n<121&&Math.Abs(n%11-c%11)==1&&r.on[n];bool good=(r.mask[c]&(1<<d))!=0&&(r.mask[c]&(1<<e))!=0&&diag;if(wrong?diag:good)r.mask[c]|=1<<(d+4);if((r.mask[c]&(1<<(d+4)))!=0&&!good)r.cornerErrors++;}}}
   for(int c=0;c<121;c++)if(r.on[c])for(int d=0;d<4;d++){int n=c+delta[d];bool expected=Adj(c,n,d)&&r.on[n],actual=(r.mask[c]&(1<<d))!=0;if(actual!=expected)r.mismatches++;}return r;
  }
 }
}
