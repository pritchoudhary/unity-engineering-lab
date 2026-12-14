using System;
using System.Collections.Generic;
namespace EngineeringLab.Geometry
{
 public struct V {public double x,y;public V(double x,double y){this.x=x;this.y=y;}public static V operator +(V a,V b)=>new V(a.x+b.x,a.y+b.y);public static V operator -(V a,V b)=>new V(a.x-b.x,a.y-b.y);public static V operator *(V a,double b)=>new V(a.x*b,a.y*b);public double Length=>Math.Sqrt(x*x+y*y);public V Unit=>Length<1e-10?new V():this*(1/Length);public static double Dot(V a,V b)=>a.x*b.x+a.y*b.y;public static double Cross(V a,V b)=>a.x*b.y-a.y*b.x;}
 public static class Queries
 {
  public static V Nearest(V p,V a,V b){var d=b-a;double t=V.Dot(d,d)<1e-12?0:Math.Max(0,Math.Min(1,V.Dot(p-a,d)/V.Dot(d,d)));return a+d*t;}
  public static bool Cone(V p,V eye,V forward,double range,double halfAngle){var d=p-eye;return d.Length<=range+1e-10&&(d.Length<1e-10||V.Dot(d.Unit,forward.Unit)>=Math.Cos(halfAngle*Math.PI/180)-1e-10);}
  public static double Sweep(V from,V to,V center,double radius){var d=to-from;var m=from-center;double a=V.Dot(d,d),c=V.Dot(m,m)-radius*radius;if(c<=0)return 0;if(a<1e-12)return -1;double b=V.Dot(m,d),disc=b*b-a*c;if(disc<0)return -1;double t=(-b-Math.Sqrt(disc))/a;return t>=0&&t<=1?t:-1;}
 }
 public static class Polygons
 {
  public static double Area(IList<V> p){double a=0;for(int i=0;i<p.Count;i++)a+=V.Cross(p[i],p[(i+1)%p.Count]);return a*.5;}
  public static List<V> Hull(IList<V> points){var p=new List<V>(points);p.Sort((a,b)=>a.x!=b.x?a.x.CompareTo(b.x):a.y.CompareTo(b.y));for(int i=p.Count-1;i>0;i--)if((p[i]-p[i-1]).Length<1e-9)p.RemoveAt(i);if(p.Count<=2)return p;var h=new List<V>();foreach(var v in p){while(h.Count>=2&&V.Cross(h[h.Count-1]-h[h.Count-2],v-h[h.Count-1])<=1e-10)h.RemoveAt(h.Count-1);h.Add(v);}int lower=h.Count;for(int i=p.Count-2;i>=0;i--){while(h.Count>lower&&V.Cross(h[h.Count-1]-h[h.Count-2],p[i]-h[h.Count-1])<=1e-10)h.RemoveAt(h.Count-1);h.Add(p[i]);}h.RemoveAt(h.Count-1);return h;}
  public static List<V> Box(IList<V> points,bool oriented){var hull=Hull(points);if(hull.Count==0)return new List<V>();double best=double.MaxValue;List<V> result=null;int count=oriented&&hull.Count>1?hull.Count:1;for(int i=0;i<count;i++){V u=oriented?(hull[(i+1)%hull.Count]-hull[i]).Unit:new V(1,0);if(u.Length<.5)u=new V(1,0);var v=new V(-u.y,u.x);double lo=double.MaxValue,hi=-lo,bottom=lo,top=-lo;foreach(var p in hull){double x=V.Dot(p,u),y=V.Dot(p,v);lo=Math.Min(lo,x);hi=Math.Max(hi,x);bottom=Math.Min(bottom,y);top=Math.Max(top,y);}double area=(hi-lo)*(top-bottom);if(area<best){best=area;result=new List<V>{u*lo+v*bottom,u*hi+v*bottom,u*hi+v*top,u*lo+v*top};}}return result;}
  public static bool Contains(IList<V> poly,V p){bool inside=false;for(int i=0,j=poly.Count-1;i<poly.Count;j=i++){var a=poly[i];var b=poly[j];if((Queries.Nearest(p,a,b)-p).Length<1e-8)return true;if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;}return inside;}
  public static bool Intersects(IList<V> a,IList<V> b){if(a.Count<3||b.Count<3)return false;foreach(var poly in new[]{a,b})for(int i=0;i<poly.Count;i++){var e=poly[(i+1)%poly.Count]-poly[i];var axis=new V(-e.y,e.x);if(axis.Length<1e-10)continue;double al=double.MaxValue,ah=-al,bl=al,bh=-al;foreach(var p in a){double d=V.Dot(p,axis);al=Math.Min(al,d);ah=Math.Max(ah,d);}foreach(var p in b){double d=V.Dot(p,axis);bl=Math.Min(bl,d);bh=Math.Max(bh,d);}if(ah<bl-1e-10||bh<al-1e-10)return false;}return true;}
  static bool Triangle(V p,V a,V b,V c){return V.Cross(b-a,p-a)>=-1e-9&&V.Cross(c-b,p-b)>=-1e-9&&V.Cross(a-c,p-c)>=-1e-9;}
  static bool Crossing(V a,V b,V c,V d){double p=V.Cross(b-a,c-a),q=V.Cross(b-a,d-a),r=V.Cross(d-c,a-c),s=V.Cross(d-c,b-c);if(p*q<-1e-12&&r*s<-1e-12)return true;return Math.Abs(p)<1e-9&&(Queries.Nearest(c,a,b)-c).Length<1e-8||Math.Abs(q)<1e-9&&(Queries.Nearest(d,a,b)-d).Length<1e-8||Math.Abs(r)<1e-9&&(Queries.Nearest(a,c,d)-a).Length<1e-8||Math.Abs(s)<1e-9&&(Queries.Nearest(b,c,d)-b).Length<1e-8;}
  public static bool Simple(IList<V> p){if(p.Count<3||Math.Abs(Area(p))<1e-9)return false;for(int i=0;i<p.Count;i++){if((p[i]-p[(i+1)%p.Count]).Length<1e-8)return false;for(int j=i+1;j<p.Count;j++){if(j==i+1||i==0&&j==p.Count-1)continue;if(Crossing(p[i],p[(i+1)%p.Count],p[j],p[(j+1)%p.Count]))return false;}}return true;}
  public static int[] Triangulate(IList<V> p){if(!Simple(p))return new int[0];var ring=new List<int>();for(int i=0;i<p.Count;i++)ring.Add(Area(p)>0?i:p.Count-1-i);var tris=new List<int>();int guard=p.Count*p.Count;while(ring.Count>3&&guard-->0){bool found=false;for(int i=0;i<ring.Count;i++){int a=ring[(i+ring.Count-1)%ring.Count],b=ring[i],c=ring[(i+1)%ring.Count];if(V.Cross(p[b]-p[a],p[c]-p[b])<=1e-10)continue;bool occupied=false;foreach(int j in ring)if(j!=a&&j!=b&&j!=c&&Triangle(p[j],p[a],p[b],p[c])){occupied=true;break;}if(occupied)continue;tris.AddRange(new[]{a,b,c});ring.RemoveAt(i);found=true;break;}if(!found)return new int[0];}if(ring.Count==3)tris.AddRange(ring);return tris.ToArray();}
  public static int[] Fan(int n){var t=new List<int>();for(int i=1;i<n-1;i++)t.AddRange(new[]{0,i,i+1});return t.ToArray();}
  public static double TriangleArea(IList<V> p,int[] t){double a=0;for(int i=0;i<t.Length;i+=3)a+=Math.Abs(V.Cross(p[t[i+1]]-p[t[i]],p[t[i+2]]-p[t[i]]))*.5;return a;}
  public static bool MeshContains(IList<V> p,int[] t,V v){for(int i=0;i<t.Length;i+=3){var a=p[t[i]];var b=p[t[i+1]];var c=p[t[i+2]];if(V.Cross(b-a,c-a)<0){var swap=b;b=c;c=swap;}if(Triangle(v,a,b,c))return true;}return false;}
 }
 public static class Deform
 {
  // Rest-coordinate evaluation: repeated evaluation never accumulates displacement.
  public static double Dent(V p,V hit,double radius,double strength,bool pinned){if(pinned&&(Math.Abs(p.x)>=3.99||Math.Abs(p.y)>=2.99))return 0;double r=(p-hit).Length/radius;if(r>=1)return 0;return -strength*Math.Pow(1-r*r,2);}
  public static V Bend(V p,double curvature){if(Math.Abs(curvature)<1e-8)return p;double a=p.y*curvature;return new V(p.x+(1-Math.Cos(a))/curvature,Math.Sin(a)/curvature);}
  public static double Sculpt(V p,V hit,double radius,double strength){double r=(p-hit).Length/radius;return r>=1?0:strength*(1-r)*(1-r)*(1+2*r);}
 }
 public static class DistanceField
 {
  public static double Circle(V p,V c,double r)=>(p-c).Length-r;
  public static double Box(V p,V c,V half){var q=new V(Math.Abs(p.x-c.x)-half.x,Math.Abs(p.y-c.y)-half.y);return new V(Math.Max(q.x,0),Math.Max(q.y,0)).Length+Math.Min(Math.Max(q.x,q.y),0);}
  public static double Union(double a,double b,double k){if(k<1e-9)return Math.Min(a,b);double h=Math.Max(0,Math.Min(1,.5+.5*(b-a)/k));return b*(1-h)+a*h-k*h*(1-h);}
  public static double Sample(V p,V center,double blend,int job){double a=Circle(p,center,1.25),b=Box(p,new V(1.1,0),new V(1.35,.95));return job==0?Union(a,b,blend):Math.Min(a,b);}
  public static double Part(V p,V center,double width,int job,bool failure){double d=Sample(p,center,job==0&&!failure?width:0,job);return job==0?Math.Max(d,-Circle(p,center,.5)):failure?d-width:Math.Abs(d)-width;}
  public static V Gradient(V p,V center,double blend,int job){const double e=.0001;return new V(Sample(p+new V(e,0),center,blend,job)-Sample(p-new V(e,0),center,blend,job),Sample(p+new V(0,e),center,blend,job)-Sample(p-new V(0,e),center,blend,job))*(1/(2*e));}
  public static V Avoid(V p,V desired,V center,double clearance,double step,bool repair){var next=p+desired.Unit*step;if(!repair)return next;double d=Sample(next,center,0,1);if(d<clearance){var g=Gradient(next,center,0,1).Unit;if(g.Length<.5)g=new V(0,1);next+=g*(clearance-d);}return next;}
 }
}
