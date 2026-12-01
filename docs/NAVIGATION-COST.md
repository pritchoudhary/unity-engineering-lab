# Navigation Cost Field Debugger

A route can be short and still be the wrong route. This project shows **what a destination costs from every reachable cell**, how painting changes that field, and why some restrictions must exclude an edge rather than merely discourage it.

This is project 14, slug `navigation-cost-field`. It extends Pathfinding Lab's source-to-goal route inspection into an editable goal-distance field. One solve supplies a field for many possible starting cells; it does not create a dynamic crowd simulation, continuous clearance guarantee or real-world hazard assessment.

## Three practical applications

| Application | Job and small changes | Distinct rule | Use / choose another approach |
|---|---|---|---|
| Terrain traversal | Route a ground courier around mud; paint roughness and tune its effort weight | Entering a tile costs `1 + weight × roughness` | Use for authored terrain preferences. Use continuous navigation and measured movement speeds when a tile model or relative effort is insufficient. |
| Congestion and movement class | Route a service carrier around an occupied narrow aisle; paint occupancy and switch pedestrian/carrier | Occupancy adds soft preference cost, but a carrier cannot enter narrow tiles | Use for static occupancy snapshots and movement-class permissions. Use reservations, collision avoidance and updated occupancy for agents competing over space in time. |
| Hazard exclusion | Route an inspection unit around an exposed zone; tune risk aversion and exclusion cutoff separately | Exposure adds a preference cost; cells with exposure **at or above** the cutoff are forbidden | Use for authored game hazard policies. This does not establish safety or model fire, weather, injuries or evacuation capacity. |

The same cardinal-grid search is shared; input meaning, permitted tiles and the operational decision differ. Terrain cost is soft. Carrier width is a class guard. Hazard cutoff is a separate policy guard. A very high weight cannot make a forbidden tile legal.

## Reproducible comparisons

Initial maps are 12×8, start `(1,4)` at index49, goal `(10,4)` at index58. Coordinates are zero based; index is `row × 12 + column`. There are two lanes, joined at columns1 and10. The direct lane is nine moves; the upper detour is thirteen. The default policy uses weight2, pedestrian movement and hazard cutoff0.90.

| Application | Weighted route moves / relative cost | Distance reference moves / active-policy cost | Other evidence |
|---|---|---|---|
| Terrain | 13 / 13.60 | 9 / 21.00 | Four extra moves avoid six rough tiles |
| Traffic | 13 / 14.44 | 9 / 18.60 | Occupancy sum0.72 versus4.80 |
| Hazard | 13 / 14.80 | 9 / 18.00 | Exposure sum0.90 versus4.50 |

These are actual pure-model outcomes from the implemented maps, not real time, safety or performance measurements. Moves are cardinal grid edges. Relative cost is the sum of **destination entry costs**, excluding the starting cell. Exposure and occupancy sums include entered cells only. They are authored scalar sums, not elapsed exposure time or probabilities. `expanded` counts cells settled while building the global weighted field; it is not a frame-rate benchmark or a fair one-to-one A* comparison.

The fixed reference selects the fewest moves while respecting the **same walls, movement class and hazard cutoff** as the active policy. Both routes are then measured under the active policy's entry costs. This isolates distance-only selection from weighted selection without granting the reference access to forbidden cells. At weight0 both choose the same deterministic shortest route.

## Repeatable stress and learning tasks

1. **Terrain:** begin with weight0. Predict whether the direct route will remain preferable at weight2. Inspect the start potential and compare the two active-policy costs. Paint more roughness in the chosen detour and identify when the direct lane becomes competitive again.
2. **Traffic:** set weight0, then switch to carrier. The route changes from nine to thirteen moves even though soft penalties are zero. Inspect the narrow tiles at indices53/54 to explain why raising or lowering congestion weight cannot restore access.
3. **Hazard:** set weight0 and cutoff0.50. The direct lane's0.75 exposure is forbidden; the detour's0.15 cells remain legal. Lower cutoff to0.15: both lanes disconnect. The cutoff is inclusive, so an exactly0.15 cell is excluded. Explain why a cheaper route is irrelevant when no legal route exists.
4. **Field repair stress:** load the repeatable stress map. A wall spans column6, disconnecting start and goal in all applications. Reopen `(6,2)`, index30, using the wall-clear brush. Rebuild and inspect the newly finite potential on the start side. The original map stays unchanged because brushes clone the map.

Reset restores the original authored snapshot. Applying context or paint should be explicit; nothing advances time automatically. An unreachable route must remain visibly unreachable rather than moving an agent through an invalid fallback path.

## Field semantics and implementation

For legal tile `u`, goal potential `D(goal)=0`. Every legal neighbor `v` offers a candidate `entryCost(v) + D(v)`; `D(u)` is their minimum. Reverse Dijkstra therefore relaxes a predecessor using **the settled destination's entry cost**, not the predecessor's cost. All legal entry costs are at least1, so extracted routes strictly decrease potential and terminate. A blocked goal gives an all-infinite field. A blocked start gives no route while preserving valid field values for other legal cells.

Neighbors and tie selection use ascending tile indices. The map is capped at32×32 and parameters are bounded. The small educational solver scans its unsettled set; larger production maps should use a priority queue and profile rebuild frequency. It recomputes complete fields after edits. It does not claim incremental updates, dynamic flow integration, reciprocal avoidance, diagonal clearance or Unity NavMesh execution.

JavaScript API: `createMap(kind,stress)`, `defaults(kind)`, `paint(map,index,layer,value)` and `solve(map,options)`. `kind` is terrain/traffic/hazard. `solve` returns walkability, entry costs, goal field, weighted/reference paths and their metrics. C# API is `EngineeringLab.NavigationCost.CostModel` with equivalent nested data types and `Create/Defaults/Paint/Solve`; kind indices0/1/2 follow that order. A Unity controller may draw tiles, field labels and paths, and feed the chosen route to a separate movement controller. A field is a routing decision, not physics or action execution.

## Actual model evidence and remaining scope

- Eight JavaScript model tests passed, including independent **forward Bellman-Ford** shortest-cost checks across36 seeded painted cases, Bellman recurrence, destination-entry semantics, deterministic ties, movement-class guards, inclusive hazard exclusion and stress repair.
- **436 compiled C# model assertions passed** using the installed Unity Mono compiler/runtime.
- `scripts/navigation-cost-parity.cs` produced108 deterministic scenarios spanning three applications, weights0/2/8, both movement classes, cutoffs0.1/0.5/0.9 and normal/stress maps. It emits both costs, both routes, all96 field values and guards. **All108 cases agree between compiled C# and JavaScript**, including10,368 field values, paths, costs and guards. The actual retained output is `tests/fixtures/navigation-cost-parity.txt`; `tests/navigation-cost-parity.test.mjs` checks the current JS model against it. Regenerate the fixture after changing the C# model.

These pure-model runs do not certify Unity scene import, Play-mode controls, presentation or actual browser rendering. Those checks belong to the integration review. Exported-player checks are excluded by the user's standing instruction. No footage, deployment or release is claimed by this document.

## Actual integration review

Saved-scene import,436 native model checks and59 actual Play assertions passed. Physical controls completed all3 domain-specific objectives and disconnection/repair challenges; painting, stale dispatch failure/retry and NavigationCost→Utility→NavigationCost roundtrip passed. Compact900×650 and desktop1920×1080 reviewed. Browser controls/keyboard/stress repair and1280/768/390 layouts reviewed;118 repository tests and production build passed. See [actual review evidence](validation/navigation-cost-2026-12-01/results.md). Project14 is implemented and reviewed, not yet published.
