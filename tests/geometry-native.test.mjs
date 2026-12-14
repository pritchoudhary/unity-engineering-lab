import test from 'node:test';
import assert from 'node:assert/strict';
import {existsSync,mkdtempSync,writeFileSync,rmSync} from 'node:fs';
import {execFileSync} from 'node:child_process';
import {tmpdir} from 'node:os';
import {join,resolve} from 'node:path';
const mono=process.env.UNITY_MONO_DIR??'/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge';
test('native geometry: analytical queries, randomized containment and area, invalid polygons and field clearance',{skip:!existsSync(join(mono,'bin/mono'))?'Installed Unity Mono required':false},()=>{
 const dir=mkdtempSync(join(tmpdir(),'geometry-native-'));
 try{
 writeFileSync(join(dir,'driver.cs'),'using System;using EngineeringLab.Geometry;class Driver{static void Main(){Console.WriteLine("GEOMETRY_MODELS_PASS "+GeometryChecks.Run());}}');
 execFileSync(join(mono,'bin/mono'),[join(mono,'lib/mono/4.5/csc.exe'),'-nologo','-out:'+join(dir,'check.exe'),resolve('unity/Assets/Geometry/GeometryModels.cs'),resolve('unity/Assets/Geometry/GeometryChecks.cs'),join(dir,'driver.cs')]);
 const out=execFileSync(join(mono,'bin/mono'),[join(dir,'check.exe')],{encoding:'utf8'});assert.match(out,/^GEOMETRY_MODELS_PASS 6816\s*$/);
 }finally{rmSync(dir,{recursive:true,force:true});}
});
