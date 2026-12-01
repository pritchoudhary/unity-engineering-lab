'use client';

import {useMemo,useRef,useState,type CSSProperties,type KeyboardEvent} from 'react';
import {createMap,defaults,paint,solve,type Kind,type Options,type Map as CostMap} from '../lib/navigation-cost.mjs';
import styles from './NavigationCostStudy.module.css';

type Tool='inspect'|'paint'|'clear'|'wall'|'narrow'|'start'|'goal';
const kinds:Kind[]=['terrain','traffic','hazard'];
const stories:Record<Kind,{title:string;tag:string;task:string;layer:'terrain'|'traffic'|'hazard';weight:string;legend:string;use:string;avoid:string;challenge:string}>={
 terrain:{title:'Courier terrain',tag:'DELIVERY / TRAVERSAL EFFORT',task:'Send a courier across muddy ground or around the service road. The shortest route and the least costly route answer different questions.',layer:'terrain',weight:'Terrain penalty',legend:'Mud intensity',use:'Authored movement effort, roads versus difficult ground, or a movement class with terrain preferences.',avoid:'These costs are designer-authored units. They do not predict actual journey time or energy consumption without calibration.',challenge:'Keep the map fixed. Start at zero terrain penalty, then raise only that penalty until the road detour costs less than the direct muddy route.'},
 traffic:{title:'Warehouse dispatch',tag:'LOGISTICS / CONGESTION & ACCESS',task:'Move a worker through a busy aisle, then try a wide carrier. A congested route is expensive; a narrow aisle can be completely unavailable.',layer:'traffic',weight:'Congestion penalty',legend:'Occupancy intensity',use:'Planning around a sampled occupancy field and enforcing movement-class access restrictions.',avoid:'A frozen cost field does not simulate moving crowds, reserve an aisle or prevent two agents from colliding. Replan and coordinate separately.',challenge:'Compare pedestrian and carrier on the same occupancy snapshot. Explain why a narrow shortcut disappears for the carrier even when its congestion penalty is zero.'},
 hazard:{title:'Inspection patrol',tag:'FIELD OPERATIONS / EXPOSURE & EXCLUSION',task:'Choose between a short exposed crossing and a longer sheltered route. Separate a soft risk preference from a hard no-entry rule.',layer:'hazard',weight:'Exposure penalty',legend:'Hazard intensity',use:'Game-agent avoidance of authored hazards, tactical exposure or designer-painted exclusion zones.',avoid:'This grid is not a real emergency-routing or safety system. It omits uncertainty, body clearance, time-varying hazards and physical escape constraints.',challenge:'Raise exposure penalty while keeping the hard threshold fixed. Then lower only the threshold: which cells become illegal, and can the goal become unreachable?'}
};
const tools:{id:Tool;label:string}[]=[{id:'inspect',label:'Inspect'},{id:'paint',label:'Paint cost'},{id:'clear',label:'Clear cost'},{id:'wall',label:'Wall'},{id:'narrow',label:'Narrow aisle'},{id:'start',label:'Move start'},{id:'goal',label:'Move goal'}];
const number=(n:number)=>Number.isFinite(n)?n.toFixed(1):'Unreachable';

export default function NavigationCostStudy(){
 const [kind,setKind]=useState<Kind>('terrain');
 return <section className={styles.suite} aria-label="Navigation cost field practical applications">
  <nav className={styles.tabs} aria-label="Cost field scenarios">{kinds.map(k=><button type="button" key={k} aria-pressed={kind===k} onClick={()=>setKind(k)}>{stories[k].title}</button>)}</nav>
  <FieldLesson key={kind} kind={kind}/>
 </section>;
}

