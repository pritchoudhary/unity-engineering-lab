import test from 'node:test';
import assert from 'node:assert/strict';
import * as g from '../lib/geometry-web.mjs';
const near=(a,b,e=1e-8)=>assert.ok(Math.abs(a-b)<=e,`${a} != ${b}`);
test('queries separate range/angle, prevent tunneling and project onto all rail spans',()=>{
 assert.equal(g.cone({x:0,y:3},{x:0,y:0},{x:1,y:0},5,30),false);
 assert.equal(g.cone({x:0,y:0},{x:0,y:0},{x:0,y:0},5,30),true);
 near(g.sweep({x:-3,y:0},{x:3,y:0},{x:0,y:0},1),1/3);
 assert.equal(g.sweep({x:2,y:2},{x:2,y:2},{x:0,y:0},1),-1);
 assert.equal(g.sweep({x:0,y:0},{x:0,y:0},{x:0,y:0},1),0);
 assert.deepEqual(g.nearest({x:0,y:0},{x:1,y:1},{x:1,y:1}),{x:1,y:1});
 const s=g.initial('queries',1),a=g.evaluate(s,true),b=g.evaluate(s);assert.equal(a.contact,-1);assert.ok(b.contact>0&&b.contact<1);near(g.len(g.sub(b.stop,{x:0,y:0})),1.3);
 for(let job=0;job<3;job++){const s=g.initial('queries',job);assert.notDeepEqual(g.evaluate(s,true).metrics,g.evaluate(s,false).metrics);}
 const s2=g.initial('queries',2);s2.input={x:3,y:1};near(g.evaluate(s2,true).distance,0);near(g.evaluate(s2).distance,0);
});
test('convex envelopes contain cargo; oriented area is no greater than AABB and SAT rejects a false candidate',()=>{
 const points=g.fixture('hull');for(let i=0;i<30;i++){const a=i*.1,p=points.map(v=>({x:v.x*Math.cos(a)-v.y*Math.sin(a),y:v.x*Math.sin(a)+v.y*Math.cos(a)})),h=g.hull(p),b=g.box(p,true);for(const q of p){assert.ok(g.contains(h,q));assert.ok(g.contains(b,q));}assert.ok(Math.abs(g.area(b))<=Math.abs(g.area(g.box(p)))+1e-9);}
 assert.equal(g.hull([{x:0,y:0},{x:0,y:0},{x:1,y:0}]).length,2);
 const s=g.initial('hull',2);assert.equal(g.evaluate(s,true).collision,true);assert.equal(g.evaluate(s).collision,false);
 for(let job=0;job<3;job++){const s=g.initial('hull',job);assert.notDeepEqual(g.evaluate(s,true).metrics,g.evaluate(s).metrics);}
});
test('ear clipping preserves concavity, area and cutout hit regions and rejects crossed/duplicate boundaries',()=>{
 const p=g.fixture('triangulation'),t=g.triangulate(p);assert.equal(t.length/3,p.length-2);near(g.triangleArea(p,t),Math.abs(g.area(p)));assert.ok(g.triangleArea(p,g.fan(p.length))>Math.abs(g.area(p)));
 assert.equal(g.contains(p,{x:0,y:1}),false);assert.equal(g.meshContains(p,t,{x:0,y:1}),false);assert.equal(g.meshContains(p,g.fan(p.length),{x:0,y:1}),true);
 near(g.triangleArea([...p].reverse(),g.triangulate([...p].reverse())),Math.abs(g.area(p)));
 const crossed=p.map(v=>({...v}));[crossed[1],crossed[4]]=[crossed[4],crossed[1]];assert.equal(g.simple(crossed),false);assert.deepEqual(g.triangulate(crossed),[]);
 assert.deepEqual(g.triangulate([{x:0,y:0},{x:1,y:0},{x:1,y:0},{x:0,y:1}]),[]);
 for(let job=0;job<3;job++){const s=g.initial('triangulation',job);assert.notDeepEqual(g.evaluate(s,true).metrics,g.evaluate(s).metrics);}
});
test('rest-space deformation keeps supports fixed, localizes sculpting and bends around an arc',()=>{
 const s=g.initial('deformation');s.input={x:-3.5,y:0};s.stress=true;s.tick=30;assert.ok(g.evaluate(s,true).edge>.1);near(g.evaluate(s).edge,0);
 const b=g.bend({x:0,y:2},.4);near(Math.hypot(b.x-2.5,b.y),2.5);assert.deepEqual(g.bend({x:1,y:2},0),{x:1,y:2});
 near(g.sculpt({x:3,y:3},{x:0,y:0},2,1),0);near(g.sculpt({x:0,y:0},{x:0,y:0},2,1),1);
 const a=g.evaluate(s);assert.deepEqual(a,g.evaluate(s));assert.equal(a.vertices.length,825);assert.ok(a.vertices.every(p=>Number.isFinite(p.h)));
 for(let job=1;job<3;job++){const v=g.initial('deformation',job);v.tick=30;assert.notDeepEqual(g.evaluate(v,true).vertices,g.evaluate(v).vertices);}
});
test('distance fields preserve bore/band semantics and rover clearance across the supported trial',()=>{
 const c={x:-1.7,y:0};near(g.circle(c,c,1.25),-1.25);assert.ok(g.part(c,c,.9,0,false)>0,'bore remains empty');
 assert.ok(g.part(c,c,.25,2,false)>0,'gasket centre stays empty');assert.ok(g.part(c,c,.25,2,true)<0,'filled plate covers centre');
 near(g.part({x:c.x-1.5,y:0},c,.25,2,false),0);near(g.part({x:c.x-1.25,y:0},c,.25,2,false),-.25);
 const s=g.initial('distance',1);for(let tick=0;tick<=40;tick++){const r=g.evaluate({...s,tick});assert.ok(r.gap>=s.setting-1e-7);}assert.ok(g.evaluate({...s,tick:30},true).gap<0);
 const hard=g.evaluate(g.initial('distance'),true),smooth=g.evaluate(g.initial('distance'));assert.notEqual(hard.cells.length,smooth.cells.length);
});
test('all fifteen tasks remain deterministic and preserve source inputs under reference evaluation',()=>{
 for(const kind of ['queries','hull','triangulation','deformation','distance'])for(let job=0;job<3;job++){
  const s=g.initial(kind,job),before=structuredClone(s);for(const setting of kind==='hull'?[-80,0,80]:kind==='queries'&&job===0?[10,38,75]:[.1,.8,2])for(const stress of [false,true]){
   const v={...s,setting,stress,tick:40};for(const wrong of [false,true]){const a=g.evaluate(v,wrong);assert.deepEqual(a,g.evaluate(v,wrong));assert.ok(a.metrics.length>0);assert.ok(a.vertices.every(p=>[p.x,p.y,p.h].every(Number.isFinite)));}}
  assert.deepEqual(s,before);
 }
});
