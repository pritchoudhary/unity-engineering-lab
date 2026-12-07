import test from 'node:test';import assert from 'node:assert/strict';import {readFileSync}from'node:fs';
import{runRope,ropeMetrics,ROPE_CASES}from'../lib/rope-cable.mjs';
test('C# solver fixture matches all 18 four-second application/pass/impulse sequences',()=>{
 const rows=readFileSync(new URL('./fixtures/rope-cable-parity.txt',import.meta.url),'utf8').trim().split('\n');assert.equal(rows.length,18);
 for(const row of rows){const [k,passes,kick,residual,clearance,...xy]=row.split(' ').map(Number),s=runRope(ROPE_CASES[k],{passes},4,!!kick),m=ropeMetrics(s);assert.ok(Math.abs(m.residual-residual)<1e-8);assert.ok(Math.abs(m.clearance-clearance)<1e-8);s.nodes.forEach((p,i)=>{assert.ok(Math.abs(p.x-xy[i*2])<1e-8);assert.ok(Math.abs(p.y-xy[i*2+1])<1e-8);});}
});
