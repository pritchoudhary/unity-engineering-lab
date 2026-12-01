export type Kind='guard'|'door'|'ability';
export type Action=[string,number?];
export type Snapshot={state:string;time:number;age:number;blocked:boolean;shots:number;rejected:number;transitions:number;log:{time:number;from:string;to:string;event:string;reason:string}[]};
export const scenarios:Record<Kind,{title:string;states:string[];events:string[];initial:string;reference:number;unit:string;task:string;use:string;avoid:string}>;
export const stressScripts:Record<Kind,Action[]>;
export function initial(kind:Kind):Snapshot;
export function step(kind:Kind,prev:Snapshot,event:string,seconds?:number,threshold?:number):Snapshot;
export function replay(kind:Kind,actions:Action[],threshold?:number):Snapshot;
