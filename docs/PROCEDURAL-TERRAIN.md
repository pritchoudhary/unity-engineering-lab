# Procedural Terrain Lab

Project 16 consumes the reviewed seeded value-noise model from Noise & Field Explorer. It asks three different terrain-authoring questions: where to place a coastal settlement, how much ground a road corridor must move, and which parts of a basin fill from a connected water source. These are distinct consumers of one height grid, not three cosmetic landscape presets.

Browser route: `/projects/procedural-terrain-lab/`. Native scene: `unity/Assets/Scenes/ProceduralTerrainLab.unity`, opened through Tools → Engineering Lab → Open Procedural Terrain Lab. Actual Editor controls/visual review is recorded in [the acceptance record](validation/terrain-2026-12-01/results.md). No exported player validation is required by the user's instruction.

## Applications and useful evidence

| Application | Practical job | Controls and fixed comparison | Evidence and limits |
| --- | --- | --- | --- |
| Coastal settlement | Inspect a dry, gentle sample before marking a settlement pad | Sea level, radial falloff and relief amplitude; compare the same seed at default settings | Dry fraction, selected height/freeboard and sampled slope. This is site screening on an authored grid, not a stable foundation, flood-risk or navigability certificate. |
| Road grading | Trade cut against fill while keeping a longitudinal corridor gentle | Target road elevation, exact corridor width and longitudinal grade; compare unchanged original ground | Cut, fill, total moved volume and maximum along-row grade before/after. This does not optimize a route, stabilize cut slopes, balance transported spoil or model a vehicle. |
| Reservoir inundation | Choose a level that stores enough water without flooding too much terrain | Water level and relief, with a fixed central source; compare default source-connected water | Connected flooded fraction, approximate storage and isolated low cells. A low cell separated by a high barrier stays dry in this connectivity model. No hydrodynamics, rainfall, seepage, spillway or dam safety. |

Every edit should invalidate stale evidence; Apply/rebuild computes a snapshot. No physical time simulation is part of the model. Keep seed unchanged for a tuning comparison. A changed seed starts a different terrain problem, so integration should keep the active seed for its default-settings reference.

## Geometry and definitions

The grid has 24 columns × 16 rows at one authored distance unit spacing. Noise samples use coordinates `(column × 0.25, row × 0.25)` with three octaves and persistence 0.5. Frequency and amplitude are exposed; the imported field implementation supplies the same reproducible values in JavaScript and C#. It is value noise, not Unity Perlin noise.

Let `n` be the noise value and `r² = ((column−11.5)/11.5)² + ((row−7.5)/7.5)²`.

- Island height: `1 + amplitude × (2n−1) − falloff × r²`. The radial term depresses edges; `dry` means height strictly greater than sea level. Sea level classifies cells without regenerating geometry. This classification includes every low cell; it does not perform ocean connectivity.
- Original road ground: `2 + amplitude × (2n−1)`. The corridor occupies exactly `roadWidth` consecutive rows beginning at `floor((16−roadWidth)/2)`. Inside it the graded plane is `roadLevel + roadGrade × (column−11.5)`. Outside it ground is unchanged. No feathering is applied; corridor boundaries can have steep artificial side slopes. The road grade metric describes the longitudinal center-parallel rows, not these side slopes.
- Reservoir ground: `1 + amplitude × (2n−1) + 3r²`. A cardinal flood fill begins at index 204 (column 13 / row 9, one-based). A cell is eligible at height ≤ water level. Only eligible cells connected to that source are flooded. If the source is above the selected water level, nothing floods even if disconnected low cells exist.

`slopes` are finite differences of the final height grid with one-sided edge differences. `maxSlope` is the maximum magnitude. Road longitudinal grade is maximum absolute height difference between horizontally adjacent corridor samples, divided by the one-unit spacing. Grade 0.10 means 10% rise per horizontal run in these authored units.

Cut sums `max(original−graded, 0)`; fill sums `max(graded−original, 0)` over road samples. Each sample stands for one unit-area column, so these are approximate cubic authored units. Reservoir storage sums `waterLevel−height` only over connected flooded samples with that same unit-area approximation. These are sample-column sums, not exact integration of a triangulated mesh or Unity Terrain volume. Boundary cells receive the same area weight as interior cells. `isolatedLow` counts eligible but source-disconnected samples; it contributes no storage. Connectivity is cardinal only, so diagonal contact does not connect water.

## Reproducible settings and actual pure-model results

Defaults: seed 17, frequency 0.5, amplitude 2, falloff 2, road level 2, road width 2, road grade 0. Water level is 0 for island/road and 1 for reservoir.

