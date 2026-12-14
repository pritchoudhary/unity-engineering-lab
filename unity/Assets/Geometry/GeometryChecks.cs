using System;
using System.Collections.Generic;
namespace EngineeringLab.Geometry
{
 public static class GeometryChecks
 {
  public static int Run(){int n=0;Action<bool,string> c=(ok,why)=>{n++;if(!ok)throw new Exception("GEOMETRY_MODEL "+why+" #"+n);};Action<double,double> near=(a,b)=>c(Math.Abs(a-b)<1e-6,"numeric "+a+" / "+b);
   c(Queries.Cone(new V(2,0),new V(),new V(1,0),3,30),"cone forward");c(!Queries.Cone(new V(0,2),new V(),new V(1,0),3,30),"cone angle");c(!Queries.Cone(new V(4,0),new V(),new V(1,0),3,30),"cone range");near(Queries.Sweep(new V(-4,0),new V(4,0),new V(),1),.375);near(Queries.Sweep(new V(0,0),new V(),new V(),1),0);near(Queries.Sweep(new V(-4,2),new V(4,2),new V(),1),-1);near(Queries.Sweep(new V(-4,1),new V(4,1),new V(),1),.5);near(Queries.Nearest(new V(5,3),new V(),new V(2,0)).x,2);
   var concave=new List<V>{new V(-3,-2),new V(3,-2),new V(3,2),new V(1,2),new V(1,0),new V(-1,0),new V(-1,2),new V(-3,2)};var tri=Polygons.Triangulate(concave);c(tri.Length==18,"n minus two triangles");near(Polygons.TriangleArea(concave,tri),20);c(!Polygons.MeshContains(concave,tri,new V(0,1)),"notch outside");c(Polygons.MeshContains(concave,tri,new V(2,1)),"wing inside");c(Polygons.TriangleArea(concave,Polygons.Fan(concave.Count))>20,"fan overlaps notch");concave.Reverse();near(Polygons.TriangleArea(concave,Polygons.Triangulate(concave)),20);
   c(Polygons.Triangulate(new[]{new V(0,0),new V(2,2),new V(0,2),new V(2,0)}).Length==0,"reject crossing");c(Polygons.Triangulate(new[]{new V(0,0),new V(1,0),new V(1,0),new V(0,1)}).Length==0,"reject duplicates");
   var rng=new Random(2048);for(int r=0;r<100;r++){var points=new List<V>();for(int i=0;i<20;i++)points.Add(new V(rng.NextDouble()*8-4,rng.NextDouble()*6-3));var hull=Polygons.Hull(points);c(hull.Count>=3,"hull exists");foreach(var p in points)c(Polygons.Contains(hull,p),"hull encloses inputs");var box=Polygons.Box(points,true);c(Math.Abs(Polygons.Area(box))<=Math.Abs(Polygons.Area(Polygons.Box(points,false)))+1e-7,"oriented no worse");foreach(var p in points)c(Polygons.Contains(box,p),"box encloses inputs");var t=Polygons.Triangulate(hull);c(t.Length==(hull.Count-2)*3,"hull triangle count");near(Polygons.TriangleArea(hull,t),Math.Abs(Polygons.Area(hull)));foreach(int i in t)c(i>=0&&i<hull.Count,"triangle index");
    V center=new V(rng.NextDouble()*2,rng.NextDouble()*2);double rad=1+rng.NextDouble();V a=new V(-5,center.y),b=new V(5,center.y);near(Queries.Sweep(a,b,center,rad),(center.x-rad+5)/10);near(Deform.Dent(new V(4,0),new V(4,0),2,1,true),0);near(Deform.Dent(new V(0,0),new V(),2,1,true),-1);near(Deform.Sculpt(new V(3,3),new V(),2,1),0);
    V p0=new V(rng.NextDouble()*3,rng.NextDouble()*3);var bent=Deform.Bend(p0,0);near((bent-p0).Length,0);c(Math.Abs(Deform.Dent(p0,new V(),2,1,true))<=1,"dent bounded");
   }
   var aPoly=new[]{new V(-2,-1),new V(0,-1),new V(0,1),new V(-2,1)};var bPoly=new[]{new V(1,-1),new V(3,-1),new V(3,1),new V(1,1)};c(!Polygons.Intersects(aPoly,bPoly),"SAT separated");c(Polygons.Intersects(aPoly,aPoly),"SAT self");near(DistanceField.Circle(new V(3,0),new V(),1),2);near(DistanceField.Box(new V(),new V(),new V(2,1)),-1);near(DistanceField.Box(new V(5,5),new V(),new V(2,1)),5);near(DistanceField.Union(2,3,0),2);c(DistanceField.Union(0,0,1)<0,"smooth union expands junction");var g=DistanceField.Gradient(new V(-4,0),new V(-1,0),0,1);c(g.x<-.99&&Math.Abs(g.y)<1e-5,"outward gradient");
   V unsafeP=new V(-4,0),safeP=unsafeP;for(int i=0;i<50;i++){unsafeP=DistanceField.Avoid(unsafeP,new V(1,0),new V(-1,0),.35,.12,false);safeP=DistanceField.Avoid(safeP,new V(1,0),new V(-1,0),.35,.12,true);c(DistanceField.Sample(safeP,new V(-1,0),0,1)>=.35-1e-6,"clearance guard");}c(DistanceField.Sample(unsafeP,new V(-1,0),0,1)<0,"failure penetrates");
   c(DistanceField.Part(new V(-1.7,0),new V(-1.7,0),.9,0,false)>0,"adapter bore stays outside material");c(DistanceField.Part(new V(-2.5,0),new V(-1.7,0),.9,0,false)<0,"adapter collar contains material");c(DistanceField.Part(new V(-1.7,0),new V(-1.7,0),.25,2,false)>0,"hollow seal center outside");c(DistanceField.Part(new V(-1.7,0),new V(-1.7,0),.25,2,true)<0,"filled failure blocks seal opening");
   return n;
  }
 }
}
