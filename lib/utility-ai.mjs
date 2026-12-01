// A deterministic decision model. Scores express authored preferences, not probabilities.
const clamp=value=>Math.max(0,Math.min(1,value));
export const scenarios={
 combat:{title:'Combat triage',inputs:[{key:'health',label:'Health',meaning:'0 = critical, 1 = healthy'},{key:'threat',label:'Incoming threat',meaning:'0 = calm, 1 = severe'},{key:'distance',label:'Target distance',meaning:'0 = close, 1 = far'}],resourceLabel:'Medical kit available',biasLabel:'Recovery weight',initial:{health:.52,threat:.2,distance:.5,resource:1},task:'Keep a near-tie from flickering, then react to a threat spike and loss of a medical kit.',use:'Explainable attack, recovery and retreat choices from measured combat context.',avoid:'Scores do not provide aiming, tactical navigation, damage simulation or guaranteed survival.'},
 worker:{title:'Maintenance dispatch',inputs:[{key:'damage',label:'Repair urgency',meaning:'0 = intact, 1 = critical damage'},{key:'backlog',label:'Haul backlog',meaning:'0 = empty, 1 = full'},{key:'fatigue',label:'Worker fatigue',meaning:'0 = rested, 1 = exhausted'}],resourceLabel:'Repair part available',biasLabel:'Repair weight',initial:{damage:.5,backlog:.58,fatigue:.4,resource:1},task:'Compare repair and hauling near a tie; then exhaust the worker or remove its repair part.',use:'Selecting one maintenance job when urgency, workload and fatigue compete.',avoid:'This selects a job; it does not allocate multiple workers, reserve resources or schedule execution.'},
 survival:{title:'Expedition needs',inputs:[{key:'thirst',label:'Thirst',meaning:'0 = hydrated, 1 = urgent'},{key:'hunger',label:'Hunger',meaning:'0 = fed, 1 = urgent'},{key:'exposure',label:'Weather exposure',meaning:'0 = sheltered, 1 = severe'}],resourceLabel:'Water available',biasLabel:'Hydration weight',initial:{thirst:.5,hunger:.58,exposure:.4,resource:1},task:'Balance drinking and foraging, then introduce dangerous exposure and unavailable water.',use:'A survival agent choosing which need to address next under eligibility constraints.',avoid:'These normalized needs are authored inputs, not physiological or weather predictions.'}
};
function normalized(value,key){if(!Number.isFinite(value)||value<0||value>1)throw new Error(`${key} must be a finite value from 0 to 1`);return value;}
export function evaluate(kind,inputs,bias=1,current=null,margin=.15){
 const config=scenarios[kind];if(!config)throw new Error('Unknown utility scenario');
 if(!Number.isFinite(bias)||bias<.5||bias>2)throw new Error('Bias must be 0.5–2');
 if(!Number.isFinite(margin)||margin<0||margin>.5)throw new Error('Switch margin must be 0–0.5');
 for(const {key} of config.inputs)normalized(inputs?.[key],key);const resource=normalized(inputs?.resource,'resource')>=.5;
 let rows;
 const row=(name,score,eligible,why,blocked)=>({name,score:clamp(score),eligible,reason:eligible?why:blocked});
 if(kind==='combat'){
  const {health,threat,distance}=inputs;
  rows=[row('Attack',.55*(1-distance)+.45*health-.2*threat,distance<=.8&&health>.1,'Close target and healthy operator support attacking.',distance>.8?'Target outside attack range.':'Health too low to attack.'),row('Heal',(1-health)*bias,resource&&health<.95,'Missing health weighted by recovery policy.',!resource?'No medical kit.':'Health already near full.'),row('Retreat',.65*threat+.35*(1-health),true,'Threat and missing health support withdrawal.','')];
 }else if(kind==='worker'){
  const {damage,backlog,fatigue}=inputs;
  rows=[row('Repair',damage*bias,resource&&damage>.02,'Damage urgency weighted by repair policy.',!resource?'No repair part.':'No meaningful damage.'),row('Haul',backlog*(1-.35*fatigue),backlog>.02,'Backlog value discounted by fatigue.','No haul backlog.'),row('Rest',fatigue,true,'Fatigue supports resting.','')];
 }else{
  const {thirst,hunger,exposure}=inputs;
  rows=[row('Drink',thirst*bias,resource&&thirst>.02,'Thirst weighted by hydration policy.',!resource?'No water available.':'No meaningful thirst.'),row('Forage',hunger*(1-.35*exposure),exposure<.9,'Hunger value discounted by exposure.','Exposure too severe to forage.'),row('Shelter',exposure,true,'Exposure supports seeking shelter.','')];
 }
 const ranked=rows.filter(r=>r.eligible).sort((a,b)=>b.score-a.score);
 const best=ranked[0],previous=rows.find(r=>r.name===current&&r.eligible);
 const gap=best.score-(previous?previous.score:(ranked[1]?.score??0));
 const retained=!!previous&&previous.name!==best.name&&gap<=margin;
 return {rows,selected:retained?previous.name:best.name,best:best.name,retained,gap};
}
export const stressInputs={
 combat:[{health:.52,threat:.2,distance:.5,resource:1},{health:.54,threat:.2,distance:.5,resource:1},{health:.52,threat:.2,distance:.5,resource:1},{health:.54,threat:.2,distance:.5,resource:1},{health:.52,threat:.95,distance:.5,resource:1},{health:.18,threat:.25,distance:.5,resource:1},{health:.18,threat:.25,distance:.5,resource:0},{health:.9,threat:.1,distance:.1,resource:1}],
 worker:[{damage:.5,backlog:.58,fatigue:.4,resource:1},{damage:.49,backlog:.58,fatigue:.4,resource:1},{damage:.51,backlog:.58,fatigue:.4,resource:1},{damage:.49,backlog:.58,fatigue:.4,resource:1},{damage:.5,backlog:.58,fatigue:.95,resource:1},{damage:.95,backlog:.58,fatigue:.3,resource:1},{damage:.95,backlog:.58,fatigue:.3,resource:0},{damage:.8,backlog:.2,fatigue:.2,resource:1}],
 survival:[{thirst:.5,hunger:.58,exposure:.4,resource:1},{thirst:.49,hunger:.58,exposure:.4,resource:1},{thirst:.51,hunger:.58,exposure:.4,resource:1},{thirst:.49,hunger:.58,exposure:.4,resource:1},{thirst:.5,hunger:.58,exposure:.95,resource:1},{thirst:.95,hunger:.58,exposure:.3,resource:1},{thirst:.95,hunger:.58,exposure:.3,resource:0},{thirst:.8,hunger:.2,exposure:.2,resource:1}]
};
export function simulate(kind,sequence=stressInputs[kind],bias=1,margin=.15){
 if(!Array.isArray(sequence)||sequence.length>512)throw new Error('Provide at most 512 input frames');
 let current=null,switches=0;const frames=[];
 for(const inputs of sequence){const decision=evaluate(kind,inputs,bias,current,margin);if(current!==null&&current!==decision.selected)switches++;current=decision.selected;frames.push({inputs:{...inputs},...decision});}
 return {frames,switches};
}