function FieldLesson({kind}:{kind:Kind}){
 const story=stories[kind];
 const [map,setMap]=useState<CostMap>(()=>createMap(kind));
 const [options,setOptions]=useState<Options>(()=>defaults(kind));
 const [committed,setCommitted]=useState(()=>({map:createMap(kind),options:defaults(kind)}));
 const [dirty,setDirty]=useState(false);
 const [tool,setTool]=useState<Tool>('inspect');
 const [brush,setBrush]=useState(.75);
 const [selected,setSelected]=useState(()=>createMap(kind).start);
 const [focus,setFocus]=useState(()=>createMap(kind).start);
 const [view,setView]=useState<'field'|'entry'>('field');
 const [message,setMessage]=useState('Inspect the computed field, or change one input and recompute deliberately.');
 const refs=useRef<(HTMLButtonElement|null)[]>([]);
 const result=useMemo(()=>solve(committed.map,committed.options),[committed]);
 const path=useMemo(()=>new Set(result.path),[result]);
 const reference=useMemo(()=>new Set(result.referencePath),[result]);
 const maxField=Math.max(1,...result.field.filter(Number.isFinite));
 const selectedCell=map.cells[selected];
 function changeOptions(next:Partial<Options>){setOptions(old=>({...old,...next}));setDirty(true);setMessage('Policy changed. Recompute to compare both routes under the new policy.');}
 function edit(id:number){
  setSelected(id);if(tool==='inspect')return;
  if((tool==='wall'||tool==='narrow')&&(id===map.start||id===map.goal)){setMessage('Move the start or goal before painting an access restriction on its cell.');return;}
  let next=map;
  if(tool==='start'||tool==='goal')next={...paint(map,id,'wall',0),[tool]:id};
  else if(tool==='wall')next=paint(map,id,'wall',map.cells[id].wall?0:1);
  else if(tool==='narrow')next=paint(map,id,'narrow',map.cells[id].narrow?0:1);
  else next=paint(map,id,story.layer,tool==='clear'?0:brush);
  setMap(next);setDirty(true);setMessage('Map edited. Existing field is hidden until you recompute; the reference will use the same edited map.');
 }
 function recompute(){setCommitted({map,options:{...options}});setDirty(false);setMessage('Field recomputed. Both routes use the same endpoints, legal cells and active cost policy.');}
 function reset(stress=false){const next=createMap(kind,stress),policy=defaults(kind);setMap(next);setOptions(policy);setCommitted({map:next,options:policy});setSelected(next.start);setFocus(next.start);setDirty(false);setTool(stress?'wall':'inspect');setMessage(stress?'Repeatable failure loaded: a solid divider disconnects start and goal. Wall is selected: reopen column 7, row 3, then recompute.':'Baseline restored. No simulation or movement runs automatically.');}
 function moveFocus(e:KeyboardEvent<HTMLButtonElement>,id:number){const x=id%map.width,y=Math.floor(id/map.width);let next=id;if(e.key==='ArrowLeft')next=y*map.width+Math.max(0,x-1);else if(e.key==='ArrowRight')next=y*map.width+Math.min(map.width-1,x+1);else if(e.key==='ArrowUp')next=Math.max(0,y-1)*map.width+x;else if(e.key==='ArrowDown')next=Math.min(map.height-1,y+1)*map.width+x;else return;e.preventDefault();setFocus(next);setSelected(next);refs.current[next]?.focus();}
 const legalCount=result.walkable.filter(Boolean).length;
 const domainTotal=(route:number[])=>route.slice(1).reduce((sum,id)=>sum+committed.map.cells[id][story.layer],0);
 const domainLabel=kind==='terrain'?'Mud crossed':kind==='traffic'?'Congestion encountered':'Exposure accumulated';
 const status=dirty?'Inputs changed — recompute before interpreting a route.':!result.metrics.reachable?'No legal route. A high cost and an impossible route are different outcomes.':result.metrics.cost<result.referenceMetrics.cost-1e-8?`Cost-aware route saves ${(result.referenceMetrics.cost-result.metrics.cost).toFixed(1)} authored cost units against the distance-only reference.`:'Both routes currently have equal active cost. Change a penalty or constraint to reveal a trade-off.';
 function heat(id:number):CSSProperties{if(dirty)return {};const ratio=view==='field'?result.field[id]/maxField:map.cells[id][story.layer];return {backgroundColor:Number.isFinite(ratio)?`hsl(${kind==='hazard'?20:kind==='traffic'?195:155} 25% ${24+Math.max(0,1-ratio)*17}%)`:'#21343a'};}
 return <div>
  <header className={styles.intro}><span className={styles.scenarioName}>{story.tag}</span><h2>{story.title}</h2><p>{story.task}</p></header>
  <div className={styles.workspace}>
   <div className={styles.field}>
    <div className={styles.fieldHeader}><strong>{dirty?'EDITED MAP / FIELD PENDING':view==='field'?'COST-TO-GO / GOAL = 0':'COST TO ENTER EACH CELL'}</strong><span>12 × 8 · cardinal steps · authored units</span></div>
    <div className={styles.boardScroll} role="region" aria-label="Scrollable field map"><div className={styles.grid} role="group" aria-label="Editable navigation cost map">{map.cells.map((cell,id)=>{
     const start=id===map.start,goal=id===map.goal,blocked=!dirty&&!result.walkable[id];
     const value=dirty?cell[story.layer].toFixed(2):view==='field'?Number.isFinite(result.field[id])?result.field[id].toFixed(0):'∞':result.walkable[id]?result.costs[id].toFixed(1):'×';
     const label=`Column ${id%map.width+1}, row ${Math.floor(id/map.width)+1}, ${start?'start, ':goal?'goal, ':''}${cell.wall?'wall':`${story.legend.toLowerCase()} ${cell[story.layer].toFixed(2)}${cell.narrow?', narrow aisle':''}`}${dirty?', awaiting recompute':`, ${blocked?'blocked':`entry cost ${result.costs[id].toFixed(2)}, cost to goal ${number(result.field[id])}`}${path.has(id)?', cost-aware route':''}${reference.has(id)?', distance-only reference':''}`}`;
     return <button type="button" key={id} ref={el=>{refs.current[id]=el}} className={styles.tile} style={heat(id)} tabIndex={id===focus?0:-1} data-wall={cell.wall||blocked} data-route={!dirty&&path.has(id)} data-reference={!dirty&&reference.has(id)} data-selected={selected===id} data-endpoint={start||goal} aria-label={label} aria-pressed={selected===id} onFocus={()=>{setFocus(id);setSelected(id)}} onKeyDown={e=>moveFocus(e,id)} onClick={()=>edit(id)}>{start?'A':goal?'G':cell.wall||blocked?'×':value}{cell.narrow&&!cell.wall&&<small>N</small>}</button>;
    })}</div></div>
    <div className={styles.legend}><span><i/>Cost-aware route</span><span><i className={styles.reference}/>Distance-only reference</span><span>A start · G goal · N narrow · × blocked · ∞ disconnected</span></div>
    <p className={styles.caption}>Arrow keys inspect neighboring cells. Enter or Space applies the selected tool. On a small screen, scroll the map sideways. {view==='entry'?'Entry numbers include the base cost of 1; shading shows the active layer’s intensity.':'Shading and numbers show remaining cost, not local intensity.'}</p>
    <div className={styles.inspector} aria-live="polite"><div><h3>Cell {selected%map.width+1}, {Math.floor(selected/map.width)+1}</h3><p>{selectedCell.wall?'Wall':`${story.legend}: ${selectedCell[story.layer].toFixed(2)}${selectedCell.narrow?' · narrow aisle':''}`}</p><strong>{dirty?'Pending':result.walkable[selected]?`${result.costs[selected].toFixed(2)} to enter`:'Blocked'}</strong></div><div><h3>Remaining cost to the goal</h3><strong>{dirty?'Recompute':number(result.field[selected])}</strong><p>The field includes future destination-entry costs. The goal is zero; the starting cell’s own entry cost is not charged.</p></div></div>
   </div>
   <div className={styles.console}>
    <header><span className={styles.eyebrow}>PAINT → RECOMPUTE → EXPLAIN</span><h3>Change the route’s meaning.</h3><p>Cost is a preference. Walls, movement access and the hazard threshold are legal constraints.</p></header>
    <label className={styles.control}><span>{story.weight}<output>{options.weight.toFixed(1)}×</output></span><input aria-label={story.weight} type="range" min="0" max="8" step=".25" value={options.weight} onChange={e=>changeOptions({weight:+e.target.value})}/><small>Entry cost = 1 + penalty × {story.legend.toLowerCase()}. Zero penalty compares geometric distance.</small></label>
    <label className={styles.control}><span>Movement class</span><select aria-label="Movement class" value={options.movement} onChange={e=>changeOptions({movement:e.target.value as Options['movement']})}><option value="pedestrian">Pedestrian · narrow allowed</option><option value="carrier">Wide carrier · narrow blocked</option></select><small>Class access is a binary authored rule; this grid does not calculate a physical body radius.</small></label>
    {kind==='hazard'&&<label className={styles.control}><span>Hard exclusion threshold<output>{options.threshold.toFixed(2)}</output></span><input aria-label="Hard exclusion threshold" type="range" min="0" max="1" step=".05" value={options.threshold} onChange={e=>changeOptions({threshold:+e.target.value})}/><small>Cells at or above this hazard level are blocked, independent of penalty weight.</small></label>}
    <fieldset className={styles.tools}><legend>Map tool</legend>{tools.map(t=><button key={t.id} type="button" aria-pressed={tool===t.id} onClick={()=>setTool(t.id)}>{t.label}</button>)}</fieldset>
    {tool==='paint'&&<label className={styles.control}><span>Brush intensity<output>{brush.toFixed(2)}</output></span><input aria-label="Brush intensity" type="range" min="0" max="1" step=".05" value={brush} onChange={e=>setBrush(+e.target.value)}/><small>Only the active {story.legend.toLowerCase()} layer is edited. Click individual cells; no drag or continuous painting is required.</small></label>}
    <button type="button" className={styles.primary} onClick={recompute}>Recompute cost field</button>
    <div className={styles.actions}><button type="button" onClick={()=>{setOptions({...options,weight:0});setDirty(true);setMessage('Distance-only policy selected. Recompute to measure both routes.');}}>Zero penalty</button><button type="button" onClick={()=>{setOptions({...options,weight:2});setDirty(true);setMessage('Standard penalty 2 selected. Recompute to measure both routes.');}}>Standard · 2×</button></div>
    <label className={styles.control}><span>Cell numbers</span><select aria-label="Cell number display" value={view} onChange={e=>setView(e.target.value as 'field'|'entry')}><option value="field">Remaining cost to goal</option><option value="entry">Local entry cost</option></select></label>
    <div className={styles.actions}><button type="button" onClick={()=>reset(true)}>Load divider stress case</button><button type="button" onClick={()=>reset()}>Reset application</button></div>
    <p className={styles.caption}>{message}</p>
   </div>
  </div>
  <div className={styles.metrics} aria-label="Route evidence"><div className={styles.metric}><span>Active route cost</span><strong>{dirty?'—':number(result.metrics.cost)}</strong><small>Distance-only route: {dirty?'—':number(result.referenceMetrics.cost)} under the same active costs</small></div><div className={styles.metric}><span>Route steps</span><strong>{dirty?'—':result.metrics.reachable?result.metrics.steps:'No route'}</strong><small>Reference: {dirty?'—':result.referenceMetrics.reachable?result.referenceMetrics.steps:'No route'} · cardinal cell transitions</small></div><div className={styles.metric}><span>{domainLabel}</span><strong>{dirty?'—':result.metrics.reachable?domainTotal(result.path).toFixed(2):'No route'}</strong><small>Reference: {dirty?'—':result.referenceMetrics.reachable?domainTotal(result.referencePath).toFixed(2):'No route'} · sum of entered cell intensities; not time or physical exposure</small></div><div className={styles.metric}><span>Reachable field cells</span><strong>{dirty?'—':result.field.filter(Number.isFinite).length}</strong><small>{dirty?'Pending recompute':`${legalCount} legal cells · ${result.expanded} settled by Dijkstra`}</small></div></div>
  <p role="status" className={styles.status}>{status}</p>
  <section className={styles.brief}><article className={styles.task}><span className={styles.eyebrow}>TRY TO EXPLAIN THE CHANGE</span><h3>Your dispatch brief</h3><p>{story.challenge}</p><p>Load the divider stress case. Inspect ∞ on the disconnected side, then reopen column 7, row 3 with the Wall tool and recompute. An unreachable field is useful evidence, not a search that needs to run longer.</p></article><div><h3>Where this helps</h3><p>{story.use}</p><h3>Where to choose another approach</h3><p>{story.avoid}</p></div></section>
  <details className={styles.details}><summary>Read the field and map it to Unity</summary><p>A reverse Dijkstra solve begins at the goal and stores the cheapest remaining cost for every legal cell. An edge from A into B charges B’s entry cost. The reverse solve must retain that direction; charging the wrong cell gives incorrect field values. Follow the neighbor with the smallest entry-cost-plus-remaining-cost, rather than blindly choosing the smallest displayed number.</p><p>The solid route follows the weighted field. The dashed distance-only reference minimizes cardinal steps while respecting exactly the same legal cells, then is measured using the active policy. Both use a deterministic tie order. Authored cost units are not seconds; all movement is four-neighbor and the map is a static snapshot.</p><p>In Unity, store cost layers and class access separately, rebuild the field when relevant costs or the destination change, and pass waypoints to a separate movement controller. Multiple agents sharing a destination can inspect the same field if their movement policy is identical. This browser lesson is JavaScript; native C# scene import, controls and visual validation are reported separately. It is not an embedded Unity WebGL player.</p></details>
 </div>;
}
