# Flood Fill & Regions

Project 17 separates three useful questions: which pixels belong to a paint bucket, whether a repaired room can reach an exit, and which disconnected habitat patches are large enough to retain. All use an explicit eligibility mask and grid adjacency, but they change the eligibility rule and the job performed after labeling. Global filtering is not the same as filling from one seed.

Browser route: `/projects/flood-fill-regions/`. Native implementation, saved scene, physical controls and actual Editor review are integration acceptance steps recorded separately. A pure model check alone does not certify the Unity scene. Exported-player checks remain excluded by user instruction.

## Applications

| Application | Practical task | Useful controls and evidence | Use / limits |
| --- | --- | --- | --- |
| Paint bucket | Fill the intended panel without leaking through a similar-color neck | Seed sample, scalar tolerance and cardinal/eight-neighbor adjacency; reached pixels, traversal order and spill count | Pixel-selection teaching, paint masks and discrete connected selection. This is a scalar channel, not perceptual color distance, alpha compositing or antialiased boundary handling. |
| Room repair | Restore a connection from the entrance to a fixed exit | Toggle floor/wall cells, rebuild, inspect reachable rooms and exit status | Tile-map connectivity validation and local repair. Connectivity is not a route, travel cost, physical agent clearance, door animation or moving-obstacle simulation. |
| Habitat regions | Keep every sufficiently large patch and remove specks | Eligibility threshold, minimum component area and cardinal/eight-neighbor adjacency; global component labels/sizes, retained area and removed cells | Binary-mask cleanup, discrete habitat/region authoring and prechecks before procedural consumers. Cell area is not ecological suitability, a NavMesh or a continuous geometric area estimate. |

The shared solver first freezes the eligibility mask, then labels connected components by breadth-first traversal. Labels use row-major discovery order; label numbers are identifiers, not size rankings. A second explicit flood from the selected seed records a deterministic visit order. The filter retains any eligible cell whose component size is at least the inclusive minimum size. It retains regions unrelated to the seed too.

Paint eligibility uses `abs(value - valueAtSeed) <= tolerance`, with a 1e-12 comparison allowance to absorb binary floating representation at decimal boundaries. It does **not** compare against the previously visited pixel; near-neighbor color chains cannot creep beyond the fixed seed tolerance. Room floor eligibility is `value >= 0.5`; habitat eligibility is `value >= threshold`. Edits invert the selected fixture scalar with `value = 1 - value`. A set of cell IDs expresses deliberate toggles; duplicates are rejected rather than applying an implicit double-toggle.

## Fixed fixtures and exact settings

Grid: 16 columns × 12 rows, 192 unit-area cells. Index is `row * 16 + column` with zero-based array coordinates. UI coordinates below are one-based. Fixtures are original authored data, not random samples or external assets.

- Paint source: index 68, C5/R5, intensity0.22. The intended panel occupies columns2–7 and rows3–10, with intensities0.20,0.22,0.24. At tolerance0.10, all48 intended cells fill and spill count is0. A neck at index87/C8R6 has value0.38. Tolerance0.20 admits that neck but not the adjacent0.70 panel:49 reached,1 spill. Stress tolerance0.60 reaches105 cells with57 outside the intended panel. Spill count uses the known authored target rectangle, not an inferred semantic segmentation mask.
- Room source: index34, C3/R3. Exit: index157, C14/R10. Default closed dividing wall gives70 reachable cells,130 eligible cells in2 components and exit unreachable. Invert gate index88/C9R6 to floor:131 cells become reachable in1 component and exit becomes reachable. Stress inverts source34 to wall; the initial frontier is empty and exit remains unreachable. This explicitly demonstrates that a blocked seed is not silently relocated.
- Habitat source: index34 is in the left3×3 patch; index40/C9R3 belongs to the right3×3 patch. Threshold0.60 and cardinal adjacency produce25 eligible cells in6 components: two9-cell patches, one4-cell speck and three single cells. Minimum8 retains18 cells across both large patches and removes7; the seed flood alone reaches only9. Index140/C13R9 lies in the rejected4-cell speck. Minimum1 retains all25, showing the consequence of disabling cleanup.
- Habitat diagonal comparison: keep threshold0.60 and minimum8, change only adjacency to eight neighbors. Three corner-contact cells join the two9-cell patches into one21-cell component; the4-cell speck remains separate. Result:2 global components and21 retained cells. Corner contact is permitted even when both side-adjacent cells are ineligible; this mode is unsuitable as a physical no-corner-cut movement rule.
- Habitat multi-control stress: diagonal adjacency, threshold0.50 and minimum1. A0.55 corridor also becomes eligible;28 cells remain in2 components,24 in the seed component. This changes several controls and is a stress input, not a one-variable causal comparison.

