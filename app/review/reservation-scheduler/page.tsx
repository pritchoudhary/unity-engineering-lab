import type{Metadata}from'next';import OperationsStudy from'../../../components/OperationsStudy';
export const metadata:Metadata={title:'Reservation Scheduler — review',robots:{index:false,follow:false}};
export default function Page(){return <main id="main" className="wrap" style={{paddingTop:50,paddingBottom:50}}><p>UNITY ENGINEERING LAB / REVIEW</p><h1>Who can use this space, and when?</h1><OperationsStudy kind="reservation"/></main>;}
