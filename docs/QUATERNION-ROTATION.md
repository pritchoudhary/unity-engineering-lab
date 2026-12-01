# Quaternion Rotation Lab

Project 21 explores three distinct jobs using actual 3D unit quaternions. The browser teaching model and native Unity Editor scene are separate implementations. Completion and validation claims belong to the recorded evidence, not this implementation description.

## Point a rate-limited tracking turret

A tracking station begins at yaw170°, looks toward yaw−170° and10° elevation, and has a45°/s actuator budget over1second. This creates a short orientation change across an authored angle wrap. The correct rule advances by at most speed×step degrees along the shortest quaternion arc. The comparison advances raw Euler components independently without wrapping; it can travel the long route and can exceed a spatial rate limit when multiple axes move together.

Use the same target and time budget, change only the speed, apply, then inspect or step the resulting trace. The slow5°/s stress cannot meet the1° alignment tolerance before the deadline. A vertical target also exposes an explicit forward/up ambiguity: this lesson rejects it and asks for an authored roll fallback. This is an aiming-orientation model, not interception, ballistics, joint-limit dynamics or network prediction.

Both tested and reference traces use bounded1/60second simulation steps with a fractional final step. The reference always uses shortest-arc rotation at the same speed and deadline. Metrics are final full-orientation error, accumulated angular travel and peak observed angular speed. A zero alignment error alone cannot establish compliance with an actuator budget.

## Bank a craft around its own forward axis

The declared job is to preserve a craft's heading/elevation while rolling its wings around local forward. Heading/elevation form the body orientation; applying local roll afterward gives `body × roll`. Applying a world-forward roll before the body orientation gives `roll × body` and usually changes the craft's forward direction.

Change heading, elevation or bank while holding the rule fixed, then compare the entire transformed airframe and its forward/up axes. The native task exercises three separately commanded orientation gates. A world-axis roll is useful when that is the intended operation; it fails this particular local-bank brief. The model does not simulate aerodynamic forces, lift, collisions, turning radius or a flight controller.

Metrics compare the declared local-bank target with actual orientation, forward-axis difference and up-axis difference. This demonstrates quaternion composition order rather than asserting that all world-space rotations are wrong.

## Blend an inspection camera between authored poses

An inspection rig hands off between two orientations. The reference normalizes endpoints, selects the same quaternion hemisphere, and uses shortest-arc SLERP at the requested blend weight. The deliberately uncorrected comparison mixes quaternion components and normalizes the result without a hemisphere correction.

Quaternions `q` and `−q` describe the same orientation. Mixing that pair50/50 produces the zero vector, which cannot be normalized into an orientation. The repeatable stress uses identical authored poses with the target representation negated. Switching to the hemisphere-aware rule repairs that input without changing the desired pose. The native task inspects blend weights0.25,0.50 and0.75 separately so an endpoint alone does not satisfy the handoff exercise.

The uncorrected comparison is **not Unity's Quaternion.Lerp implementation**. Unity's API normalizes its interpolation; do not infer its behavior from this intentionally incomplete teaching rule. Normalized linear interpolation with appropriate sign handling is useful in some real applications; SLERP's constant angular progression is the specific reference here. Neither interpolation rule plans a collision-free camera position or establishes perceptual camera comfort.

At exactly180° endpoint separation, two opposite arcs are equally short. A unique turn direction requires an authored preference; float and double arithmetic can choose different branches at that tie. Metrics include angular deviation from this implementation's chosen shortest-arc reference, angular progress from the initial pose, and the raw component-blend length before normalization. If that length collapses, the result is explicitly invalid and cannot be accepted as zero error.

## Coordinate and API mapping

Vectors use Unity's X-right, Y-up, Z-forward axes. Authored elevation is positive upward, so the orientation constructor is:

```csharp
Quaternion.AngleAxis(yaw, Vector3.up)
    * Quaternion.AngleAxis(-elevation, Vector3.right)
    * Quaternion.AngleAxis(roll, Vector3.forward);
```

The rightmost rotation acts on a vector first. The browser model uses the same multiplication convention and actual quaternion-vector rotation. Scene art may scale its primitive geometry, but orientation logic remains unit-quaternion rotation without nonuniform-scale decomposition.

Official API references:

- [Quaternion multiplication](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Quaternion-operator_multiply.html) for ordered composition and vector rotation.
- [Quaternion.RotateTowards](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Quaternion.RotateTowards.html) for an angular movement budget.
- [Quaternion.Slerp](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Quaternion.Slerp.html) for clamped interpolation.
- [Quaternion.LookRotation](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Quaternion.LookRotation.html) for forward/up orientation construction. This lesson deliberately rejects degenerate vectors instead of relying on an engine fallback.
- [Quaternion.Lerp](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Quaternion.Lerp.html) for Unity's normalized interpolation API, which differs from the raw comparison above.

## Validation and reproducibility

`tests/quaternion-rotation.test.mjs` contains independent expanded axis-matrix and Rodrigues-vector oracles, unit/sign invariants, angular-rate/monotonicity properties, composition cases and antipodal/input guards. `scripts/quaternion-parity.cs` executes the real compiled C# model and emits77 cases consumed by `tests/quaternion-parity.test.mjs`. Endpoint quaternions, rotated basis vectors, acceptance and sampled motion traces are compared. Angular metrics permit a1e−4degree cross-runtime tolerance because inverse cosine amplifies tiny dot-product differences near identical rotations; vector/quaternion components use1e−8.

Actual browser controls, responsive visuals, native Editor API comparisons, saved-scene checks, Play-mode checks, physical controls, failure/retry and scene switching must be recorded separately before counting this project reviewed. Exported-player checks remain excluded by the user's instruction.


Actual browser/native acceptance is recorded in [the December1 evidence](validation/quaternion-2026-12-01/results.md), including the initial180° oracle failure and successful narrowly qualified rerun.
