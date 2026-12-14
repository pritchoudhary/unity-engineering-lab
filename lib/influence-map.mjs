/** Bounded 11×9 teaching grid. Coordinates are cell units, not Unity navigation. */
export const INFLUENCE_SIZE = Object.freeze({width:11,height:9,count:99});
export const RESOURCE_SITES = Object.freeze([{cell:47,stock:0,label:'Old orchard'},{cell:19,stock:5,label:'North orchard'},{cell:85,stock:3,label:'South orchard'}]);
const distance=(x,z)=>Math.sqrt(x*x+z*z);
export function influenceAt(cell,emitter){return Math.max(0,1-distance(cell%11-emitter.x,Math.floor(cell/11)-emitter.z)/3.8);}
export function influenceBlocked(job,cell,closed=false){const x=cell%11,z=Math.floor(cell/11);return job===2&&x===5&&z>0&&z<7&&(closed||z!==4);}
function neighbors(cell){const x=cell%11,z=Math.floor(cell/11),out=[];if(x>0)out.push(cell-1);if(x<10)out.push(cell+1);if(z>0)out.push(cell-11);if(z<8)out.push(cell+11);return out;}
export function evaluateInfluence(job,{x=5,z=4,weight=5,shortcut=false,closed=false}={}){
 if(!Number.isInteger(job)||job<0||job>2||![x,z,weight].every(Number.isFinite)||x<0||x>10||z<0||z>8||weight<0||weight>8)throw new RangeError('Use application 0–2, a beacon inside the board, and danger cost 0–8.');
 const field=Array.from({length:99},(_,i)=>influenceAt(i,{x,z})),start=job===2?46:44;
 let destination=54,perceivedUtility=0;
 if(job===1){perceivedUtility=-Infinity;for(const site of RESOURCE_SITES){if(!shortcut&&!site.stock)continue;const amount=shortcut&&site.cell===47?9:site.stock,score=amount-distance(start%11-site.cell%11,Math.floor(start/11)-Math.floor(site.cell/11))*.35-weight*field[site.cell];if(score>perceivedUtility){destination=site.cell;perceivedUtility=score;}}}
 const dist=Array(99).fill(Infinity),previous=Array(99).fill(-1),done=Array(99).fill(false);dist[start]=0;
 for(let iteration=0;iteration<99;iteration++){
  let a=-1;for(let i=0;i<99;i++)if(!done[i]&&(a<0||dist[i]<dist[a]))a=i;
  if(a<0||!Number.isFinite(dist[a]))break;done[a]=true;if(a===destination)break;
  for(const b of neighbors(a)){const edge=influenceBlocked(job,b,closed)?Infinity:1+(shortcut?0:weight)*field[b];if(!done[b]&&dist[a]+edge<dist[b]){dist[b]=dist[a]+edge;previous[b]=a;}}
 }
 const route=[];if(Number.isFinite(dist[destination])){for(let at=destination;at>=0;at=previous[at]){route.push(at);if(at===start)break;}route.reverse();}
 const stock=job===1?RESOURCE_SITES.find(s=>s.cell===destination).stock:null;
 return {start,destination,route,field,found:route.length>0,solverCost:dist[destination],steps:Math.max(0,route.length-1),peak:route.reduce((m,c)=>Math.max(m,field[c]),0),exposure:route.slice(1).reduce((sum,c)=>sum+field[c],0),worldCost:route.slice(1).reduce((sum,c)=>sum+1+weight*field[c],0),stock,perceivedUtility,actualUtility:job===1?stock-distance(start%11-destination%11,Math.floor(start/11)-Math.floor(destination/11))*.35-weight*field[destination]:null};
}
