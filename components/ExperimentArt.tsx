import type { ReactNode } from 'react';
import styles from './ExperimentArt.module.css';

type Props = { slug: string; large?: boolean; className?: string; decorative?: boolean };
const descriptions: Record<string, string> = {
 "geometric-query-workbench":"Watchtower targeting; Swept drone clearance; Cable attachment.",
 "convex-hull-bounds":"Cargo wrapping; Oriented crate bounds; False collision rejection.",
 "polygon-triangulation":"Courtyard floor; Region area audit; Cutout hit regions.",
 "runtime-mesh-deformation":"Supported impact; Curved sign; Local terrain sculpt.",
 "signed-distance-fields":"Duct adapter blending; Rover clearance; Hollow gasket.",
 'tactical-cover':'Four courtyard shelters compete on sampled protection, a useful peek and a legal route.',
 'squad-coordination':'Three expedition members rotate behind a leader and wait for a shared rally condition.',
 'grid-field-of-view':'A watchtower sight ray crosses a doorway and smoke while a remembered target stays behind.',
 'hex-grid':'An island hex route avoids expensive marsh and a crosshair chooses a nearby tile.',
 'influence-map':'A delivery route bends around a danger field while a direct route crosses its centre.',
 'behavior-tree-debugger':'A decision tree branches through an alarm interrupt, a prerequisite sequence and a bounded retry loop.',
 'blackboard-knowledge-store':'Reports travel from observation to a timestamped shared record while an older message is rejected.',
 'goap-planner':'A multistep crafting route competes with a direct purchase route toward the same goal.',
 'reservation-scheduler':'Shared-resource booking bars shift from overlapping requests to separated reservations.',
 'task-allocation-lab':'Three workers connect to three task sites through a complete matching that preserves scarce eligibility.',
 'animation-blending-workbench':'Two walking figures compare synchronized stride timing, an isolated aiming arm and a fading hit offset.',
 'rope-cable-dynamics':'A suspended pallet, supported service cable and loaded bridge show three distance-constraint boundary conditions.',
 'collision-response-lab':'A bouncing sample, braking parcel and head-on carts expose three different changes in motion at contact.',

 'inverse-kinematics-lab':'A guided elbow, planted sole and constrained tool chain expose three different inverse kinematics jobs.',
 'quaternion-rotation-lab':'A tracking barrel, banked airframe and two authored camera orientations expose different routes through 3D rotation.',
 'coordinate-space-lab':'A rotated tool frame, two facing sockets and camera-relative ground arrows distinguish three coordinate-space tasks.',
 'wave-function-collapse':'Unresolved tile domains narrow into matching door, road and material-edge modules beside one visible contradiction.',
 'procedural-dungeon-builder':'Carved corridors link room blocks, cave cells cluster into connected floors and a key precedes a locked gate.',
 'flood-fill-regions':'Connected cells form a painted region, a doorway links rooms and separate habitat patches are counted.',
 'procedural-terrain-lab':'A coastal relief, graded road and connected blue reservoir show three constraints on seeded terrain.',
 'noise-field-explorer':'Layered terrain contours, wind vectors and a threshold material mask reveal three applications of the same seeded field.',
 'navigation-cost-field':'A painted traversal-cost field bends a delivery route around expensive cells while a short reference crosses them.',
 'utility-ai-sandbox':'Three competing action scores select an eligible job while a blocked resource excludes the highest raw score.',
 'state-machine-workbench':'Four connected state nodes show a guarded transition and a rejected input.',
 'pathfinding-lab':'A robot navigates around warehouse storage through a doorway, with visible graph connections and a sound source.',
  'spring-physics-lab': 'A menu highlight overshoots its destination, then settles along a spring response curve.',
  'scene-health-inspector': 'Three scene objects expose a disconnected dependency beside a deliberate repair connection.',
  'vehicle-suspension': 'A suspended vehicle body rides above two wheels on an uneven proving road.',
  'spline-editor': 'Two movable control handles bend a courier rail through an arrival gate.',
  'scene-placement': 'A sculpture, a bench and a display occupy separate snapped gallery positions.',
  'ballistics-lab': 'Two projectile arcs compare clearing a wall with striking its face.',
  'steering-behaviors': 'A delivery robot bends its route around an obstacle toward an open dock.',
  'flocking-lab': 'Individual agents converge through a narrow gate toward a shared destination.',
  'camera-composition': 'A moving subject leaves a camera dead zone while a wider safe frame preserves context.',
  'visibility-occlusion': 'A wall interrupts one sight ray while a second route reaches the visible relay.',
};