Defaults for every application: tolerance0.10, diagonalfalse, threshold0.60, minimum8, no edits; source68 for paint and34 for room/habitat. Controls are bounded: source integer0–191, tolerance/threshold finite0–1, minimum integer1–192, boolean adjacency and unique integer edit IDs0–191. Invalid controls throw rather than clamping silently.

## Comparison contract

The named reference is the **original unedited fixture with default controls**, retaining the active source cell. This makes an authored repair or threshold change visible against the original problem. It does not claim to use identical edited masks. Preserve this wording in browser/native evidence. For a strict one-variable experiment, reset first, change one control and keep source/edits fixed. Moving the source changes paint eligibility as well as which region is explored; that is an input change, not merely moving an output marker.

Useful challenge sequences:

1. Paint: inspect a panel sample, predict a bounded fill, rebuild at0.10 and inspect the48-cell result. Raise only tolerance to0.20 and then0.60; explain the neck/spill evidence. Return to0.10 and fill deliberately.
2. Rooms: rebuild closed state, diagnose why the exit is unreachable, toggle gate88, rebuild and prove the exit belongs to the source component. Block source34 and explain the empty frontier. Reset before another repair.
3. Habitat: set minimum1 to see all specks retained. Increase only minimum to8 and inspect samples34,40 and140 to prove filtering is global. Then compare four/eight neighbors with threshold fixed before trying the multi-control stress.

## API and Unity mapping

JavaScript `lib/regions.mjs`: `defaults(kind)`, `stress(kind)`, `fixture(kind)`, `neighbors(id,width,height,diagonal)`, `labelRegions(mask,width,height,diagonal)` and `evaluate(kind,options)`. Kinds: paint/rooms/habitat. C# `EngineeringLab.Regions.RegionModel` exposes `Defaults/Stress/Fixture/Neighbors/LabelRegions/Evaluate`; integer kinds0/1/2 follow that order. `Options.Clone()` copies the edit array.

Result fields: width/height, values, eligible/reached/retained masks, component labels, sizes, seed traversal order, source/target and metrics. Ineligible labels are−1. Metrics count reached/eligible cells, components, retained cells/regions, removed cells, target reachability and paint spill. A queue-step preview should reveal `order` progressively without re-running or auto-advancing the solver. A result is stale after every relevant control/edit/source change; rebuild before committing a practical action.

Unity consumers can apply the masks to tile selections, editor textures, semantic maps or procedural validation. Keep topology analysis separate from rendered geometry, path search and gameplay execution. Recompute only when the authored data changes; this bounded example contains192 cells, so no background worker or continuous update is required. Breadth-first traversal is O(cells+adjacencies), with O(cells) visited/label/queue storage. Do not generalize these small fixtures into a measured production-performance claim.

## Actual pure-model evidence

- Nine JavaScript behavior tests pass. An independent union-find oracle enumerates adjacency by coordinate differences and checks all eligible cell pairs, component sizes, seed reachability and retained masks across18 configurations. Other tests cover seed-relative tolerance/non-creep, room gate repair, blocked-seed stress, inclusive minimum/threshold behavior, diagonal corner contacts, reproducibility, frontier uniqueness/connectivity, monotonic controls and invalid input.
- **21,233 compiled C# model assertions pass** using Unity6000.5.2f1's installed Mono compiler/runtime.
- **18 actual compiled C#/JavaScript cases agree**, comparing3,456 scalar values,10,368 mask flags, all labels/component sizes, exact traversal order and all metrics. The fixture is `tests/fixtures/regions-parity.txt`, producer `scripts/regions-parity.cs`, checked by `tests/regions-parity.test.mjs`. Ten total project tests pass.
- Native physical input, actual scene import/Play, layouts and video footage are separate acceptance work. No public release or footage is claimed by these model results.

Reproduce from the repository root:

```sh
UNITY_SCRIPTING=/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" "$UNITY_SCRIPTING/MonoBleedingEdge/lib/mono/4.5/csc.exe" -nologo -out:/tmp/regions-parity.exe unity/Assets/Regions/RegionModel.cs unity/Assets/Regions/RegionChecks.cs scripts/regions-parity.cs
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" /tmp/regions-parity.exe > /tmp/regions-parity.txt
node --test tests/regions*.test.mjs
```

Compare regenerated stdout with the retained fixture; stderr reports the actual C# assertion count. These are original algorithms/fixtures built for this lab; no third-party code, assets or dataset reused.


## Actual integration review

The browser lesson and saved `unity/Assets/Scenes/RegionsLab.unity` are integrated. Actual Editor scene/model checks and40scenarioassertions at900×650/1920×1080 pass. All3physicaltasks, failure/retry, direct editing, manual reveal and scene roundtrip reviewed. Browser controls and desktop/tablet/mobile layouts reviewed;148repositorytests and static/typechecked production build pass. See [the acceptance record](validation/regions-2026-12-01/results.md) for exact input sequences and boundaries. No exported-player or hot-reload-persistence claim.
