// Original vector presentation of actual browser teaching-model states; not Unity footage.
import sharp from 'sharp';
import {spawnSync} from 'node:child_process';
import {mkdir,writeFile,readFile,rm} from 'node:fs/promises';
import {createHash} from 'node:crypto';
import {resolve,join} from 'node:path';
import {simulate,inspect,obstacle,agentRadius} from '../lib/steering.mjs';
const out=resolve(process.argv[2]??'../../steering-linkedin-2026-12-07-v2');
const W=3840,H=1440,FPS=20,N=80,ACTIVE=60;
const C={cream:'#f7f6ef',ink:'#203a32',orange:'#c34b26',green:'#3b705b',pale:'#dce5db',line:'#b9c7ba',violet:'#695477',red:'#a83d25'};
const esc=s=>String(s).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
const text=(x,y,s,size=20,color=C.ink,anchor='start')=>`<text x="${x}" y="${y}" font-family="Helvetica,Arial,sans-serif" font-size="${size}" font-weight="500" text-anchor="${anchor}" fill="${color}">${esc(s)}</text>`;
const line=(x,y,a,b,color=C.line,width=2,extra='')=>`<path d="M${x} ${y}L${a} ${b}" fill="none" stroke="${color}" stroke-width="${width}" ${extra}/>`;
const poly=(points,color,width=3,extra='')=>`<polyline points="${points.map(p=>p.join(',')).join(' ')}" fill="none" stroke="${color}" stroke-width="${width}" stroke-linejoin="round" ${extra}/>`;
const circle=(x,y,r,fill,extra='')=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${fill}" ${extra}/>`;
const arrow=(x,y,a,b,color,width=3)=>line(x,y,a,b,color,width,`marker-end="url(#arrow-${color.slice(1)})"`);
const badge=(x,y,s,color=C.ink)=>`<rect x="${x}" y="${y-22}" width="${s.length*10+24}" height="31" rx="7" fill="${color}"/>`+text(x+12,y,s,17,'#fff');
const robot=(x,y,angle,scale=1)=>`<g transform="translate(${x} ${y}) rotate(${angle}) scale(${scale})"><rect x="-17" y="-13" width="34" height="26" rx="8" fill="${C.orange}"/><rect x="-10" y="-19" width="18" height="5" rx="2" fill="${C.ink}"/><rect x="-10" y="14" width="18" height="5" rx="2" fill="${C.ink}"/><path d="M4-6L12 0 4 6" fill="none" stroke="white" stroke-width="2"/></g>`;
const specs=[
 {slug:'arrival',title:'WHEN SHOULD THE ROBOT START BRAKING?',mode:0,values:[{slowRadius:.5},{slowRadius:2}],labels:['Brake in the last 0.5 m','Brake in the last 2.0 m'],condition:'Dock close-up · same speed 3 m/s · acceleration limit 4 m/s²',start:3.4,end:5.4},
 {slug:'avoidance',title:'CAN IT SEE THE OBSTACLE SOON ENOUGH?',mode:1,values:[{lookAhead:.2},{lookAhead:1.5}],labels:['See 0.2 s ahead','See 1.5 s ahead'],condition:'Same drum and detour rule · speed 3 m/s · acceleration limit 4 m/s²',start:1.3,end:8.2},
 {slug:'pursuit',title:'WHICH POINT SHOULD THE ROBOT AIM FOR?',mode:2,values:[{speed:2,acceleration:2,prediction:0},{speed:2,acceleration:2,prediction:2}],labels:['Aim at the target now · 0 s','Aim ahead of the target · 2 s'],condition:'Courier 1.2 m/s · pursuer speed 2 m/s · acceleration limit 2 m/s²',start:0,end:6.9}
];
await mkdir(out,{recursive:true});
const manifest={revision:2,format:{width:W,height:H,fps:FPS,frames:N,durationSeconds:4,activeSeconds:3,finalHoldSeconds:1,hashtag:'#UnityEngineeringLab',type:'vector-rendered browser teaching model; not Unity footage'},source:{model:'lib/steering.mjs',sha256:createHash('sha256').update(await readFile(new URL('../lib/steering.mjs',import.meta.url))).digest('hex'),rendererSha256:createHash('sha256').update(await readFile(new URL(import.meta.url))).digest('hex')},clips:[]};
function frame(spec,runs,t,held){
 const rate=(spec.end-spec.start)/3;
 let body=`<defs>${[C.orange,C.violet,C.green].map(c=>`<marker id="arrow-${c.slice(1)}" markerWidth="7" markerHeight="7" refX="6" refY="3.5" orient="auto"><path d="M0 0L7 3.5 0 7Z" fill="${c}"/></marker>`).join('')}</defs><rect width="1280" height="480" fill="${C.cream}"/>`;
 body+=text(32,43,spec.title,25)+text(1248,43,'#UnityEngineeringLab',21,C.ink,'end')+text(32,82,spec.condition,17)+text(1248,82,`${t.toFixed(2)} s · ${held?'held':rate.toFixed(2)+'× playback'}`,17,C.ink,'end');
 for(let j=0;j<2;j++){
  const px=32+j*620,py=110,run=runs[j],f=inspect(run,t),cw=596,ch=350;
  body+=`<rect x="${px}" y="${py}" width="${cw}" height="${ch}" rx="18" fill="#edf0e6" stroke="${C.line}"/><path d="M${px+18} ${py}H${px+cw-18}Q${px+cw} ${py} ${px+cw} ${py+18}V${py+52}H${px}V${py+18}Q${px} ${py} ${px+18} ${py}Z" fill="${C.ink}"/>`+text(px+22,py+34,spec.labels[j],23,'#f6f5ec');
  const map=spec.mode===0?(p=>[px+40+(p[0]-8.5)*102,py+220-p[1]*102]):spec.mode===1?(p=>[px+28+p[0]*33,py+245-p[1]*33]):(p=>[px+40+p[1]*35,py+325-p[0]*35]);
  body+=`<defs><clipPath id="scene-${j}"><rect x="${px+8}" y="${py+(spec.mode===2?96:104)}" width="${cw-16}" height="${ch-(spec.mode===2?104:112)}"/></clipPath></defs>`;
  const history=run.frames.filter(p=>p.time<=Math.min(t,run.duration));
  let scene='';
  for(let k=1;k<6;k++)scene+=line(px+14,py+104+k*36,px+cw-14,py+104+k*36,'#dde4d9',1);
  let state='',stateColor=C.ink;
  if(spec.mode===0){
   const [dx,dy]=map([12,0]),radius=run.parameters.slowRadius*102;
   scene+=`<rect x="${dx-radius}" y="${dy-45}" width="${radius}" height="90" rx="9" fill="${C.pale}"/>`+line(px+14,dy,px+cw-14,dy,C.line,3)+line(dx,py+155,dx,py+310,C.green,4,'stroke-dasharray="8 6"');
   scene+=text(dx,py+143,'DOCK',18,C.green,'middle')+text(dx-radius/2,dy+68,'Braking zone',15,C.green,'middle');
   const peak=Math.max(0,...history.map(p=>p.position[0]-12));
   const past=f.position[0]-12;
   if(peak>.08){state=`Overshot by ${peak.toFixed(2)} m`;stateColor=C.red;scene+=`<rect x="${dx}" y="${dy-42}" width="${peak*102}" height="84" fill="#e7b49f" opacity=".45"/>`;}
   else if(t>=run.duration){state='Stopped at the dock';stateColor=C.green;}
   else state=f.position[0]>12-run.parameters.slowRadius?'Braking':'Approaching';
   const speed=Math.abs(f.velocity[0]);
   scene+=text(px+24,py+307,`Speed ${speed.toFixed(1)} m/s`,18)+text(px+cw-24,py+307,`${Math.abs(past).toFixed(2)} m ${past>0?'past':'before'} dock`,18,C.ink,'end');
   if(speed>.1){const [rx,ry]=map(f.position);scene+=arrow(rx,ry-35,rx+f.velocity[0]*25,ry-35,C.orange,3);}
  }else if(spec.mode===1){
   const [ox,oy]=map(obstacle),[gx,gy]=map([16,0]);
   scene+=circle(ox,oy,obstacle[2]*33,C.green)+text(ox,oy+5,'DRUM',15,'white','middle');
   scene+=`<path d="M${gx-12} ${gy-26}H${gx+12}V${gy+26}H${gx-12}" fill="none" stroke="${C.green}" stroke-width="4"/>`+text(gx,gy+48,'Dock',16,C.green,'middle');
   const speed=Math.hypot(...f.velocity),l=speed*run.parameters.lookAhead,[rx,ry]=map(f.position);
   if(speed>.01){const end=map([f.position[0]+f.velocity[0]/speed*l,f.position[1]+f.velocity[1]/speed*l]);scene+=arrow(rx,ry,...end,C.violet,4);}
   if(run.collision&&t>=run.duration){state='CONTACT — could not turn in time';stateColor=C.red;scene+=circle(rx,ry,agentRadius*33+5,'none',`stroke="${C.red}" stroke-width="3"`);}
   else if(t>=run.duration){state='Cleared the drum · reached dock';stateColor=C.green;}
   else if(f.position[0]>10){state='Clear of the drum';stateColor=C.green;}
   else if(f.aim[1]>0){state='Obstacle seen · turning';stateColor=C.violet;const aim=map(f.aim);scene+=circle(...aim,7,'none',`stroke="${C.violet}" stroke-width="2"`)+text(aim[0],aim[1]-15,'Detour point',15,C.violet,'middle');}
   else state='Looking along the direction of travel';
   scene+=text(px+24,py+310,'Purple arrow = look-ahead',17,C.violet);
  }else{
   const [tx,ty]=map(f.target),[ax,ay]=map(f.aim),[rx,ry]=map(f.position);
   scene+=line(...map([6,3]),...map([6,13.8]),C.line,2,'stroke-dasharray="6 6"');
   scene+=circle(tx,ty,10,C.green)+text(tx,ty+30,'Target now',16,C.green,'middle');
   if(t<run.duration){
    scene+=arrow(rx,ry,ax,ay,C.violet,3)+circle(ax,ay,16,'none',`stroke="${C.violet}" stroke-width="3"`);
    if(j)scene+=text(ax,ay+55,'Aim ahead',17,C.violet,'middle');
    else scene+=text(ax,ay+55,'Aim here',17,C.violet,'middle');
    const gap=Math.hypot(f.target[0]-f.position[0],f.target[1]-f.position[1]);state=held?`Still chasing · gap ${gap.toFixed(2)} m`:'Purple ring = steering aim';
   }else{state=`INTERCEPTED at ${run.duration.toFixed(2)} s`;stateColor=C.green;scene+=circle(tx,ty,20,'none',`stroke="${C.green}" stroke-width="3"`);}
   if(t<run.duration)scene+=arrow(tx+15,ty-7,tx+53,ty-7,C.green,2);
  }
  scene+=poly(history.map(p=>map(p.position)),C.orange,3,'opacity=".65"');
  const [rx,ry]=map(f.position),vmap=map([f.position[0]+f.velocity[0],f.position[1]+f.velocity[1]]),angle=Math.atan2(vmap[1]-ry,vmap[0]-rx)*180/Math.PI;
  scene+=robot(rx,ry,angle,spec.mode===0?1:spec.mode===1?.58:.65);
  body+=`<g clip-path="url(#scene-${j})">${scene}</g>`+badge(px+18,py+83,state,stateColor);
 }
 return `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 1280 480">${body}</svg>`;
}
function ff(args){const r=spawnSync('ffmpeg',['-hide_banner','-loglevel','error','-y',...args],{encoding:'utf8',maxBuffer:2e6});if(r.status)throw Error(r.stderr);}
for(const spec of specs){
 const frames=join(out,`.${spec.slug}-frames`);await mkdir(frames,{recursive:true});const runs=spec.values.map(p=>simulate(spec.mode,p));
 const times=Array.from({length:N},(_,n)=>spec.start+Math.min(n/ACTIVE,1)*(spec.end-spec.start));
 for(let n=0;n<N;n++)await sharp(Buffer.from(frame(spec,runs,times[n],n>=ACTIVE))).png().toFile(join(frames,`${String(n).padStart(3,'0')}.png`));
 const input=join(frames,'%03d.png'),base=join(out,spec.slug+'-4k');
 ff(['-framerate',String(FPS),'-i',input,'-vf','palettegen=stats_mode=full',join(frames,'palette.png')]);
 ff(['-framerate',String(FPS),'-i',input,'-i',join(frames,'palette.png'),'-lavfi','paletteuse=dither=sierra2_4a','-loop','0',base+'.gif']);
 ff(['-framerate',String(FPS),'-i',input,'-an','-c:v','libx264','-preset','medium','-crf','17','-pix_fmt','yuv420p','-movflags','+faststart',base+'.mp4']);
 for(const n of [0,20,40,60,79])await sharp(join(frames,`${String(n).padStart(3,'0')}.png`)).toFile(base+`-frame${n}.png`);
 const files={};for(const ext of ['gif','mp4']){const p=base+'.'+ext;files[p]={sha256:createHash('sha256').update(await readFile(p)).digest('hex')};}
 manifest.clips.push({...spec,files,simulationSampleTimes:times,notes:['Three seconds of model playback, then one second holding both panels at the same comparison time.','Each completed run holds its actual event state; unfinished runs stop only at the shared comparison endpoint.','Pursuit scene is rotated for readability; both panels use the same uniform 35px/metre mapping.','Arrival is a matched close-up; motion is not exaggerated.'],runs:runs.map(r=>({parameters:r.parameters,completed:r.completed,collision:r.collision,duration:r.duration,overshoot:r.overshoot,closest:r.closest,path:r.path}))});
 await rm(frames,{recursive:true,force:true});await writeFile(join(out,'capture-manifest.json'),JSON.stringify(manifest,null,2)+'\n');console.log('Rendered '+base);
}
