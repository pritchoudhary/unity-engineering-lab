# Accelerated expansion: 100 distinct projects

User direction: November 30, 2026. Target 100 total, replacing 52 and superseding the brief 50-project request. Preserve the original 52 concepts in ROADMAP.md; the 48 proposed additions below bring the idea backlog to exactly 100. These identifiers are backlog IDs, not implementation counts or delivery order. Each row is a proposed reusable system with three intended applications, not a completed project.

## Execution order and acceptance

- Current: finish the FSM milestone, then Utility AI. Existing 11 projects have different validation depths; neither eleven nor twelve means fully released.
- Next foundations: navigation costs; procedural fields/terrain; stateful interaction/abilities; collision/constraints. Build consumers after their dependencies exist.
- Later batches: authoring/data, rendering/audio, performance, multiplayer, tooling. Order additions within these groups according to dependencies and user feedback.
- Parallelize independent model/scenario work when authorized; serialize shared registry, native scene switching and export integration. Keep no more than two new integrations active to bound review cost.
- Every project: three distinct applications, meaningful tunables, fixed evidence, repeatable stress input, learning task, use/avoid guidance, Unity mapping, saved native scene and faceless video brief. Player/visual validation remains its own gate.
- Use a milestone ledger: proposed → models/scenarios implemented → native import/Play reviewed → exported player checked → approved for publication. Only the final gate earns release-ready status.
- Reassess sustainable throughput after the next two-project batch. No deadline for all 100 has been agreed. Acceleration is not authorization to publish, merge future PRs or skip review.

## Additional 48 proposed systems

| ID | Project / reusable capability | Three practical applications | Dependency |
|---|---|---|---|
| 53 | Behavior Tree Debugger | patrol branch; rescue sequence; interrupted repair | FSM, perception |
| 54 | GOAP Planner | gather/craft; resupply; rescue preparation | state model, cost search |
| 55 | Blackboard & Knowledge Store | expiring threat; shared squad clue; resource discovery | events, perception |
| 56 | Influence Map Lab | tactical pressure; resource attraction; safe retreat | fields, navigation costs |
| 57 | Tactical Cover Selector | exposure scoring; flanking position; fallback cover | visibility, navigation |
| 58 | Squad Coordination | formation slots; role assignment; regroup | steering, pathfinding |
| 59 | Reservation Scheduler | shared workbench; one-lane crossing; docking bays | FSM, time windows |
| 60 | Task Allocation Lab | courier dispatch; repair priorities; harvesting jobs | utility, assignment solver |
| 61 | Grid Field-of-View | room exploration; smoke-limited sight; fog memory | grid geometry |
| 62 | Hex-Grid Toolkit | tactical range; axial placement; weighted routes | graph search |
| 63 | Flood Fill & Regions | connected rooms; paint bucket; enclosed liquid cells | grid representation |
| 64 | Geometric Query Workbench | cone selection; swept circle; nearest surface | vector geometry |
| 65 | Convex Hull & Bounds | placement envelope; selection outline; broad-phase proxy | geometry queries |
| 66 | Polygon Triangulation | floor mesh; map region; irregular UI mask | geometry queries |
| 67 | Mesh Simplification | prop LOD; terrain patch; collision proxy | mesh analysis |
| 68 | Runtime Mesh Deformation | dented panel; bent sign; sculpt brush | mesh data |
| 69 | Signed Distance Fields | soft shape union; avoidance field; outline mask | field explorer |
| 70 | Voronoi & Delaunay Lab | territory partition; sample neighbors; procedural cells | geometric predicates |
| 71 | Erosion Workbench | rain channels; thermal slippage; sediment settling | terrain, fields |
| 72 | Road Network Generator | city blocks; terrain-aware road; branching trail | spline, costs |
| 73 | Constraint Layout Solver | room furniture; modular facade; dashboard packing | constraint representation |
| 74 | Procedural Vegetation | branching plant; canopy distribution; growth limits | curves, seeded randomness |
| 75 | Tile Autotiling Toolkit | wall joins; shoreline edges; connected pipes | neighborhood rules |
| 76 | Runtime Decal Projector | impact mark; placement preview; area telegraph | mesh/UV queries |
| 77 | Coordinate Space Lab | world/local handle; socket alignment; camera-relative input | transforms |
| 78 | Floating Origin Toolkit | distant vehicle; orbital scene; streamed route | coordinate spaces |
| 79 | Quaternion Rotation Lab | turret tracking; banking craft; orientation blending | coordinate spaces |
| 80 | PID Controller Lab | platform leveling; cruise speed; motor aiming | spring/control basics |
| 81 | Kinematic Character Controller | slopes; step climbing; moving platforms | swept collision |
| 82 | Platformer Jump Workbench | jump height; coyote window; variable release | character movement, input |
| 83 | Input Buffer & Combo Parser | ordered combo; hold recognition; buffered action | input recording, FSM |
| 84 | Time Domain Toolkit | hit stop; slow-motion projectile; unscaled UI | clock abstraction |
| 85 | Camera Shot Sequencer | dialogue cuts; replay shot; guided exhibit | camera, splines |
| 86 | Dialogue Graph Runtime | conditional reply; interrupt/resume; localized choice | state graph, data schema |
| 87 | Quest Dependency Toolkit | branching objective; optional milestone; recoverable quest | DAGs, save state |
| 88 | Economy & Crafting Rules | recipe graph; scarcity loop; upgrade trade-off | inventory, dependency graph |
| 89 | Event Channel Inspector | damage flow; objective signal; async loading event | typed event routing |
| 90 | Command & Undo Toolkit | scene placement undo; inventory action; puzzle rollback | snapshots, commands |
| 91 | Data Validation Pipeline | item schema; dialogue links; asset contract | scene health, schemas |
| 92 | Localization Layout Lab | text expansion; RTL layout; plural rules | UI, data validation |
| 93 | Virtualized List Benchmark | inventory grid; event log; asset browser | UI, profiling |
| 94 | Async Loading Orchestrator | cancellable scene load; dependency group; progress weighting | lifecycle, async tasks |
| 95 | Addressable Lifetime Lab | shared texture; scene lease; pooled asset | loading, reference counting |
| 96 | Texture Streaming Budget | mip selection; camera distance; constrained residency | asset audit, memory |
| 97 | GPU Instancing Workbench | vegetation field; repeated props; moving markers | render budget |
| 98 | Render Target & Portal Lab | monitor feed; planar portal; recursive depth limit | camera, render targets |
| 99 | Network Authority Simulator | contested pickup; ownership transfer; host validation | networking, state events |
| 100 | Snapshot Compression Lab | transform quantization; delta state; packet loss recovery | interpolation, replay |

All assets and narratives should remain original or attributed. These are bounded educational prototypes; networking, safety, AI and performance claims need evidence specific to the demonstrated environment. Browser analogies are not validated Unity exports.
