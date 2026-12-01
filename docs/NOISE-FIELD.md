# Noise & Field Explorer

One seeded, continuous value-noise field supports three different authoring decisions: where relief becomes steep, how a spatial wind changes a flight, and which material cells pass a threshold. These are authored teaching units. The height preview is not a terrain production system, the wind is not weather prediction, and the mask is not a texture-memory benchmark.

Browser route: `/projects/noise-field-explorer/`. Native companion: `unity/Assets/Scenes/NoiseFieldLab.unity`; actual native menu/physical review is recorded in [the acceptance record](validation/noise-field-2026-12-01/results.md). Apply explicitly after edits; inspect a fixed same-seed reference. No animation or time advances automatically.

## Shared field, different applications

| Application | Job and useful controls | Evidence | Use / limits |
|---|---|---|---|
| Terrain survey | Choose a low-slope site; vary frequency, octave detail or height gain | Sampled heights, finite-difference slopes, neighboring-height roughness | Authored relief and placement screening. A low sampled slope does not certify a stable foundation, navigation clearance or terrain between samples. |
| Wind flight | Compensate a drone's heading under the same frozen wind; vary strength or heading | Fixed-step trail, endpoint dock error and sampled wind RMS | Reproducible game wind variation. Separate the field from steering, physics, collision and autopilot control. |
| Material mask | Choose threshold for a useful coverage band, then place only on selected cells | Selected fraction, cardinal connected regions and legal-cell evidence | Authored blend/deposition masks. This does not perform texture filtering, material rendering or resource distribution optimization. |

The scalar generator is unchanged across applications. Terrain maps `height = gain × (2 × value − 1)`. Wind uses two decorrelated scalar fields for its two vector components. Material selection uses the inclusive rule `value >= threshold`. A seed reproduces the same pattern; changing the seed changes the comparison problem, so fixed references retain the active seed.

## Reproducible settings and observed results

Default controls: seed17, frequency1, three octaves, persistence0.5, height gain1, wind strength1, mask threshold0.55, heading0°. The sample grid is24×16 with spacing0.25 field units, covering coordinates0..5.75 and0..3.75. This finite preview does not represent every point of the continuous field.

- Terrain: neighboring-height roughness0.145073 and maximum sampled slope2.64332. There are34/384 sample sites with slope at most0.25; index49 has slope0.0275213. Gain2 doubles heights, slopes and roughness without changing the underlying noise, wind or mask.
- Wind: a three-second default flight ends1.07402 normalized distance units from dock(3,0). Heading−15° reduces that error to0.491526; heading−20° gives0.531863. A0.60 tolerance is achievable with the original wind, rather than turning wind strength off. Heading alone cannot in general make both endpoint coordinates exact: the fine search near−16.75° still gives about0.4781 error.
- Mask: threshold0.55 selects63/384 cells (16.40625%) in13 cardinal regions. Threshold0.50 selects119/384 cells (30.98958%), inside a20–45% teaching coverage band. Indices2,11 and19 are legal and separated by at least three grid cells. Threshold0 selects all cells; threshold1 selects none for the recorded seeds.

The repeatable stress preset retains seed17 but sets frequency4, five octaves and persistence0.8. Terrain roughness rises to0.312760; mask selection at0.55 becomes37.23958% in47 regions. Default-heading wind endpoint error falls to0.184933: additional spatial variation can cancel over a journey, so greater visual detail does not imply greater net drift. This multi-control preset is a stress input, not a one-variable causal comparison. Change a single control from defaults for a controlled lesson.

## Mechanism and numerical scope

A32-bit integer coordinate hash supplies lattice values. Cubic smoothstep interpolates the four corners of each square. Fractal layering doubles frequency each octave and scales amplitudes by persistence; normalization by the amplitude sum keeps values in[0,1]. This is original seeded value noise, not Unity's `Mathf.PerlinNoise`, a Perlin-gradient implementation or a claim that all noise families behave identically. C# uses unchecked unsigned arithmetic; JavaScript uses `Math.imul` and unsigned shifts to reproduce the same hash, including negative coordinates.

Frequency is bounded0.25..4, octaves1..5, persistence0..0.8, seed0..65535, gain/strength0..2, threshold0..1 and heading−60..60°. High-frequency structure can alias or disappear on the fixed preview grid. Sampled slope is a grid finite difference, not an analytic derivative or a footprint assessment; more terrain resolution and appropriate filtering are needed for production consumers. Mask region count uses cardinal adjacency, so diagonal contact does not join regions.

