# Rope method comparisons

Three existing applications remain: cargo winch, service cable and loaded bridge. Methods are controlled comparisons inside those applications, not extra projects. Switching a mode resets both trajectories, pauses playback and keeps the same application inputs. Reset and repeatable impulse operate on both models; direct winch anchor edits affect both pinned nodes without teleporting dynamic cargo.

| Mode | Orange | Mint | Held fixed |
|---|---|---|---|
| Original pass budget | Position Verlet + PBD, chosen passes | Position Verlet + PBD, 24 passes | 16 links, initial geometry, masses, pins, gravity, damping, 120 Hz and inputs |
| Predictor comparison | Velocity-based semi-implicit Euler + PBD | Position Verlet + PBD | Everything above plus identical pass budget |
| Constraint comparison | Position Verlet + XPBD | Position Verlet + PBD | Everything above plus identical pass budget; XPBD adds per-link axial compliance |

The Euler velocity is reconstructed **after** projection as `(newPosition − previousPosition) / h`. Damping retains 0.995 of velocity before gravity. With the same discrete forces and projection, these Euler and Verlet formulations should nearly coincide. A tiny node gap is an informative result; the demonstration does not invent a winner or claim one method is inherently more stable.

XPBD follows the distance-constraint update in [Macklin, Müller and Chentanez (2016), equations 17–18 and Algorithm 1](https://matthias-research.github.io/pages/publications/XPBD.pdf). With `C = distance − rest`, `alphaTilde = compliance / h²`, and inverse masses `wA,wB`, solve `deltaLambda = (−C − alphaTilde * lambda)/(wA + wB + alphaTilde)`. Apply `deltaPositionA = −normal * wA * deltaLambda`, and the opposite weighted correction to B. Each link accumulates lambda across alternating solver sweeps; all multipliers reset at the next substep. This implementation adds axial compliance only, without the paper's optional dissipative constraint model.

Compliance has units **m/N**, equivalently s²/kg. Zero reaches the PBD distance-update limit. At 1E−5 m/N each link has an axial coefficient of 100,000 N/m; this is a teaching setting, not measured rope data. The discretization is fixed at 16 links; changing link count would require a material/discretization model. At finite solve budgets coupled constraints still have convergence error; this does not promise exact independence from iteration count or step size.

Evidence distinguishes maximum node separation from the named reference, geometric length deviation `|C|/rest`, positive axial extension, and the compliant equation residual `|C + alphaTilde * lambda|/rest`. PBD length deviation indicates an incompletely enforced inextensible constraint. XPBD length deviation can include intended material extension. PBD is not physical truth, and none of these labels claims a validated engineering tension estimate. Existing clearance tasks and failure/repair presets remain available.

Choose based on the job: PBD for inexpensive visual cables; XPBD when controllable axial compliance matters; Unity Rigidbody joints for short collision-heavy chains; richer Cosserat rods when bending/twist matter. Rigidbody and Cosserat implementations are outside this milestone. Contact, self-collision, pulley sliding, cable friction, breakage and certified loading remain absent.

## Verification performed

- `node --test tests/rope-cable.test.mjs tests/rope-native-parity.test.mjs`: 16 tests passed, including the independent one-link compliant solution, accumulated multiplier behavior, zero-compliance PBD limit, matched predictor equivalence, multiplier reset, impulse/pin/anchor consistency and default fixtures.
- All 153 original fixture nodes across three applications and 1/8/24 passes preserved bitwise in JavaScript.
- 1,530 JS/C# coordinate comparisons across three applications, three pass budgets and five method/compliance configurations passed; maximum observed difference 9.9143E−14 m.
- All-source native runtime and Editor compilation passed; the existing IK API deprecation warnings remain.
- Native model validator now includes method checks; Play validator exercises all applications in both new modes, matched pass/time budgets, pause/reset semantics and finite evidence. **These new Editor/physical/visual checks must still actually run before claiming them.** No exported player or new footage was created.

Use **Tools → Engineering Lab → Validate Rope Cable Models**, then **Validate Rope Cable Play** in the saved scene. The native inspector retains RUN [SPACE], adds the mode selector and per-link compliance controls, and includes an All labs menu with Escape dismissal. Scene switching remains subject to actual Editor review by the root agent.
