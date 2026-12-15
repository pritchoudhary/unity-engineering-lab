using System;
using System.Collections.Generic;

namespace EngineeringLab.SpatialCraft
{
    // Pure, bounded geometry. Vertex clustering is deliberately NOT quadric-error decimation.
    public struct P3
    {
        public double x,y,z;
        public P3(double x,double y,double z){this.x=x;this.y=y;this.z=z;}
        public static P3 operator +(P3 a,P3 b)=>new P3(a.x+b.x,a.y+b.y,a.z+b.z);
        public static P3 operator -(P3 a,P3 b)=>new P3(a.x-b.x,a.y-b.y,a.z-b.z);
        public static P3 operator *(P3 a,double k)=>new P3(a.x*k,a.y*k,a.z*k);
        public double Length=>Math.Sqrt(Dot(this,this));
        public static double Dot(P3 a,P3 b)=>a.x*b.x+a.y*b.y+a.z*b.z;
        public static P3 Cross(P3 a,P3 b)=>new P3(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);
    }
    public sealed class SurfaceData
    {
        public readonly List<P3> vertices=new List<P3>();
        public readonly List<int> triangles=new List<int>();
        public readonly List<bool> protect=new List<bool>();
        public double protectedMovement;
        public int Faces=>triangles.Count/3;
        public int Add(P3 p,bool keep=false){vertices.Add(p);protect.Add(keep);return vertices.Count-1;}
    }
    public static class SurfaceModel
    {
        struct Cell : IEquatable<Cell>
        {
            int x,y,z,pin;
            public Cell(P3 p,double size,int pin){x=(int)Math.Floor(p.x/size+.5);y=(int)Math.Floor(p.y/size+.5);z=(int)Math.Floor(p.z/size+.5);this.pin=pin;}
            public bool Equals(Cell c)=>x==c.x&&y==c.y&&z==c.z&&pin==c.pin;
            public override bool Equals(object o)=>o is Cell&&Equals((Cell)o);
            public override int GetHashCode()=>((x*397^y)*397^z)*397^pin;
        }
        public static SurfaceData Cluster(SurfaceData source,double size,bool keepFeatures)
        {
            if(!Finite(size)||size<.05||size>4)throw new ArgumentOutOfRangeException("size");
            var result=new SurfaceData();var groups=new Dictionary<Cell,int>();var sums=new List<P3>();var counts=new List<int>();var map=new int[source.vertices.Count];
            for(int i=0;i<source.vertices.Count;i++)
            {
                P3 p=source.vertices[i];if(!Finite(p.x)||!Finite(p.y)||!Finite(p.z))throw new ArgumentException("Non-finite vertex");
                var key=new Cell(p,size,keepFeatures&&source.protect[i]?i:-1);int index;
                if(!groups.TryGetValue(key,out index)){index=sums.Count;groups.Add(key,index);sums.Add(new P3());counts.Add(0);}
                sums[index]=sums[index]+p;counts[index]++;map[i]=index;
            }
            for(int i=0;i<sums.Count;i++)sums[i]=sums[i]*(1.0/counts[i]);
            for(int i=0;i<map.Length;i++)if(source.protect[i])result.protectedMovement=Math.Max(result.protectedMovement,(source.vertices[i]-sums[map[i]]).Length);
            var used=new Dictionary<int,int>();var faces=new HashSet<string>();
            for(int i=0;i<source.triangles.Count;i+=3)
            {
                int a=map[source.triangles[i]],b=map[source.triangles[i+1]],c=map[source.triangles[i+2]];
                if(a==b||b==c||a==c||P3.Cross(sums[b]-sums[a],sums[c]-sums[a]).Length<1e-10)continue;
                var sorted=new[]{a,b,c};Array.Sort(sorted);if(!faces.Add(sorted[0]+":"+sorted[1]+":"+sorted[2]))continue;
                foreach(int old in new[]{a,b,c}){int next;if(!used.TryGetValue(old,out next)){next=result.Add(sums[old]);used.Add(old,next);}result.triangles.Add(next);}
            }
            return result;
        }
        static bool Finite(double n)=>!double.IsInfinity(n)&&!double.IsNaN(n);
        public static P3 Closest(P3 p,P3 a,P3 b,P3 c)
        {
            P3 ab=b-a,ac=c-a,ap=p-a;double d1=P3.Dot(ab,ap),d2=P3.Dot(ac,ap);if(d1<=0&&d2<=0)return a;
            P3 bp=p-b;double d3=P3.Dot(ab,bp),d4=P3.Dot(ac,bp);if(d3>=0&&d4<=d3)return b;
            double vc=d1*d4-d3*d2;if(vc<=0&&d1>=0&&d3<=0)return a+ab*(d1/(d1-d3));
            P3 cp=p-c;double d5=P3.Dot(ab,cp),d6=P3.Dot(ac,cp);if(d6>=0&&d5<=d6)return c;
            double vb=d5*d2-d1*d6;if(vb<=0&&d2>=0&&d6<=0)return a+ac*(d2/(d2-d6));
            double va=d3*d6-d5*d4;if(va<=0&&d4-d3>=0&&d5-d6>=0)return b+(c-b)*((d4-d3)/((d4-d3)+(d5-d6)));
            double den=va+vb+vc;if(Math.Abs(den)<1e-20)return a;return a+ab*(vb/den)+ac*(vc/den);
        }
        public static double Gap(SurfaceData mesh,P3 point)
        {
            double best=double.PositiveInfinity;
            for(int i=0;i<mesh.triangles.Count;i+=3){var q=Closest(point,mesh.vertices[mesh.triangles[i]],mesh.vertices[mesh.triangles[i+1]],mesh.vertices[mesh.triangles[i+2]]);best=Math.Min(best,(q-point).Length);}
            return best;
        }
        public static double SampledError(SurfaceData source,SurfaceData reduced)
        {double worst=0;foreach(var p in source.vertices)worst=Math.Max(worst,Gap(reduced,p));return worst;}
        public static bool LaneClear(SurfaceData mesh,double radius)
        {if(mesh.Faces==0)return false;for(int i=0;i<=80;i++)if(Gap(mesh,new P3(0,.8,-2+4.0*i/80))<radius-1e-8)return false;return true;}
        public static SurfaceData Fixture(int job,bool stress=false)
        {
            if(job==0)return Beacon(stress?2.6:1.4);
            if(job==1)return Terrain(stress?1.1:.65);
            var mesh=new SurfaceData();Box(mesh,new P3(-1.15,1.1,0),new P3(.45,1.1,.4));Box(mesh,new P3(1.15,1.1,0),new P3(.45,1.1,.4));Box(mesh,new P3(0,2.35,0),new P3(1.6,.25,.4));return mesh;
        }
        static SurfaceData Beacon(double mast)
        {
            var m=new SurfaceData();const int count=32;double[] y={0,.2,.35,1.35,1.55,1.9,2.05,2.2,2.2+mast};double[] r={1.1,1.15,.85,.85,1.1,.5,.13,.09,.09};
            for(int j=0;j<y.Length;j++)for(int i=0;i<count;i++){double a=i*2*Math.PI/count;m.Add(new P3(r[j]*Math.Cos(a),y[j],r[j]*Math.Sin(a)),j>=6);}
            for(int j=0;j<y.Length-1;j++)for(int i=0;i<count;i++){int a=j*count+i,b=j*count+(i+1)%count,c=a+count,d=b+count;m.triangles.AddRange(new[]{a,c,b,b,c,d});}
            int bottom=m.Add(new P3()),top=m.Add(new P3(0,y[y.Length-1],0),true);
            for(int i=0;i<count;i++){int next=(i+1)%count;m.triangles.AddRange(new[]{bottom,i,next,top,(y.Length-1)*count+next,(y.Length-1)*count+i});}return m;
        }
        public static double Height(double x,double z,double strength=.65)=>.45+strength*Math.Exp(-.6*(x*x+z*z))+.18*Math.Sin(x*1.7)*Math.Cos(z*1.3);
        static SurfaceData Terrain(double strength)
        {
            var m=new SurfaceData();const int nx=16,nz=12;
            for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){double px=-4+x*.5,pz=-3+z*.5;m.Add(new P3(px,Height(px,pz,strength),pz),x==0||x==nx||z==0||z==nz);}
            for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){int i=z*(nx+1)+x;m.triangles.AddRange(new[]{i,i+nx+1,i+1,i+1,i+nx+1,i+nx+2});}return m;
        }
        static void Box(SurfaceData m,P3 center,P3 half)
        {
            P3[] normal={new P3(0,0,1),new P3(0,0,-1),new P3(1,0,0),new P3(-1,0,0),new P3(0,1,0),new P3(0,-1,0)};
            P3[] u={new P3(half.x,0,0),new P3(-half.x,0,0),new P3(0,0,-half.z),new P3(0,0,half.z),new P3(half.x,0,0),new P3(half.x,0,0)};
            P3[] v={new P3(0,half.y,0),new P3(0,half.y,0),new P3(0,half.y,0),new P3(0,half.y,0),new P3(0,0,-half.z),new P3(0,0,half.z)};
            for(int face=0;face<6;face++){P3 n=normal[face],c=center+new P3(n.x*half.x,n.y*half.y,n.z*half.z);int first=m.vertices.Count;foreach(var p in new[]{c-u[face]-v[face],c+u[face]-v[face],c+u[face]+v[face],c-u[face]+v[face]})m.Add(p,Math.Abs(Math.Abs(p.x)-.7)<1e-8&&p.y<=2.1+1e-8);m.triangles.AddRange(new[]{first,first+1,first+2,first,first+2,first+3});}
        }
    }
}
