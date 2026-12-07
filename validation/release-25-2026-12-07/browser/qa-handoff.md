# Browser QA handoff — December7,2026

## Actual browser access result

**Not run.** The dedicated Chrome DOM tab creation returned `Browser is not available: chrome`; `cua.listBrowsers()` returned `[]`. Relevant tool metadata exposes no alternative Chrome DOM controller. No native Chrome, external Playwright, browser/CDP endpoint or undocumented browser API was used. No tab was created, no screenshot exists and no actual responsive/control/console/overflow pass is claimed.

Root is handling actual review serially after native Unity checks. The dev server is `http://127.0.0.1:3292`.

## Settings and evidence for actual review

Use desktop1280×800 and mobile390×844 (or actual available observed sizes; record those). At each project, check initial held state, scenario switching, all visible controls, tab order/focus, meaningful failure and repair, mobile text/controls, document horizontal overflow and browser console. Record browser identity, viewport, source commit and actual screenshots.

### Animation Blending Workbench

Route:`/projects/animation-blending-workbench/`

1. **Phase-aligned walk/run**: Evaluate one-second rehearsal → Play/Pause/Rewind; inspect0.15,0.75,1.00s and time slider. Default weight0.50, Share cycle phase should pass with0.000 maximum lower-body pose difference. Load failure case switches to independent clocks; evaluate/check should reject with about0.394 maximum lower-body difference. Repair by Share cycle phase alone; re-evaluate/check.
2. **Upper-body aim**: Switch scenario (must hold at0). Default mask on, weight1,40° aim passes. Load failure case removes lower-body protection; evaluate/check should reject with0.500 lower-body difference while aim error remains0°. Repair by checking Protect the walking lower body. Change Aim direction slider and verify stale evidence disappears until re-evaluation.
3. **Additive reaction**: Load failure case uses Override with the delta. Evaluate; inspect1.00s recovery. Maximum torso difference20°, recovery bias16° at default lean20°/weight0.8. Repair Add a delta and re-evaluate; both errors should become0. Change kick/lean independently, check same-time comparison.

Source finding requiring accurate release wording: the component still says native AnimationClips/PlayableGraph/saved scene/parity are not implemented. This is historical text from the browser-only milestone; update based on the root's actual completed native evidence, without turning compile evidence into physical-review claims.

### Rope & Cable Dynamics

Route:`/projects/rope-cable-dynamics/`

Controls: Run simulation/Pause, Step1/60s, Reset, Repeatable impulse, Try failure, Repair baseline; length/pass/load sliders, support checkbox for routing, reference checkbox, named pass presets. Run fixed4.00 simulated seconds for deterministic comparison; continuous UI pauses automatically at12s. Use paused steps for exact time if needed.

1. **Winch / cargo dock**: drag trolley, then use focused scene's arrow keys; cargo should respond through the cable, not teleport. Try failure (slack1.4,load8,passes1) gives4s clearance approximately−1.6784m and14.679% largest link error. Repair baseline (slack1.00,load3,passes8) gives clearance+0.1696m. Reset must preserve current tunables but clear dynamic history.
2. **Cable / service gantry**: support checkbox and visible support marker should alter the pinned center. Failure4s clearance approximately−1.8676m. Repair baseline support on/slack1.12/load3/passes8 gives+0.9470m. Compare support on/off with otherwise identical inputs; do not call the24-pass comparison physical truth.
3. **Bridge / inspection load**: failure4s clearance approximately−1.9513m. Repair baseline slack1.05/load3/passes8 gives+0.7222m. Change load separately from passes, inspect error and sag, check reference toggle.

### Collision Response Lab

Route:`/projects/collision-response-lab/`

Run trial/Pause trial, Step0.1s, Reset time, timeline scrub, sliders, Original setup, Load stress case, explanatory disclosure. No trial starts on entry or scenario change. Changing one control clears attempt and time. All trials end at4s.

1. **Receiving tray**: default height1.60m/e0.40 predicts first rebound0.256m and16% energy retention. Stress e0.95 predicts1.444m/90.25% and misses0.35m centre-rise guard. Repair restitution only to0.40; run and inspect both same-height samples. Verify guard line/captions readable on mobile.
2. **Unloading deck**: default μ0.35,8°,3m/s stops inside2.5m; stress μ0.05 has no finite stop and crosses the bay. Repair μ0.35 alone. Check that a stopped parcel does not reverse; frame/markers explicitly identify travel beyond visible diagram.
3. **Cart transfer**: default mA=mB=2kg/e0.40/v3 gives A0.90m/s,B2.10m/s,momentum6→6kg·m/s. Stress mB8kg/e0.90 gives A−1.56m/s,B1.14m/s, misses transfer. Restore Original setup; vary receiver mass at fixed e0.40 and observe reversal boundary. Set speed0: no impact must be invented. At very slow speed contact may occur after the4s trial; velocity evidence is explicitly at4s.

## Independent source/model checks performed

`model-expected.json` was generated by executing the integrated JavaScript model modules, not by browser UI. It records default/failure/repair inputs and expected measurements across all9cases. All three animation defaults pass and all three named failures reject. Every rope failure has negative4s clearance and every repair has positive4s clearance. Collision default/stress metrics agree with the source project's tested contact laws. This establishes model expectations only.

Potential responsive risk from source inspection (not an observed defect): SVG diagram text scales with its viewBox, so collision/rope internal captions may become small at390px. Inspect actual mobile captures; move explanation into HTML captions or simplify/scale labels if needed. Do not claim sharp mobile labels merely from CSS breakpoints.
