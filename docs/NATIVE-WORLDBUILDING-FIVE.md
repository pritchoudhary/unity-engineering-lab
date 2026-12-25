# Five native worldbuilding systems

This review branch adds five distinct systems from existing roadmap proposals71–75, on top of the two pending native systems in PR38. It does not add five browser pages or publish a website. Preserve the stacked review dependency on feat/native-mesh-voronoi.

## Erosion Workbench

Saved scene: Assets/Scenes/ErosionLab.unity.

- Sandpile slippage: move the pile; compare discarded sand with conservative downhill transfer.
- Rain-cut channel: move the rain source; compare missing carried sediment with a closed bed/suspension transfer.
- Settling basin: move a suspended cloud; compare lost grains with deposition into the bed.

Bed height and suspended sediment are stores of the same solid material. A transfer needs a source and destination.

Closed 11x11 teaching model, not calibrated geology or a fluid solver.

## Road Network Generator

Saved scene: Assets/Scenes/RoadNetworkLab.unity.

- Ridge crossing: include elevation change in road cost.
- Four-village connection: compare independent nearest links with a spanning tree of candidate roads.
- Grade-constrained road: exclude segments above the selected rise limit.

Road cost ranks legal alternatives; connectivity and maximum grade are separate requirements.

Finite four-neighbor grid. No traffic, continuous road geometry, vehicle or NavMesh simulation.

## Constraint Layout Solver

Saved scene: Assets/Scenes/ConstraintLayoutLab.unity.

- Workshop: fit three furniture footprints outside a doorway reservation.
- Facade: fit panel rectangles around a reserved window.
- Dashboard: pack instruments below a reserved status strip.

Choose positions that satisfy every hard rectangle/gap constraint before judging their preference score.

Three axis-aligned rectangles on a discrete candidate grid. No global optimality or accessibility certification.

## Procedural Vegetation

Saved scene: Assets/Scenes/ProceduralVegetationLab.unity.

- Sapling: branch a silhouette within63segments.
- Orchard: accept seeded seedlings only when trunk spacing fits.
- Roots: reject candidate segments that enter the rock exclusion.

A seed makes generation repeatable; local growth still needs explicit budgets, spacing and collision constraints.

Original procedural geometry, not biological growth. Bounded local root steering can stop or miss the goal.

## Tile Autotiling Toolkit

Saved scene: Assets/Scenes/TileAutotilingLab.unity.

- Masonry: update cardinal wall joins after a cell edit.
- Shoreline: permit corner fill only with diagonal and both cardinal neighbors.
- Pipes: create reciprocal sockets toward occupied neighbors.

Tile geometry follows explicit neighborhood rules; an adjacent diagonal alone cannot establish every connection.

Bounded illustrative occupancy rules, not a complete commercial tile set or fluid-pressure solver.

## Common controls and review boundaries

Start held. Click in the reserved world viewport or use arrows to edit the gold input. Select an application explicitly. Minus/plus adjusts the useful parameter (actual degrees, spacing, clearance or multiplier shown); tiles use cell occupancy rather than an unused numeric parameter; Try shortcut enables the named incomplete rule; Apply reference repairs it without discarding inputs. View reference swaps the same large scene to the named fixed-rule result. Erosion supports deliberate Step/Run/Pause. Reset and Stress are explicit. Plan/Angled change the camera. All labs opens saved scene navigation. Guide shows task, how/why and limits; compact views use a full guide sheet rather than overlapping the world with a permanent large sidebar.

Minimum Game view900×650, Full HD recommended. Undersized views show an enlargement instruction and disable the task camera. Body text18px and buttons44px; actual sharpness, picking, focus and readability are reviewed separately in the validation report. Numerical layouts alone do not prove visual quality.

Implementation uses actual Unity MeshFilters, generated geometry, scene GameObjects, transforms, ray/plane picking, lights, cameras and GUI. Pure C# models do not claim Unity Terrain erosion, NavMesh roads, biological growth, Rigidbody transport or fluid physics. Reused world parts reduce GameObject churn; rebuilding the small model still allocates managed collections. Measure CPU/allocation observations separately from frame timing.

Generation: Engineering Lab/Worldbuilding/Create five saved scenes. Scene authoring is explicit. The opt-in development request queue acts only within this project when a Temp request file is intentionally created; no recurring generation without that request.

No exported player or WebGL checks. Pritish subsequently requested merging both native PRs after checks. Normal merge requires an external approval or explicitly approved owner bypass; no publication was requested for this batch. Owner visual acceptance and older native quality carryover remain open.
