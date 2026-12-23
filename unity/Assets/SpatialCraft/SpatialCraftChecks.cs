using System;
using System.Collections.Generic;
using EngineeringLab.Geometry;

namespace EngineeringLab.SpatialCraft
{
    public static class SpatialCraftChecks
    {
        static int count;
        static void Check(bool ok,string why){count++;if(!ok)throw new Exception("SPATIAL_MODEL #"+count+" "+why);}
        public static int Run()
        {
            count=0;
            for(int job=0;job<3;job++)foreach(bool stress in new[]{false,true})foreach(double size in new[]{.25,.6,1,1.6,2.4})
            {
                var source=SurfaceModel.Fixture(job,stress);foreach(bool keep in new[]{false,true})
                {
                    var mesh=SurfaceModel.Cluster(source,size,keep);Check(mesh.Faces<=source.Faces,"reduction never invents source faces");
                    foreach(int index in mesh.triangles)Check(index>=0&&index<mesh.vertices.Count,"valid reduced indices");
                    for(int i=0;i<mesh.triangles.Count;i+=3)Check(P3.Cross(mesh.vertices[mesh.triangles[i+1]]-mesh.vertices[mesh.triangles[i]],mesh.vertices[mesh.triangles[i+2]]-mesh.vertices[mesh.triangles[i]]).Length>1e-10,"no degenerate triangle");
                    if(keep)Check(mesh.protectedMovement<1e-10,"protected samples retain their exact coordinates");
                    Check(!double.IsNaN(SurfaceModel.SampledError(source,mesh)),"error is defined, Infinity explicitly means missing surface");
                }
            }
            for(int j=0;j<2;j++){var source=SurfaceModel.Fixture(j);var naive=SurfaceModel.Cluster(source,1.6,false);var guarded=SurfaceModel.Cluster(source,1.6,true);Check(naive.Faces<guarded.Faces,"preserving detail can cost triangles");Check(SurfaceModel.SampledError(source,guarded)<SurfaceModel.SampledError(source,naive),"prepared protected result lowers sampled error");Check(naive.protectedMovement>.1,"prepared shortcut moves critical features");}
            var gate=SurfaceModel.Fixture(2);Check(SurfaceModel.LaneClear(gate,.28),"original gate permits the courier");Check(!SurfaceModel.LaneClear(SurfaceModel.Cluster(gate,1.6,false),.28),"coarse proxy closes gate");Check(SurfaceModel.LaneClear(SurfaceModel.Cluster(gate,1.6,true),.28),"protected opening remains clear");
            var plane=new SurfaceData();plane.Add(new P3(0,0,0));plane.Add(new P3(1,0,0));plane.Add(new P3(0,0,1));plane.triangles.AddRange(new[]{0,1,2});Check(Math.Abs(SurfaceModel.Gap(plane,new P3(.2,2,.2))-2)<1e-10,"analytical point/triangle distance");Check((SurfaceModel.Closest(new P3(2,0,0),new P3(),new P3(1,0,0),new P3(0,0,1))-new P3(1,0,0)).Length<1e-10,"closest vertex outside triangle");
            var fixedSites=PartitionModel.Fixture();var fixedResult=PartitionModel.Build(fixedSites);Check(PartitionModel.Components(8,PartitionModel.NearestTwo(fixedSites))==2,"nearest-two network misses the inter-cluster link");Check(PartitionModel.Components(8,fixedResult.edges)==1,"Delaunay candidate network connects the fixture");Check(PartitionModel.WrongSamples(fixedSites)>50,"x-only shortcut misassigns map samples");
            var random=new Random(4170);
            for(int trial=0;trial<24;trial++)
            {
                var sites=new List<V>();for(int i=0;i<8;i++)sites.Add(new V(-4.5+9*random.NextDouble(),-3+6*random.NextDouble()));
                var result=PartitionModel.Build(sites);Check(result.valid&&result.reason=="","general-position fixture accepted");double area=0;
                for(int i=0;i<sites.Count;i++)
                {
                    var cell=result.cells[i];area+=Math.Abs(Polygons.Area(cell));Check(Polygons.Contains(cell,sites[i]),"site lies in its own cell");
                    foreach(var p in cell)for(int k=0;k<sites.Count;k++)Check((p-sites[i]).Length<=(p-sites[k]).Length+1e-7,"clipped cell obeys every bisector");
                }
                Check(Math.Abs(area-70)<1e-7,"partition exactly covers the bounded rectangle by area");
                Check(Math.Abs(Polygons.TriangleArea(sites,result.triangles.ToArray())-Math.Abs(Polygons.Area(Polygons.Hull(sites))))<1e-7,"Delaunay triangles cover convex hull");
                Check(PartitionModel.Components(8,result.edges)==1,"general-position triangulation is connected");
                for(int i=0;i<result.triangles.Count;i+=3)
                {
                    V a=sites[result.triangles[i]],b=sites[result.triangles[i+1]],c=sites[result.triangles[i+2]],centre;double radius;
                    PartitionModel.Circumcircle(a,b,c,out centre,out radius);Check(V.Cross(b-a,c-a)>0,"consistent triangle winding");
                    foreach(var p in sites)Check(V.Dot(p-centre,p-centre)>=radius-1e-6,"empty circumcircle");
                    V probe=(a+b+c)*(1.0/3),weights;double value;int triangle;Check(PartitionModel.Estimate(sites,result,probe,out value,out weights,out triangle),"interior interpolation exists");Check(Math.Abs(value-PartitionModel.Temperature(probe))<1e-9,"barycentric interpolation recovers authored affine field");Check(weights.x>=0&&weights.y>=0&&weights.x+weights.y<=1+1e-9,"convex interpolation weights");
                }
            }
            var duplicate=PartitionModel.Fixture();duplicate[1]=duplicate[0];Check(!PartitionModel.Build(duplicate).valid,"duplicate station rejected");
            var line=new List<V>{new V(-2,0),new V(0,0),new V(2,0)};Check(PartitionModel.Build(line).triangles.Count==0,"collinear stations do not invent a surface");
            var square=new List<V>{new V(-1,-1),new V(1,-1),new V(1,1),new V(-1,1)};var tie=PartitionModel.Build(square);Check(tie.cells.Count==4&&tie.triangles.Count==0&&tie.reason.Contains("Cocircular"),"cocircular ambiguity explicit; cells still work");
            V w;double v;int t;Check(!PartitionModel.Estimate(fixedSites,fixedResult,new V(4.9,3.4),out v,out w,out t),"outside-hull estimate unavailable");
            return count;
        }
    }
}
