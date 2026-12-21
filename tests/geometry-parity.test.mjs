import test from 'node:test';
import assert from 'node:assert/strict';
import {existsSync,mkdtempSync,writeFileSync,rmSync} from 'node:fs';
import {execFileSync} from 'node:child_process';
import {join,resolve} from 'node:path';
import {tmpdir} from 'node:os';
import * as g from '../lib/geometry-web.mjs';
const mono=process.env.UNITY_MONO_DIR??'/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge';
test('browser geometry primitives match merged native C# models over 151 controlled input sets',{skip:!existsSync(join(mono,'bin/mono'))?'Unity Mono required':false},()=>{
 const dir=mkdtempSync(join(tmpdir(),'geometry-parity-'));
 try{
 writeFileSync(join(dir,'driver.cs'),`using System;using System.Collections.Generic;using System.Globalization;using EngineeringLab.Geometry;class Driver{static void Main(){CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;var poly=new List<V>{new V(-3,-2),new V(3,-2),new V(3,2),new V(1,2),new V(1,0),new V(-1,0),new V(-1,2),new V(-3,2)};for(int i=0;i<151;i++){var p=new V(-4+8.0*i/150,3*Math.Sin(i*.37));var c=new V(-1.7,0);var a=Queries.Nearest(p,new V(-3,-1),new V(2,1));var b=Deform.Bend(p,.35);var v=DistanceField.Avoid(p,new V(1,0),c,.7,.14,true);double[] row={a.x,a.y,Queries.Cone(p,new V(-3,0),new V(1,0),5,38)?1:0,Queries.Sweep(new V(-3.8,0),p,new V(),1.3),Polygons.Contains(poly,p)?1:0,Polygons.MeshContains(poly,Polygons.Triangulate(poly),p)?1:0,Polygons.TriangleArea(poly,Polygons.Triangulate(poly)),Deform.Dent(p,c,4,1.2,true),Deform.Dent(p,c,4,1.2,false),b.x,b.y,Deform.Sculpt(p,c,2.2,1.4),DistanceField.Sample(p,c,.9,0),DistanceField.Part(p,c,.25,2,false),DistanceField.Part(p,c,.9,0,false),v.x,v.y};Console.WriteLine(string.Join(",",Array.ConvertAll(row,x=>x.ToString("R"))));}}}`);
 execFileSync(join(mono,'bin/mono'),[join(mono,'lib/mono/4.5/csc.exe'),'-nologo','-out:'+join(dir,'check.exe'),resolve('unity/Assets/Geometry/GeometryModels.cs'),join(dir,'driver.cs')]);
 const rows=execFileSync(join(mono,'bin/mono'),[join(dir,'check.exe')],{encoding:'utf8'}).trim().split('\n');assert.equal(rows.length,151);
 for(let i=0;i<rows.length;i++){const p={x:-4+8*i/150,y:3*Math.sin(i*.37)},c={x:-1.7,y:0},poly=g.fixture('triangulation'),a=g.nearest(p,{x:-3,y:-1},{x:2,y:1}),b=g.bend(p,.35),v=g.avoid(p,{x:1,y:0},c,.7,.14,true),expected=[a.x,a.y,+g.cone(p,{x:-3,y:0},{x:1,y:0},5,38),g.sweep({x:-3.8,y:0},p,{x:0,y:0},1.3),+g.contains(poly,p),+g.meshContains(poly,g.triangulate(poly),p),g.triangleArea(poly,g.triangulate(poly)),g.dent(p,c,4,1.2,true),g.dent(p,c,4,1.2,false),b.x,b.y,g.sculpt(p,c,2.2,1.4),g.sample(p,c,.9,0),g.part(p,c,.25,2,false),g.part(p,c,.9,0,false),v.x,v.y],actual=rows[i].split(',').map(Number);assert.equal(actual.length,expected.length);expected.forEach((x,j)=>assert.ok(Math.abs(x-actual[j])<1e-7,`row ${i} column ${j}: ${x} vs ${actual[j]}`));}
 }finally{rmSync(dir,{recursive:true,force:true});}
});
