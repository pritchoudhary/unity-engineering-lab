# Noise & Field Explorer — faceless video brief

Viewer question: How can one repeatable pattern become hills, wind and a material mask?

Visual hook: keep seed17 visible while the same field becomes a relief map, two-component wind arrows and a selected material region. Show a drone missing its dock before a heading change reduces the error. Planned shots only; no video footage exists.

Plain-language explanation: a seed and coordinates produce repeatable values that vary smoothly between anchor points. The consumer gives those values meaning: height, velocity or a yes/no selection. Analogy: a repeatable topographic pattern can guide several decisions. Limitation: two decorrelated scalar fields form the wind vectors; a height map alone does not uniquely define a wind field.

## Multiple applications

1. Terrain survey: freeze the pattern, double height gain and compare neighboring-height roughness and sampled slopes. Inspect index49 (gentle default site) against a steep sample. Explain that sampled slope is not foundation safety or full terrain validation.
2. Flight compensation: use the same wind at strength1 for three seconds. Compare heading0° with−15°: actual model dock error1.07402 versus0.491526. Hold the dock at(3,0), display both trajectories and mark their endpoints.
3. Material/deposition mask: compare thresholds0.55 and0.50 on the same seed. Actual selected fractions16.40625% and30.98958%. Show why a selected-cell placement can become illegal when the threshold rises.

## Controlled comparison and failure

Defaults: seed17, frequency1, octaves3, persistence0.5, gain1, strength1, threshold0.55, heading0°. Use24×16 samples at spacing0.25. Change one control per comparison and keep the reference on the same seed. Preserve the coordinate transform: wind flight samples at position+(3,2). Keep default integration step1/120s; halve only that step for a numerical comparison.

Failure hook: increasing detail can increase roughness and mask fragmentation while reducing net flight drift, because local directions can cancel. The stress preset frequency4/octaves5/persistence0.8 yields terrain roughness0.312760,47 mask regions and wind dock error0.184933. Clearly call this a multi-control stress case, not a one-variable causal result. Also show an excluded material placement and a steep foundation selection failing with an explicit reason.

Viewer challenge: find a heading that enters the0.60 dock tolerance without turning wind off; then explain why the same seed does not mean a perfect docking solution. Tune a20–45% mask coverage band and find three spaced legal deposition samples. Explain what would change with a higher-resolution mask.

## Planned shot/narration sequence

- Show the miss, then freeze the field and ask what should change.
- Label seed, sample position and field value; explain repeatability before equations.
- Raise terrain gain; hold all pattern controls fixed.
- Overlay wind trajectories at0° and−15°, with matching time labels and dock-error readout.
- Reveal the mask with threshold0.55 then0.50 and inspect selected versus excluded cells.
- Introduce the detail stress case and its counterintuitive drift result.
- End on the viewer challenge and use/avoid limits.

Use screen recordings and diagrams with optional voice-over; no face camera. Large annotations/captions must carry the explanation when muted. Keep code secondary; name value noise and finite-difference slope only after the visual behavior is clear.

Capture status: no video footage recorded. Pure model evidence: ten behavior tests, one36-case compiled parity test and4,698 compiled C# assertions. Actual browser/native stills and physical controls are recorded in [the integration review](../validation/noise-field-2026-12-01/results.md). Reusable stills include `../validation/noise-field-2026-12-01/unity-wind-complete.png`, `unity-mask-complete.png`, `unity-terrain-complete.png` and `browser-wind-field.png` in that directory. These are images, not recordings. Record the source commit, viewport, seed, controls, coordinate offset and timestep with actual footage. Distinguish JavaScript browser footage from Unity Editor Play footage. No exported-player checks are required by user instruction.

Original model and primitive/vector presentation; no third-party art, music or narration service selected. Exclude credentials, personal files and unrelated work from recording. Narration method, post-April upload cadence and launch batch remain undecided. No publishing, uploading or messages are authorized by this brief.
