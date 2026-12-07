/** Original bounded contact-law model. No claim of browser or Unity PhysX simulation. */
export const kinds=['drop','slide','impact'];
export const gravity=9.81;
export function defaults(kind='drop'){return {height:1.6,restitution:.4,friction:.35,angle:8,speed:3,massA:2,massB:2};}
export function stress(kind){return {...defaults(kind),...(kind==='drop'?{restitution:.95}:kind==='slide'?{friction:.05}:{massB:8,restitution:.9})};}
export function reference(o){return {...o,restitution:.4,friction:.35,massB:2};}
export function valid(o){return o&&['height','restitution','friction','angle','speed','massA','massB'].every(k=>Number.isFinite(o[k]))&&o.height>=.2&&o.height<=3&&o.restitution>=0&&o.restitution<=1&&o.friction>=0&&o.friction<=1&&o.angle>=0&&o.angle<=25&&o.speed>=0&&o.speed<=5&&o.massA>=.25&&o.massA<=8&&o.massB>=.25&&o.massB<=8;}
export function sample(kind,o,time){
 if(!kinds.includes(kind)||!valid(o)||!Number.isFinite(time)||time<0||time>4)throw new RangeError('Use a known application, bounded finite settings and time between 0 and 4 seconds.');
 if(kind==='drop'){
  let y=o.height,v=0,left=time,hits=0;while(left>1e-10&&hits<64){const hit=(v+Math.sqrt(v*v+2*gravity*y))/gravity;if(left<hit){y+=v*left-.5*gravity*left*left;v-=gravity*left;left=0;}else{left-=hit;v=-o.restitution*(v-gravity*hit);y=0;hits++;if(v<.015){v=0;left=0;}}}return {time,x:0,y:Math.max(0,y),vA:v,vB:0,hits};
 }
 if(kind==='slide'){
  const theta=o.angle*Math.PI/180,drive=gravity*Math.sin(theta),normal=gravity*Math.cos(theta),a=drive-o.friction*normal;
  if(o.speed===0&&drive<=(o.friction+.1)*normal)return {time,x:0,y:0,vA:0,vB:0,hits:0};
  const stop=a<0?o.speed/-a:Infinity,t=Math.min(time,stop);return {time,x:o.speed*t+.5*a*t*t,y:0,vA:Math.max(0,o.speed+a*t),vB:0,hits:time>=stop?1:0};
 }
 const xA=-2.2,xB=.6,width=.8,tc=o.speed>0?(xB-xA-width)/o.speed:Infinity;
 const a=(o.massA-o.restitution*o.massB)*o.speed/(o.massA+o.massB),b=(1+o.restitution)*o.massA*o.speed/(o.massA+o.massB);
 return {time,x:xA+o.speed*Math.min(time,tc)+(time>tc?a*(time-tc):0),y:xB+(time>tc?b*(time-tc):0),vA:time>=tc?a:o.speed,vB:time>=tc?b:0,hits:time>=tc?1:0};
}
export function evaluate(kind,o){
 if(!kinds.includes(kind)||!valid(o))return {valid:false,accepted:false,metrics:{},trace:[],error:'Settings are outside the supported finite bounds.'};
 const trace=Array.from({length:481},(_,i)=>sample(kind,o,i/120));let metrics,accepted;
 if(kind==='drop'){metrics={impactTime:Math.sqrt(2*o.height/gravity),impactSpeed:Math.sqrt(2*gravity*o.height),reboundHeight:o.restitution**2*o.height,energyFraction:o.restitution**2};accepted=metrics.reboundHeight<=.35;}
 else if(kind==='slide'){const a=gravity*(Math.sin(o.angle*Math.PI/180)-o.friction*Math.cos(o.angle*Math.PI/180));const moving=sample(kind,o,4);metrics={acceleration:a,stopTime:o.speed===0&&moving.x===0?0:a<0?o.speed/-a:null,stopDistance:o.speed===0&&moving.x===0?0:a<0?o.speed**2/(-2*a):null,distanceAtFour:moving.x};accepted=metrics.stopTime!==null&&metrics.stopTime<=4&&metrics.stopDistance<=2.5;}
 else {const after=sample(kind,o,4),p0=o.massA*o.speed,p1=o.massA*after.vA+o.massB*after.vB,k0=.5*o.massA*o.speed**2,k1=.5*o.massA*after.vA**2+.5*o.massB*after.vB**2;metrics={velocityA:after.vA,velocityB:after.vB,momentumBefore:p0,momentumAfter:p1,momentumResidual:p1-p0,kineticBefore:k0,kineticAfter:k1};accepted=after.hits===1&&after.vA>=0&&after.vB>=1.5&&after.vB<=3;}
 return {valid:true,accepted,metrics,trace,error:null};
}
