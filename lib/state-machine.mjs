// Deterministic event/timer teaching model. Each input makes at most one transition.
export const scenarios = {
 guard: {title:'Warehouse watch', states:['Patrol','Alert','Chase','Search'], events:['See intruder','Lose sight','Reach last position'], initial:'Patrol', reference:1.5, unit:'Confirmation / search seconds', task:'Lose a brief sighting before confirmation, then compare a sustained sighting.', use:'Small, explicit enemy behavior with observable decisions.', avoid:'Many competing needs or deeply nested behavior; use utility scoring or a behavior tree.'},
 door: {title:'Loading-bay interlock',states:['Closed','Opening','Open','Closing'],events:['Request open','Request close','Block sensor','Clear sensor'], initial:'Closed',reference:1.5,unit:'Travel seconds',task:'Start closing, obstruct the sensor, then retry only after clearing it.',use:'A door lifecycle with an explicit obstruction guard.',avoid:'Real safety control: this is a discrete teaching model without redundant sensors or physical clearance guarantees.'},
 ability: {title:'Pulse launcher',states:['Ready','Charging','Cooldown'],events:['Press trigger','Release trigger','Interrupt'],initial:'Ready',reference:1.5,unit:'Minimum charge / cooldown seconds',task:'Try a short charge, a complete charge, and an interruption.',use:'An ability with legal inputs, charge requirements and cooldown.',avoid:'Overlapping abilities, queued combo inputs or animation authority without a richer orchestration layer.'}
};
export function initial(kind){if(!scenarios[kind])throw new Error('Unknown scenario');return {state:scenarios[kind].initial,time:0,age:0,blocked:false,shots:0,rejected:0,transitions:0,log:[]};}
export function step(kind,prev,event,seconds=0,threshold=1.5){
 if(!Number.isFinite(threshold)||threshold<.25||threshold>4)throw new Error('Timing must be 0.25–4 seconds');
 if(event!=='Advance'&&!scenarios[kind]?.events.includes(event))throw new Error('Unknown event');
 if(event==='Advance'&&(!Number.isFinite(seconds)||seconds<0||seconds>10))throw new Error('Advance must be 0–10 seconds');
 const s={...prev,log:[...prev.log]},from=s.state; let reason='',to=from;
 if(event==='Advance'){
  let remaining=seconds;
  // Consume exact timer boundaries, including remainder after a state change.
  while(remaining>0){const timed=kind==='guard'&&(s.state==='Alert'||s.state==='Search')||kind==='door'&&(s.state==='Opening'||s.state==='Closing')||kind==='ability'&&s.state==='Cooldown';
   const amount=timed?Math.min(remaining,Math.max(0,threshold-s.age)):remaining;s.age+=amount;s.time+=amount;remaining-=amount;
   if(timed&&s.age>=threshold-1e-9){const old=s.state;s.state=kind==='guard'?(old==='Alert'?'Chase':'Patrol'):kind==='door'?(old==='Opening'?'Open':'Closed'):'Ready';s.age=0;s.transitions++;s.log.push({time:s.time,from:old,to:s.state,event:'Timer',reason:'Timing threshold reached'});}else break;
  }
  return s;
 }
 if(kind==='guard'){
  if(event==='See intruder'&&(from==='Patrol'||from==='Search')){to='Alert';reason='Sighting starts confirmation';}
  if(event==='Lose sight'&&from==='Alert'){to='Patrol';reason='Brief sighting not confirmed';}
  if(event==='Lose sight'&&from==='Chase'){to='Search';reason='Search remembered location';}
  if(event==='Reach last position'&&from==='Search'){to='Patrol';reason='Search complete';}
 }else if(kind==='door'){
  if(event==='Block sensor'){s.blocked=true;if(from==='Closing'){to='Opening';reason='Obstruction reverses closure';}else reason='Obstruction latched';}
  if(event==='Clear sensor'){s.blocked=false;reason='Sensor cleared';}
  if(event==='Request open'&&(from==='Closed'||from==='Closing')){to='Opening';reason='Opening requested';}
  if(event==='Request close'&&from==='Open'&&!s.blocked){to='Closing';reason='Sensor permits closure';}
 }else{
  if(event==='Press trigger'&&from==='Ready'){to='Charging';reason='Charge started';}
  if(event==='Release trigger'&&from==='Charging'){to=s.age>=threshold?'Cooldown':'Ready';reason=s.age>=threshold?'Pulse fired':'Released before charge completed';if(s.age>=threshold)s.shots++;else s.rejected++;}
  if(event==='Interrupt'&&from==='Charging'){to='Cooldown';reason='Interrupted: cooldown, no shot';}
 }
 if(to!==from){s.state=to;s.age=0;s.transitions++;}else if(!reason){s.rejected++;reason=kind==='door'&&event==='Request close'&&s.blocked?'Rejected: obstruction sensor active':'Rejected: input illegal in current state';}
 s.log.push({time:s.time,from,to:s.state,event,reason});return s;
}
export const stressScripts={
 guard:[['See intruder'],['Advance',.5],['Lose sight'],['See intruder'],['Advance',2],['Lose sight'],['Advance',2]],
 door:[['Request open'],['Advance',2],['Request close'],['Advance',.5],['Block sensor'],['Advance',2],['Request close'],['Clear sensor'],['Request close'],['Advance',2]],
 ability:[['Press trigger'],['Advance',.5],['Release trigger'],['Press trigger'],['Advance',2],['Release trigger'],['Press trigger'],['Advance',2],['Press trigger'],['Interrupt'],['Advance',2]]
};
export function replay(kind,actions,threshold=1.5){return actions.reduce((s,[event,dt])=>step(kind,s,event,dt??0,threshold),initial(kind));}
