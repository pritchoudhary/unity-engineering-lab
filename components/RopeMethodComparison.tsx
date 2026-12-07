'use client';
import {ropeMetrics,ropeNodeGap,type RopeState} from '../lib/rope-cable.mjs';
import styles from './RopeCableStudy.module.css';
const methods=[
 {name:'Semi-implicit Euler + PBD',short:'Semi-implicit Euler + PBD',color:'#f4a36b',why:'Velocity is stored directly and corrected after PBD. This is not forward Euler on stiff springs.'},
 {name:'Position Verlet + PBD',short:'Verlet + PBD',color:'#81d9c3',why:'Motion is stored in current and previous positions. PBD enforces link distances.'},
 {name:'Position Verlet + XPBD',short:'Verlet + XPBD',color:'#b9adff',why:'The same Verlet prediction, with adjustable axial compliance in the constraint solve.'}
];
export default function RopeMethodComparison({states,selected,onSelect,job,onAnchor}:{states:RopeState[];selected:boolean[];onSelect:(i:number)=>void;job:number;onAnchor:(x:number)=>void}){
 const all=states.map(ropeMetrics),time=all[0].time;
 const low=Math.min(-.7,...states.flatMap(s=>s.nodes.map(n=>n.y-.6)));
 const left=job===0?-1.9:-4.7,right=job===0?1.9:4.7,top=5;
 // All panels use precisely the same world bounds. The grid never scales each method independently.
 const minX=Math.min(left,...states.flatMap(s=>s.nodes.map(n=>n.x-.7)));
 const maxX=Math.max(right,...states.flatMap(s=>s.nodes.map(n=>n.x+.7)));
 const x=(v:number)=>v*80,y=(v:number)=>-v*80;
 const box=`${x(minX)} ${y(top)} ${x(maxX-minX)} ${80*(top-low)}`;
 function drag(e:React.PointerEvent<SVGSVGElement>){if(job!==0)return;const r=e.currentTarget.getBoundingClientRect(),scale=Math.min(r.width/(80*(maxX-minX)),r.height/(80*(top-low))),pad=(r.width-scale*80*(maxX-minX))/2;onAnchor(minX+(e.clientX-r.left-pad)/(scale*80));}
 return <section className={styles.methodCompare} aria-label="Three rope methods">
  <div className={styles.compareHeading}><h3>Select the ropes. Run the same experiment.</h3><output>Shared simulation time: {time.toFixed(2)} s</output></div>
  <fieldset className={styles.methodSelection}><legend>Visible rope methods</legend>{methods.map((m,i)=><label key={m.name}><input type="checkbox" checked={selected[i]} onChange={()=>onSelect(i)}/><span style={{borderColor:m.color}}>{m.name}</span></label>)}</fieldset>
  <div className={styles.methodGrid} data-visible-count={selected.filter(Boolean).length}>
   {methods.map((method,i)=>selected[i]&&<article className={styles.methodCard} key={method.name} aria-label={method.name}>
    <header><h4 style={{color:method.color}}>{method.short}</h4><p>{states[i].settings.passes} passes · 120 Hz{ i===2?` · α ${states[i].settings.compliance.toExponential(1)} m/N`:''}</p></header>
    <svg viewBox={box} role="img" aria-label={`${method.name}, ${['suspended cargo','supported cable','loaded bridge'][job]}; same world scale`} onPointerDown={e=>{if(job!==0)return;drag(e);e.currentTarget.setPointerCapture(e.pointerId);}} onPointerMove={e=>{if(e.currentTarget.hasPointerCapture(e.pointerId))drag(e);}}>
     <defs><pattern id={`method-grid-${i}`} width="80" height="80" patternUnits="userSpaceOnUse"><path d="M80 0H0V80" fill="none" stroke="#29464a" strokeWidth="1"/></pattern></defs>
     <rect x={x(minX)} y={y(top)} width={x(maxX-minX)} height={80*(top-low)} fill={`url(#method-grid-${i})`}/>
     {job===0?<><path d={`M${x(-3.5)} ${y(4.6)}H${x(3.5)}`} stroke="#698185" strokeWidth="12"/><path d={`M${x(minX)} ${y(.3)}H${x(maxX)}`} stroke="#d3b88e" strokeDasharray="8 7"/><rect x={x(states[i].nodes[0].x)-22} y={y(4.55)} width="44" height="20" rx="4" fill={method.color}/></>:<><path d={`M${x(-4)} ${y(0)}V${y(3.5)}M${x(4)} ${y(0)}V${y(3.5)}`} stroke="#698185" strokeWidth="12"/><path d={`M${x(minX)} ${y(job===1?1.75:.75)}H${x(maxX)}`} stroke="#d3b88e" strokeDasharray="8 7"/>{job===1&&states[i].settings.support&&<path d={`M0 ${y(4.8)}V${y(3.65)}`} stroke="#8eaaa2" strokeWidth="10"/>}</>}
     <polyline points={states[i].nodes.map(n=>`${x(n.x)},${y(n.y)}`).join(' ')} fill="none" stroke={method.color} strokeWidth="5" strokeLinejoin="round"/>
     {states[i].nodes.map((n,j)=><g key={j}>{job===2&&j>0&&<rect x={x(n.x)-12} y={y(n.y)-4} width="24" height="8" fill="#b2946c"/>}<circle cx={x(n.x)} cy={y(n.y)} r={n.inv?3:7} fill={n.inv?method.color:'#e3e9df'}/></g>)}
     {job!==1&&<g transform={`translate(${x(states[i].nodes[job===0?16:8].x)},${y(all[i].cargoY)})`}><rect x="-24" y="0" width="48" height="32" fill={method.color}/><path d="M-24 12H24M0 0V32" stroke="#173438" strokeWidth="3"/><rect x="-29" y="32" width="58" height="8" fill="#997b58"/></g>}
    </svg>
    <div className={styles.methodReadout}><dl><dt>Clearance</dt><dd>{all[i].clearance.toFixed(2)} m</dd><dt>Total rope length</dt><dd>{all[i].length.toFixed(2)} m</dd><dt>Max node gap vs Verlet/PBD</dt><dd>{ropeNodeGap(states[i],states[1])<.0001?'Under 0.1 mm':`${(ropeNodeGap(states[i],states[1])*100).toFixed(1)} cm`}</dd></dl><p>{method.why}</p></div>
   </article>)}
  </div>
  {!selected.some(Boolean)&&<p className={styles.emptyMethods}>Select one or more ropes above. Choose all three for a synchronized comparison.</p>}
  <p className={styles.compareExplanation}><strong>What to watch:</strong> Euler/PBD and Verlet/PBD should nearly match in this implementation. XPBD can stretch more as compliance increases. That is an intended material response—not proof of lower accuracy. All panels use the same world scale{job===0?'; drag a trolley to move every anchor together.':'. The dashed line is the same clearance envelope in every panel.'}</p>
 </section>;
}
