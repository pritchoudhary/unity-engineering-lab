export const jobs:string[];
export function distance(a:number[],b:number[]):number;
export function twoBone(root:number[],target:number[],upper:number,lower:number,bend?:number):any;
export function forward(angles:number[],lengths?:number[]):number[][];
export function ccd(target:number[],budget?:number,limit?:number):any;
export function defaults(job:string):any;
export function stress(job:string):any;
export function evaluate(job:string,input?:any):any;

export function previewPose(job:string,input?:any):number[][];