- Island defaults: dry fraction 107/384 = 27.8646%, maximum sampled slope 0.852541. Site index 200 (C9/R9) has height 2.026591 and slope 0.0831224. Index 176 has height 1.982842 and slope 0.168720. Index 254 has height 0.446358 and slope 0.221832. These are feasible inspected samples for a slope ≤ 0.35, dry-land fraction ≥ 20% teaching goal; require falloff ≥ 1 to preserve the island problem.
- Road defaults: cut 9.332179, fill 18.026182, total moved 27.358361. Original longitudinal grade 0.577491; graded longitudinal grade 0. Changing only road level to 1.6 gives cut 17.253112, fill 6.747115 and total moved 24.000227. It meets a 25-unit earthwork budget while retaining width 2 and zero longitudinal grade. A lower level needs more cut; a higher level needs more fill. This is a controlled example, not a claim of global optimum.
- Reservoir defaults: 23/384 = 5.98958% connected flooded, storage 7.551176 and zero isolated low cells. Changing only water level to 2 gives 79/384 = 20.5729% flooded, storage 57.268779 and zero isolated low cells. This meets a 50–80 storage band with flooded fraction ≤ 30%. Level 2.5 gives 41.4063% flooded and storage 113.986742, illustrating the land/storage trade-off.

Stress retains seed 17 and sets frequency 2, amplitude 4. Island sea level becomes 1, road grade becomes 0.2, reservoir water level becomes 3. This is a repeatable multi-control stress preset, not a one-variable causal comparison. Island dry fraction falls to 14.5833% and maximum slope is 4.939316. Road grade becomes 20%, total moved volume 84.026436. Reservoir source-connected area is 47.3958%, storage 270.810877; six additional low cells remain isolated and contribute no storage. High frequency on the fixed grid can alias or miss detail; a more complex visual pattern does not certify better terrain.

## Learning sequence and failure cases

1. Island: keep the seed and geometry, raise sea level, predict whether dry area can increase. Inspect one gentle dry sample and one wet or steep sample. Explain why lowering water does not flatten the terrain. Apply a stronger falloff and identify the usable-land cost.
2. Road: hold width/grade/pattern fixed, compare road level 2 with 1.6. Predict cut versus fill before rebuilding. Confirm total moved volume and original/graded longitudinal slopes. Increase width and explain the additional footprint/earthwork. Set 20% grade to fail a 10% vehicle-route teaching constraint; side slopes still need separate work.
3. Reservoir: compare water levels 1, 2 and 2.5. Identify the storage-versus-inundated-area trade-off. Apply the stress case, inspect a disconnected low sample and explain why its height alone does not make it flooded. A source above water level produces zero connected storage.

## APIs and validation

`lib/terrain.mjs` exports `defaults(kind)`, `stress(kind)`, `evaluate(kind, options)` and the pure `connectedFlood(heights, width, height, level, source)` helper. Kinds are island/road/reservoir. Results provide original/final heights, finite-difference slopes, dry/corridor/flood masks, source index and metrics. Equivalent C# API is `EngineeringLab.TerrainLab.TerrainModel` with `Defaults`, `Stress`, `Evaluate`, `ConnectedFlood`; integer kinds 0/1/2 follow the same order. Options have `Clone()`.

Bounds: seed integer 0–65535, frequency 0.25–2, amplitude 0.5–4, falloff 0–4, water level −2–6, road level 0–5, corridor width integer 1–5, grade −0.2–0.2. Invalid/non-finite values reject rather than silently producing evidence.

Actual evidence from this model milestone:

- Eight JavaScript behavior tests pass: seed/reproducibility and cross-application transforms, radial/sea-level isolation, exact road widths and analytic grade, earthwork conservation/budget, independent small-grid barrier/no-wrapping flood oracles, monotonic storage/isolated pockets, stress and invalid controls.
- 14,444 compiled C# model assertions pass using the installed Unity Mono compiler/runtime.
- One parity test compares 18 actual compiled C# cases: three applications × two seeds × default/tuned/stress profiles. All 20,736 numeric array values, 20,736 boolean mask values and metrics match JavaScript within 1e−9. Fixture is `tests/fixtures/terrain-parity.txt`; producer is `scripts/terrain-parity.cs`.

Reproduce from the repository root:

```sh
UNITY_SCRIPTING=/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" "$UNITY_SCRIPTING/MonoBleedingEdge/lib/mono/4.5/csc.exe" -nologo -out:/tmp/terrain-parity.exe unity/Assets/NoiseField/FieldModel.cs unity/Assets/TerrainLab/TerrainModel.cs unity/Assets/TerrainLab/TerrainChecks.cs scripts/terrain-parity.cs
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" /tmp/terrain-parity.exe > /tmp/terrain-parity.txt
node --test tests/terrain*.test.mjs
```

The compiler's stderr marker reports assertion execution. Compare regenerated stdout against the retained fixture. Actual browser/native visual controls, integration tests and screenshots must be recorded separately; these model results do not claim a successful Editor scene, WebGL execution, public deployment or video recording.

## Unity consumers

Bake heights into a mesh, or map them to a Unity Terrain heightmap using explicit normalization, spacing and world origin. Keep the logical grid and mesh coordinate mapping identical for picking, roads and water overlays. Rebuild geometry only after relevant input changes; mask/selection updates can reuse geometry. Preserve reference settings and the seed. Material color, a plane at water elevation and triangle interpolation are presentation aids; the evidence uses the documented grid-column model. A production terrain pipeline needs resolution/LOD, seam handling, colliders, navigation, erosion/filtering and target-device profiling beyond this teaching milestone.