Wind velocity at flight position(x,y) samples the vector field at(x+3,y+2). The nominal craft velocity has unit speed at the selected heading; wind adds a spatial velocity, without inertia or collision. The dock is(3,0). Forward Euler advances the authored kinematic model for exactly three seconds, default step1/120s (360 edges,361 points). The bounded alternate step range is1/960..1/30s. `drift` measures endpoint difference from the nominal endpoint at the current heading; `dockError` measures difference from the fixed dock. `windRms` measures the24×16 vector sample grid, not a trajectory-specific gust average. Overlay arrows with `windAt(position.x+3,position.y+2,options)` to match the trajectory's coordinate system.

## Learning tasks and failure cases

1. Keep seed/frequency/octaves fixed and double terrain gain. Predict which metrics should scale and which should remain unchanged. Inspect a gentle site and a steep one; explain why their sampled slope does not certify the intervening terrain.
2. Keep wind strength1 and the same pattern. Compare heading0 with−15°. Inspect a single trajectory step, then halve the integration step and compare endpoints. Explain why compensating heading differs from reducing wind strength.
3. Keep the pattern fixed and move threshold from0.55 to0.50. Compare coverage and connected-region count. Raise the threshold until an intended deposition site becomes illegal; a placement should reject rather than silently choose another site.
4. Apply the stress preset and compare all three outcomes. Explain why rougher sampled relief and more fragmented material coverage can coexist with less net flight drift. Reset before testing an individual control.

## APIs and Unity mapping

JavaScript exports `defaults(kind)`, `stress(kind)`, `sample(x,y,options)`, `windAt(x,y,options)`, `traceWind(options,dt)` and `evaluate(kind,options)`. Kinds are terrain/wind/mask. Evaluation returns raw samples, heights, slopes, wind vectors, mask, wind trajectory and metrics. C# `EngineeringLab.NoiseField.FieldModel` exposes equivalent `Defaults/Stress/Sample/WindAt/TraceWind/Evaluate`; integer kind0/1/2 follows the same order. `FieldModel.Options.Clone()` lets a reference retain the active seed while resetting the other controls.

A Unity consumer can bake field samples into mesh/texture data or query continuous positions. Rebuild only on relevant edits, preserve the seed and coordinate transform, and keep placement/flight/material execution separate from field generation. Do not present the browser model as an embedded Unity WebGL build. Exported-player checks are excluded by the user's instruction; actual Unity Editor import, Play, controls and presentation are integration acceptance steps.

## Actual pure-model evidence

- Ten JavaScript behavior tests pass. Independent BigInt modular arithmetic checks the hash; a four-corner interpolation oracle checks scalar samples. Tests also cover bounds, continuity, reproducibility, gain isolation, inclusive/monotonic masks, independent disjoint-set region counts, zero-wind analytic trajectories, integration convergence, feasible compensation and invalid controls.
- **4,698 compiled C# model assertions pass** using the installed Unity Mono compiler/runtime.
- **36 compiled C#/JavaScript application cases agree**, spanning three applications, two seeds, three detail profiles and original/tuned controls. This compares69,120 scalar/height/slope/vector values,13,824 mask flags,12,996 full trajectory points and all metrics. These are actual compiled outputs retained in `tests/fixtures/noise-field-parity.txt`; its producer is `scripts/noise-field-parity.cs`, checked by `tests/noise-field-parity.test.mjs`.
- The11 project tests above do not certify browser layout or native Unity physical input. The integration review records those separately. No footage, public publication or Unity player execution is claimed here.

Reproduce the compiled fixture from the repository root:

```sh
UNITY_SCRIPTING=/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" "$UNITY_SCRIPTING/MonoBleedingEdge/lib/mono/4.5/csc.exe" -nologo -out:/tmp/noise-field-parity.exe unity/Assets/NoiseField/FieldModel.cs unity/Assets/NoiseField/FieldChecks.cs scripts/noise-field-parity.cs
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" /tmp/noise-field-parity.exe > /tmp/noise-field-parity.txt
node --test tests/noise-field*.test.mjs
```

Compare the regenerated stdout with the retained fixture. The stderr marker reports actual assertion execution. An initial compile caught a C# multiple-declarator `var` error; it was corrected before the successful compiled checks and fixture generation.


## Actual integration acceptance

Unity 6000.5.2f1 imported the saved scene without missing scripts. The Editor menus passed 4,698 model assertions and 43 scenario assertions at both desktop 1920×1080 and compact 900×650. Physical controls completed survey, delivery and coating, including direct terrain/mask selection, A/D compensation, manual stepping, rejection/retry and cross-scene return. Browser interaction and 1280/768/390 layouts passed review. All 129 repository Node tests and the production static/typechecked build passed. See the linked acceptance record for exact settings, stills and limits. No exported player or footage claim.
