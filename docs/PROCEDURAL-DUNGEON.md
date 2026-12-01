# Procedural Dungeon Builder

Project18 turns generated floor into three different level-design decisions. The room generator carves connections between seeded room dimensions; the cave generator evolves a binary occupancy field; the vault checks movement through locked gates while tracking acquired keys. These are distinct generation and validation rules, rather than alternate skins for one layout.

Browser: `/projects/procedural-dungeon-builder/`. Native: `unity/Assets/Scenes/ProceduralDungeonLab.unity`, or Tools → Engineering Lab → Open Procedural Dungeon Builder. Actual integration evidence is recorded in [the review](validation/dungeon-2026-12-01/results.md). Browser output is JavaScript, not a Unity WebGL player. Exported-player checks remain excluded by user instruction.

| Application | Useful decision | Controls | Evidence / boundary |
| --- | --- | --- | --- |
| Rooms and corridors | Connect authored room anchors without hiding isolated rooms | Seed, room count, corridor links and width | Floor components, reached cells and entry-to-exit path. Anchors are fixed; seed varies room dimensions. Grid connectivity does not certify body clearance, pacing or room furnishing. |
| Cellular caves | Smooth a noisy floor while retaining usable connected area | Initial wall density, synchronous smoothing rounds, keep-largest filtering | Floor coverage, component count and largest component. Filtering can delete valuable space; it does not reconnect it. This is a bounded cellular rule, not geological simulation. |
| Key–lock progression | Place keys before the gates that require them | First-key shift and optional bypass | Stateful search over `(cell, acquired key mask)`; legal exit reachability and bypass detection. A geometric flood alone ignores lock order. Two persistent, nonconsumable keys; no one-way doors, inventory capacity, enemies or encounter pacing. |

All maps are24×16 with solid boundaries and cardinal movement. The deterministic unsigned32-bit LCG uses seed0–65535. References keep the current seed with original scenario settings. Changing the seed refreshes the reference as well; do not call that a fixed-map comparison. Changing several controls via Stress is a repeatable combined failure input, not a one-variable causal test.

## Reproducible model settings

Seed17 defaults: six rooms, five links, corridor width1; cave wall density0.43, three smoothing rounds, keep-largest true; vault key shift0 and no bypass. Same-seed results: rooms109floor cells, one component,39-step route; caves239floor cells, one component,21-step route; vault136floor cells,17-step legal route, two acquired keys, no bypass.

Stress: rooms use only two links (four floor components and unreachable exit); caves use density0.60, zero smoothing and no largest-component filter (44components, entry component1cell); vault shifts the first key eight cells beyond the gate (geometric floor still connected, but no legal exit). These numbers are pure-model observations; native scene acceptance remains separately recorded.

Use this for tile-generation prototypes, level-authoring diagnostics and teaching procedural constraints. Use dedicated production systems for geometry stitching, navigation clearance, furnishing, difficulty assessment and robust content validation across larger seed budgets. Original generation code reuses the earlier Flood Fill & Regions neighbor/component semantics; no outside artwork or third-party generator is copied.

## Native practical controls

The Unity scene starts in manual design preview. R generates; WASD/arrows move one cardinal cell; clicking a floor cell traverses a legal route under currently held keys. N performs one deliberate waypoint traversal. Movement is discrete and immediate, not a Rigidbody/controller or collision-clearance simulation. Space accepts the exercised design; Retry restores defaults. Every tuning edit invalidates the generated evidence and clears the route.

Rooms require visiting every station and reaching the exit; R, then N six times, Space completes seed17. A cave requires one useful connected floor and three anchors separated by at least six Manhattan grid steps; R, then N/F three times, Space completes seed17. Manhattan separation is not measured walking distance. The vault requires actually collecting both keys and reaching the exit while the model finds no lock bypass; R, N three times, Space. Matching gates lower when the held key is collected.

Validate Dungeon Models, Validate Dungeon Scene and Validate Dungeon Play Mode run separate model, saved-reference and active Play checks. Native physical/visual review is distinct from those assertions. The18-scene selector includes the new scene. Screenshots are review stills, not video recordings or exported-player evidence.
