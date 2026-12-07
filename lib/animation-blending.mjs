// Authored planar pose channels, not imported humanoid clips or a root-motion model.
export const channels=['leftX','leftY','rightX','rightY','hipY','torso','arm'];
export const jobs=['gait','aim','reaction'];
const mix=(a,b,w)=>w===0?a:w===1?b:a+(b-a)*w;
const wrap=t=>((t%1)+1)%1;
const frames=[
 [-.3,0,.3,0,1.2,0,-10],
 [0,.25,0,0,1.25,-5,15],
 [.3,0,-.3,0,1.2,0,10],
 [0,0,0,.25,1.25,5,-15],
 [-.3,0,.3,0,1.2,0,-10]
];
export function clipPose(kind,phase){if(!['walk','run'].includes(kind)||!Number.isFinite(phase))throw new RangeError('Choose a finite walk/run phase.');const p=wrap(phase)*4,i=Math.floor(p),f=p-i;let v=frames[i].map((x,j)=>mix(x,frames[i+1][j],f));if(kind==='run')v=v.map((x,j)=>j<4?x*(j%2===0?1.6:1.8):j===4?1.2+(x-1.2)*2:x*1.4);return Object.fromEntries(channels.map((k,j)=>[k,v[j]]));}
export function blendPose(a,b,weight){if(!Number.isFinite(weight)||weight<0||weight>1||!channels.every(k=>Number.isFinite(a[k])&&Number.isFinite(b[k])))throw new RangeError('Finite complete poses and a 0–1 weight are required.');return Object.fromEntries(channels.map(k=>[k,mix(a[k],b[k],weight)]));}
export function reactionEnvelope(time){if(!Number.isFinite(time)||time<0||time>1)throw new RangeError('Use a replay time from 0 to 1 second.');return time<=.15?time/.15:time<=.75?1-(time-.15)/.6:0;}
export function defaults(job){if(job==='gait')return {weight:.5,policy:'phase',time:.25};if(job==='aim')return {weight:1,mask:true,angle:40,time:.25};if(job==='reaction')return {weight:.8,mode:'additive',lean:20,kick:-30,time:.25};throw new RangeError('Unknown blend job.');}
export function stress(job){return {...defaults(job),...(job==='gait'?{policy:'clock'}:job==='aim'?{mask:false}:{mode:'override'})};}
function validate(job,o){if(![o.weight,o.time].every(Number.isFinite)||o.weight<0||o.weight>1||o.time<0||o.time>1)throw new RangeError('Use a 0–1 weight and a 0–1 second replay time.');if(job==='gait'&&!['phase','clock'].includes(o.policy))throw new RangeError('Choose shared phase or separate clocks.');if(job==='aim'&&(typeof o.mask!=='boolean'||!Number.isFinite(o.angle)||Math.abs(o.angle)>60))throw new RangeError('Choose an upper-body mask and a finite aim angle within ±60°.');if(job==='reaction'&&(!['additive','override'].includes(o.mode)||![o.lean,o.kick].every(Number.isFinite)||Math.abs(o.lean)>40||Math.abs(o.kick)>40))throw new RangeError('Use a bounded lean/kick and an additive or override layer.');}
function footGap(a,b){return Math.max(Math.hypot(a.leftX-b.leftX,a.leftY-b.leftY),Math.hypot(a.rightX-b.rightX,a.rightY-b.rightY),Math.abs(a.hipY-b.hipY));}
export function sample(job,options,time){const o={...defaults(job),...options,time};validate(job,o);const base=clipPose('walk',time);let actual,reference,phaseGap=0;
 if(job==='gait'){const runPhase=o.policy==='phase'?time:time/.6;actual=blendPose(base,clipPose('run',runPhase),o.weight);reference=blendPose(base,clipPose('run',time),o.weight);const d=Math.abs(wrap(time)-wrap(runPhase));phaseGap=Math.min(d,1-d);}
 else if(job==='aim'){const layer={leftX:-.2,leftY:0,rightX:.2,rightY:0,hipY:1.2,torso:0,arm:o.angle};actual=blendPose(base,layer,o.weight);if(o.mask)for(const k of ['leftX','leftY','rightX','rightY','hipY'])actual[k]=base[k];reference={...base,torso:0,arm:o.angle};}
 else{base.torso+=o.lean;const delta=o.kick*reactionEnvelope(time);actual={...base,torso:o.mode==='additive'?base.torso+o.weight*delta:mix(base.torso,delta,o.weight)};reference={...base,torso:base.torso+o.weight*delta};}
 return {time,base,actual,reference,phaseGap,footGap:footGap(actual,reference),aimError:job==='aim'?Math.abs(actual.torso+actual.arm-o.angle):0,torsoError:Math.abs(actual.torso-reference.torso)};
}
export function evaluate(job,input={}){const o={...defaults(job),...input};validate(job,o);const trace=Array.from({length:121},(_,i)=>sample(job,o,i/120)),current=sample(job,o,o.time),maxFootGap=Math.max(...trace.map(x=>x.footGap)),maxAimError=Math.max(...trace.map(x=>x.aimError)),maxTorsoError=Math.max(...trace.map(x=>x.torsoError)),recoveryBias=trace[120].torsoError;
 const accepted=job==='gait'?o.weight>=.25&&o.weight<=.75&&maxFootGap<=.02:job==='aim'?maxAimError<=1&&maxFootGap<=.02:o.weight>=.25&&Math.abs(o.kick)>=10&&maxTorsoError<=1&&recoveryBias<=1;
 return {...current,trace,accepted,metrics:{maxFootGap,maxAimError,maxTorsoError,recoveryBias},referencePolicy:job==='gait'?'Same walk/run poses and weight; share normalized cycle phase. Different source durations are 1.0 s and 0.6 s.':job==='aim'?'Same walking base and aim target; full-weight upper-body-only override. Lower-body channels remain unchanged.':'Same base lean, kick and weight; add the zero-centred reaction delta. Recovery returns to the moving base pose.'};
}
