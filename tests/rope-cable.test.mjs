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

// Closed-form checks independent of the multi-link simulation.
import {projectRopeLink,createRopePair,ropeNodeGap,ROPE_DT} from '../lib/rope-cable.mjs';
test('XPBD single link matches known compliant solution and accumulates its multiplier',()=>{
 const a={x:0,y:0,inv:0},b={x:2,y:0,inv:1};const alpha=ROPE_DT**2;let lambda=projectRopeLink(a,b,1,alpha);assert.equal(b.x,1.5);assert.equal(lambda,-.5);
 lambda=projectRopeLink(a,b,1,alpha,lambda);assert.equal(b.x,1.5);assert.equal(lambda,-.5);assert.equal(a.x,0);
 const c={x:0,y:0,inv:1},d={x:2,y:0,inv:1};projectRopeLink(c,d,1,0);assert.equal(c.x,.5);assert.equal(d.x,1.5);
});
test('XPBD zero compliance converges to the PBD constraint update under the same predictor',()=>{
 for(const kind of ROPE_CASES){const pair=createRopePair(kind,{compliance:0},'compliance');kickRope(pair.user);kickRope(pair.fixed);stepRope(pair.user,480);stepRope(pair.fixed,480);assert.ok(ropeNodeGap(pair.user,pair.fixed)<1e-10,kind);}
});
test('velocity Euler reconstructs after projection and matches position Verlet with same input',()=>{
 for(const kind of ROPE_CASES)for(const passes of [1,8,24]){const pair=createRopePair(kind,{passes},'integrator');kickRope(pair.user);kickRope(pair.fixed);if(kind==='winch'){moveRopeAnchor(pair.user,1.25);moveRopeAnchor(pair.fixed,1.25);}stepRope(pair.user,480);stepRope(pair.fixed,480);assert.ok(ropeNodeGap(pair.user,pair.fixed)<1e-10,`${kind}/${passes}`);for(const p of pair.user.nodes)if(p.inv){assert.equal(p.vx,(p.x-p.px)/ROPE_DT);assert.equal(p.vy,(p.y-p.py)/ROPE_DT);}}
});
test('XPBD multiplier resets each substep and pins/impulses stay deterministic in every mode',()=>{
 for(const kind of ROPE_CASES)for(const mode of ['passes','integrator','compliance']){const a=createRopePair(kind,{},mode),b=createRopePair(kind,{},mode);kickRope(a.user);kickRope(b.user);stepRope(a.user,20);stepRope(b.user,20);b.user.lambdas.fill(12345);stepRope(a.user);stepRope(b.user);assert.deepEqual(a.user,b.user);for(let i=0;i<a.user.nodes.length;i++)if(!a.user.nodes[i].inv){assert.equal(a.user.nodes[i].x,createRope(kind).nodes[i].x);assert.equal(a.user.nodes[i].y,createRope(kind).nodes[i].y);}}
});
test('default position-Verlet/PBD fixtures remain bitwise unchanged',()=>{
 const expected={winch:[.06004700163484353,.5729204617475515],routing:[4,3.5],bridge:[-.00021992074376185828,.7881215569499616]};
 for(const kind of ROPE_CASES){const s=runRope(kind,{},4,true),p=s.nodes[kind==='bridge'?8:16];assert.equal(p.x,expected[kind][0]);assert.equal(p.y,expected[kind][1]);}
});
test('compliance produces intended extension while the compliant equation has its own residual',()=>{
 const pair=createRopePair('winch',{passes:24,compliance:.0001},'compliance');stepRope(pair.user,480);stepRope(pair.fixed,480);const m=ropeMetrics(pair.user),r=ropeMetrics(pair.fixed);assert.ok(m.extension>r.extension);assert.ok(m.compliantResidual<m.residual);assert.ok(ropeNodeGap(pair.user,pair.fixed)>.01);
});
import{readFileSync}from'node:fs';
test('all 153 original default-method fixture nodes are bitwise preserved across three pass budgets',()=>{for(const f of JSON.parse(readFileSync(new URL('./fixtures/rope-default.json',import.meta.url),'utf8'))){const actual=runRope(f.kind,{passes:f.passes},4,true);assert.deepEqual(actual.nodes.map(p=>[p.x,p.y]),f.nodes);}});
