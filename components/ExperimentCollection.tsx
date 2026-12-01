'use client';
import {useMemo,useState,type ReactNode} from 'react';
import styles from './LabExperience.module.css';
type Entry={slug:string;title:string;group:string;content:ReactNode;searchText?:string};
export default function ExperimentCollection({entries}:{entries:Entry[]}){
 const [group,setGroup]=useState('All'),[query,setQuery]=useState('');
 const groups=useMemo(()=>['All',...Array.from(new Set(entries.map(e=>e.group)))],[entries]);
 const words=query.trim().toLocaleLowerCase().split(/\s+/).filter(Boolean);
 const shown=entries.filter(e=>(group==='All'||e.group===group)&&words.every(word=>`${e.title} ${e.group} ${e.searchText??''}`.toLocaleLowerCase().includes(word)));
 function explore(value:string){setQuery(value);setGroup('All');}
 return <>
  <div className={styles.finder}>
   <div><label htmlFor="experiment-question">What are you trying to build?</label><p>Search a practical problem, then explore the mechanism behind it.</p></div>
   <div className={styles.finderInput}><input id="experiment-question" type="search" value={query} placeholder="Try camera, moving target or scene" onChange={event=>setQuery(event.target.value)}/>{query&&<button onClick={()=>setQuery('')}>Clear search</button>}</div>
   <div className={styles.suggestions} aria-label="Suggested experiment searches"><span>Start with a question</span>{[{label:'Follow an actor',query:'camera'},{label:'Lead a moving target',query:'moving target'},{label:'Repair a scene',query:'scene'}].map(item=><button key={item.query} onClick={()=>explore(item.query)}>{item.label}</button>)}</div>
  </div>
  <div className={styles.collectionTools}><div className={styles.filters} aria-label="Explore experiments by topic">{groups.map(name=><button key={name} aria-pressed={group===name} onClick={()=>setGroup(name)}>{name==='All'?'All experiments':name}</button>)}</div><p role="status" aria-live="polite">{shown.length} {shown.length===1?'experiment':'experiments'}{query?' matching your search':' to explore'}</p></div>
  {shown.length?<div className={styles.collection}>{shown.map(entry=><article key={entry.slug} className={styles.experiment}>{entry.content}</article>)}</div>:<div className={styles.emptySearch}><h3>No experiment matches yet.</h3><p>Try a broader problem or explore all the current studies. The collection keeps growing.</p><button onClick={()=>{setGroup('All');setQuery('');}}>Show all experiments</button></div>}
 </>;
}
