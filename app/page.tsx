import type { Metadata } from 'next';
import Link from '../components/PortfolioLink';
import SpringIntro from '../components/SpringIntro';
import ExperimentArt from '../components/ExperimentArt';
import ExperimentCollection from '../components/ExperimentCollection';
import ExperimentNotebook from '../components/ExperimentNotebook';
import PracticePaths from '../components/PracticePaths';
import styles from '../components/LabExperience.module.css';
import { projects } from '../lib/projects';
import { experimentGuides } from '../lib/experiment-guides';
export const metadata:Metadata={alternates:{canonical:'/'}};
export default function Home(){
 const entries=projects.map(p=>{const guide=experimentGuides[p.slug];return {slug:p.slug,title:p.title,group:guide.group,searchText:[guide.hook,guide.payoff,...guide.applications,guide.tune,guide.compare,guide.failure,p.description].join(' '),content:<>
  <Link className={styles.artLink} prefetch={false} href={`/projects/${p.slug}/`} aria-label={`Explore ${p.title}`}><ExperimentArt slug={p.slug}/></Link>
  <div className={styles.copy}><span className={styles.category}>{p.title}</span><h3><Link prefetch={false} href={`/projects/${p.slug}/`}>{guide.hook}</Link></h3><p>{guide.payoff}</p><div className={styles.applications}>{guide.applications.map(a=><span key={a}>{a}</span>)}</div><Link prefetch={false} className={styles.open} href={`/projects/${p.slug}/`}>Try {p.title}</Link><ExperimentNotebook title={p.title} tune={guide.tune} compare={guide.compare} failure={guide.failure}/></div>
 </>};});
 return <main id="main" className={styles.home}>
  <section className={`wrap ${styles.hero}`}><div><span className={styles.introLabel}>Unity Engineering Lab / Pritish Choudhary</span><h1>What happens<br/><span>if you change it?</span></h1><p className={styles.lead}>Get into the details of Unity through experiments you can actually use. Take a practical problem, change one input, and discover why the outcome changes.</p><div className={styles.heroActions}><a href="#experiments" className="button dark">Find an experiment</a><Link href="/experience/" className="text-link">Meet the engineer</Link></div><p className={styles.heroNote}>An expanding collection of physics, motion, AI, camera and authoring studies. More questions to explore, more experiments to build.</p></div><SpringIntro/></section>
  <PracticePaths/>
  <section id="experiments" className={`wrap ${styles.collectionSection}`}><div className={styles.sectionHead}><div><span className={styles.introLabel}>Pick a question worth exploring</span><h2>A collection of<br/>small discoveries.</h2></div><p>Different settings. Different constraints. A shared way to learn by trying, comparing and asking why.</p></div><ExperimentCollection entries={entries}/></section>
  <section className={styles.darkSection}><div className="wrap"><span className={styles.introLabel} style={{color:'#c9dacf'}}>Not every convincing animation is a reliable system</span><h2>Make it work.<br/>Then ask where it fails.</h2><p>A flock can look natural and still overlap. A clear ray can leave a camera clipping through cover. The interesting lesson often starts where the simplest version stops working.</p><Link prefetch={false} href="/projects/visibility-occlusion/">Explore the visibility problem</Link></div></section>
  <section className={`wrap ${styles.closing}`}><div><span className={styles.introLabel}>Built to keep evolving</span><h2>Learn the mechanism.<br/>Take the idea further.</h2><p>I’m building more studies and sharing the practical decisions behind them. Each is a starting point for understanding a system, rather than a promise that one solution fits every project.</p><Link className="text-link" href="/about/">Why I’m building the lab</Link></div><div className={styles.principles}><article><h3>You set the pace</h3><p>Start deliberately, pause, inspect and repeat. Experiments run when you choose to use them.</p></article><article><h3>The comparison stays visible</h3><p>Named references and measurable outcomes let you judge the change, beyond how it looks.</p></article><article><h3>The evidence has boundaries</h3><p>These are browser teaching models. Corresponding native Unity Editor work and its validation are documented separately.</p></article></div></section>
 </main>;
}