function Drawing({ children }: { children: ReactNode }) {
  return <g fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">{children}</g>;
}
function Node({ x, y, active = false }: { x: number; y: number; active?: boolean }) {
  return <g transform={`translate(${x} ${y})`}><rect x="-23" y="-23" width="46" height="46" rx="12" className={active ? styles.rustFill : styles.panelFill}/><rect x="-9" y="-9" width="18" height="18" rx="4" className={styles.creamFill}/></g>;
}
function Robot({ x, y, rotate = 0 }: { x: number; y: number; rotate?: number }) {
  return <g transform={`translate(${x} ${y}) rotate(${rotate})`}><rect x="-27" y="-20" width="54" height="40" rx="12" className={styles.panelFill}/><rect x="-19" y="-26" width="12" height="7" rx="3" className={styles.creamFill}/><rect x="7" y="-26" width="12" height="7" rx="3" className={styles.creamFill}/><rect x="-19" y="19" width="12" height="7" rx="3" className={styles.creamFill}/><rect x="7" y="19" width="12" height="7" rx="3" className={styles.creamFill}/><path d="M-9-7h18v14H-9z" className={styles.rustFill}/><path d="m16-5 6 5-6 5"/></g>;
}

function Scene({ slug }: { slug: string }) {
  switch (slug) {
    case 'geometric-query-workbench': return <Drawing><path d="M80 210L360 65L380 215Z" className={styles.panelFill}/><circle cx="80" cy="210" r="14"/><circle cx="230" cy="130" r="16" className={styles.rustFill}/><circle cx="180" cy="65" r="12"/><path d="M80 210L230 130" className={styles.rustLine}/></Drawing>;
    case 'convex-hull-bounds': return <Drawing><path d="M70 70H410V220H70Z" className={styles.faint}/><path d="M85 165L285 75L395 135L190 215Z" className={styles.panelFill}/><circle cx="85" cy="165" r="8"/><circle cx="285" cy="75" r="8"/><circle cx="395" cy="135" r="8"/><circle cx="190" cy="215" r="8"/></Drawing>;
    case 'polygon-triangulation': return <Drawing><path d="M80 220V60H180V140H290V60H400V220Z" className={styles.panelFill}/><path d="M80 220L180 60M80 220L180 140L400 220L290 140L400 60" className={styles.rustLine}/></Drawing>;
    case 'runtime-mesh-deformation': return <Drawing><path d="M70 205Q240 45 410 205M70 165Q240 5 410 165M70 125Q240-35 410 125"/><path d="M100 110L100 190M180 65L180 145M260 55L260 135M340 80L340 160" className={styles.rustLine}/></Drawing>;
    case 'signed-distance-fields': return <Drawing><circle cx="190" cy="140" r="80" className={styles.panelFill}/><path d="M190 80H390V200H190"/><circle cx="190" cy="140" r="35"/><path d="M70 140H310M190 30V250" className={styles.faint}/><circle cx="270" cy="140" r="8" className={styles.rustFill}/></Drawing>;

    case 'tactical-cover': return <Drawing>{[100,210,320,420].map((x,i)=><g key={x}><rect x={x-27} y={120+i%2*50} width="54" height="18" className={styles.panelFill}/><circle cx={x} cy={160+i%2*50} r="13" className={i===2?styles.rustFill:styles.creamFill}/></g>)}<path d="M60 260H320V180M80 50 420 210M80 50 100 160" className={styles.dashed}/><circle cx="80" cy="50" r="18" className={styles.rustFill}/></Drawing>;
    case 'squad-coordination': return <Drawing><Node x={260} y={80} active/>{[140,260,380].map(x=><g key={x}><circle cx={x} cy="220" r="26" className={styles.panelFill}/><path d={`M${x} 192V150`} className={styles.dashed}/></g>)}<path d="M140 140h240m-120-30v30M190 270h140"/></Drawing>;
    case 'grid-field-of-view': return <Drawing><rect x="245" y="50" width="24" height="95" className={styles.panelFill}/><rect x="245" y="190" width="24" height="85" className={styles.panelFill}/><circle cx="100" cy="170" r="24" className={styles.rustFill}/><path d="M125 170h290M125 160 380 70" className={styles.dashed}/><circle cx="415" cy="170" r="19"/><circle cx="360" cy="70" r="19" className={styles.panelFill}/><path d="M320 140q35 25 0 60m25-60q35 25 0 60"/></Drawing>;
    case 'hex-grid': return <Drawing>{[0,1,2,3].map(i=>[0,1,2].map(j=><path key={`${i}-${j}`} d={`M${95+i*90+j%2*45} ${65+j*75}l40 23v46l-40 23-40-23v-46Z`} className={i===2?styles.rustFill:styles.panelFill}/>))}<path d="M95 110 185 110 230 185 320 185 365 260" strokeWidth="5"/></Drawing>;
    case 'influence-map': return <Drawing><path d="M80 240H520" strokeDasharray="8 7"/><circle cx="300" cy="240" r="76" className={styles.rustFill} opacity=".18"/><circle cx="300" cy="240" r="26" className={styles.rustFill}/><path d="M80 240V110H520V240" strokeWidth="5"/><Robot x={80} y={240}/><Node x={520} y={240} active/></Drawing>;

    case 'behavior-tree-debugger': return <Drawing><Node x={240} y={55} active/><path d="M240 78v33M95 135v-24h290v24M240 111v24"/><Node x={95} y={160}/><Node x={240} y={160} active/><Node x={385} y={160}/><path d="M240 183v40m-45 30v-30h90v30M365 210q-25 55 25 55q43-6 20-42m-16-2 16 2-2 16" className={styles.rustLine}/><circle cx="195" cy="261" r="12"/><circle cx="285" cy="261" r="12"/><path d="m65 56 20-30 20 30Z" className={styles.rustFill}/></Drawing>;
    case 'blackboard-knowledge-store': return <Drawing><rect x="175" y="65" width="140" height="180" rx="12" className={styles.panelFill}/><path d="M195 105h98m-98 40h70m-70 40h85m-85 35h55"/><circle cx="68" cy="90" r="25" className={styles.rustFill}/><path d="M95 90h62m-13-9 13 9-13 9M330 210h70m-13-9 13 9-13 9" className={styles.rustLine}/><circle cx="402" cy="90" r="27"/><path d="M402 70v20l16 9M360 145l25 25m-25 0 25-25"/><path d="M375 125q-50 10-37 60" className={styles.dashed}/></Drawing>;
    case 'goap-planner': return <Drawing><Node x={70} y={180}/><Node x={180} y={180}/><Node x={290} y={180}/><Node x={410} y={180} active/><path d="M94 180h61m50 0h60m50 0h70" strokeWidth="4"/><path d="M70 155V65h340v90" className={styles.dashed}/><path d="m395 140 15 15 15-15" className={styles.rustLine}/><path d="M50 240h380M175 235v10m110-10v10" className={styles.faint}/></Drawing>;
    case 'reservation-scheduler': return <Drawing><path d="M60 55v205h375M60 120h375m-375 65h375" className={styles.faint}/><rect x="80" y="72" width="135" height="28" rx="6" className={styles.rustFill}/><rect x="140" y="103" width="140" height="28" rx="6" className={styles.panelFill}/><path d="m165 142 16 16m-16 0 16-16" className={styles.rustLine}/><rect x="80" y="205" width="115" height="28" rx="6" className={styles.panelFill}/><rect x="215" y="205" width="135" height="28" rx="6" className={styles.panelFill}/><path d="M200 202v36m-6-36h12m-12 36h12" className={styles.rustLine}/></Drawing>;
    case 'task-allocation-lab': return <Drawing>{[70,150,230].map((y,i)=><g key={y}><circle cx="85" cy={y} r="22" className={i===2?styles.rustFill:styles.panelFill}/><rect x="365" y={y-22} width="44" height="44" rx="5" className={styles.creamFill}/></g>)}<path d="M107 70 365 150M107 150 365 230M107 230 365 70" strokeWidth="4" className={styles.rustLine}/><path d="M107 70h258M107 150h258M107 230h258" className={styles.dashed}/><path d="m234 56 15 15m-15 0 15-15"/></Drawing>;
    case 'animation-blending-workbench': return <Drawing>{[130,335].map((x,i)=><g key={x} transform={`translate(${x} 65)`}><circle cx="0" cy="0" r="17" className={i?styles.panelFill:styles.rustFill}/><path d="M0 20v65m0-44 46-17m-46 61-33 65m33-65 38 55" strokeWidth="8" className={i?styles.faint:styles.rustLine}/><path d="M-62 158H62M-25 176h50"/><path d="M-37 150h18m50-10h20" strokeWidth="5"/></g>)}<path d="M210 125h56m-12-10 12 10-12 10M92 246q38-22 76 0m123 0q38-22 76 0"/><path d="M179 90l16-8m-10-7 10 7-2 12" className={styles.rustLine}/><rect x="215" y="195" width="50" height="30" rx="8" className={styles.panelFill}/><path d="M225 210h30m-15-10v20"/></Drawing>;
    case 'rope-cable-dynamics': return <Drawing><path d="M60 60h90M105 60v100" strokeWidth="5"/><rect x="75" y="162" width="60" height="43" rx="4" className={styles.rustFill}/><path d="M85 205v10m40-10v10M55 230h100"/><path d="M190 90q36 115 70 0q35 115 70 0" className={styles.rustLine} strokeWidth="4"/><path d="M190 90v150m70-150v150m70-150v150M180 240h160"/><circle cx="260" cy="90" r="8" className={styles.creamFill}/><path d="M365 100v150m85-150v150m-85-100q42 150 85 0" strokeWidth="4"/><path d="m373 175 10 8m3 5 10 6m3 0h10m4-4 10-8m3-4 10-12" strokeWidth="7"/><rect x="397" y="157" width="24" height="24" className={styles.panelFill}/></Drawing>;
    case 'collision-response-lab': return <Drawing><path d="M50 230h115m-105 0v-70m95 70v-70" strokeWidth="5"/><circle cx="105" cy="91" r="17" className={styles.rustFill}/><path d="M105 115v80q35-75 50-23" className={styles.dashed}/><path d="m145 174 10-2 3-12M190 230h100" strokeWidth="4"/><g transform="translate(230 170) rotate(12)"><rect x="-24" y="-24" width="48" height="42" rx="4" className={styles.rustFill}/><path d="M-12-22v38m24-38v38M-47 22h98" strokeWidth="4"/></g><path d="M195 260h70m-12-8 12 8-12 8"/><path d="M320 230h125" strokeWidth="4"/>{[350,415].map((x,i)=><g key={x}><rect x={x-22} y="173" width="44" height="37" rx="4" className={i?styles.panelFill:styles.rustFill}/><circle cx={x-13} cy="219" r="7"/><circle cx={x+13} cy="219" r="7"/></g>)}<path d="M325 151h45m-10-8 10 8-10 8M390 128h46m-10-8 10 8-10 8" className={styles.rustLine}/></Drawing>;

    case 'inverse-kinematics-lab': return <Drawing><circle cx="85" cy="204" r="14"/><path d="M85 204l43-83 65 35" strokeWidth="9" className={styles.rustLine}/><circle cx="128" cy="121" r="10"/><circle cx="193" cy="156" r="13"/><path d="M177 156h32M193 140v32M236 202l73-29M267 96l-20 55 42 30 28-10" strokeWidth="7"/><path d="M350 215l-10-65 40-47 45 30" strokeWidth="9" className={styles.rustLine}/><circle cx="340" cy="150" r="8"/><circle cx="380" cy="103" r="8"/></Drawing>;
    case 'quaternion-rotation-lab': return <Drawing><path d="M54 214l52-13 30 17-52 14zM88 201l30-67 13 7-30 68M120 137l43-29" strokeWidth="4"/><circle cx="178" cy="99" r="17"/><path d="M160 99h36M178 81v36M216 176l52-34 56 9-49 10 28 54-26-18-32 11 13-33z" className={styles.rustLine}/><path d="M222 232l44-34M340 119l29-9 20 17-31 9zM358 136v28l31-9v-28M359 149l29-8M328 171q32 37 70 0"/><path d="m387 170 12 1-4 12"/></Drawing>;
    case 'coordinate-space-lab': return <Drawing><path d="M65 235h350M80 250V55" className={styles.faint}/><g transform="translate(170 170) rotate(-28)"><path d="M0 0h115M0 0v-100" className={styles.rustLine} strokeWidth="4"/><path d="m103-8 12 8-12 8m-8-96-8-12-8 12" className={styles.rustLine}/><rect x="40" y="-75" width="40" height="45" rx="6" className={styles.panelFill}/></g><path d="M313 90h55v47h-55m55-24h36m-13-9 13 9-13 9" strokeWidth="3"/><circle cx="170" cy="170" r="8" className={styles.creamFill}/><circle cx="360" cy="220" r="15" className={styles.rustFill}/><path d="M360 220l-55-55m7 0h-7v7"/></Drawing>;
    case 'wave-function-collapse': return <Drawing>{Array.from({length:18},(_,i)=><g key={i} transform={`translate(${60+i%6*61} ${42+Math.floor(i/6)*62})`}><rect width="53" height="53" rx="5" className={i===10?styles.rustFill:styles.panelFill}/>{i<7?<><circle cx="16" cy="17" r="3"/><circle cx="37" cy="17" r="3"/><circle cx="16" cy="37" r="3"/><circle cx="37" cy="37" r="3"/></>:i===10?<path d="m15 15 23 23m0-23L15 38"/>:<path d={i%3===0?'M0 27H53':i%3===1?'M27 0V27H53':'M27 0V53'} className={styles.rustLine} strokeWidth="6"/>}</g>)}</Drawing>;
    case 'procedural-dungeon-builder': return <Drawing><path d="M105 80h140v120h130" className={styles.rustLine} strokeWidth="16"/>{[[60,40,90,80],[200,40,90,80],[330,160,90,80]].map(([x,y,w,h],i)=><rect key={i} x={x} y={y} width={w} height={h} rx="9" className={styles.panelFill}/>)}<circle cx="180" cy="80" r="11" className={styles.creamFill}/><path d="M190 80h26m-7 0v10"/><rect x="235" y="150" width="20" height="28" rx="3" className={styles.rustFill}/><path d="M240 150v-7a5 5 0 0 1 10 0v7"/><path d="m91 79 10 10 18-23m244 134h22"/></Drawing>;
    case 'flood-fill-regions': return <Drawing>{Array.from({length:48},(_,i)=><rect key={i} x={55+i%8*46} y={30+Math.floor(i/8)*40} width="40" height="34" rx="5" className={([9,10,17,18,25,26,27].includes(i))?styles.rustFill:styles.panelFill}/>)}<path d="M207 77v112m0-56h48" strokeWidth="5"/><circle cx="124" cy="126" r="8" className={styles.creamFill}/><path d="M308 85h54v65h-54Z" strokeDasharray="5 4"/></Drawing>;

    case 'procedural-terrain-lab': return <Drawing><path d="M45 230 100 180 150 200 210 70 270 130 340 95 430 230Z" className={styles.panelFill}/><path d="M45 230 100 180 150 200 210 70 270 130 340 95 430 230"/><path d="M70 220Q140 190 205 200T400 185" className={styles.rustLine} strokeWidth="9"/><path d="M220 225h190v35H220Z" className={styles.faint}/><path d="M220 240h190" strokeDasharray="7 5"/><rect x="105" y="140" width="28" height="33" className={styles.creamFill}/></Drawing>;

    case 'noise-field-explorer': return <Drawing><path d="M50 220Q110 60 190 150T430 75M50 180Q110 20 190 110T430 35M50 260Q110 100 190 190T430 115" className={styles.faint}/><path d="M50 220Q110 60 190 150T430 75" className={styles.rustLine} strokeWidth="4"/>{[0,1,2,3].map(i=><g key={i}><path d={`M${70+i*92} 70l35-15m-13-3 13 3-7 12`}/><rect x={70+i*92} y="245" width="40" height="25" rx="4" className={i%2?styles.rustFill:styles.panelFill}/></g>)}</Drawing>;
    case 'navigation-cost-field': return <Drawing>{Array.from({length:35},(_,i)=><rect key={i} x={75+(i%7)*48} y={38+Math.floor(i/7)*46} width="42" height="40" rx="4" className={i%7===3&&i<28?styles.rustFill:styles.panelFill}/>)}<path d="M96 150h280" className={styles.dashed}/><path d="M96 150v91h280v-91" className={styles.rustLine} strokeWidth="5"/><circle cx="96" cy="150" r="8" className={styles.creamFill}/><circle cx="376" cy="150" r="8" className={styles.creamFill}/></Drawing>;
    case 'utility-ai-sandbox': return <Drawing><path d="M80 220V60m0 160h320" className={styles.faint}/><rect x="110" y="115" width="60" height="105" rx="7" className={styles.panelFill}/><rect x="210" y="65" width="60" height="155" rx="7" className={styles.rustFill}/><rect x="310" y="145" width="60" height="75" rx="7" className={styles.panelFill}/><path d="m225 35 15 15 15-15m-130 55 30-30m-30 0 30 30"/><path d="M200 245h80" className={styles.rustLine}/></Drawing>;
    case 'state-machine-workbench': return <Drawing><path d="M140 100H340V200H140Z"/><path d="m320 90 20 10-20 10m-160 80-20 10 20 10"/><Node x={140} y={100} active/><Node x={340} y={100}/><Node x={340} y={200}/><Node x={140} y={200}/><path d="M240 50v35m-10-10 10 10 10-10" className={styles.rustLine}/></Drawing>;
    case 'pathfinding-lab': return <Drawing>
      <rect x="65" y="40" width="350" height="220" rx="12" className={styles.faint}/>
      <path d="M205 40v90m0 55v75" strokeWidth="15"/>
      <rect x="280" y="75" width="70" height="45" rx="5" className={styles.panelFill}/>
      <rect x="280" y="190" width="70" height="45" rx="5" className={styles.panelFill}/>
      <path d="M112 87 190 143 220 143 265 135 365 155M112 87 190 172 220 172 365 155M265 135 265 175 365 155" className={styles.faint}/>
      <path d="M112 87 190 143 220 143 365 155" className={styles.rustLine} strokeWidth="5"/>
      {[190,220].map(x=><circle key={x} cx={x} cy="143" r="5" className={styles.rustFill}/>)}
      <Robot x={112} y={87} rotate={35}/><circle cx="365" cy="155" r="11" className={styles.rustFill}/>
      <path d="M382 138q17 17 0 34m10-43q26 26 0 52" className={styles.rustLine}/>
    </Drawing>;
    case 'spring-physics-lab': return <Drawing>
      <rect x="54" y="48" width="372" height="84" rx="20" className={styles.panelFill}/>
      <path d="M178 68v44m124-44v44" className={styles.faint}/>
      <rect x="318" y="66" width="88" height="48" rx="12" className={styles.dashed}/>
      <rect x="222" y="66" width="88" height="48" rx="12" className={`${styles.rustFill} ${styles.lift}`}/>
      <path d="M78 90h53m-53 8h32m73-8h23" className={styles.faint}/>
      <path d="M62 226h356M70 160v74" className={styles.faint}/>
      <path d="M78 222c27 0 34-88 70-62s33 68 64 31 39-24 60-9 32 5 49 0 37 0 77 0" className={styles.rustLine} strokeWidth="3"/>
      <path d="M78 182h320" className={styles.dashed}/><circle cx="398" cy="182" r="5" className={styles.creamFill}/>
    </Drawing>;
    case 'scene-health-inspector': return <Drawing>
      <path d="M115 104v83h87m76 0h87v-83" className={styles.faint}/>
      <path d="M140 78h40m20 0h48" className={styles.rustLine}/>
      <path d="m180 70 8 16m5-16 8 16" className={styles.rustLine}/>
      <path d="M294 78h46"/>
      <Node x={115} y={78}/><Node x={271} y={78} active/><Node x={365} y={78}/><Node x={240} y={187}/>
      <path d="M215 187h-13m76 0h-13" className={styles.rustLine}/>
      <path d="M193 139c30-21 64-21 94 0" className={styles.dashed}/>
      <circle cx="240" cy="138" r="11" className={styles.panelFill}/><path d="m235 138 4 4 7-8"/>
      <path d="M78 235h324" className={styles.faint}/>
    </Drawing>;
    case 'vehicle-suspension': return <Drawing>
      <path d="M40 232h73l15-12h55l19 12h63l20-22h54l15 22h86" className={styles.faint}/>
      <path d="M112 100h62l25-37h98l28 37h45v52H112z" className={styles.panelFill}/>
      <path d="m208 77-15 23h103l-15-23z" className={styles.creamFill}/>
      <path d="M158 143v12l-9 6 18 10-18 10 18 10-9 6v13m164-67v12l-9 6 18 10-18 10 18 10-9 6v13" className={styles.rustLine} strokeWidth="3"/>
      <path d="M112 154h258M240 110v32" className={styles.faint}/>
      {[158,322].map((x) => <g key={x}><circle cx={x} cy="210" r="23" className={styles.panelFill}/><circle cx={x} cy="210" r="10"/><path d={`M${x-5} 206l10 8m0-8-10 8`}/></g>)}
      <path d="M81 115v65m-6-58 6-7 6 7m-12 51 6 7 6-7" className={styles.dashed}/>
    </Drawing>;
    case 'spline-editor': return <Drawing>
      <path d="M65 214 155 55m170 0 90 159" className={styles.faint}/>
      <path d="M65 214C155 55 325 55 415 214" strokeWidth="13" className={styles.track}/>
      <path d="M65 214C155 55 325 55 415 214" strokeWidth="2"/>
      {[155,325].map(x => <g key={x}><circle cx={x} cy="55" r="10" className={styles.rustFill}/><circle cx={x} cy="55" r="3" className={styles.creamFill}/></g>)}
      <g className={styles.lift}><rect x="214" y="82" width="52" height="31" rx="8" className={styles.rustFill}/><path d="M224 92h31m-24 8h17"/></g>
      <path d="M387 233v-43h45v43" strokeWidth="5"/>
      <circle cx="65" cy="214" r="7" className={styles.creamFill}/><path d="M48 242h68m269 0h61" className={styles.faint}/>
    </Drawing>;
    case 'scene-placement': return <Drawing>
      <path d="m48 193 192-98 192 98-192 74z" className={styles.panelFill}/>
      <g className={styles.faint}><path d="m96 169 192 79m-144-103 192 84m-144-109 192 90M96 211l192-93m-144 113 192-86m-144 105 192-80"/></g>
      <g className={styles.lift}><path d="m116 160 27-14 29 14-28 13zM116 160v21l28 13 28-13v-21" className={styles.panelFill}/><path d="m128 146 16-39 16 39-16 10z" className={styles.rustFill}/></g>
      <path d="m217 188 42-22 51 22-43 21z" className={styles.creamFill}/><path d="M225 193v23m73-23v23m-31-7v20"/>
      <path d="m285 137 24-12 25 12v-53l-25-11-24 12z" className={styles.panelFill}/><path d="m293 91 16-8 17 8v30l-17-8-16 8z" className={styles.rustFill}/>
      <path d="m90 87 20 10 20-10m-20 10v29m257 72 18-8 18 8" className={styles.dashed}/>
    </Drawing>;
    case 'ballistics-lab': return <Drawing>
      <path d="M42 229h396" className={styles.faint}/>
      <path d="M218 229v-94h39v94" className={styles.panelFill}/><path d="M225 145h25m-25 15h25m-25 15h25m-25 15h25" className={styles.faint}/>
      <path d="M80 207Q240-98 397 210" className={styles.rustLine} strokeWidth="3"/>
      <path d="M80 207q80-104 138-45" className={styles.dashed}/>
      <path d="m210 154 16 16m0-16-16 16" className={styles.rustLine}/>
      <g className={styles.lift}><circle cx="305" cy="98" r="8" className={styles.rustFill}/><path d="m283 86 8 4m-1-14 8 6"/></g>
      <path d="M66 229v-25l27-18 12 16-23 15v12" className={styles.panelFill}/>
      <ellipse cx="397" cy="213" rx="24" ry="10"/><ellipse cx="397" cy="213" rx="11" ry="4" className={styles.rustLine}/>
    </Drawing>;
    case 'steering-behaviors': return <Drawing>
      <path d="M47 229h386M48 49h384" className={styles.faint}/>
      <path d="M95 193c88 0 61-120 152-120s69 122 138 122" className={styles.dashed}/>
      <ellipse cx="239" cy="173" rx="29" ry="13" className={styles.panelFill}/><path d="M210 173v-40c0-17 58-17 58 0v40" className={styles.panelFill}/><ellipse cx="239" cy="133" rx="29" ry="13"/>
      <Robot x={121} y={176} rotate={-30}/>
      <path d="M367 154h48v73h-48m-7-59h-19m19 45h-19" strokeWidth="4"/>
      <path d="m378 184 8 8-8 8" className={styles.rustLine}/><circle cx="408" cy="143" r="5" className={styles.rustFill}/>
    </Drawing>;
    case 'flocking-lab': return <Drawing>
      <path d="M290 35v79m0 51v80" strokeWidth="8" className={styles.track}/><path d="M290 35v79m0 51v80"/>
      <path d="M63 68c112-13 123 63 227 71 47 0 60-14 91-14M61 210c117 9 134-64 229-71" className={styles.dashed}/>
      {[[76,96,17],[112,73,18],[131,121,8],[83,163,-12],[127,194,-20],[169,93,23],[172,155,-8],[203,124,10],[220,154,-7],[257,137,0],[318,138,-5],[353,120,-10]].map(([x,y,r], i) => <path key={i} transform={`translate(${x} ${y}) rotate(${r})`} d="m-9-6 18 6-18 6 4-6z" className={i>8 ? styles.rustFill : styles.creamFill}/>)}
      <circle cx="392" cy="135" r="22" className={styles.panelFill}/><circle cx="392" cy="135" r="8" className={styles.rustFill}/>
      <path d="M282 118h16m-16 43h16" className={styles.rustLine}/>
    </Drawing>;
    case 'camera-composition': return <Drawing>
      <rect x="48" y="36" width="384" height="208" rx="17" className={styles.panelFill}/>
      <path d="M72 95V60h42m252 0h42v35M72 185v35h42m252 0h42v-35" strokeWidth="3"/>
      <rect x="167" y="90" width="146" height="100" rx="9" className={styles.dashed}/>
      <path d="M68 202h344m-291-9v18m214-18v18" className={styles.faint}/>
      <path d="M160 160h47m-8-6 8 6-8 6" className={styles.rustLine}/>
      <g className={styles.lift}><circle cx="310" cy="111" r="13" className={styles.rustFill}/><path d="M310 126v43m0-30-19 17m19-17 21 12m-21 18-15 28m15-28 17 28" strokeWidth="7" className={styles.rustLine}/></g>
      <path d="M232 133h16m-8-8v16" className={styles.faint}/>
    </Drawing>;
    case 'visibility-occlusion': return <Drawing>
      <path d="M48 228h384M48 49h384" className={styles.faint}/>
      <path d="M233 80v140h32V80z" className={styles.panelFill}/><path d="M240 91h18m-18 15h18m-18 15h18m-18 15h18m-18 15h18m-18 15h18m-18 15h18m-18 15h18" className={styles.faint}/>
      <circle cx="101" cy="166" r="17" className={styles.rustFill}/><path d="M101 193v-10m-17 15h34"/>
      <path d="m118 166 115-15" className={styles.rustLine} strokeWidth="3"/>
      <path d="m265 147 103-13" className={styles.dashed}/><path d="m225 143 16 16m0-16-16 16" className={styles.rustLine}/>
      <path d="M114 155 174 64h194" className={styles.dashed}/>
      <path d="M368 59v19m-10 0h20m-10 46v40m-12 0h24"/>
      <circle cx="368" cy="64" r="13" className={styles.creamFill}/><circle cx="368" cy="134" r="13" className={styles.panelFill}/>
    </Drawing>;
    default: return <Drawing><path d="M60 220h360M60 140h360M60 60h360" className={styles.faint}/><circle cx="240" cy="140" r="60"/><path d="m205 140 25 25 45-50" className={styles.rustLine}/></Drawing>;
  }
}

/** Static, server-renderable artwork; the actual interactive lesson is loaded separately. */
export default function ExperimentArt({ slug, large = false, className = '', decorative = false }: Props) {
  return <div className={`${styles.art} ${large ? styles.large : ''} ${className}`}>
    <svg viewBox="0 0 480 280" width="480" height="280" role={decorative ? undefined : 'img'} aria-hidden={decorative || undefined} aria-label={decorative ? undefined : descriptions[slug] || 'An engineering study with a controlled comparison.'} focusable="false">
      <Scene slug={slug}/>
    </svg>
  </div>;
}
