// Independent C# port parity. The shim replaces only Unity's scalar math utilities;
// actual PlayableGraph output is separately tested by the Editor validation menu.
import {mkdtempSync,writeFileSync,readFileSync,rmSync} from 'node:fs';
import {tmpdir} from 'node:os';import {join,resolve} from 'node:path';import {execFileSync} from 'node:child_process';import {sample,defaults,jobs,channels} from '../lib/animation-blending.mjs';
const monoRoot=process.env.UNITY_MONO_ROOT||'/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting/MonoBleedingEdge';
const dir=mkdtempSync(join(tmpdir(),'animation-model-'));
try{
writeFileSync(join(dir,'driver.cs'),`using System;using System.Globalization;using EngineeringLab.AnimationBlending;
namespace UnityEngine{public static class Mathf{public static float Repeat(float t,float n){return t-(float)Math.Floor(t/n)*n;}public static int FloorToInt(float n){return (int)Math.Floor(n);}public static float Lerp(float a,float b,float t){return a+(b-a)*t;}}}
class Driver{static void Main(){foreach(BlendJob j in Enum.GetValues(typeof(BlendJob)))foreach(bool safe in new[]{true,false})foreach(float w in new[]{0f,.5f,1f}){var s=new BlendSettings();s.Defaults(j);s.safe=safe;s.weight=w;for(int i=0;i<=120;i++)foreach(bool reference in new[]{false,true}){var p=BlendModel.Sample(s,i/120f,reference);Console.WriteLine(String.Join(",",Array.ConvertAll(p,v=>v.ToString("R",CultureInfo.InvariantCulture))));}}}}`);
execFileSync(join(monoRoot,'bin/mono'),[join(monoRoot,'lib/mono/4.5/csc.exe'),'-nologo','-out:'+join(dir,'driver.exe'),resolve('unity/Assets/AnimationBlending/BlendModel.cs'),join(dir,'driver.cs')]);
const rows=execFileSync(join(monoRoot,'bin/mono'),[join(dir,'driver.exe')],{encoding:'utf8',maxBuffer:4e6}).trim().split('\n');let row=0,max=0,count=0;
for(const job of jobs)for(const safe of [true,false])for(const weight of [0,.5,1])for(let i=0;i<=120;i++)for(const reference of [false,true]){const o={...defaults(job),weight,...(job==='gait'?{policy:safe?'phase':'clock'}:job==='aim'?{mask:safe}:{mode:safe?'additive':'override'})};const expected=sample(job,o,i/120)[reference?'reference':'actual'];const values=rows[row++].split(',').map(Number);channels.forEach((c,j)=>{const error=Math.abs(values[j]-expected[c]);max=Math.max(max,error);count++;if(error>3e-5)throw Error(`${job} ${safe} ${weight} ${i} ${reference} ${c}: ${values[j]} vs ${expected[c]}`);});}
console.log(`PASS ${count} independent C#/JS channel comparisons; max error ${max}. Engine evaluation requires the separate Unity Play-mode validator.`);
}finally{rmSync(dir,{recursive:true,force:true});}
