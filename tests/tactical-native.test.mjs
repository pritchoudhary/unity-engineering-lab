import test from 'node:test';
import assert from 'node:assert/strict';
import {existsSync,mkdtempSync,writeFileSync,rmSync} from 'node:fs';
import {execFileSync} from 'node:child_process';
import {tmpdir} from 'node:os';
import {join,resolve} from 'node:path';
const mono=process.env.UNITY_MONO_DIR??'/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge';
test('five native tactical models pass independent route, geometry, memory and coordination checks', {skip:!existsSync(join(mono,'bin/mono'))?'Installed Unity Mono required':false},()=>{
 const dir=mkdtempSync(join(tmpdir(),'tactical-native-'));
 try{
  writeFileSync(join(dir,'driver.cs'),'using System;using EngineeringLab.Tactical;class Driver{static void Main(){Console.WriteLine("TACTICAL_MODELS_PASS "+TacticalChecks.Run());}}');
  execFileSync(join(mono,'bin/mono'),[join(mono,'lib/mono/4.5/csc.exe'),'-nologo','-out:'+join(dir,'checks.exe'),resolve('unity/Assets/Tactical/TacticalModels.cs'),resolve('unity/Assets/Tactical/TacticalChecks.cs'),join(dir,'driver.cs')]);
  const output=execFileSync(join(mono,'bin/mono'),[join(dir,'checks.exe')],{encoding:'utf8'}).trim();
  assert.match(output,/^TACTICAL_MODELS_PASS 4505$/);
 }finally{rmSync(dir,{recursive:true,force:true});}
});
