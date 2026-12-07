import test from 'node:test';
import assert from 'node:assert/strict';
import {createRope,stepRope,kickRope,moveRopeAnchor,ropeMetrics,runRope,ROPE_CASES} from '../lib/rope-cable.mjs';
test('rope starts deliberately without advancing, pins and number of links differ by job',()=>{
 for(const [kind,pins] of [['winch',1],['routing',3],['bridge',2]]){const s=createRope(kind);assert.equal(s.steps,0);assert.equal(s.nodes.length,17);assert.equal(s.nodes.filter(p=>!p.inv).length,pins);}
 assert.equal(createRope('routing',{support:false}).nodes.filter(p=>!p.inv).length,2);
});
test('fixed-step replay and stress are deterministic for each application',()=>{
 for(const kind of ROPE_CASES){assert.deepEqual(runRope(kind,{},4,true),runRope(kind,{},4,true));const a=createRope(kind);stepRope(a,240);const b=createRope(kind);for(let i=0;i<240;i++)stepRope(b);assert.deepEqual(a,b);}
});
test('finite bounded fixtures preserve pin coordinates under ten second kick',()=>{
 for(const kind of ROPE_CASES)for(const passes of [1,8,24]){const a=createRope(kind,{passes,load:8,slack:1.5}),pins=a.nodes.map((p,i)=>p.inv?null:[i,p.x,p.y]).filter(Boolean);kickRope(a);stepRope(a,1200);for(const p of a.nodes)assert.ok(Number.isFinite(p.x)&&Number.isFinite(p.y));for(const [i,x,y]of pins){assert.equal(a.nodes[i].x,x);assert.equal(a.nodes[i].y,y);}}
});
test('24-pass reference reduces residual relative to 1-pass approximation',()=>{
 for(const kind of ROPE_CASES){const coarse=ropeMetrics(runRope(kind,{passes:1,load:8})),fine=ropeMetrics(runRope(kind,{passes:24,load:8}));assert.ok(fine.residual<coarse.residual,kind);}
});
test('winch slack lowers payload; anchor control clamps without teleporting dynamic cargo',()=>{
 assert.ok(ropeMetrics(runRope('winch',{slack:1.45})).cargoY<ropeMetrics(runRope('winch',{slack:1})).cargoY);
 const s=createRope('winch'),end={...s.nodes[16]};moveRopeAnchor(s,10);assert.equal(s.nodes[0].x,3);assert.deepEqual(s.nodes[16],end);stepRope(s,60);assert.notEqual(s.nodes[16].x,end.x);
});
test('routing support removes underpass obstruction; bridge slack increases deflection',()=>{
 const on=ropeMetrics(runRope('routing',{support:true})),off=ropeMetrics(runRope('routing',{support:false}));assert.ok(on.minY>off.minY);
 assert.ok(ropeMetrics(runRope('bridge',{slack:1.4})).sag>ropeMetrics(runRope('bridge',{slack:1.05})).sag);
});
test('stress changes motion; reset rebuilds identical unloaded history; invalid kind rejected',()=>{
 for(const kind of ROPE_CASES){const a=createRope(kind),b=createRope(kind);kickRope(a);stepRope(a,30);stepRope(b,30);assert.notDeepEqual(a.nodes,b.nodes);assert.deepEqual(createRope(kind),createRope(kind));}
 assert.throws(()=>createRope('invalid'),RangeError);
});
test('every named failure crosses its envelope and repair restores positive clearance',()=>{
 for(const kind of ROPE_CASES){assert.ok(ropeMetrics(runRope(kind,{passes:1,slack:1.4,load:8,support:false})).clearance<0,kind+' failure');assert.ok(ropeMetrics(runRope(kind,{passes:8,slack:kind==='winch'?1:kind==='bridge'?1.05:1.12,load:3,support:true})).clearance>0,kind+' recovery');}
});
