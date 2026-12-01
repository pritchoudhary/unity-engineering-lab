using System;
using System.Collections.Generic;
using EngineeringLab.Regions;
namespace EngineeringLab.Dungeon {
 public static class DungeonModel {
  const int W=24,H=16,N=W*H;
  public sealed class Options {public int seed=17,roomCount=6,links=5,corridorWidth=1,smoothing=3,keyShift;public double density=.43;public bool keepLargest=true,bypass;public Options Clone(){return (Options)MemberwiseClone();}}
  public sealed class Room {public int x,y,width,height,center;}
  public sealed class Metrics {public int floorCount,componentCount,reachedCount,largestSize,pathLength,keysCollected;public double coverage;public bool exitReached,lockBypassed;}
  public sealed class Result {public int width=W,height=H,source,target;public bool[] floor,reached;public int[] labels,sizes,order,path,doors,keys;public Room[] rooms;public Metrics metrics;}
  sealed class Random {uint state;public Random(int seed){state=(uint)seed;}public double Next(){state=unchecked(state*1664525u+1013904223u);return state/4294967296.0;}}
  static void Kind(int kind){if(kind<0||kind>2)throw new ArgumentOutOfRangeException("kind");}
  static void Validate(Options o){if(o==null||o.seed<0||o.seed>65535||o.roomCount<3||o.roomCount>6||o.links<0||o.links>5||o.corridorWidth<1||o.corridorWidth>3||double.IsNaN(o.density)||double.IsInfinity(o.density)||o.density<.25||o.density>.65||o.smoothing<0||o.smoothing>5||o.keyShift< -3||o.keyShift>10)throw new ArgumentOutOfRangeException("options");}
  public static Options Defaults(int kind=0){Kind(kind);return new Options();}
  public static Options Stress(int kind=0){var o=Defaults(kind);if(kind==0)o.links=2;if(kind==1){o.density=.6;o.smoothing=0;o.keepLargest=false;}if(kind==2)o.keyShift=8;return o;}
  static void Carve(bool[] f,int x,int y){if(x>0&&x<W-1&&y>0&&y<H-1)f[y*W+x]=true;}
  static void Rect(bool[] f,int x,int y,int w,int h){for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)Carve(f,i,j);}
  public static Result Evaluate(int kind,Options o){Kind(kind);Validate(o);var random=new Random(o.seed);var floor=new bool[N];var rooms=new List<Room>();var doors=new List<int>();var keys=new List<int>();int source=0,target=0;
   if(kind==0){int[,] centers={{4,4},{12,4},{20,4},{20,11},{12,11},{4,11}};for(int i=0;i<o.roomCount;i++){int cx=centers[i,0],cy=centers[i,1],width=3+(int)(random.Next()*4),height=3+(int)(random.Next()*3),x=cx-width/2,y=cy-height/2;Rect(floor,x,y,width,height);rooms.Add(new Room{x=x,y=y,width=width,height=height,center=cy*W+cx});}
    int lo= -(o.corridorWidth-1)/2,hi=lo+o.corridorWidth;
    for(int i=0;i<Math.Min(o.links,rooms.Count-1);i++){int a=rooms[i].center,b=rooms[i+1].center,x=a%W,y=a/W,tx=b%W,ty=b/W;for(;;){for(int d=lo;d<hi;d++)Carve(floor,x,y+d);if(x==tx)break;x+=Math.Sign(tx-x);}for(;;){for(int d=lo;d<hi;d++)Carve(floor,x+d,y);if(y==ty)break;y+=Math.Sign(ty-y);}}
    source=rooms[0].center;target=rooms[rooms.Count-1].center;
   }else if(kind==1){for(int y=1;y<H-1;y++)for(int x=1;x<W-1;x++)floor[y*W+x]=random.Next()>=o.density;for(int step=0;step<o.smoothing;step++){var next=new bool[N];for(int y=1;y<H-1;y++)for(int x=1;x<W-1;x++){int walls=0;for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)if((dx!=0||dy!=0)&&!floor[(y+dy)*W+x+dx])walls++;next[y*W+x]=walls<5;}floor=next;}
    if(o.keepLargest){var all=RegionModel.LabelRegions(floor,W,H);int big=-1,size=0;for(int i=0;i<all.sizes.Length;i++)if(all.sizes[i]>size){size=all.sizes[i];big=i;}for(int i=0;i<N;i++)floor[i]=big>=0&&all.labels[i]==big;}
    source=Array.IndexOf(floor,true);target=Array.LastIndexOf(floor,true);
   }else{foreach(int x in new[]{1,9,17}){Rect(floor,x,4,6,7);int px=x+2,n=1+(int)(random.Next()*3);for(int d=0;d<n;d++)Carve(floor,px,3-d);}for(int x=1;x<=22;x++)Carve(floor,x,7);doors.Add(7*W+8);doors.Add(7*W+16);keys.Add(7*W+5+o.keyShift);keys.Add(7*W+12);source=7*W+3;target=7*W+20;if(o.bypass){for(int x=3;x<=20;x++)Carve(floor,x,2);for(int y=2;y<=7;y++){Carve(floor,3,y);Carve(floor,20,y);}}}
   var components=RegionModel.LabelRegions(floor,W,H);var reached=new bool[N];var order=new List<int>();var parent=new int[N*4];for(int i=0;i<parent.Length;i++)parent[i]=-2;int[] path=new int[0];var m=new Metrics{componentCount=components.sizes.Length};int exitState=-1;
   if(source>=0&&floor[source]){int mask=0;for(int i=0;i<keys.Count;i++)if(keys[i]==source)mask|=1<<i;int start=mask*N+source;var queue=new List<int>{start};parent[start]=-1;int bits=mask;for(int q=0;q<queue.Count;q++){int state=queue[q],id=state%N,held=state/N;if(!reached[id]){reached[id]=true;order.Add(id);}bits|=held;if(id==target){m.exitReached=true;if(exitState<0)exitState=state;if(kind==2&&held!=3)m.lockBypassed=true;}foreach(int next in RegionModel.Neighbors(id,W,H)){if(!floor[next])continue;int door=doors.IndexOf(next);if(door>=0&&(held&(1<<door))==0)continue;int collected=held;for(int i=0;i<keys.Count;i++)if(next==keys[i])collected|=1<<i;int nextState=collected*N+next;if(parent[nextState]!=-2)continue;parent[nextState]=state;queue.Add(nextState);}}
    m.keysCollected=((bits&1)!=0?1:0)+((bits&2)!=0?1:0);if(exitState>=0){var p=new List<int>();for(int state=exitState;state>=0;state=parent[state])p.Add(state%N);p.Reverse();path=p.ToArray();}
   }
   for(int i=0;i<N;i++)if(floor[i])m.floorCount++;foreach(int size in components.sizes)m.largestSize=Math.Max(m.largestSize,size);m.reachedCount=order.Count;m.coverage=m.floorCount/(double)N;m.pathLength=path.Length>0?path.Length-1:0;
   return new Result{floor=floor,reached=reached,labels=components.labels,sizes=components.sizes,order=order.ToArray(),path=path,rooms=rooms.ToArray(),doors=doors.ToArray(),keys=keys.ToArray(),source=source,target=target,metrics=m};
  }
  static int assertions;static void Assert(bool value,string message){assertions++;if(!value)throw new Exception("Dungeon model: "+message);}
  public static int Check(){assertions=0;for(int kind=0;kind<3;kind++){for(int seed=0;seed<64;seed++){var o=Defaults(kind);o.seed=seed;var r=Evaluate(kind,o);var again=Evaluate(kind,o);Assert(r.floor.Length==N&&r.labels.Length==N,"grid lengths");int count=0;for(int i=0;i<N;i++){Assert(r.floor[i]==again.floor[i],"determinism");if(r.floor[i])count++;Assert(r.labels[i]>=0==r.floor[i],"labels correspond to floor");Assert(!r.reached[i]||r.floor[i],"reachable floor");if(i%W==0||i%W==W-1||i/W==0||i/W==H-1)Assert(!r.floor[i],"sealed boundary");}Assert(count==r.metrics.floorCount,"floor count");Assert(r.order.Length==r.metrics.reachedCount,"unique reached");Assert(new HashSet<int>(r.order).Count==r.order.Length,"unique traversal");if(r.path.Length>0){Assert(r.path[0]==r.source&&r.path[r.path.Length-1]==r.target,"path endpoints");int held=0;foreach(int id in r.path){int door=Array.IndexOf(r.doors,id);Assert(door<0||(held&(1<<door))!=0,"path key before door");for(int k=0;k<r.keys.Length;k++)if(r.keys[k]==id)held|=1<<k;}for(int i=1;i<r.path.Length;i++){int a=r.path[i-1],b=r.path[i];Assert(Math.Abs(a%W-b%W)+Math.Abs(a/W-b/W)==1,"adjacent path");}}if(kind==0)Assert(r.metrics.reachedCount==r.metrics.floorCount&&r.metrics.exitReached,"connected rooms");if(kind==1)Assert(r.metrics.componentCount<=1,"largest cave component");if(kind==2)Assert(r.metrics.exitReached&&r.metrics.keysCollected==2&&!r.metrics.lockBypassed,"valid lock progression");}
    var stress=Evaluate(kind,Stress(kind));Assert(!stress.metrics.exitReached,"stress exit fails");}
   var bypass=Defaults(2);bypass.bypass=true;Assert(Evaluate(2,bypass).metrics.lockBypassed,"detect bypass");var deadlock=Defaults(2);deadlock.keyShift=3;Assert(!Evaluate(2,deadlock).metrics.exitReached,"key on own locked door");var solid=Defaults(1);solid.density=.65;solid.smoothing=5;for(int seed=0;seed<20;seed++){solid.seed=seed;var r=Evaluate(1,solid);Assert(r.source>=0||r.metrics.floorCount==0,"empty cave allowed");}
   bool rejected=false;try{var invalid=Defaults();invalid.density=double.NaN;Evaluate(0,invalid);}catch(ArgumentOutOfRangeException){rejected=true;}Assert(rejected,"reject NaN");return assertions;
  }
 }
}
