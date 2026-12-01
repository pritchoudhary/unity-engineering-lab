# Quaternion Rotation Lab — planned faceless explanation

Status: shot plan only. No project21 footage has been captured. Browser and native Unity Editor evidence must remain distinct. No upload or narration method is selected.

Viewer question: **Why can two objects reach the same angles by completely different routes?**

Plain-language explanation: an orientation is more than three independently changing numbers. Quaternions describe a rotation; choosing the route, the axis frame and the interpolation rule still requires a deliberate decision.

Analogy: two routes can connect the same places. The analogy helps explain shortest arcs but does not represent quaternion components as physical map coordinates.

## Planned hook and applications

1. Show the turret at170° and the target at−170°. Ask whether the short turn is20° or340°. Hold speed45°/s, deadline1s and target elevation10° fixed; compare shortest arc with raw Euler-component stepping. Then lower only speed to5°/s and show a missed deadline.
2. Show a craft at heading60°, elevation20°, bank30°. Change only multiplication order. Freeze the forward axis and wing silhouettes so the viewer can see whether the roll belongs to the craft or the world.
3. Show a camera handoff at weights0.25,0.50,0.75. Keep the poses fixed and negate the target quaternion's representation. Explain why `q` and `−q` are the same orientation, but an uncorrected50/50 component mix can become zero.

Use a screen recording, axis diagrams and optional voice-over. No face camera is needed. Keep the quaternion-component math optional until the visual failure is understandable.

## Controlled comparisons and failure

- Turret: identical starting/target orientations and deadline; change only the rotation rule, then separately change only angular speed.
- Craft: identical yaw/elevation/bank; change only local versus world composition.
- Handoff: identical start/end orientations and weight; change only the interpolation rule or target quaternion sign. Do not call the raw teaching comparison Unity Quaternion.Lerp.
- Failure: aim straight upward with a fixed world-up reference, or mix identical orientations represented by opposing quaternions without sign correction. Show an explicit invalid result and repair it deliberately.

## Viewer challenge

Keep the turret deadline fixed and find the smallest angular budget that aligns it. Explain why the same quaternion primitive does not by itself choose a safe flight path or comfortable camera move.

## Planned narration and screen actions

- “These angle values look far apart. The orientations are close.” Show the wrap-crossing turret.
- “Which axis do you mean?” Isolate the body-forward and world-forward arrows during the craft comparison.
- “Two signs, one orientation.” Toggle the endpoint representation without moving the target ghost.
- “The rule needs a limit and a fallback.” Show a deadline miss and an undefined up direction.

Save actual settings, source commit, capture paths and measurements only after capture exists. Use large labels and captions that explain the comparison with sound muted. Sources are the official Unity API references in `docs/QUATERNION-ROTATION.md`; no external art, music or footage has been copied.
