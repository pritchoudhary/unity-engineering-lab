import {test} from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import {simulate} from '../lib/utility-ai.mjs';

// Actual compiled C# output; regenerate with scripts/utility-csharp-parity.cs.
// Agreement here establishes model parity, not Unity scene or input validation.
const lines=fs.readFileSync(new URL('./fixtures/utility-csharp-parity.txt',import.meta.url),'utf8').trim().split('\n');
test('compiled Utility fixture covers all 216 expected decisions once',()=>{
 assert.equal(lines.length,216);
 const seen=new Set();
 for(const line of lines){const fields=line.trim().split('|');assert.equal(fields.length,14);const [kind,bias,margin,frame]=fields.map(Number);assert.ok([0,1,2].includes(kind));assert.ok([.5,1,2].includes(bias));assert.ok([0,.15,.5].includes(margin));assert.ok(Number.isInteger(frame)&&frame>=0&&frame<8);const key=fields.slice(0,4).join('|');assert.ok(!seen.has(key));seen.add(key);for(const i of [6,9,11,13])assert.ok(['True','False'].includes(fields[i]));}
});
test('216 compiled C# decisions agree with browser scores, eligibility and policy',()=>{
 for(const line of lines){
  const fields=line.trim().split('|'),[kind,bias,margin,frame]=fields.map(Number),label=`kind=${kind} bias=${bias} margin=${margin} frame=${frame}`;
  const decision=simulate(['combat','worker','survival'][kind],undefined,bias,margin).frames[frame];
  assert.equal(decision.selected,fields[4],`${label} selected`);assert.equal(decision.best,fields[5],`${label} best`);assert.equal(decision.retained,fields[6]==='True',`${label} retained`);assert.ok(Math.abs(decision.gap-Number(fields[7]))<1e-12,`${label} gap`);
  for(let i=0;i<3;i++){assert.ok(Math.abs(decision.rows[i].score-Number(fields[8+i*2]))<1e-12,`${label} row${i} score`);assert.equal(decision.rows[i].eligible,fields[9+i*2]==='True',`${label} row${i} eligible`);}
 }
});
