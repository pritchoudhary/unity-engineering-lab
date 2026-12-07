// Original vector presentation of the actual browser teaching-model states, not Unity footage.
import sharp from 'sharp';
import {spawnSync} from 'node:child_process';
import {mkdir,writeFile,readFile,rm} from 'node:fs/promises';
import {createHash} from 'node:crypto';
import {resolve,join} from 'node:path';
import {simulate,inspect,obstacle,agentRadius} from '../lib/steering.mjs';
const out=resolve(process.argv[2]??'../../steering-linkedin-2026-12-07'),W=3840,H=1440,FPS=20,N=80;
const C={cream:'#f7f6ef',ink:'#203a32',orange:'#c34b26',green:'#3b705b',pale:'#dce5db',line:'#b9c7ba',violet:'#695477'};
const esc=s=>String(s).replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;');
const text=(x,y,s,size=20,color=C.ink,anchor='start')=>`<text x="${x}" y="${y}" font-family="Helvetica,Arial,sans-serif" font-size="${size}" font-weight="500" text-anchor="${anchor}" fill="${color}">${esc(s)}</text>`;
const line=(x,y,a,b,color=C.line,width=2,extra='')=>`<path d="M${x} ${y}L${a} ${b}" fill="none" stroke="${color}" stroke-width="${width}" ${extra}/>`;
const poly=(points,color,width=3,extra='')=>`<polyline points="${points.map(p=>p.join(',')).join(' ')}" fill="none" stroke="${color}" stroke-width="${width}" stroke-linejoin="round" ${extra}/>`;
const circle=(x,y,r,fill,extra='')=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${fill}" ${extra}/>`;
const robot=(x,y,angle,color=C.orange)=>`<g transform="translate(${x} ${y}) rotate(${angle})"><rect x="-17" y="-13" width="34" height="26" rx="8" fill="${color}"/><rect x="-10" y="-19" width="18" height="5" rx="2" fill="${C.ink}"/><rect x="-10" y="14" width="18" height="5" rx="2" fill="${C.ink}"/><path d="M4-6L12 0 4 6" fill="none" stroke="white" stroke-width="2"/></g>`;
const specs=[
 {slug:'arrival',title:'STEERING / ARRIVING AT A DOCK',mode:0,values:[{slowRadius:.5},{slowRadius:2}],labels:['Slowing radius: 0.5 m','Slowing radius: 2.0 m'],condition:'Same destination · speed 3 m/s · acceleration limit 4 m/s²',seconds:8},
 {slug:'avoidance',title:'STEERING / MAKING ROOM TO TURN',mode:1,values:[{lookAhead:.2},{lookAhead:1.5}],labels:['Look-ahead: 0.2 s','Look-ahead: 1.5 s'],condition:'Same obstacle · speed 3 m/s · acceleration limit 4 m/s²',seconds:8.5},
 {slug:'pursuit',title:'STEERING / FOLLOWING A MOVING COURIER',mode:2,values:[{prediction:0},{prediction:2}],labels:['Prediction horizon: 0 s','Prediction horizon: 2 s'],condition:'Same courier at 1.2 m/s · pursuer speed 3 m/s · acceleration limit 4 m/s²',seconds:4}
];
await mkdir(out,{recursive:true});
const manifest={format:{width:W,height:H,fps:FPS,frames:N,durationSeconds:4,hashtag:'#UnityEngineeringLab',type:'vector-rendered browser teaching model; not Unity footage'},source:{model:'lib/steering.mjs',sha256:createHash('sha256').update(await readFile(new URL('../lib/steering.mjs',import.meta.url))).digest('hex')},clips:[]};
function frame(spec,runs,t){
 let body=`<rect width="1280" height="480" fill="${C.cream}"/>`+text(32,43,spec.title,27)+text(1248,43,'#UnityEngineeringLab',21,C.ink,'end')+text(32,82,spec.condition,17)+text(1248,82,`${t.toFixed(2)} s · ${(spec.seconds/4).toFixed(spec.seconds===8.5?3:0)}× playback`,17,C.ink,'end');
 for(let j=0;j<2;j++){
  const px=32+j*620,py=110,run=runs[j],f=inspect(run,t),cw=596,ch=338;
  body+=`<rect x="${px}" y="${py}" width="${cw}" height="${ch}" rx="18" fill="#edf0e6" stroke="${C.line}"/><path d="M${px+18} ${py}H${px+cw-18}Q${px+cw} ${py} ${px+cw} ${py+18}V${py+52}H${px}V${py+18}Q${px} ${py} ${px+18} ${py}Z" fill="${C.ink}"/>`+text(px+22,py+34,spec.labels[j],23,'#f6f5ec');
  const map=spec.mode===0?(p=>[px+36+p[0]*37,py+205-p[1]*25]):spec.mode===1?(p=>[px+38+p[0]*31,py+214-p[1]*31]):(p=>[px+60+p[0]*53,py+295-p[1]*25]);
  for(let k=1;k<7;k++)body+=line(px+18,py+52+k*38,px+cw-18,py+52+k*38,'#dde4d9',1);
  const trace=run.frames.filter(p=>p.time<=Math.min(t,run.duration)).map(p=>map(p.position));
  if(spec.mode===0){
   const [dx,dy]=map([12,0]),radius=run.parameters.slowRadius*37;
   body+=`<rect x="${dx-radius}" y="${dy-46}" width="${radius}" height="92" rx="10" fill="${C.pale}"/>`+line(px+36,dy,px+cw-24,dy,C.line,3)+`<path d="M${dx-14} ${dy-28}H${dx+14}V${dy+28}H${dx-14}" fill="none" stroke="${C.green}" stroke-width="5"/>`+text(dx,dy-53,'Dock',18,C.ink,'middle');
  }else if(spec.mode===1){
   const [ox,oy]=map(obstacle);body+=circle(ox,oy,obstacle[2]*31,C.green)+text(ox,oy+5,'Drum',16,'white','middle');
   const [gx,gy]=map([16,0]);body+=`<path d="M${gx-10} ${gy-24}H${gx+10}V${gy+24}H${gx-10}" fill="none" stroke="${C.green}" stroke-width="4"/>`;
   const speed=Math.hypot(...f.velocity),l=speed*run.parameters.lookAhead;
   if(speed>.01){const end=map([f.position[0]+f.velocity[0]/speed*l,f.position[1]+f.velocity[1]/speed*l]),start=map(f.position);body+=line(...start,...end,C.violet,3,'stroke-dasharray="6 5"');}
   if(run.collision&&t>=run.duration){const [cx,cy]=map(f.position);body+=circle(cx,cy,agentRadius*31+8,'none',`stroke="${C.orange}" stroke-width="3"`)+text(cx-10,cy+46,'Contact',18,C.orange);}
  }else{
   const [tx,ty]=map(f.target),[ax,ay]=map(f.aim),[sx,sy]=map(f.position);
   body+=line(...map([6,3]),...map([6,8]),C.line,2,'stroke-dasharray="6 6"');
   body+=circle(tx,ty,12,C.green)+text(tx+32,ty+5,'Courier',18,C.ink);
   if(run.parameters.prediction>0&&t<run.duration)body+=line(sx,sy,ax,ay,C.violet,2,'stroke-dasharray="6 5"')+circle(ax,ay,8,'none',`stroke="${C.violet}" stroke-width="2"`);
   if(t>=run.duration)body+=circle(tx,ty,22,'none',`stroke="${C.green}" stroke-width="2"`);
  }
  body+=poly(trace,C.orange,3,'opacity=".65"');const [rx,ry]=map(f.position),a=Math.atan2(f.velocity[1],f.velocity[0])*180/Math.PI;
  body+=robot(rx,ry,-a);
 }
 return `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 1280 480">${body}</svg>`;
}
function ff(args){const r=spawnSync('ffmpeg',['-hide_banner','-loglevel','error','-y',...args],{encoding:'utf8',maxBuffer:2e6});if(r.status)throw Error(r.stderr);}
for(const spec of specs){
 const frames=join(out,`.${spec.slug}-frames`);await mkdir(frames,{recursive:true});const runs=spec.values.map(p=>simulate(spec.mode,p));
 for(let n=0;n<N;n++){const t=n/FPS*(spec.seconds/4);await sharp(Buffer.from(frame(spec,runs,t))).png().toFile(join(frames,`${String(n).padStart(3,'0')}.png`));}
 const input=join(frames,'%03d.png'),base=join(out,spec.slug+'-4k');
 ff(['-framerate',String(FPS),'-i',input,'-vf','palettegen=stats_mode=full',join(frames,'palette.png')]);
 ff(['-framerate',String(FPS),'-i',input,'-i',join(frames,'palette.png'),'-lavfi','paletteuse=dither=sierra2_4a','-loop','0',base+'.gif']);
 ff(['-framerate',String(FPS),'-i',input,'-an','-c:v','libx264','-preset','medium','-crf','17','-pix_fmt','yuv420p','-movflags','+faststart',base+'.mp4']);
 await sharp(join(frames,'040.png')).toFile(base+'-still.png');
 const files={};for(const ext of ['gif','mp4','png']){const p=ext==='png'?base+'-still.png':base+'.'+ext;files[p]={sha256:createHash('sha256').update(await readFile(p)).digest('hex')};}
 manifest.clips.push({...spec,files,simulationSampleTimes:Array.from({length:N},(_,n)=>n/FPS*spec.seconds/4),runs:runs.map(r=>({parameters:r.parameters,completed:r.completed,collision:r.collision,duration:r.duration,overshoot:r.overshoot,closest:r.closest}))});
 await rm(frames,{recursive:true,force:true});await writeFile(join(out,'capture-manifest.json'),JSON.stringify(manifest,null,2)+'\n');console.log('Rendered '+base);
}
