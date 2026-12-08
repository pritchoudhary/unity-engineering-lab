import type{Metadata}from'next';import BehaviorTreeStudy from'../../../components/BehaviorTreeStudy';
export const metadata:Metadata={title:'Behavior Tree Debugger — review',robots:{index:false,follow:false}};
export default function Page(){return <main id="main" className="wrap" style={{paddingTop:50,paddingBottom:50}}><p>UNITY ENGINEERING LAB / REVIEW</p><h1>What should interrupt an agent?</h1><p>Operate a warehouse alarm, a medical-kit handoff and a calibration bench. Follow actual tree decisions instead of guessing why a running task continued.</p><BehaviorTreeStudy/></main>;}
