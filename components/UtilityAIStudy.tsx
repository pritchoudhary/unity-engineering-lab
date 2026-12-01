'use client';

import {useMemo,useState} from 'react';
import {evaluate,simulate,scenarios,stressInputs,type Kind,type Inputs,type Decision} from '../lib/utility-ai.mjs';
import styles from './UtilityAIStudy.module.css';

const kinds:Kind[]=['combat','worker','survival'];
const accents:Record<Kind,string>={combat:'TACTICAL RESPONSE / SECTOR 03',worker:'SERVICE DISPATCH / BAY 04',survival:'FIELD EXPEDITION / RIDGE CAMP'};
const presets:Record<Kind,{label:string;inputs:Inputs}[]>={
 combat:[{label:'Near tie',inputs:{health:.52,threat:.2,distance:.5,resource:1}},{label:'Threat spike',inputs:{health:.52,threat:.95,distance:.5,resource:1}},{label:'Critical / no kit',inputs:{health:.18,threat:.25,distance:.5,resource:0}}],
 worker:[{label:'Competing jobs',inputs:{damage:.5,backlog:.58,fatigue:.4,resource:1}},{label:'Exhausted worker',inputs:{damage:.5,backlog:.58,fatigue:.95,resource:1}},{label:'Urgent / no part',inputs:{damage:.95,backlog:.58,fatigue:.3,resource:0}}],
 survival:[{label:'Competing needs',inputs:{thirst:.5,hunger:.58,exposure:.4,resource:1}},{label:'Severe weather',inputs:{thirst:.5,hunger:.58,exposure:.95,resource:1}},{label:'Thirsty / dry source',inputs:{thirst:.95,hunger:.58,exposure:.3,resource:0}}]
};

export default function UtilityAIStudy(){
 const [kind,setKind]=useState<Kind>('combat');
 return <section className={styles.suite} aria-label="Utility AI practical applications">
  <nav className={styles.tabs} aria-label="Utility AI scenarios">{kinds.map(k=><button key={k} type="button" aria-pressed={kind===k} onClick={()=>setKind(k)}>{scenarios[k].title}</button>)}</nav>
  <Lesson key={kind} kind={kind}/>
 </section>;
}

