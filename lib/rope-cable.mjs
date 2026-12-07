/** Original planar Verlet / position-based distance-constraint teaching model.
 * Optional XPBD axial compliance; no contacts, friction, breakage or engineering tension estimate. */
export const ROPE_DT = 1 / 120;
export const ROPE_SEGMENTS = 16;
export const ROPE_CASES = ['winch', 'routing', 'bridge'];
export function ropeSettings(kind = 'winch', options = {}) {
  if (!ROPE_CASES.includes(kind)) throw new RangeError('Unknown rope application');
  return {kind, passes: Math.max(1, Math.min(32, Math.round(options.passes ?? 8))),
    slack: Math.max(1, Math.min(1.5, options.slack ?? 1.12)),
    load: Math.max(.5, Math.min(8, options.load ?? 3)), support: options.support ?? true,
    anchorX: Math.max(-3, Math.min(3, options.anchorX ?? 0)),
    integrator: options.integrator==='euler'?'euler':'verlet', solver: options.solver==='xpbd'?'xpbd':'pbd',
    compliance: Math.max(0,Math.min(.001,options.compliance??.00001))};
}
export function createRope(kind = 'winch', options = {}) {
  const settings = ropeSettings(kind, options), nodes = [], n = ROPE_SEGMENTS;
  for (let i = 0; i <= n; i++) {
    const t = i / n;
    const x = kind === 'winch' ? settings.anchorX + Math.sin(t * Math.PI) * .12 : -4 + 8 * t;
    const y = kind === 'winch' ? 4.3 - 3.3 * t : kind === 'bridge' ? 2.8 - Math.sin(t * Math.PI) * .55 : 3.5 - Math.sin(t * Math.PI) * .5;
    const pinned = i === 0 || (kind !== 'winch' && i === n) || (kind === 'routing' && settings.support && i === n / 2);
    const mass = (kind === 'winch' && i === n) || (kind === 'bridge' && i === n / 2) ? settings.load : .2;
    nodes.push({x, y, px: x, py: y, inv: pinned ? 0 : 1 / mass,...(settings.integrator==='euler'?{vx:0,vy:0}:{})});
  }
  if (kind === 'routing' && settings.support) nodes[n / 2].y = nodes[n / 2].py = 3.65;
  return {settings, nodes, rest: (kind === 'winch' ? 3.3 : 8) * settings.slack / n, steps: 0, lambdas:Array(n).fill(0)};
}
export function stepRope(state, count = 1) {
  for (let tick = 0; tick < count; tick++) {
    state.lambdas.fill(0); // Total multipliers accumulate within this substep only (XPBD Algorithm 1).
    for (const p of state.nodes) if (p.inv) {
      if(state.settings.integrator==='euler'){p.px=p.x;p.py=p.y;p.vx*=.995;p.vy=p.vy*.995-9.81*ROPE_DT;p.x+=p.vx*ROPE_DT;p.y+=p.vy*ROPE_DT;continue;}
      const vx = (p.x - p.px) * .995, vy = (p.y - p.py) * .995;
      p.px = p.x; p.py = p.y; p.x += vx; p.y += vy - 9.81 * ROPE_DT * ROPE_DT;
    }
    for (let pass = 0; pass < state.settings.passes; pass++) {
      // Alternating sweep reduces a persistent one-way ordering bias.
      for (let j = 0; j < ROPE_SEGMENTS; j++) {
        const i = pass % 2 ? ROPE_SEGMENTS - 1 - j : j;
        if(state.settings.solver==='xpbd'){state.lambdas[i]=projectRopeLink(state.nodes[i],state.nodes[i+1],state.rest,state.settings.compliance,state.lambdas[i]);continue;}
        const a = state.nodes[i], b = state.nodes[i + 1], dx = b.x - a.x, dy = b.y - a.y;
        const d = Math.hypot(dx, dy), w = a.inv + b.inv;
        if (d < 1e-10 || w === 0) continue;
        const c = (d - state.rest) / (d * w);
        a.x += dx * c * a.inv; a.y += dy * c * a.inv;
        b.x -= dx * c * b.inv; b.y -= dy * c * b.inv;
      }
    }
    if(state.settings.integrator==='euler')for(const p of state.nodes)if(p.inv){p.vx=(p.x-p.px)/ROPE_DT;p.vy=(p.y-p.py)/ROPE_DT;}
    state.steps++;
  }
  return state;
}
export function kickRope(state) {
  for (let i = 1; i < state.nodes.length; i++) {
    const p = state.nodes[i]; if (p.inv) {const impulse=Math.sin(i / ROPE_SEGMENTS * Math.PI)*2.5;p.px-=impulse*ROPE_DT;if(state.settings.integrator==='euler')p.vx+=impulse;}
  }
  return state;
}
export function moveRopeAnchor(state, x) {
  if (state.settings.kind !== 'winch') return;
  const next = Math.max(-3, Math.min(3, x)); state.settings.anchorX = next;
  state.nodes[0].x = state.nodes[0].px = next;
}
export function ropeMetrics(state) {
  let compliantResidual=0,extension=0;
  let residual = 0, minY = Infinity, length = 0;
  for (let i = 0; i < state.nodes.length; i++) {
    const p = state.nodes[i]; minY = Math.min(minY, p.y);
    if (i) { const a = state.nodes[i - 1], d = Math.hypot(p.x - a.x, p.y - a.y); length += d;extension=Math.max(extension,(d-state.rest)/state.rest);compliantResidual=Math.max(compliantResidual,Math.abs(d-state.rest+state.settings.compliance/(ROPE_DT*ROPE_DT)*state.lambdas[i-1])/state.rest); residual = Math.max(residual, Math.abs(d - state.rest) / state.rest); }
  }
  const k = state.settings.kind, cargo = state.nodes[k === 'winch' ? ROPE_SEGMENTS : ROPE_SEGMENTS / 2];
  return {residual, compliantResidual:state.settings.solver==='xpbd'?compliantResidual:residual, extension, length, minY, cargoY: cargo.y, time: state.steps * ROPE_DT,
    clearance: k === 'winch' ? cargo.y - .8 : k === 'bridge' ? minY - .75 : minY - 1.75,
    sag: (k === 'bridge' ? 2.8 : 3.5) - minY};
}
export function runRope(kind, options = {}, seconds = 4, stress = false) {
  const state = createRope(kind, options); if (stress) kickRope(state);
  return stepRope(state, Math.round(seconds / ROPE_DT));
}

