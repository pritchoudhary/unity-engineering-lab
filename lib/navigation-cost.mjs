// Authored, static grid snapshots. Costs are relative effort, not elapsed time or safety probabilities.
export const kinds=['terrain','traffic','hazard'];
export function defaults(kind){checkKind(kind);return {kind,weight:2,movement:'pedestrian',threshold:.9};}
function checkKind(kind){if(!kinds.includes(kind))throw new RangeError('Unknown cost application');}
export function createMap(kind,stress=false){
 checkKind(kind);const width=12,height=8,cells=Array.from({length:96},()=>({wall:true,narrow:false,terrain:0,traffic:0,hazard:0}));
 for(let x=1;x<=10;x++)for(const y of [2,4])cells[y*width+x].wall=false;
 for(const x of [1,10])cells[3*width+x].wall=false;
 for(let x=3;x<=8;x++){cells[4*width+x][kind]=kind==='hazard'?.75:kind==='traffic'?.8:1;cells[2*width+x][kind]=kind==='hazard'?.15:kind==='traffic'?.12:.05;}
 if(kind==='traffic'){cells[4*width+5].narrow=true;cells[4*width+6].narrow=true;}
 if(stress)for(let y=0;y<height;y++)cells[y*width+6].wall=true;
 return {width,height,start:49,goal:58,cells};
}
export function paint(map,index,layer,value){
 validateMap(map);if(!Number.isInteger(index)||index<0||index>=map.cells.length||!['wall','narrow','terrain','traffic','hazard'].includes(layer)||!Number.isFinite(value)||value<0||value>1)throw new RangeError('Invalid brush');
 if((index===map.start||index===map.goal)&&((layer==='wall'&&value>=.5)||(layer==='narrow'&&value>=.5)))throw new RangeError('Keep terminals open');
 const next={...map,cells:map.cells.map(c=>({...c}))};next.cells[index][layer]=['wall','narrow'].includes(layer)?value>=.5:value;return next;
}
function validateMap(m){if(!m||!Number.isInteger(m.width)||!Number.isInteger(m.height)||m.width<2||m.height<2||m.width>32||m.height>32||m.cells?.length!==m.width*m.height||![m.start,m.goal].every(n=>Number.isInteger(n)&&n>=0&&n<m.cells.length))throw new RangeError('Invalid bounded grid');for(const c of m.cells)if(typeof c.wall!=='boolean'||typeof c.narrow!=='boolean'||!['terrain','traffic','hazard'].every(k=>Number.isFinite(c[k])&&c[k]>=0&&c[k]<=1))throw new RangeError('Invalid cell');}
function neighbors(m,id){const x=id%m.width,y=Math.floor(id/m.width);return [x>0?id-1:-1,x<m.width-1?id+1:-1,y>0?id-m.width:-1,y<m.height-1?id+m.width:-1].filter(n=>n>=0).sort((a,b)=>a-b);}
function fieldFor(m,walk,costs){const dist=Array(m.cells.length).fill(Infinity),done=Array(m.cells.length).fill(false);let expanded=0;if(!walk[m.goal])return {dist,expanded};dist[m.goal]=0;for(;;){let id=-1;for(let i=0;i<dist.length;i++)if(!done[i]&&(id<0||dist[i]<dist[id]))id=i;if(id<0||!Number.isFinite(dist[id]))break;done[id]=true;expanded++;for(const prev of neighbors(m,id))if(walk[prev]&&!done[prev]){const candidate=dist[id]+costs[id];if(candidate<dist[prev])dist[prev]=candidate;}}return {dist,expanded};}
function route(m,walk,costs,dist){if(!walk[m.start]||!Number.isFinite(dist[m.start]))return [];const path=[m.start];let id=m.start;while(id!==m.goal&&path.length<=m.cells.length){let next=-1,best=Infinity;for(const n of neighbors(m,id))if(walk[n]){const score=costs[n]+dist[n];if(score<best){best=score;next=n;}}if(next<0||!Number.isFinite(best)||dist[next]>=dist[id])return [];id=next;path.push(id);}return id===m.goal?path:[];}
function metrics(m,path,costs){return {reachable:path.length>0,steps:Math.max(0,path.length-1),cost:path.length?path.slice(1).reduce((s,id)=>s+costs[id],0):Infinity,exposure:path.slice(1).reduce((s,id)=>s+m.cells[id].hazard,0),congestion:path.slice(1).reduce((s,id)=>s+m.cells[id].traffic,0)};}
export function solve(map,options){
 validateMap(map);if(!options)throw new RangeError('Policy required');const {kind,weight,movement,threshold}=options;checkKind(kind);if(!Number.isFinite(weight)||weight<0||weight>8||!Number.isFinite(threshold)||threshold<0||threshold>1||!['pedestrian','carrier'].includes(movement))throw new RangeError('Invalid policy');
 const walkable=map.cells.map(c=>!c.wall&&!(movement==='carrier'&&c.narrow)&&!(kind==='hazard'&&c.hazard>=threshold));const costs=map.cells.map(c=>1+weight*c[kind]);const weighted=fieldFor(map,walkable,costs),uniform=fieldFor(map,walkable,costs.map(()=>1));const path=route(map,walkable,costs,weighted.dist),referencePath=route(map,walkable,costs.map(()=>1),uniform.dist);
 return {field:weighted.dist,costs,walkable,path,referencePath,metrics:metrics(map,path,costs),referenceMetrics:metrics(map,referencePath,costs),expanded:weighted.expanded};
}
