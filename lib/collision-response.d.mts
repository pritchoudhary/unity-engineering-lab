export type Kind='drop'|'slide'|'impact';
export type Options={height:number;restitution:number;friction:number;angle:number;speed:number;massA:number;massB:number};
export type Sample={time:number;x:number;y:number;vA:number;vB:number;hits:number};
export type Result={valid:boolean;accepted:boolean;metrics:Record<string,number|null>;trace:Sample[];error:string|null};
export const kinds:Kind[];export const gravity:number;
export function defaults(kind?:Kind):Options;export function stress(kind:Kind):Options;export function reference(o:Options):Options;export function valid(o:Options):boolean;export function sample(kind:Kind,o:Options,time:number):Sample;export function evaluate(kind:Kind,o:Options):Result;
