import test from 'node:test';
import assert from 'node:assert/strict';
import {existsSync,mkdtempSync,writeFileSync,rmSync} from 'node:fs';
import {execFileSync} from 'node:child_process';
import {join,resolve} from 'node:path';
import {tmpdir} from 'node:os';
const mono=process.env.UNITY_MONO_DIR??'/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge';
test('native spatial models: protected simplification, real opening clearance, Voronoi coverage, empty circles and interpolation',{skip:!existsSync(join(mono,'bin/mono'))?'Installed Unity Mono required':false},()=>{
 const folder=mkdtempSync(join(tmpdir(),'spatial-craft-'));
 try{
 writeFileSync(join(folder,'driver.cs'),'using System;using EngineeringLab.SpatialCraft;class Driver{static void Main(){Console.WriteLine("SPATIAL_MODELS_PASS "+SpatialCraftChecks.Run());}}');
 execFileSync(join(mono,'bin/mono'),[join(mono,'lib/mono/4.5/csc.exe'),'-nologo','-out:'+join(folder,'models.exe'),...['Geometry/GeometryModels.cs','SpatialCraft/SurfaceModels.cs','SpatialCraft/PartitionModels.cs','SpatialCraft/SpatialCraftChecks.cs'].map(p=>resolve('unity/Assets',p)),join(folder,'driver.cs')]);
 const out=execFileSync(join(mono,'bin/mono'),[join(folder,'models.exe')],{encoding:'utf8'});assert.match(out,/^SPATIAL_MODELS_PASS \d+\s*$/);assert.ok(+out.trim().split(' ').at(-1)>10000);console.log(out.trim());
 }finally{rmSync(folder,{recursive:true,force:true});}
});
