import test from 'node:test';
import assert from 'node:assert/strict';
import {existsSync,mkdtempSync,writeFileSync,rmSync} from 'node:fs';
import {execFileSync} from 'node:child_process';
import {join,resolve} from 'node:path';
import {tmpdir} from 'node:os';
const mono=process.env.UNITY_MONO_DIR??'/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge';
test('native worldbuilding models: solid conservation, connected legal roads, layout constraints, growth budgets and reciprocal tiles',{skip:!existsSync(join(mono,'bin/mono'))?'Installed Unity Mono required':false},()=>{
 const folder=mkdtempSync(join(tmpdir(),'worldbuilding-'));
 try{
 writeFileSync(join(folder,'driver.cs'),'using System;using EngineeringLab.Worldbuilding;class Driver{static void Main(){Console.WriteLine("WORLDBUILDING_MODELS_PASS "+WorldModelChecks.Run());}}');
 execFileSync(join(mono,'bin/mono'),[join(mono,'lib/mono/4.5/csc.exe'),'-nologo','-out:'+join(folder,'models.exe'),...['Worldbuilding/WorldModels.cs','Worldbuilding/WorldModelChecks.cs'].map(p=>resolve('unity/Assets',p)),join(folder,'driver.cs')]);
 const out=execFileSync(join(mono,'bin/mono'),[join(folder,'models.exe')],{encoding:'utf8'});assert.match(out,/^WORLDBUILDING_MODELS_PASS \d+\s*$/);assert.ok(+out.trim().split(' ').at(-1)===52814);console.log(out.trim());
 }finally{rmSync(folder,{recursive:true,force:true});}
});
