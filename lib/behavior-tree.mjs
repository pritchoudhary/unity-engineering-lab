/** Original bounded behavior-tree teaching model. One tick is one decision/movement step, not a measured second. */
export const BT_CASES=['patrol','rescue','repair'];
const leaf=(id,kind)=>({id,kind});
export function treeFor(kind){
 if(kind==='patrol')return {id:'priority',kind:'selector',children:[{id:'alarm-branch',kind:'sequence',children:[leaf('threat','condition'),leaf('beacon','action'),leaf('alarm','action')]},leaf('patrol','action')]};
 if(kind==='rescue')return {id:'rescue',kind:'sequence',children:[leaf('kit','action'),leaf('patient','action'),leaf('treat','action')]};
 if(kind==='repair')return {id:'repair',kind:'sequence',children:[leaf('isolate','action'),{id:'retry',kind:'retry',children:[leaf('calibrate','action')]}]};
 throw new RangeError('Unknown behavior-tree application');
}
export function createBehavior(kind='patrol',options={}){
 const settings={reactive:options.reactive??true,confirmTicks:options.confirmTicks??1,treatTicks:options.treatTicks??2,maxAttempts:options.maxAttempts??3,faults:options.faults??2};
 if(typeof settings.reactive!=='boolean')throw new RangeError('reactive');
 for(const [key,lo,hi]of[['confirmTicks',1,4],['treatTicks',1,4],['maxAttempts',1,5],['faults',0,5]])if(!Number.isInteger(settings[key])||settings[key]<lo||settings[key]>hi)throw new RangeError(key);
 return {kind,settings,tree:treeFor(kind),tick:0,x:0,threat:false,threatAge:0,alarm:false,alarmTick:null,hasKit:false,kitStock:true,treated:false,powerLive:true,repaired:false,attempts:0,faultsLeft:settings.faults,blocked:0,aborts:0,done:false,root:'IDLE',active:'Ready',memory:{},progress:{},trace:{},running:[],events:[]};
}
export function behaviorInput(s,event){
 if(!['threat','clear-threat','lose-kit','restock','power'].includes(event))throw new RangeError('Unknown input');
 if(event==='threat'){s.threat=true;s.threatAge=0;s.events.push('Alarm sensor activated');}
 if(event==='clear-threat'){s.threat=false;s.threatAge=0;s.alarm=false;s.events.push('Alarm sensor cleared');}
 if(event==='lose-kit'){s.hasKit=false;s.events.push('Medical kit removed');}
 if(event==='restock'){s.kitStock=!s.kitStock;s.events.push(s.kitStock?'Supply restocked':'Supply empty');}
 if(event==='power'){s.powerLive=!s.powerLive;s.events.push(s.powerLive?'Power restored':'Power isolated');}
 s.events=s.events.slice(-12);return s;
}
function action(s,id){
 s.active=id;
 const move=(target)=>{s.x+=Math.max(-2,Math.min(2,target-s.x));return Math.abs(s.x-target)<1e-9;};
 if(id==='patrol'){s.x=(s.x+1)%7;return 'RUNNING';}
 if(id==='beacon')return move(6)?'SUCCESS':'RUNNING';
 if(id==='alarm'){if(!s.alarm)s.alarmTick=s.tick;s.alarm=true;return 'SUCCESS';}
 if(id==='kit'){if(s.hasKit)return 'SUCCESS';if(!s.kitStock)return 'FAILURE';if(!move(0))return 'RUNNING';s.hasKit=true;return 'SUCCESS';}
 if(id==='patient')return move(6)?'SUCCESS':'RUNNING';
 if(id==='treat'){
  if(!s.hasKit){s.blocked++;s.events.push('Treatment blocked: kit missing');return 'FAILURE';}
  s.progress[id]=(s.progress[id]??0)+1;
  if(s.progress[id]<s.settings.treatTicks)return 'RUNNING';s.treated=true;return 'SUCCESS';
 }
 if(id==='isolate'){s.powerLive=false;return 'SUCCESS';}
 if(id==='calibrate'){
  if(s.powerLive){s.blocked++;s.events.push('Calibration blocked: live power');return 'FAILURE';}
  s.progress[id]=(s.progress[id]??0)+1;if(s.progress[id]<2)return 'RUNNING';
  s.progress[id]=0;s.attempts++;
  if(s.faultsLeft>0){s.faultsLeft--;s.events.push('Calibration attempt '+s.attempts+' failed');return 'FAILURE';}
  s.repaired=true;s.events.push('Calibration passed on attempt '+s.attempts);return 'SUCCESS';
 }
 throw new Error('Unknown action '+id);
}
function visit(s,n,active){
 let result;
 if(n.kind==='condition')result=s.threat&&s.threatAge>=s.settings.confirmTicks?'SUCCESS':'FAILURE';
 else if(n.kind==='action'){result=action(s,n.id);if(result==='RUNNING')active.push(n.id);}
 else if(n.kind==='retry'){
  result=visit(s,n.children[0],active);
  if(result==='FAILURE'){const failures=(s.memory[n.id]??0)+1;s.memory[n.id]=failures;result=failures<s.settings.maxAttempts?'RUNNING':'FAILURE';}
 }else{
  const sequence=n.kind==='sequence';let i=s.settings.reactive?0:s.memory[n.id]??0;
  result=sequence?'SUCCESS':'FAILURE';
  for(;i<n.children.length;i++){
   const child=visit(s,n.children[i],active);
   if(child==='RUNNING'){s.memory[n.id]=i;result=child;break;}
   if(child===(sequence?'FAILURE':'SUCCESS')){result=child;delete s.memory[n.id];break;}
  }
  if(result!=='RUNNING')delete s.memory[n.id];
 }
 s.trace[n.id]=result;return result;
}
export function tickBehavior(s,count=1){
 if(!Number.isInteger(count)||count<0||count>200)throw new RangeError('Tick count');
 for(let i=0;i<count;i++){
  s.tick++;if(s.done)continue;if(s.threat)s.threatAge++;
  s.trace={};const next=[];s.root=visit(s,s.tree,next);
  for(const id of s.running)if(!next.includes(id)&&!Object.hasOwn(s.trace,id)){s.progress[id]=0;s.aborts++;s.trace[id]='ABORTED';s.events.push('Aborted '+id);}
  const clearIdle=n=>{if(!Object.hasOwn(s.trace,n.id))delete s.memory[n.id];n.children?.forEach(clearIdle);};clearIdle(s.tree);
  s.running=next;
  if(s.kind!=='patrol'&&s.root!=='RUNNING'){s.done=true;s.active=s.root==='SUCCESS'?'Complete':'Stopped: retry/reset required';}
  s.events=s.events.slice(-12);
 }
 return s;
}
export function behaviorPair(kind,options={}){return {user:createBehavior(kind,options),reference:createBehavior(kind,{...options,reactive:true,maxAttempts:3})};}
export function behaviorEvidence(s){return {tick:s.tick,root:s.root,action:s.active,position:s.x,alarm:s.alarm,alarmTick:s.alarmTick,hasKit:s.hasKit,treated:s.treated,repaired:s.repaired,attempts:s.attempts,aborts:s.aborts,blocked:s.blocked};}
