using System;
namespace EngineeringLab.RopeCable {
 // Original deterministic planar PBD teaching solver; optional XPBD axial compliance.
 // No contacts, calibrated material data or validated tension estimate.
 public sealed class RopeNode { public double x,y,px,py,inv,vx,vy; public RopeNode(double x,double y,double inv){this.x=px=x;this.y=py=y;this.inv=inv;} }
 public sealed class RopeState {
  public int kind,passes,steps,integrator,solver; public double compliance;public double[] lambdas=new double[16]; public double slack,load,anchorX,rest; public bool support; public RopeNode[] nodes;
 }
 public struct RopeEvidence { public double residual,extension,compliantResidual,length,minY,cargoY,clearance,sag,time; }
 public static class RopeModel {
  public const int Segments=16; public const double Dt=1.0/120;
  public static RopeState Create(int kind=0,int passes=8,double slack=1.12,double load=3,bool support=true,double anchorX=0,int integrator=0,int solver=0,double compliance=.00001){
   if(kind<0||kind>2)throw new ArgumentOutOfRangeException("kind");
   var s=new RopeState{integrator=integrator==1?1:0,solver=solver==1?1:0,compliance=Math.Max(0,Math.Min(.001,compliance)),kind=kind,passes=Math.Max(1,Math.Min(32,passes)),slack=Math.Max(1,Math.Min(1.5,slack)),load=Math.Max(.5,Math.Min(8,load)),support=support,anchorX=Math.Max(-3,Math.Min(3,anchorX)),nodes=new RopeNode[17]};
   for(int i=0;i<=Segments;i++){double t=(double)i/Segments,x=kind==0?s.anchorX+Math.Sin(t*Math.PI)*.12:-4+8*t,y=kind==0?4.3-3.3*t:kind==2?2.8-Math.Sin(t*Math.PI)*.55:3.5-Math.Sin(t*Math.PI)*.5;
    bool pin=i==0||(kind!=0&&i==Segments)||(kind==1&&support&&i==Segments/2);double mass=(kind==0&&i==Segments)||(kind==2&&i==Segments/2)?s.load:.2;s.nodes[i]=new RopeNode(x,y,pin?0:1/mass);
   }if(kind==1&&support)s.nodes[8].y=s.nodes[8].py=3.65;s.rest=(kind==0?3.3:8)*s.slack/Segments;return s;
  }
  public static void Step(RopeState s,int count=1){for(int tick=0;tick<count;tick++){
   Array.Clear(s.lambdas,0,Segments);
   foreach(var p in s.nodes)if(p.inv!=0){if(s.integrator==1){p.px=p.x;p.py=p.y;p.vx*=.995;p.vy=p.vy*.995-9.81*Dt;p.x+=p.vx*Dt;p.y+=p.vy*Dt;continue;}double vx=(p.x-p.px)*.995,vy=(p.y-p.py)*.995;p.px=p.x;p.py=p.y;p.x+=vx;p.y+=vy-9.81*Dt*Dt;}
   for(int pass=0;pass<s.passes;pass++)for(int j=0;j<Segments;j++){int i=pass%2==1?Segments-1-j:j;if(s.solver==1){s.lambdas[i]=Project(s.nodes[i],s.nodes[i+1],s.rest,s.compliance,s.lambdas[i]);continue;}var a=s.nodes[i];var b=s.nodes[i+1];double dx=b.x-a.x,dy=b.y-a.y,d=Math.Sqrt(dx*dx+dy*dy),w=a.inv+b.inv;if(d<1e-10||w==0)continue;double c=(d-s.rest)/(d*w);a.x+=dx*c*a.inv;a.y+=dy*c*a.inv;b.x-=dx*c*b.inv;b.y-=dy*c*b.inv;}
   if(s.integrator==1)foreach(var p in s.nodes)if(p.inv!=0){p.vx=(p.x-p.px)/Dt;p.vy=(p.y-p.py)/Dt;}
   s.steps++;
  }}
  public static void Kick(RopeState s){for(int i=1;i<s.nodes.Length;i++){var p=s.nodes[i];if(p.inv!=0){double impulse=Math.Sin((double)i/Segments*Math.PI)*2.5;p.px-=impulse*Dt;if(s.integrator==1)p.vx+=impulse;}}}
  public static void MoveAnchor(RopeState s,double x){if(s.kind!=0)return;s.anchorX=Math.Max(-3,Math.Min(3,x));s.nodes[0].x=s.nodes[0].px=s.anchorX;}
  public static RopeEvidence Measure(RopeState s){var m=new RopeEvidence{minY=double.PositiveInfinity,time=s.steps*Dt};for(int i=0;i<s.nodes.Length;i++){var p=s.nodes[i];m.minY=Math.Min(m.minY,p.y);if(i>0){var a=s.nodes[i-1];double d=Math.Sqrt((p.x-a.x)*(p.x-a.x)+(p.y-a.y)*(p.y-a.y));m.length+=d;m.extension=Math.Max(m.extension,(d-s.rest)/s.rest);m.compliantResidual=Math.Max(m.compliantResidual,Math.Abs(d-s.rest+s.compliance/(Dt*Dt)*s.lambdas[i-1])/s.rest);m.residual=Math.Max(m.residual,Math.Abs(d-s.rest)/s.rest);}}if(s.solver==0)m.compliantResidual=m.residual;m.cargoY=s.nodes[s.kind==0?Segments:Segments/2].y;m.clearance=s.kind==0?m.cargoY-.8:s.kind==2?m.minY-.75:m.minY-1.75;m.sag=(s.kind==2?2.8:3.5)-m.minY;return m;}
  // XPBD Eq18; per-link compliance m/N, multipliers reset once per substep.
  public static double Project(RopeNode a,RopeNode b,double rest,double compliance,double lambda=0){double dx=b.x-a.x,dy=b.y-a.y,d=Math.Sqrt(dx*dx+dy*dy),w=a.inv+b.inv;if(d<1e-10||w==0)return lambda;double alpha=compliance/(Dt*Dt),dl=(-(d-rest)-alpha*lambda)/(w+alpha),nx=dx/d,ny=dy/d;a.x-=nx*a.inv*dl;a.y-=ny*a.inv*dl;b.x+=nx*b.inv*dl;b.y+=ny*b.inv*dl;return lambda+dl;}
  public static double NodeGap(RopeState a,RopeState b){double result=0;for(int i=0;i<a.nodes.Length;i++){double x=a.nodes[i].x-b.nodes[i].x,y=a.nodes[i].y-b.nodes[i].y;result=Math.Max(result,Math.Sqrt(x*x+y*y));}return result;}

 }
}
