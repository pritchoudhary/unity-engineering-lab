export type OperationKind='goap'|'reservation'|'allocation';
export interface Action{name:string;need:number;add:number;del:number;cost:number}
export interface Plan{found:boolean;state:number;cost:number;path:number[];expanded:number}
export interface Booking{id:number;request:number;duration:number;dir:number;mask:number;deadline:number;start:number;end:number;resource:number}
export interface Schedule{rows:Booking[];unserved:number;collisions:number;wait:number;missed:number;finish:number}
export interface Assignment{found:boolean;pairs:number[];cost:number|null;late:number|null;feasible:number}
export const operationKinds:OperationKind[];export const titles:Record<OperationKind,string[]>;
export function domain(job:number,directCost?:number):Action[];
export function plan(job:number,options?:{directCost?:number;fewest?:boolean;disabled?:number},initial?:number):Plan;
export function applyAction(job:number,state:number,index:number,options?:{directCost?:number;disabled?:number}):{state:number;applied:boolean};
export function bookings(job:number,delay?:number):Omit<Booking,'start'|'end'|'resource'>[];
export function conflicts(job:number,a:Booking,b:Booking,clearance?:number):boolean;
export function schedule(job:number,options?:{clearance?:number;delay?:number;unsafe?:boolean}):Schedule;
export function assignmentData(job:number):{agents:number[][];tasks:number[][];skills:number[];needs:number[];duration:number[];deadline:number[]};
export function costMatrix(job:number,options?:{penalty?:number;blocked?:number}):({travel:number;finish:number;late:number;cost:number}|null)[][];
export function allocate(job:number,options?:{greedy?:boolean;penalty?:number;blocked?:number}):Assignment;
