const {chromium}=await import(process.env.LAB_PLAYWRIGHT_MODULE||'playwright');
import {writeFileSync,mkdirSync} from 'node:fs';
const destination=new URL('.',import.meta.url).pathname.replace(/\/$/,'');mkdirSync(destination+'/captures',{recursive:true});
const cases=[['geometric-query-workbench','Geometric Query Workbench'],['convex-hull-bounds','Convex Hull & Bounds'],['polygon-triangulation','Polygon Triangulation'],['runtime-mesh-deformation','Runtime Mesh Deformation'],['signed-distance-fields','Signed Distance Fields']];
const browser=await chromium.launch({headless:true,executablePath:'/Applications/Google Chrome.app/Contents/MacOS/Google Chrome'}),results=[],errors=[];
try{
 for(const width of [1280,390])for(const [slug,title] of cases){
  const page=await browser.newPage({viewport:{width,height:900},reducedMotion:'reduce'});page.on('pageerror',e=>errors.push({slug,width,message:e.message}));page.on('console',m=>{if(m.type()==='error')errors.push({slug,width,message:m.text()});});
  await page.goto('http://127.0.0.1:3299/projects/'+slug+'/');const lab=page.getByRole('region',{name:title,exact:true});await lab.waitFor();await lab.scrollIntoViewIfNeeded();
  for(let job=0;job<3;job++){
   await lab.getByRole('navigation',{name:'Practical applications'}).getByRole('button').nth(job).click();await lab.getByRole('button',{name:'Load failure',exact:true}).click();
   const current=lab.getByRole('heading',{name:'Your setup',exact:true}).locator('..'),ref=lab.getByRole('heading',{name:'Fixed-rule reference',exact:true}).locator('..');
   const bad=await current.locator('dl').innerText(),good=await ref.locator('dl').innerText();if(bad===good)throw new Error(`${slug} job${job} no failure evidence difference`);
   await current.screenshot({path:destination+`/captures/${slug}-task${job+1}-${width}.png`});
   const before=await lab.locator('input').evaluateAll(xs=>xs.map(x=>x.value));await lab.getByRole('button',{name:'Use reference rule',exact:true}).click();
   const repaired=await current.locator('dl').innerText(),expected=await ref.locator('dl').innerText();if(repaired!==expected)throw new Error(`${slug} job${job} repair unequal`);
   const after=await lab.locator('input').evaluateAll(xs=>xs.map(x=>x.value));if(JSON.stringify(before)!==JSON.stringify(after))throw new Error(`${slug} repair reset inputs`);
   const overflow=await page.evaluate(()=>document.documentElement.scrollWidth>window.innerWidth);if(overflow)throw new Error(`${slug} overflow at ${width}`);
   const small=await lab.getByRole('button').evaluateAll(xs=>xs.filter(e=>{const r=e.getBoundingClientRect();return r.width<43.5||r.height<43.5}).map(x=>x.innerText));if(small.length)throw new Error(`small buttons ${small}`);
   if(slug==='polygon-triangulation'){await lab.getByRole('button',{name:/^Load stress/}).click();if(!await current.getByText('Invalid outline — edit or reset').isVisible())throw new Error('no invalid boundary');await lab.getByRole('button',{name:/^Undo stress/}).click();}
   results.push({slug,width,job,failure:bad,reference:good,repair:repaired,inputsPreserved:true,overflow:false,buttonsAtLeast44:true});
  }
  await lab.getByRole('navigation',{name:'Practical applications'}).getByRole('button').nth(0).click();await lab.getByRole('button',{name:'Load failure',exact:true}).click();await lab.getByRole('heading',{name:'Your setup',exact:true}).scrollIntoViewIfNeeded();await page.screenshot({path:destination+`/captures/${slug}-${width}.png`,fullPage:true});await page.close();
 }
 if(errors.length)throw new Error(JSON.stringify(errors));writeFileSync(destination+'/browser-flows.json',JSON.stringify({flows:results,consoleErrors:errors},null,2));console.log('BROWSER_FLOWS_PASS',results.length);
}finally{await browser.close();writeFileSync(destination+'/browser-partial.json',JSON.stringify({flows:results,consoleErrors:errors},null,2));}
