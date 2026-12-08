// Original deterministic knowledge/lease teaching model. Ticks are decisions, not seconds.
export const defaults={memory:3,relayDelay:3,latest:true,lease:3};
export function createKnowledge(kind='sighting',settings={}){
 if(!['sighting','relay','resource'].includes(kind))throw new RangeError('Unknown job');
 const p={...defaults,...settings};for(const k of['memory','relayDelay','lease']){if(!Number.isFinite(p[k]))throw new RangeError(k);p[k]=Math.max(k==='relayDelay'?0:1,Math.min(10,Math.round(p[k])));}p.latest=!!p.latest;
 return {kind,settings:p,tick:0,truth:3,entry:null,queue:[],serial:0,x:0,decision:'Held — choose an input',accepted:0,rejected:0,expired:0,staleSteps:0,waitTicks:0,blocked:0,collected:0,stock:1,leaseOwner:'',leaseUntil:0,abandoned:false,events:[]};
}
function log(s,text){s.events.push(`${s.tick}: ${text}`);if(s.events.length>10)s.events.shift();}
export function reportKnowledge(s,x,observedAt=s.tick,delay=0,source='Scout'){
 const m={x,observedAt,revision:++s.serial,source,receivedAt:s.tick+delay};s.queue.push(m);log(s,`${source} observed station ${x}; delivery tick ${m.receivedAt}`);deliver(s);
}
function deliver(s){const due=s.queue.filter(m=>m.receivedAt<=s.tick);s.queue=s.queue.filter(m=>m.receivedAt>s.tick);for(const m of due){const e=s.entry;
 if(m.observedAt>s.tick||(s.settings.latest&&e&&(m.observedAt<e.observedAt||m.observedAt===e.observedAt&&m.revision<=e.revision))){s.rejected++;log(s,'Older report rejected');continue;}
 s.entry={...m,expiredLogged:false};s.accepted++;log(s,`Stored ${m.source} observation of ${m.x}`);
 }}
export function readKnowledge(s){if(!s.entry)return {valid:false,reason:'unknown',x:null,age:null};const age=s.tick-s.entry.observedAt;const ttl=s.kind==='relay'?10:s.settings.memory;return {valid:age<ttl,reason:age<ttl?'fresh':'expired',x:s.entry.x,age};}
export function knowledgeInput(s,event){
 if(event==='observe')reportKnowledge(s,s.truth);
 else if(event==='move-hidden'){s.truth=s.truth===3?7:3;log(s,'Target moved out of view; knowledge unchanged');}
 else if(event==='old-report')reportKnowledge(s,3,s.tick,s.settings.relayDelay,'West scout');
 else if(event==='new-report'){s.truth=7;reportKnowledge(s,7,s.tick,1,'East scout');}
 else if(event==='claim'){if(!s.leaseOwner||s.tick>=s.leaseUntil){s.leaseOwner='A';s.leaseUntil=s.tick+s.settings.lease;s.abandoned=true;log(s,'Worker A claimed the rack, then disconnected');}}
 else if(event==='consume'){s.stock=0;log(s,'Another system emptied the rack; cached report unchanged');}
 else if(event==='inspect'){reportKnowledge(s,s.stock?6:-1,s.tick,0,'Rack inspection');}
 else throw new RangeError('Unknown input');
}
function approach(a,b){return a+Math.sign(b-a)*Math.min(2,Math.abs(b-a));}
export function stepKnowledge(s){s.tick++;deliver(s);const k=readKnowledge(s);if(!k.valid&&s.entry&&!s.entry.expiredLogged){s.entry.expiredLogged=true;s.expired++;log(s,'Observation expired; value is not current truth');}
 if(s.kind==='resource'){
 if(s.collected){s.decision='Delivery complete';return;}
 if(s.leaseOwner&&s.tick>=s.leaseUntil){log(s,`Lease ${s.leaseOwner} expired`);s.leaseOwner='';}
 if(s.leaseOwner==='A'){s.waitTicks++;s.decision='B waits: A still owns the lease';return;}
 // B must inspect the authoritative rack at collection, even with a cached positive report.
 if(!k.valid||k.x!==6){s.decision='B needs a fresh stocked-rack report';return;}
 if(!s.leaseOwner){s.leaseOwner='B';s.leaseUntil=s.tick+s.settings.lease;log(s,'Worker B acquired lease');}
 s.x=approach(s.x,6);s.decision='B carries lease toward rack';
 if(s.x===6){if(s.stock>0){s.stock--;s.collected++;s.decision='B collected one authoritative item';log(s,'Stock decremented once');}else{s.blocked++;s.decision='Rack empty: collection refused';reportKnowledge(s,-1,s.tick,0,'Rack inspection');}s.leaseOwner='';}
 }else if(k.valid){s.x=approach(s.x,k.x);s.decision=`Investigate reported station ${k.x}`;if(k.x!==s.truth)s.staleSteps++;}
 else s.decision='Search locally — no current target report';
}
export function knowledgePair(kind,settings={}){const user=createKnowledge(kind,settings),reference=createKnowledge(kind,{...settings,...(kind==='sighting'?{memory:3}:kind==='relay'?{latest:true}:{lease:3})});return {user,reference};}
