export const channels:string[];export const jobs:string[];
export function clipPose(kind:string,phase:number):Record<string,number>;
export function blendPose(a:Record<string,number>,b:Record<string,number>,weight:number):Record<string,number>;
export function reactionEnvelope(time:number):number;
export function defaults(job:string):any;export function stress(job:string):any;
export function sample(job:string,options:any,time:number):any;
export function evaluate(job:string,input?:any):any;