function Lesson({kind}:{kind:Kind}){
 const config=scenarios[kind];
 const [sequence,setSequence]=useState<Inputs[]>([{...config.initial}]);
 const [cursor,setCursor]=useState(0);
 const [draft,setDraft]=useState<Inputs>({...config.initial});
 const [pending,setPending]=useState(false);
 const [bias,setBias]=useState(1);
 const [margin,setMargin]=useState(.15);
 const tuned=useMemo(()=>simulate(kind,sequence,bias,margin),[kind,sequence,bias,margin]);
 const fixed=useMemo(()=>simulate(kind,sequence,1,.15),[kind,sequence]);
 const current=tuned.frames[cursor],fixedCurrent=fixed.frames[cursor];
 const shown=pending?evaluate(kind,draft,bias,current.selected,margin):current;
 const shownReference=pending?evaluate(kind,draft,1,fixedCurrent.selected,.15):fixedCurrent;
 const inputs=pending?draft:sequence[cursor];
 const inspectedSwitches=countSwitches(tuned.frames.slice(0,cursor+1));
 const fixedSwitches=countSwitches(fixed.frames.slice(0,cursor+1));
 const canCommit=cursor<511;
 function edit(key:string,value:number){setDraft({...inputs,[key]:value});setPending(true)}
 function apply(next:Inputs=draft){const branch=[...sequence.slice(0,cursor+1),{...next}];setSequence(branch);setCursor(branch.length-1);setDraft({...next});setPending(false)}
 function inspect(index:number){setCursor(index);setDraft({...sequence[index]});setPending(false)}
 function stress(){const next=stressInputs[kind].map(input=>({...input}));setSequence(next);setCursor(next.length-1);setDraft({...next[next.length-1]});setPending(false)}
 function reset(){setSequence([{...config.initial}]);setCursor(0);setDraft({...config.initial});setPending(false);setBias(1);setMargin(.15)}
 const selectedRow=shown.rows.find(row=>row.name===shown.selected)!;
 const retainedRow=shown.rows.find(row=>row.name===shown.best)!;
 return <div className={styles.lesson}>
  <header className={styles.intro}><span className={styles.eyebrow}>CONTEXT → ELIGIBILITY → PREFERENCE → DECISION</span><h2>{config.title}</h2><p>{config.task}</p></header>
  <div className={styles.workspace}>
   <div className={styles.monitor}>
    <Scene kind={kind} inputs={inputs} decision={shown}/>
    <div className={styles.readout} aria-live="polite"><div className={styles.readoutTop}><span>{pending?'NEXT DECISION PREVIEW':'INSPECTED DECISION'}</span><span>{pending?'Not yet applied':`Step ${cursor+1} / ${sequence.length}`}</span></div><strong>{shown.selected}</strong><p>{shown.retained?`${shown.best} scores higher, but its ${shown.gap.toFixed(3)} advantage does not exceed your ${margin.toFixed(2)} switch margin.`:selectedRow.reason}</p><div className={styles.scoreNote}>Chosen utility <b>{selectedRow.score.toFixed(3)}</b><span>Highest eligible <b>{retainedRow.score.toFixed(3)}</b></span></div></div>
    <div className={styles.comparison} aria-label="Decision comparison"><div><span>Your policy</span><strong>{shown.selected}</strong><small>{inspectedSwitches} switches through step {cursor+1}</small></div><div><span>Fixed reference</span><strong>{shownReference.selected}</strong><small>{fixedSwitches} switches · weight 1.00 / margin 0.15</small></div></div>
   </div>
   <div className={styles.console}>
    <div className={styles.consoleTitle}><span className={styles.eyebrow}>01 / CHANGE THE SITUATION</span><h3>What does the agent know?</h3><p>Edit a measured input, then apply the decision. Nothing advances on its own.</p></div>
    <div className={styles.controls}>{config.inputs.map(({key,label,meaning})=><label key={key} className={styles.control}><span>{label}<output>{inputs[key].toFixed(2)}</output></span><input type="range" min="0" max="1" step=".01" value={inputs[key]} onChange={e=>edit(key,+e.target.value)}/><small>{meaning}</small></label>)}
     <label className={styles.resource}><input type="checkbox" checked={inputs.resource>=.5} onChange={e=>edit('resource',e.target.checked?1:0)}/><span>{config.resourceLabel}<small>Availability is a guard. A high score cannot override it.</small></span></label>
    </div>
    <div className={styles.presetRow} aria-label="Repeatable situations">{presets[kind].map(preset=><button type="button" key={preset.label} onClick={()=>{setDraft({...preset.inputs});setPending(true)}}>{preset.label}</button>)}</div>
    <button type="button" className={styles.apply} disabled={!canCommit} onClick={()=>apply(inputs)}>Apply decision</button>
    <p className={styles.caption}>{pending?'The scene and scores preview the next input; Apply records it in both policies.':`Current action: ${current.selected}. Repeating the same input records another decision, not elapsed time.`}</p>
    {!canCommit&&<p className={styles.caption}>The 512-step inspection limit is reached. Reset, load the short stress test or branch from an earlier step.</p>}
    <details className={styles.policy} open><summary>02 / Tune the decision policy</summary>
     <label className={styles.control}><span>{config.biasLabel}<output>{bias.toFixed(2)}×</output></span><input type="range" min=".5" max="2" step=".05" value={bias} onChange={e=>setBias(+e.target.value)}/><small>Only this action’s preference is weighted. Scores saturate at 1.</small></label>
     <label className={styles.control}><span>Switch margin<output>{margin.toFixed(2)}</output></span><input type="range" min="0" max=".5" step=".01" value={margin} onChange={e=>setMargin(+e.target.value)}/><small>A challenger must exceed the current eligible action by more than this amount.</small></label>
     <div className={styles.presetRow} aria-label="Decision policy presets"><button type="button" onClick={()=>{setBias(1);setMargin(0)}}>Immediate · 0.00</button><button type="button" onClick={()=>{setBias(1);setMargin(.15)}}>Reference · 0.15</button><button type="button" onClick={()=>{setBias(1);setMargin(.35)}}>Committed · 0.35</button></div><p className={styles.caption}>Policy edits replay the recorded input sequence. The fixed reference always keeps weight 1.00 and margin 0.15.</p>
    </details>
   </div>
  </div>
  <section className={styles.trace} aria-label="Repeatable stress and decision inspection"><div className={styles.traceHeading}><div><span className={styles.eyebrow}>03 / REPEAT THE SAME INPUTS</span><h3>Stable decisions—or slow reactions?</h3></div><div className={styles.presetRow}><button type="button" className={styles.stress} onClick={stress}>Load 8-step stress test</button><button type="button" onClick={reset}>Reset scenario</button></div></div><p>The stress sequence alternates near a tie, then adds urgency and removes a resource. Compare Immediate with Committed; inspect the first disagreement.</p>
   <label className={styles.control}><span>Inspect recorded decision<output>{cursor+1} / {sequence.length}</output></span><input type="range" min="0" max={sequence.length-1} step="1" value={cursor} onChange={e=>inspect(+e.target.value)}/></label>
   <div className={styles.transport}><button type="button" disabled={cursor===0} onClick={()=>inspect(cursor-1)}>Previous step</button><button type="button" disabled={cursor===sequence.length-1} onClick={()=>inspect(cursor+1)}>Next step</button><span>{pending?'A situation edit is awaiting Apply.':`Inspecting ${cursor===0?'the initial choice':'a committed choice'}.`}</span></div>
   <div className={styles.steps} role="group" aria-label="Recorded decision steps">{tuned.frames.map((frame,i)=><button type="button" key={i} aria-pressed={cursor===i} onClick={()=>inspect(i)}><span>{i+1}</span>{frame.selected}{frame.selected!==fixed.frames[i].selected&&<small>differs from reference</small>}</button>)}</div>
   <p className={styles.caption}>Applying at an earlier step replaces the later branch. The initial choice is not counted as a switch. A situation preview is not included in the recorded switch counts.</p>
  </section>
  <section className={styles.evidence} aria-label="Action scores and eligibility"><div><span className={styles.eyebrow}>04 / INSPECT THE EVIDENCE</span><h3>Why this action?</h3><p>Scores are authored preferences from 0 to 1, not success probabilities. Ineligible actions remain visible so you can see why a tempting choice was excluded.</p></div><div className={styles.tableWrap}><table><caption>{pending?'Next-input preview':'Recorded step'} · same inputs for both policies</caption><thead><tr><th scope="col">Action</th><th scope="col">Your score</th><th scope="col">Reference</th><th scope="col">Eligibility and evidence</th></tr></thead><tbody>{shown.rows.map(row=>{const ref=shownReference.rows.find(r=>r.name===row.name)!;return <tr key={row.name} className={row.name===shown.selected?styles.chosenRow:''}><th scope="row">{row.name}{row.name===shown.selected&&<small>chosen</small>}</th><td><div className={styles.bar} aria-hidden="true"><span style={{width:`${row.score*100}%`}}/></div><strong>{row.score.toFixed(3)}</strong></td><td>{ref.score.toFixed(3)}{row.name===shownReference.selected&&<small>chosen</small>}</td><td><b className={row.eligible?styles.eligible:styles.blocked}>{row.eligible?'Eligible':'Blocked'}</b><span>{row.reason}</span></td></tr>})}</tbody></table></div>
  </section>
  <div className={styles.notes}><article><h3>Where to use it</h3><p>{config.use}</p></article><article><h3>Where it stops</h3><p>{config.avoid}</p></article><article><h3>Your challenge</h3><p>Load the stress test and set the margin to zero. Then raise it to 0.35. Which small switches disappear, and which urgent response is delayed? Remove a resource and explain why its action must be abandoned even with a large margin.</p></article></div>
  <details className={styles.mapping}><summary>How this maps to Unity</summary><p>A decision controller evaluates eligible actions, scores context and retains an eligible current action until a challenger clears the switch margin. A separate state machine executes the selected behavior. Re-evaluate when relevant context changes; choosing an action does not complete the job.</p><p>This is a JavaScript browser teaching model. Corresponding C# model checks and Unity scene/build review have separate evidence; this page is not an embedded Unity WebGL player.</p></details>
 </div>;
}

