import type{Metadata}from'next';import KnowledgeStudy from'../../../components/KnowledgeStudy';
export const metadata:Metadata={title:'Blackboard & Knowledge Store — review',robots:{index:false,follow:false}};
export default function Page(){return <main id="main" className="wrap" style={{paddingTop:50,paddingBottom:50}}><p>UNITY ENGINEERING LAB / REVIEW</p><h1>What does your AI actually know?</h1><p>Separate the world from an agent’s last report. Test stale sightings, delayed squad messages and abandoned resource claims.</p><KnowledgeStudy/></main>;}
