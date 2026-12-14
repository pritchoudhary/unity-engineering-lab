export const INFLUENCE_SIZE:Readonly<{width:number;height:number;count:number}>;
export const RESOURCE_SITES:readonly {cell:number;stock:number;label:string}[];
export type InfluenceSettings={x?:number;z?:number;weight?:number;shortcut?:boolean;closed?:boolean};
export type InfluenceResult={start:number;destination:number;route:number[];field:number[];found:boolean;solverCost:number;steps:number;peak:number;exposure:number;worldCost:number;stock:number|null;perceivedUtility:number;actualUtility:number|null};
export function influenceAt(cell:number,emitter:{x:number;z:number}):number;
export function influenceBlocked(job:number,cell:number,closed?:boolean):boolean;
export function evaluateInfluence(job:number,settings?:InfluenceSettings):InfluenceResult;
