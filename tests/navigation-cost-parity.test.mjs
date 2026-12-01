import test from 'node:test';import assert from 'node:assert/strict';import fs from 'node:fs';
import {createMap,defaults,solve} from '../lib/navigation-cost.mjs';
// Retained actual output of scripts/navigation-cost-parity.cs compiled with CostModel/CostChecks.
// This compares JS to that C# execution, not to a second JS implementation.
test('108 compiled C#/JS cases agree on every field value, route, entry cost total and hard guard',()=>{
 const lines=fs.readFileSync(new URL('./fixtures/navigation-cost-parity.txt',import.meta.url),'utf8').trim().split('\n');assert.equal(lines.length,108);let values=0;
 const equal=(a,b)=>{if(!Number.isFinite(a)||!Number.isFinite(b))assert.equal(a,b);else assert.ok(Math.abs(a-b)<1e-9,`${a} differs from C# ${b}`);};
 for(const line of lines){const [kindIndex,weight,movement,threshold,stress,cost,refCost,path,refPath,field,walk]=line.split('|');const kind=['terrain','traffic','hazard'][+kindIndex];const map=createMap(kind,stress==='1');const r=solve(map,{...defaults(kind),weight:+weight,movement,threshold:+threshold});equal(r.metrics.cost,+cost);equal(r.referenceMetrics.cost,+refCost);assert.equal(r.path.join(','),path);assert.equal(r.referencePath.join(','),refPath);const fields=field.split(',');assert.equal(fields.length,96);fields.forEach((value,i)=>{equal(r.field[i],+value);values++;});assert.equal(r.walkable.map(v=>v?1:0).join(','),walk);for(const route of [r.path,r.referencePath])for(const id of route){assert.ok(!map.cells[id].wall);if(movement==='carrier')assert.ok(!map.cells[id].narrow);if(kind==='hazard')assert.ok(map.cells[id].hazard<+threshold);}}
 assert.equal(values,10368);
});
