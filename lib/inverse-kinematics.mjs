const rad=Math.PI/180;
export const jobs=['reach','plant','tool'];
const clamp=(x,a,b)=>Math.max(a,Math.min(b,x));
export const distance=(a,b)=>Math.hypot(a[0]-b[0],a[1]-b[1]);
function finite(values){if(!values.every(Number.isFinite))throw new RangeError('Use finite inputs.');}
export function twoBone(root,target,upper,lower,bend=1){
 finite([...root,...target,upper,lower,bend]);
 if(upper<=0||lower<=0||upper>4||lower>4||![-1,1].includes(bend))throw new RangeError('Bone lengths must be positive, at most 4 m; bend is ±1.');
 const dx=target[0]-root[0],dy=target[1]-root[1],requested=Math.hypot(dx,dy),d=clamp(requested,Math.abs(upper-lower),upper+lower),ux=requested>1e-12?dx/requested:1,uy=requested>1e-12?dy/requested:0;
 let mid,end;
 if(d<1e-12){mid=[root[0]-uy*upper*bend,root[1]+ux*upper*bend];end=[...root];}
 else{const x=(upper*upper-lower*lower+d*d)/(2*d),h=Math.sqrt(Math.max(0,upper*upper-x*x))*bend;mid=[root[0]+ux*x-uy*h,root[1]+uy*x+ux*h];end=[root[0]+ux*d,root[1]+uy*d];}
 return {points:[[...root],mid,end],error:distance(end,target),reachable:requested>=Math.abs(upper-lower)-1e-9&&requested<=upper+lower+1e-9,requested,minimum:Math.abs(upper-lower),maximum:upper+lower};
}
export function forward(angles,lengths=[1,.8,.6]){let points=[[0,0]],angle=0;for(let j=0;j<angles.length;j++){angle+=angles[j]*rad;const p=points[j];points.push([p[0]+lengths[j]*Math.cos(angle),p[1]+lengths[j]*Math.sin(angle)]);}return points;}
export function ccd(target,budget=8,limit=110){
 finite([...target,budget,limit]);if(!Number.isInteger(budget)||budget<1||budget>80||limit<5||limit>170)throw new RangeError('Use 1–80 sweeps and a 5–170° local joint limit.');
 let angles=[20,55,-35].map(a=>clamp(a,-limit,limit)),points=forward(angles),trace=[points],used=0;
 for(let step=0;step<budget&&distance(points[3],target)>1e-5;step++){
  for(let j=2;j>=0;j--){points=forward(angles);const p=points[j],e=points[3],ax=e[0]-p[0],ay=e[1]-p[1],bx=target[0]-p[0],by=target[1]-p[1];if(Math.hypot(ax,ay)<1e-12||Math.hypot(bx,by)<1e-12)continue;let delta=Math.atan2(ax*by-ay*bx,ax*bx+ay*by)/rad;
   // Choose the bounded local rotation directly; no angle wrapping can jump a stop.
   angles[j]=clamp(angles[j]+delta,-limit,limit);
  }
  points=forward(angles);trace.push(points);used++;
 }
 return {points,angles,trace,used,error:distance(points[3],target),atStops:angles.filter(a=>Math.abs(Math.abs(a)-limit)<1e-7).length};
}
export function defaults(job){if(job==='reach')return {x:1.4,y:1.2,upper:1.1,lower:.9,bend:1};if(job==='plant')return {x:.6,y:0,hip:1.8,slope:20,method:'surface'};if(job==='tool')return {x:1.3,y:1.1,budget:8,limit:110};throw new RangeError('Unknown job.');}
// A visible starting pose must preserve the same link lengths as the solved pose.
export function previewPose(job,input){const o={...defaults(job),...input};if(job==='reach'){const mid=[Math.cos(-.96)*o.upper,Math.sin(-.96)*o.upper];return [[0,0],mid,[mid[0]+Math.cos(.35)*o.lower,mid[1]+Math.sin(.35)*o.lower]];}if(job==='plant'){const knee=[Math.cos(-1.5),o.hip+Math.sin(-1.5)];return [[0,o.hip],knee,[knee[0]+Math.cos(.15),knee[1]+Math.sin(.15)]];}return forward([20,55,-35].map(a=>clamp(a,-o.limit,o.limit)));}
export function stress(job){if(job==='reach')return {...defaults(job),x:2.5,y:1.5};if(job==='plant')return {...defaults(job),slope:30,method:'flat'};if(job==='tool')return {...defaults(job),limit:15};throw new RangeError('Unknown job.');}
export function evaluate(job,input){const o={...defaults(job),...input};finite(Object.values(o).filter(v=>typeof v==='number'));if(Math.abs(o.x)>3||Math.abs(o.y)>3)throw new RangeError('Target is outside the 3 m work area.');
 if(job==='reach'){const target=[o.x,o.y],actual=twoBone([0,0],target,o.upper,o.lower,o.bend),reference=twoBone([0,0],target,o.upper,o.lower,1),guideError=distance(actual.points[1],reference.points[1]);return {actual,reference,target,accepted:actual.error<=.02&&guideError<=.02,metrics:{error:actual.error,referenceError:reference.error,guideError},trace:[actual.points],note:actual.reachable?'Two bend solutions can reach the same handle. This task asks for the marked elbow side.':'Target is outside the geometric reach annulus. The solver clamps; it does not stretch bones.'};}
 if(job==='plant'){if(o.hip<.8||o.hip>2.5||Math.abs(o.slope)>40||!['surface','flat'].includes(o.method))throw new RangeError('Use hip 0.8–2.5 m, slope ±40°, surface/flat orientation.');
 const a=o.slope*rad,n=[-Math.sin(a),Math.cos(a)],sole=[o.x,o.y+Math.tan(a)*o.x],target=[sole[0]+n[0]*.12,sole[1]+n[1]*.12],actual=twoBone([0,o.hip],target,1,1,1),reference=twoBone([0,o.hip],target,1,1,1),angle=o.method==='surface'?a:0,centre=[actual.points[2][0]-n[0]*.12,actual.points[2][1]-n[1]*.12],heel=[centre[0]-.25*Math.cos(angle),centre[1]-.25*Math.sin(angle)],toe=[centre[0]+.25*Math.cos(angle),centre[1]+.25*Math.sin(angle)],clear=p=>(p[0]-sole[0])*n[0]+(p[1]-sole[1])*n[1],heelGap=clear(heel),toeGap=clear(toe);
 return {actual,reference,target,sole,heel,toe,normal:n,accepted:actual.error<=.02&&Math.max(Math.abs(heelGap),Math.abs(toeGap))<=.02,metrics:{error:actual.error,referenceError:reference.error,heelGap,toeGap},trace:[actual.points],note:'Ankle position alone cannot plant a sole. Signed gaps are measured perpendicular to the infinite ground plane; negative means penetration. This is one static foot, not gait or balance.'};}
 const target=[o.x,o.y],actual=ccd(target,o.budget,o.limit),reference=ccd(target,80,o.limit);return {actual,reference,target,accepted:actual.error<=.02,metrics:{error:actual.error,referenceError:reference.error,sweeps:actual.used,stops:actual.atStops},trace:actual.trace,note:'Each sweep rotates distal joints before proximal ones. The 80-sweep comparison uses identical start and stops; it is a higher-budget local solver, not proof of a global optimum or reachability.'};
}
