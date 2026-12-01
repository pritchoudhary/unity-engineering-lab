import {labelRegions,neighbors} from './regions.mjs';
export const kinds=['rooms','caves','keys'];
const W=24,H=16,N=W*H;
function kindCheck(kind){if(!kinds.includes(kind))throw new RangeError('Unknown dungeon application');}
export function defaults(kind='rooms'){kindCheck(kind);return {seed:17,roomCount:6,links:5,corridorWidth:1,density:.43,smoothing:3,keepLargest:true,keyShift:0,bypass:false};}
export function stress(kind='rooms'){const o=defaults(kind);if(kind==='rooms')o.links=2;if(kind==='caves'){o.density=.6;o.smoothing=0;o.keepLargest=false;}if(kind==='keys')o.keyShift=8;return o;}
function validate(o){const integer=(x,a,b)=>Number.isInteger(x)&&x>=a&&x<=b;if(!o||!integer(o.seed,0,65535)||!integer(o.roomCount,3,6)||!integer(o.links,0,5)||!integer(o.corridorWidth,1,3)||!Number.isFinite(o.density)||o.density<.25||o.density>.65||!integer(o.smoothing,0,5)||typeof o.keepLargest!=='boolean'||!integer(o.keyShift,-3,10)||typeof o.bypass!=='boolean')throw new RangeError('Outside dungeon controls');}
function rng(seed){let state=seed>>>0;return()=>{state=(Math.imul(state,1664525)+1013904223)>>>0;return state/4294967296;};}
function trace(parent,state){const p=[];for(let n=state;n>=0;n=parent[n])p.push(n%N);return p.reverse();}
export function evaluate(kind,o){kindCheck(kind);validate(o);const random=rng(o.seed),floor=Array(N).fill(false),rooms=[],doors=[],keys=[];let source=0,target=0;
 const carve=(x,y)=>{if(x>0&&x<W-1&&y>0&&y<H-1)floor[y*W+x]=true;};
 const rect=(x,y,w,h)=>{for(let j=y;j<y+h;j++)for(let i=x;i<x+w;i++)carve(i,j);};
 if(kind==='rooms'){
  const centers=[[4,4],[12,4],[20,4],[20,11],[12,11],[4,11]];
  for(let i=0;i<o.roomCount;i++){const[cx,cy]=centers[i],width=3+Math.floor(random()*4),height=3+Math.floor(random()*3),x=cx-Math.floor(width/2),y=cy-Math.floor(height/2);rect(x,y,width,height);rooms.push({x,y,width,height,center:cy*W+cx});}
  const lo=-Math.floor((o.corridorWidth-1)/2),hi=lo+o.corridorWidth;
  for(let i=0;i<Math.min(o.links,rooms.length-1);i++){const a=rooms[i].center,b=rooms[i+1].center;let x=a%W,y=Math.floor(a/W),tx=b%W,ty=Math.floor(b/W);for(;;){for(let d=lo;d<hi;d++)carve(x,y+d);if(x===tx)break;x+=Math.sign(tx-x);}for(;;){for(let d=lo;d<hi;d++)carve(x+d,y);if(y===ty)break;y+=Math.sign(ty-y);}}
  source=rooms[0].center;target=rooms.at(-1).center;
 }else if(kind==='caves'){
  for(let y=1;y<H-1;y++)for(let x=1;x<W-1;x++)floor[y*W+x]=random()>=o.density;
  for(let step=0;step<o.smoothing;step++){const next=Array(N).fill(false);for(let y=1;y<H-1;y++)for(let x=1;x<W-1;x++){let walls=0;for(let dy=-1;dy<=1;dy++)for(let dx=-1;dx<=1;dx++)if((dx||dy)&&!floor[(y+dy)*W+x+dx])walls++;next[y*W+x]=walls<5;}floor.splice(0,N,...next);}
  if(o.keepLargest){const all=labelRegions(floor,W,H),big=all.sizes.length?all.sizes.indexOf(Math.max(...all.sizes)):-1;for(let i=0;i<N;i++)floor[i]=big>=0&&all.labels[i]===big;}
  source=floor.indexOf(true);target=floor.lastIndexOf(true);
 }else{
  for(const x of [1,9,17]){rect(x,4,6,7);const px=x+2;for(let d=0,n=1+Math.floor(random()*3);d<n;d++)carve(px,3-d);}
  for(let x=1;x<=22;x++)carve(x,7);doors.push(7*W+8,7*W+16);keys.push(7*W+5+o.keyShift,7*W+12);source=7*W+3;target=7*W+20;
  if(o.bypass){for(let x=3;x<=20;x++)carve(x,2);for(let y=2;y<=7;y++){carve(3,y);carve(20,y);}}
 }
 const all=labelRegions(floor,W,H),reached=Array(N).fill(false),order=[],parent=Array(N*4).fill(-2);let path=[],exitReached=false,keysCollected=0,lockBypassed=false,exitState=-1;
 if(source>=0&&floor[source]){let mask=0;keys.forEach((k,i)=>{if(k===source)mask|=1<<i;});const start=mask*N+source,queue=[start];parent[start]=-1;let bits=mask;
  for(let q=0;q<queue.length;q++){const state=queue[q],id=state%N,held=Math.floor(state/N);if(!reached[id]){reached[id]=true;order.push(id);}bits|=held;if(id===target){exitReached=true;if(exitState<0)exitState=state;if(kind==='keys'&&held!==3)lockBypassed=true;}
   for(const next of neighbors(id,W,H)){if(!floor[next])continue;const door=doors.indexOf(next);if(door>=0&&!(held&(1<<door)))continue;let collected=held;keys.forEach((k,i)=>{if(next===k)collected|=1<<i;});const nextState=collected*N+next;if(parent[nextState]!==-2)continue;parent[nextState]=state;queue.push(nextState);}
  }
  keysCollected=(bits&1?1:0)+(bits&2?1:0);if(exitState>=0)path=trace(parent,exitState);
 }
 const floorCount=floor.filter(Boolean).length;
 return {width:W,height:H,floor,labels:all.labels,sizes:all.sizes,reached,order,path,rooms,doors,keys,source,target,metrics:{floorCount,componentCount:all.sizes.length,reachedCount:order.length,largestSize:all.sizes.length?Math.max(...all.sizes):0,coverage:floorCount/N,exitReached,pathLength:path.length?path.length-1:0,keysCollected,lockBypassed}};
}
