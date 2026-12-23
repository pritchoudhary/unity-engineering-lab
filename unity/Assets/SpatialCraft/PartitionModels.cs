using System;
using System.Collections.Generic;
using EngineeringLab.Geometry;

namespace EngineeringLab.SpatialCraft
{
    public sealed class PartitionResult
    {
        public List<List<V>> cells=new List<List<V>>();
        public List<int> triangles=new List<int>();
        public HashSet<int> edges=new HashSet<int>();
        public bool valid=true;public string reason="";
    }
    public static class PartitionModel
    {
        public const double Width=5,Depth=3.5;
        public static List<V> Fixture()=>new List<V>{new V(-3.8,-1.3),new V(-2.5,-.8),new V(-3.4,1.6),new V(-2.3,1.3),new V(2.1,-1.6),new V(3.8,-.9),new V(3.6,1.3),new V(2,1.8)};
        public static int Edge(int a,int b)=>Math.Min(a,b)*100+Math.Max(a,b);
        static double Turn(V a,V b,V c)=>V.Cross(b-a,c-a);
        public static PartitionResult Build(IList<V> sites,bool shortcut=false)
        {
            var result=new PartitionResult();if(sites.Count<1||sites.Count>24)throw new ArgumentException("Use 1–24 sites");
            for(int i=0;i<sites.Count;i++){V p=sites[i];if(double.IsNaN(p.x)||double.IsNaN(p.y)||double.IsInfinity(p.x)||double.IsInfinity(p.y)||Math.Abs(p.x)>Width||Math.Abs(p.y)>Depth)throw new ArgumentException("Site outside bounded map");for(int j=0;j<i;j++)if((p-sites[j]).Length<1e-7){result.valid=false;result.reason="Duplicate stations: separate them before partitioning.";return result;}}
            for(int i=0;i<sites.Count;i++)
            {
                var cell=new List<V>{new V(-Width,-Depth),new V(Width,-Depth),new V(Width,Depth),new V(-Width,Depth)};
                for(int j=0;j<sites.Count&&cell.Count>0;j++)if(j!=i){V n=sites[j]-sites[i];if(shortcut)n.y=0;double limit=shortcut?(sites[j].x*sites[j].x-sites[i].x*sites[i].x)/2:(V.Dot(sites[j],sites[j])-V.Dot(sites[i],sites[i]))/2;if(n.Length<1e-12){if(j<i)cell.Clear();continue;}cell=Clip(cell,n,limit);}
                result.cells.Add(cell);
            }
            // Bounded exhaustive predicates make the small fixture inspectable, not production robust geometry.
            bool anyArea=false,ambiguous=false;
            for(int a=0;a<sites.Count;a++)for(int b=a+1;b<sites.Count;b++)for(int c=b+1;c<sites.Count;c++)
            {
                double cross=Turn(sites[a],sites[b],sites[c]);if(Math.Abs(cross)<1e-8)continue;anyArea=true;
                V centre;double radius;Circumcircle(sites[a],sites[b],sites[c],out centre,out radius);bool empty=true,tied=false;
                for(int k=0;k<sites.Count;k++)if(k!=a&&k!=b&&k!=c){double d=V.Dot(sites[k]-centre,sites[k]-centre)-radius;if(d< -1e-7){empty=false;break;}if(Math.Abs(d)<1e-7)tied=true;}
                if(empty&&tied){ambiguous=true;continue;}if(!empty)continue;
                if(cross>0)result.triangles.AddRange(new[]{a,b,c});else result.triangles.AddRange(new[]{a,c,b});
                result.edges.Add(Edge(a,b));result.edges.Add(Edge(b,c));result.edges.Add(Edge(c,a));
            }
            if(sites.Count>=3&&(!anyArea||ambiguous)){result.triangles.Clear();result.edges.Clear();result.reason=!anyArea?"Collinear stations: no 2D triangulation or interior estimate.":"Cocircular tie: Voronoi cells remain valid; move one station to choose a unique triangulation.";}
            return result;
        }
        static List<V> Clip(List<V> polygon,V normal,double limit)
        {
            var next=new List<V>();for(int i=0;i<polygon.Count;i++){V a=polygon[i],b=polygon[(i+1)%polygon.Count];double da=V.Dot(a,normal)-limit,db=V.Dot(b,normal)-limit;if(da<=1e-10)next.Add(a);if((da<0)!=(db<0))next.Add(a+(b-a)*(da/(da-db)));}return next;
        }
        public static void Circumcircle(V a,V b,V c,out V centre,out double radiusSquared)
        {
            V u=b-a,v=c-a;double den=2*V.Cross(u,v);if(Math.Abs(den)<1e-12){centre=new V();radiusSquared=double.PositiveInfinity;return;}double uu=V.Dot(u,u),vv=V.Dot(v,v);centre=a+new V((v.y*uu-u.y*vv)/den,(u.x*vv-v.x*uu)/den);radiusSquared=V.Dot(centre-a,centre-a);
        }
        public static int Owner(IList<V> sites,V point,bool shortcut=false)
        {int best=-1;double distance=double.PositiveInfinity;for(int i=0;i<sites.Count;i++){V d=point-sites[i];double value=d.x*d.x+(shortcut?0:d.y*d.y);if(value<distance){distance=value;best=i;}}return best;}
        public static HashSet<int> NearestTwo(IList<V> sites)
        {
            var edges=new HashSet<int>();for(int i=0;i<sites.Count;i++){var order=new List<int>();for(int j=0;j<sites.Count;j++)if(i!=j)order.Add(j);int current=i;order.Sort((a,b)=>{int c=(sites[a]-sites[current]).Length.CompareTo((sites[b]-sites[current]).Length);return c==0?a.CompareTo(b):c;});for(int k=0;k<Math.Min(2,order.Count);k++)edges.Add(Edge(i,order[k]));}return edges;
        }
        public static int Components(int count,HashSet<int> edges)
        {
            var seen=new bool[count];int components=0;for(int i=0;i<count;i++)if(!seen[i]){components++;var todo=new Queue<int>();todo.Enqueue(i);seen[i]=true;while(todo.Count>0){int a=todo.Dequeue();foreach(int e in edges){int x=e/100,y=e%100,b=x==a?y:y==a?x:-1;if(b>=0&&!seen[b]){seen[b]=true;todo.Enqueue(b);}}}}return components;
        }
        public static double Temperature(V p)=>18+.6*p.x+.4*p.y;
        public static bool Estimate(IList<V> sites,PartitionResult result,V probe,out double value,out V weights,out int triangle)
        {
            value=0;weights=new V();triangle=-1;
            for(int i=0;i<result.triangles.Count;i+=3){V a=sites[result.triangles[i]],b=sites[result.triangles[i+1]],c=sites[result.triangles[i+2]];double den=Turn(a,b,c);if(Math.Abs(den)<1e-10)continue;double wa=V.Cross(b-probe,c-probe)/den,wb=V.Cross(c-probe,a-probe)/den,wc=1-wa-wb;if(wa>=-1e-9&&wb>=-1e-9&&wc>=-1e-9){weights=new V(wa,wb);value=wa*Temperature(a)+wb*Temperature(b)+wc*Temperature(c);triangle=i/3;return true;}}
            return false;
        }
        public static int WrongSamples(IList<V> sites)
        {int n=0;for(int z=0;z<15;z++)for(int x=0;x<21;x++)if(Owner(sites,new V(-4.9+x*.49,-3.4+z*.48),true)!=Owner(sites,new V(-4.9+x*.49,-3.4+z*.48)))n++;return n;}
    }
}
