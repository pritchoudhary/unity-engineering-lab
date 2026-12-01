# Wave Function Collapse Lab

Project19 explores a bounded simple-tiled constraint generator. Each cell starts with a set of allowed tiles. An explicit observation chooses among the smallest unresolved domains, then adjacency constraints remove unsupported neighbors. A zero-size domain is a contradiction. Minimum domain cardinality is used here, not weighted Shannon entropy; authored weights influence tile choice. This implementation does not learn overlapping pixel patterns or claim to reproduce every feature of the original algorithm.

Conceptual reference: Maxim Gumin’s [WaveFunctionCollapse](https://github.com/mxgmn/WaveFunctionCollapse), especially the simple tiled model and observation/propagation cycle. This lab uses original code and authored tile art/rules. No third-party sample artwork is reused.

## Three practical jobs

- Modular interiors: orient compatible door openings, close the perimeter and audit access through the completed plan. A tile can match every neighboring doorway while belonging to a disconnected pocket.
- Village streets: match road ports, connect named endpoints and evaluate intersection density. A legal road seam does not guarantee a useful depot route or an acceptable junction budget.
- Mosaic/material tiling: match categorical edge colors and control accent coverage. Seam compatibility is a local rule; the final material distribution remains a separate measured design constraint.

Shared mechanics: deterministic seeded choice, authored socket catalogs, bounded observation budget, constraint propagation and explicit pins. The domains, constraints, visuals and global acceptance rules differ. Report local completion separately from passing the application’s global audit. A contradiction remains visible; this milestone does not promise automatic backtracking or universal successful generation.

Keep seed and input pins fixed while changing one tile weight or catalog policy. The named reference uses original application controls with the same seed and clearly stated pin policy. A multi-control stress case is repeatable but not a one-variable causal comparison. Full exact controls, results and native acceptance belong in the validation record after actual review.

## Where this fits

Useful for tilemap prototypes, modular authoring diagnostics, constrained street networks and surface-pattern authoring. Use broader search, explicit graph/mission construction, navigation/clearance checks and production art validation when those requirements matter. Local adjacency cannot certify globally playable content, continuous geometry, character clearance or encounter pacing. Weights are preferences rather than hard quotas.

Browser lessons are JavaScript. Saved Unity scene, Editor import/Play, physical controls and compact/desktop visual checks are separate acceptance gates; a matching C# model does not establish them. Exported-player checks remain excluded by user instruction.

## Model contract and repeatable settings

Grid10×8; socket order north/east/south/west. Every perimeter socket must be zero. Interior catalog has12modules and doorway category2. Street catalog has all16binaryroadmasks and an optional hard exclusion of degree3/4junctions. Mosaic catalog uses16two-colorWangtiles with binary categorical edge labels. These catalogs use authored edge compatibility; no image-pattern learning, prefab geometry or symmetry inference.

Original rules: branch preference1, junctions allowed, accent preference1. Interior seed17 includes an authored critical route between source31/C2R4 and target38/C9R4, with required room ends23,43,26,46. Completing it yields70floor cells,12reachable cells,16matching-floor components and0seam errors. It certifies the required corridor/room ends, not the58other floor cells. The lesson intentionally exposes that boundary.

Street seed2 completes with73road cells,17reachable cells,16junctions and a9step endpoint route. Same-seed branch preference0.1 produces2junctions and no exit route; preference4 produces42junctions and an exit route, exceeding the18junction budget. Excluding junction pieces is a hard catalog restriction, producing0junctions and no exit route for seed2. A weight is a sampling preference, not an intersection quota.

Mosaic seed0 with accent preference1 gives1all-light tile and40%light-edge-side coverage; preference4 gives2all-light tiles and41.25%. Coverage is the fraction of all320edge-side labels that are light, including two sides at each shared seam. It is not a measured pixel-area fraction or a count of accent cells. The separate design brief is25–55%edge-side coverage and1–8all-light tiles.

Stress fixes adjacent incompatible tiles at31/32 for interiors/streets or11/12 for mosaic. Propagation stops on the first empty domain, preserving neighboring possibilities for inspection. The counter represents empty domains found before stopping, not a total count of all contradictions implied by the whole map. A contradiction in a collapsed run does not prove every assignment under the original rules is impossible.

Each manual step deterministically replays the same seed, pins and palette up to the requested observation budget0–80. Same-seed reference is fully assembled with original weights, palette and pins; it is not a synchronized intermediate state and does not preserve user-added pins. Changing the seed changes the reference.

## Browser controls

Propagate pins computes initial domains without a random observation. Observe one cell increments the decision budget; Finish layout makes one bounded attempt. Pointer/arrow probing and the tile palette let you fix or remove a hard pin. Rule edits hide old maps and evidence; reset restores defaults. Completed access scenarios offer an explicit Show audited route overlay; a missing path stays visibly explained. Global checks stay separate from local seam completion.

## Website learning paths

Three static paths now connect existing mechanisms: camera response→framing→clearance; AI preferences→states→navigation; and terrain→dungeon→tile constraints. The homepage paths use server-rendered HTML/SVG and normal project links, with no added animation loop, tracker or dependency. They remain part of the review build; the public16-project site and deferred18-project release are separate.

## Native controls and actual review

Open `Assets/Scenes/WaveCollapseLab.unity` or Tools → Engineering Lab → Open Wave Function Collapse. R initializes, N observes one cell, G finishes. Click/arrows probe, brackets cycle the pin palette and P adds/replaces/removes the selected pin. Gold corners mark hard pins; current pin and palette are separate inspector values. F surveys the next required interior location, advances the street courier one route cell, or samples the selected material face; Space checks the task. All actions are deliberate.

Original physical sequences: interiorG,Ffive times,Space; streetG,Fnine times,Space; materialG,probe26/F,probe0/F,Space. Recorded automation uses80mskeyholds so Unityframe input receives distinct presses. These are logical authoring/audit tasks, not physical character clearance or a full driving simulator. [Actual acceptance](validation/wfc-2026-12-01/results.md) records model/browser/Editor scope, warnings, fixes and limitations.
