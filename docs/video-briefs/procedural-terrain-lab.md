# Procedural Terrain Lab — faceless video brief

Viewer question: How does a generated landscape become a useful place to build, drive or store water?

Visual hook: hold the same seed while a coastal site is rejected, a road becomes flat but moves too much ground, and a reservoir stores more water while flooding too much land. Planned footage only; no recordings exist.

Plain explanation: generating heights is the start. Each use adds a different constraint: dry gentle land, a road's slope and earthwork, or connected water and storage. Analogy: the same map serves a builder, road crew and water planner; the model is authored game terrain, not an engineering safety assessment.

## Three applications

1. Coastal settlement: inspect a dry gentle sample, raise sea level without regenerating heights, then see land disappear. Seed 17, frequency 0.5, amplitude 2, falloff 2, sea level 0. Index 200 (C9/R9) is height 2.026591, slope 0.0831224. Dry area 27.8646%. Explain sampled slope versus a whole building footprint.
2. Road grading: hold seed, width 2 and grade 0; change only road level 2 → 1.6. Actual cut/fill totals move from 27.358361 to 24.000227, crossing a 25-unit budget. Show that cut increases while fill falls. The road becomes longitudinally flat; its sharp side slopes remain unresolved.
3. Reservoir: keep terrain fixed, change water level 1 → 2. Actual storage 7.551176 → 57.268779; connected flooded area 5.98958% → 20.5729%. Raise to 2.5 for 41.4063% land inundation. Explain why extra stored water has a land cost.

Controlled comparison: use the default seed 17, frequency 0.5, amplitude 2, falloff 2, width 2, road grade 0. Change one relevant control; same-seed reference retains original settings. Grid 24×16, spacing 1; source index 204/C13R9. Volume uses one unit-area column per sample, not exact mesh integration.

Failure case: stress frequency 2/amplitude 4 and reservoir level 3. Six low samples are disconnected from the source and do not fill, despite passing the local height threshold. Show the boundary/path explanation before the flood-fill name. Water model is static connectivity, with no rainfall, seepage or flow dynamics.

Viewer challenge: find a dry gentle settlement site, reduce road earthwork below 25 without a grade above 10%, then store 50–80 units while flooding no more than 30% of the reservoir grid. Explain why success in one application does not certify another.

## Planned shots and narration

- Open on an attractive terrain view; show the decision before exposing controls.
- Freeze seed and point out original heights versus application constraints.
- Place a coastal marker, then raise water and contrast the same site.
- Display cut/fill as two quantities, changing road elevation once.
- Reveal connected reservoir water and the isolated low pockets.
- End on a clear viewer task and use/avoid guidance.

Use screen recordings and diagrams with optional voice-over; no face camera. Large captions, cursor highlights, labels and visible metrics must carry the story when muted. Avoid presenting cubic authored units as real-world survey measurements.

Capture status: no footage recorded. Pure-model evidence consists of eight behavior tests, one 18-case compiled parity test and 14,444 compiled C# assertions. Integration must record actual scene/browser controls and capture settings before claiming visual acceptance. Save source commit, viewport, seed, exact inputs and capture paths with actual recordings. Browser footage is JavaScript; Unity Editor footage is separately validated native work. Exported-player checks are excluded by user instruction.

Original height transformations consume the in-repository original value-noise model. No third-party art/music, narration provider or upload selected. Narration method and post-April cadence remain undecided; do not publish or upload from this brief.


Actual integration stills: `../validation/terrain-2026-12-01/unity-island-final.png`, `unity-road-complete.png`, `unity-reservoir-final.png` and `browser-reservoir-desktop.png` in that directory. [Acceptance record](../validation/terrain-2026-12-01/results.md) contains actual control sequences and sizes. These are PNG review images; no video footage exists. Final42Editorassertions pass at900×650/1920×1080, with physical operations and scene switching reviewed. Record source identity/viewport with any future video capture.