// XPBD distance update: deltaLambda = (-C-alphaTilde*lambda)/(sumInvMass+alphaTilde).
// compliance is per-link axial compliance in m/N = s²/kg. No damping constraint term.
export function projectRopeLink(a,b,rest,compliance,lambda=0){
 const dx=b.x-a.x,dy=b.y-a.y,d=Math.hypot(dx,dy),w=a.inv+b.inv;if(d<1e-10||w===0)return lambda;
 const alpha=compliance/(ROPE_DT*ROPE_DT),dl=(-(d-rest)-alpha*lambda)/(w+alpha),nx=dx/d,ny=dy/d;
 a.x-=nx*a.inv*dl;a.y-=ny*a.inv*dl;b.x+=nx*b.inv*dl;b.y+=ny*b.inv*dl;return lambda+dl;
}
export function createRopePair(kind,options={},mode='passes'){
 const shared={...options,integrator:'verlet',solver:'pbd'};
 return {user:createRope(kind,{...shared,...(mode==='integrator'?{integrator:'euler'}:mode==='compliance'?{solver:'xpbd'}:{})}),fixed:createRope(kind,{...shared,passes:mode==='passes'?24:options.passes??8})};
}
export function ropeNodeGap(a,b){return Math.max(...a.nodes.map((p,i)=>Math.hypot(p.x-b.nodes[i].x,p.y-b.nodes[i].y)));}