function countSwitches(frames:{selected:string}[]){return frames.reduce((count,frame,i)=>count+(i>0&&frame.selected!==frames[i-1].selected?1:0),0)}

function Scene({kind,inputs,decision}:{kind:Kind;inputs:Inputs;decision:Decision}){
 const chosen=decision.selected;
 const on=(action:string)=>chosen===action;
 const color=(action:string)=>on(action)?'#f0a975':'#76968b';
 const text='#e4eee6',muted='#a5bdb0';
 return <svg className={styles.scene} viewBox="0 0 720 430" role="img" aria-label={`${scenarios[kind].title}. Selected action: ${chosen}. ${decision.retained?'Current action retained by switch margin.':'Highest eligible preference selected.'}`}>
  <rect width="720" height="430" fill="#132d29"/><path d="M35 345H685M35 275H685M35 205H685M35 135H685M100 95V375M200 95V375M300 95V375M400 95V375M500 95V375M600 95V375" stroke="#25443b"/>
  <text x="32" y="38" fill={muted} fontSize="14" letterSpacing="1.3">{accents[kind]}</text>
  {kind==='combat'?<>
   <path d="M70 180V300H195V180Z" fill="#2c4f43" stroke={color('Retreat')} strokeWidth={on('Retreat')?4:2}/><path d="M87 196h90m-90 20h90m-90 20h90" stroke="#577368"/><text x="76" y="327" fill={color('Retreat')} fontSize="18">RETREAT</text>
   <rect x="298" y="295" width="85" height="65" rx="7" fill="#375b4a" stroke={color('Heal')} strokeWidth={on('Heal')?4:2}/><path d="M340 308v38m-19-19h38" stroke={inputs.resource>=.5?'#d8e9dc':'#6e7e73'} strokeWidth="7"/>{inputs.resource<.5&&<path d="m306 302 69 50" stroke="#efad83" strokeWidth="4"/>}<text x="306" y="389" fill={color('Heal')} fontSize="18">RECOVER</text>
   <path d={`M${on('Retreat')?175:on('Heal')?335:340} ${on('Heal')?285:210}  ${505+inputs.distance*100} 180`} stroke={color('Attack')} strokeWidth="3" strokeDasharray="7 7"/>
   <circle cx={on('Retreat')?175:on('Heal')?335:340} cy={on('Heal')?285:210} r="23" fill="#c9dfd1" stroke="#142d28" strokeWidth="5"/><path d={`M${520+inputs.distance*100} 150v58m-20-29h40`} stroke="#ecaa78" strokeWidth="4"/><circle cx={520+inputs.distance*100} cy="179" r="33" fill="none" stroke={color('Attack')} strokeWidth="2"/>
   <text x="513" y="245" fill={color('Attack')} fontSize="18">TARGET</text><rect x="265" y="111" width="150" height="12" rx="6" fill="#365348"/><rect x="265" y="111" width={150*inputs.health} height="12" rx="6" fill="#b0d7ba"/><text x="265" y="99" fill={text} fontSize="16">HEALTH {Math.round(inputs.health*100)}%</text><path d="M570 78 530 105m35-2-14 30" stroke="#efad83" strokeWidth={2+inputs.threat*9} opacity={.3+inputs.threat*.7}/>
  </>:kind==='worker'?<>
   <rect x="65" y="135" width="150" height="155" rx="8" fill="#315346" stroke={color('Repair')} strokeWidth={on('Repair')?4:2}/><path d="M92 160h95v55H92Zm0 70h95" stroke="#89a493" fill="none" strokeWidth="3"/><path d="m141 154-12 25 22 10-15 24" stroke="#efad83" strokeWidth={2+inputs.damage*5}/><text x="70" y="321" fill={color('Repair')} fontSize="19">REPAIR RIG</text><text x="72" y="112" fill={muted} fontSize="16">URGENCY {Math.round(inputs.damage*100)}%</text>
   <path d="M470 290h170m-155 0V125m0 55h145" stroke="#719184" strokeWidth="4"/>{[0,1,2,3,4,5].map(i=><rect key={i} x={495+(i%3)*43} y={i<3?238:193} width="35" height="40" rx="3" fill={inputs.backlog>i/6?'#ae9469':'#244337'} stroke={color('Haul')}/>)}<text x="480" y="321" fill={color('Haul')} fontSize="19">HAUL QUEUE</text>
   <path d="M260 340h150m-125 0v35m100-35v35" stroke={color('Rest')} strokeWidth={on('Rest')?6:4}/><text x="293" y="405" fill={color('Rest')} fontSize="18">REST</text><circle cx={on('Repair')?235:on('Haul')?455:335} cy={on('Rest')?315:230} r="23" fill="#c9dfd1" stroke="#142d28" strokeWidth="5"/>
   <rect x="278" y="88" width="136" height="12" rx="6" fill="#365348"/><rect x="278" y="88" width={136*inputs.fatigue} height="12" rx="6" fill="#e3ab78"/><text x="278" y="77" fill={text} fontSize="15">FATIGUE {Math.round(inputs.fatigue*100)}%</text><text x="76" y="357" fill={inputs.resource>=.5?muted:'#f0ba94'} fontSize="16">{inputs.resource>=.5?'PART READY':'PART UNAVAILABLE'}</text>
  </>:<>
   <path d="m20 220 140-125 135 125 105-120 100 120 110-85 100 85v175H20Z" fill="#203f36"/><path d="M30 335q150-75 300 0t350 0" stroke="#6d8e78" fill="none" strokeWidth="3"/>
   <path d="M80 270q45-40 90 0t90 0v50H80Z" fill={inputs.resource>=.5?'#507c7a':'#3a4f43'} stroke={color('Drink')} strokeWidth={on('Drink')?4:2}/>{inputs.resource<.5&&<path d="m100 278 130 27" stroke="#edb27e" strokeWidth="4"/>}<text x="92" y="349" fill={color('Drink')} fontSize="18">WATER SOURCE</text>
   <path d="m470 290 75-125 85 125Z" fill="#54725a" stroke={color('Shelter')} strokeWidth={on('Shelter')?4:2}/><path d="m545 225 30 65h-60Z" fill="#182e25"/><text x="498" y="325" fill={color('Shelter')} fontSize="18">SHELTER</text>
   <path d="M325 250v85m-25-45 25-25 25 25" stroke={color('Forage')} strokeWidth="5"/><circle cx="301" cy="266" r="13" fill="#bfa16c"/><circle cx="347" cy="276" r="13" fill="#bfa16c"/><text x="300" y="364" fill={color('Forage')} fontSize="18">FORAGE</text>
   <circle cx={on('Drink')?235:on('Shelter')?495:365} cy={on('Drink')?286:on('Shelter')?290:310} r="20" fill="#d5e3cf" stroke="#142d28" strokeWidth="5"/>
   {Array.from({length:Math.round(inputs.exposure*12)},(_,i)=><path key={i} d={`m${275+i*26} ${80+(i%3)*15}-10 24`} stroke="#a9c8c4" strokeWidth="3"/>)}<text x="35" y="77" fill={muted} fontSize="16">THIRST {Math.round(inputs.thirst*100)}% · HUNGER {Math.round(inputs.hunger*100)}%</text>
  </>}
 </svg>;
}
