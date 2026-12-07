'use client';

import {useId, useState} from 'react';
import styles from './ExperimentNotebook.module.css';

type Brief = {title:string; tune:string; compare:string; failure:string};
const sections = [
  {key:'tune',label:'Try a change',heading:'Change one thing'},
  {key:'compare',label:'Read the evidence',heading:'Make a fair comparison'},
  {key:'failure',label:'Find the limit',heading:'Push it until the rule stops helping'}
] as const;
type Section = typeof sections[number]['key'];

export default function ExperimentNotebook({title,tune,compare,failure}:Brief) {
  const [open,setOpen]=useState<Section|null>(null);
  const id=useId();
  const values={tune,compare,failure};
  const selected=sections.find(section=>section.key===open);
  return <div className={styles.notebook}>
    <p className={styles.prompt}>A small brief before you begin</p>
    <div className={styles.choices} role="group" aria-label={`Explore the ${title} brief`}>
      {sections.map(section=><button key={section.key} id={`${id}-${section.key}`} type="button" aria-expanded={open===section.key} aria-controls={`${id}-note`} onClick={()=>setOpen(current=>current===section.key?null:section.key)}>
        <span>{section.label}</span><span aria-hidden="true">{open===section.key?'−':'+'}</span>
      </button>)}
    </div>
    <div id={`${id}-note`} className={styles.note} hidden={!selected} role="region" aria-labelledby={selected?`${id}-${selected.key}`:undefined}>
      {selected&&<><p className={styles.noteHeading}>{selected.heading}</p><p>{values[selected.key]}</p></>}
    </div>
  </div>;
}
