export type RopeKind = 'winch'|'routing'|'bridge';
export type RopeSettings = {kind:RopeKind;passes:number;slack:number;load:number;support:boolean;anchorX:number;integrator:'verlet'|'euler';solver:'pbd'|'xpbd';compliance:number};
export type RopeNode = {x:number;y:number;px:number;py:number;inv:number;vx?:number;vy?:number};
export type RopeState = {settings:RopeSettings;nodes:RopeNode[];rest:number;steps:number;lambdas:number[]};
export const ROPE_DT:number; export const ROPE_SEGMENTS:number; export const ROPE_CASES:RopeKind[];
export function ropeSettings(kind?:RopeKind,options?:Partial<RopeSettings>):RopeSettings;
export function createRope(kind?:RopeKind,options?:Partial<RopeSettings>):RopeState;
export function stepRope(state:RopeState,count?:number):RopeState;
export function kickRope(state:RopeState):RopeState;
export function moveRopeAnchor(state:RopeState,x:number):void;
export function ropeMetrics(state:RopeState):{residual:number;compliantResidual:number;extension:number;length:number;minY:number;cargoY:number;time:number;clearance:number;sag:number};
export function runRope(kind:RopeKind,options?:Partial<RopeSettings>,seconds?:number,stress?:boolean):RopeState;

export type RopeComparison='passes'|'integrator'|'compliance';
export function createRopePair(kind:RopeKind,options?:Partial<RopeSettings>,mode?:RopeComparison):{user:RopeState;fixed:RopeState};
export function ropeNodeGap(a:RopeState,b:RopeState):number;
export function projectRopeLink(a:RopeNode,b:RopeNode,rest:number,compliance:number,lambda?:number):number;
