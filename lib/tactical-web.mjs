/** Deterministic counterparts of TacticalModels.cs. Small authored boards; no engine simulation. */
export const distance=(a,b)=>Math.hypot(a.x-b.x,a.z-b.z);
export const gridPoint=c=>({x:c%11,z:Math.floor(c/11)});
function four(c){const {x,z}=gridPoint(c);return [...(x>0?[c-1]:[]),...(x<10?[c+1]:[]),...(z>0?[c-11]:[]),...(z<8?[c+11]:[])];}
function search(count,start,goal,neighbors,cost){
 const d=Array(count).fill(Infinity),prev=Array(count).fill(-1),done=Array(count).fill(false);d[start]=0;
 for(let k=0;k<count;k++){let a=-1;for(let i=0;i<count;i++)if(!done[i]&&(a<0||d[i]<d[a]))a=i;if(a<0||!Number.isFinite(d[a]))break;done[a]=true;if(a===goal)break;for(const b of neighbors(a)){const v=d[a]+cost(a,b);if(!done[b]&&v<d[b]){d[b]=v;prev[b]=a;}}}
 const cells=[];if(Number.isFinite(d[goal])){for(let a=goal;a>=0;a=prev[a]){cells.push(a);if(a===start)break;}cells.reverse();}return {cells,found:cells.length>0,cost:d[goal]};
}
export function clearSegment(a,b,walls,inflate=0){
 for(const w of walls){let lo=0,hi=1,hit=true;for(const [axis,size] of [['x','w'],['z','d']]){const origin=a[axis],delta=b[axis]-origin,extent=w[size]/2+inflate;if(Math.abs(delta)<1e-12){if(origin<w[axis]-extent||origin>w[axis]+extent){hit=false;break;}}else{let t0=(w[axis]-extent-origin)/delta,t1=(w[axis]+extent-origin)/delta;if(t0>t1)[t0,t1]=[t1,t0];lo=Math.max(lo,t0);hi=Math.min(hi,t1);if(lo>hi){hit=false;break;}}}if(hit)return false;}return true;
}
const wall=(x,z,w,d)=>({x,z,w,d});
export const coverPads=[{x:2,z:2},{x:4,z:3},{x:7,z:2},{x:8,z:6}];
export function coverWalls(job){return job===0?[wall(2,3,.9,.32),wall(4,4,1.7,.35),wall(7,3,2,.35),wall(8,7,1.5,.35)]:job===1?[wall(2,3,1.5,.4),wall(4,4,1.7,.4),wall(7,3,1.2,.4),wall(8,7,1.5,.4),wall(6,5,.4,2)]:[wall(2,3,1.5,.4),wall(4,4,1.7,.4),wall(7,3,1.5,.4),wall(8,7,1.5,.4),wall(5,4,.4,7.5),wall(1.2,2,.25,2.4),wall(2.8,2,.25,2.4),wall(2,.8,1.8,.25)];}
function checkJob(job){if(!Number.isInteger(job)||job<0||job>2)throw new RangeError('Application must be 0–2.');}
export function coverEvaluate(job,{x=5,z=8,weight=4,shortcut=false}={}){
 checkJob(job);if(![x,z,weight].every(Number.isFinite)||x<0||x>10||z<0||z>8||weight<0||weight>12)throw new RangeError('Invalid cover settings');
 const walls=coverWalls(job),primary={x,z},threats=job===0?[primary,{x:9,z:5}]:[primary],start=job===2?{x:0,z:0}:{x:1,z:1};
 const pads=coverPads.map(p=>{let exposed=0;for(const enemy of threats)for(let sample=-1;sample<=1;sample++)if(clearSegment(enemy,{x:p.x+sample*.32,z:p.z},walls))exposed++;
 const peek=clearSegment({x:p.x+.95,z:p.z+.65},primary,walls)||clearSegment({x:p.x-.95,z:p.z+.65},primary,walls),path=search(99,job===2?0:12,p.z*11+p.x,four,(a,b)=>clearSegment(gridPoint(a),gridPoint(b),walls,.22)?1:Infinity),valid=shortcut||(path.found&&(job!==1||peek));return {exposed,peek,reachable:path.found,path,score:valid?distance(start,p)+(shortcut?0:weight*exposed):Infinity};});
 let chosen=-1;for(let i=0;i<4;i++)if(Number.isFinite(pads[i].score)&&(chosen<0||pads[i].score<pads[chosen].score))chosen=i;
 return {chosen,pads,walls,threats,start};
}
export function squadSlot(leader,i,heading,spacing,wrong=false){const x=(i-1)*spacing,z=-spacing,a=(wrong?0:heading)*Math.PI/180;return{x:leader.x+x*Math.cos(a)-z*Math.sin(a),z:leader.z+x*Math.sin(a)+z*Math.cos(a)};}
function toward(a,b,speed){const d=distance(a,b);return d<=speed?{...b}:{x:a.x+(b.x-a.x)/d*speed,z:a.z+(b.z-a.z)/d*speed};}
export function squadEvaluate(job,{heading=90,setting=1.2,scout=true,ticks=0,shortcut=false}={}){
 checkJob(job);if(!Number.isFinite(heading)||heading<0||heading>180||!Number.isFinite(setting)||setting<.2||setting>3||!Number.isInteger(ticks)||ticks<0||ticks>60)throw new RangeError('Invalid squad settings');
 const leader={x:5,z:4},destination={x:8,z:6};let members=[{x:3,z:3},{x:5,z:2},{x:7,z:3}],phase=0,unsafe=false,engineer=false,passed=false;
 for(let tick=1;tick<=ticks;tick++){if(job===0)members=members.map((p,i)=>toward(p,squadSlot(leader,i,heading,setting,shortcut),.55));else if(job===1){if(scout&&tick>=3)engineer=true;if(shortcut?tick>=2:scout&&engineer){if(scout&&engineer){passed=true;phase=2;}else{unsafe=true;phase=1;}}}else{members=members.map((p,i)=>toward(p,destination,i===2?.18:.7));const centre={x:members.reduce((n,p)=>n+p.x,0)/3,z:members.reduce((n,p)=>n+p.z,0)/3};if(shortcut?distance(centre,destination)<=setting:members.every(p=>distance(p,destination)<=setting))phase=2;}}
 return {members,leader,destination,phase,unsafe,engineer,passed,ready:members.filter(p=>distance(p,destination)<=setting).length,error:Math.max(...members.map((p,i)=>distance(p,squadSlot(leader,i,heading,setting)))),slots:members.map((_,i)=>squadSlot(leader,i,heading,setting))};
}
export function sightWall(c,closed=false){const{x,z}=gridPoint(c);return (x===5&&z>=1&&z<=7&&(z!==4||closed))||(z===6&&x>=7&&x<=9);}
export function smoke(c){const{x,z}=gridPoint(c);return x>=3&&x<=7&&z===4;}
function segmentDistance(p,a,b){const dx=b.x-a.x,dz=b.z-a.z,den=dx*dx+dz*dz,t=den===0?0:Math.max(0,Math.min(1,((p.x-a.x)*dx+(p.z-a.z)*dz)/den));return distance(p,{x:a.x+t*dx,z:a.z+t*dz});}
export function visible(from,to,job,range,density,shortcut=false,closed=false){const a=gridPoint(from),b=gridPoint(to);if(distance(a,b)>range+.00001)return false;let opacity=0;for(let c=0;c<99;c++){if(c===from||c===to)continue;const p=gridPoint(c),crosses=shortcut&&job===0?segmentDistance(p,a,b)<.15:!clearSegment(a,b,[wall(p.x,p.z,1,1)]);if(!crosses)continue;if(sightWall(c,closed))return false;if(job===1&&smoke(c)&&!shortcut)opacity+=density;}return opacity<1;}
export function sightEvaluate(job,{observer=45,enemy=51,range=10,density=.4,closed=false,shortcut=false,trail=[]}={}){
 checkJob(job);if(![observer,enemy,...trail].every(c=>Number.isInteger(c)&&c>=0&&c<99)||!Number.isInteger(range)||range<1||range>12||!Number.isFinite(density)||density<0||density>1)throw new RangeError('Invalid sight settings');
 let known=Array(99).fill(false),last=-1,current=[];for(const target of [...trail,enemy]){current=Array.from({length:99},(_,i)=>visible(observer,i,job,range,density,shortcut,closed));known=known.map((v,i)=>v||current[i]);if(current[target]||(shortcut&&job===2))last=target;}
 return {current,known,last,enemyVisible:current[enemy],count:current.filter(Boolean).length,queries:99};
}
export const hexCells=(()=>{const a=[];for(let q=-4;q<=4;q++)for(let r=Math.max(-4,-q-4);r<=Math.min(4,-q+4);r++)a.push({q,r});return a;})();
const hexIndex=h=>hexCells.findIndex(c=>c.q===h.q&&c.r===h.r);
export const hexDistance=(a,b)=>(Math.abs(a.q-b.q)+Math.abs(a.r-b.r)+Math.abs(a.q-b.q+a.r-b.r))/2;
export const hexWorld=h=>({x:Math.sqrt(3)*(h.q+h.r*.5),z:1.5*h.r});
const away=n=>Math.sign(n)*Math.floor(Math.abs(n)+.5);
export function hexRound(p,wrong=false){const q=p.x/Math.sqrt(3)-p.z/3,r=p.z*2/3,s=-q-r;let qi=away(q),ri=away(r);const si=away(s);if(!wrong){const qe=Math.abs(qi-q),re=Math.abs(ri-r),se=Math.abs(si-s);if(qe>re&&qe>se)qi=-ri-si;else if(re>se)ri=-qi-si;}return{q:qi,r:ri};}
export const hexTerrain=(h,blocked=false)=>h.q===0&&h.r>=-2&&h.r<=2?blocked?99:5:h.r===-3?1:2;
const dirs=[{q:1,r:0},{q:1,r:-1},{q:0,r:-1},{q:-1,r:0},{q:-1,r:1},{q:0,r:1}];
export function hexEvaluate(job,{q=3,r=0,budget=8,x=.8,z=.7,blocked=false,shortcut=false}={}){
 checkJob(job);const goal={q,r};if(hexIndex(goal)<0||![q,r].every(Number.isInteger)||!Number.isFinite(budget)||budget<0||budget>30||![x,z].every(Number.isFinite)||Math.abs(x)>6||Math.abs(z)>6)throw new RangeError('Invalid hex settings');
 const start={q:-3,r:0},neighbors=i=>dirs.map(d=>hexIndex({q:hexCells[i].q+d.q,r:hexCells[i].r+d.r})).filter(i=>i>=0),pathTo=g=>search(61,hexIndex(start),hexIndex(g),neighbors,(_a,b)=>hexTerrain(hexCells[b],blocked)>=99?Infinity:shortcut?1:hexTerrain(hexCells[b],blocked)),path=pathTo(goal),cost=path.cells.slice(1).reduce((sum,i)=>sum+hexTerrain(hexCells[i],blocked),0),picked=hexRound({x,z},shortcut);
 const reachable=job===1?hexCells.map((h,i)=>({i,cost:shortcut?hexDistance(start,h):pathTo(h).cost})).filter(h=>h.cost<=budget).map(h=>h.i):[];
 return {path,cost,picked,pickedWorld:hexWorld(picked),pickError:distance({x,z},hexWorld(picked)),reachable,start,goal};
}
