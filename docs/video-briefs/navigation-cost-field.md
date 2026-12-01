# Navigation Cost Field Debugger — faceless video brief

Viewer question: Why does a route planner take the longer road—and when should a shortcut be completely forbidden?

Hook: show the same two-lane courier map at weight0 and weight2. The nine-move shortcut crosses six rough tiles; the thirteen-move detour costs13.60 instead of21 under the active policy. Freeze the field labels, then paint a barrier and show one whole side become unreachable. These are planned shots, not recorded footage.

Plain explanation: each tile has an entry price. Work backward from the goal to write the cheapest remaining total on every legal tile. The agent follows decreasing totals. Analogy: comparing shopping routes by travel plus tolls, rather than distance alone. Limitation: these authored scalar prices do not model actual travel time, traffic flow or safety.

## Applications to show

1. **Terrain courier:** roughness weight changes which walkable lane is worthwhile. Inspect the price of the final destination step and explain why the starting tile is not paid again.
2. **Service carrier:** occupancy discourages a lane, but a narrow tile forbids the carrier. Set weight0 and switch pedestrian to carrier; the legal route changes even with no soft penalty.
3. **Hazard inspection:** separate preference from exclusion. At weight0/cutoff0.50, direct0.75 exposure is forbidden and the0.15 detour remains. At cutoff0.15, inclusive exclusion makes both lanes unreachable.

## Controlled comparisons and reproducible settings

Use `createMap(kind)` at12×8 with start49/goal58. Keep the map and movement class fixed while comparing weight0 and2. The distance reference always obeys the same class/cutoff guards and is priced under the active policy.

Actual model defaults, weight2/pedestrian/cutoff0.90:

- Terrain:13moves/cost13.60 versus reference9moves/cost21.00.
- Congestion:13moves/cost14.44/occupancy sum0.72 versus9moves/cost18.60/sum4.80.
- Hazard:13moves/cost14.80/exposure sum0.90 versus9moves/cost18.00/sum4.50.

Repeatable failure: `createMap(kind,true)` blocks column6. Clear the wall at tile30 `(6,2)` and rebuild. Show infinite field values becoming finite on the disconnected side. Keep the result labeled as a static authored snapshot; fewer moves and lower hazard sums do not prove real safety.

## Planned screen and narration sequence

- Ask which lane the courier should use before showing scores.
- Reveal costs on two neighboring cells; explain remaining cost to goal with one simple label.
- Compare the same input at two weights and keep both route totals visible.
- Transfer the principle to carrier restrictions, then hazard exclusion.
- Paint the column barrier; let the viewer predict why every route disappears.
- Repair one upper tile and inspect the field propagation.
- End with the viewer challenge: find a weight that just changes the terrain route, then explain why the same slider cannot let a wide carrier cross a narrow tile.

Use screen recording and diagrams with optional voice-over; no face camera. Keep annotations large, captions readable and explanations useful muted. Introduce “Dijkstra” and equations only after the concrete decision is understood.

Capture status: **no footage recorded**. Pure-model runs currently provide eight passing JS tests and436 compiled C# assertions; 108 compiled C#/JS cases also agree across10,368 field values, paths, costs and guards. Native/browser review must be tied to its actual integration record. Save exact commit, viewport, brush edits and visible policy settings when recording. Label JavaScript browser footage separately from Unity Editor Play footage. Exported-player checks are excluded by user instruction.

Original model and presentation assets; no third-party art/music/narration selected. No upload, publication or messaging authorized by this brief. Voice method and post-April upload cadence remain undecided.

Actual browser and Unity Editor review stills/settings are now recorded in `docs/validation/navigation-cost-2026-12-01/results.md`. These are PNG review captures; no video recording exists. Use the documented13.6-versus21 terrain comparison and the native four-stage brief for future footage.
