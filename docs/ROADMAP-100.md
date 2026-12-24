# Accelerated expansion: 100 distinct projects

User direction: November 30, 2026. Target 25 total projects this week (November 30–December 6), and 25 per month over four months to reach 100, replacing 52 and superseding the brief 50-project request. Preserve the original 52 concepts in ROADMAP.md; the 48 proposed additions below bring the idea backlog to exactly 100. These identifiers are backlog IDs, not implementation counts or delivery order. Each row is a proposed reusable system with three intended applications, not a completed project.

## Execution order and acceptance

- Current, December 8: this revision contains 30 distinct source implementations, with 30 browser lessons live. PR 28/29 merged Behavior Tree/Knowledge Store; the authorized operations batch adds GOAP, Reservation and Allocation at positions 28–30 from existing proposal IDs 54/59/60. Each has three practical applications and recorded native/browser checks. The December 10 public release is verified separately; it does not establish full native aesthetic acceptance. Preserve native quality carryover.
- December14 review batch: Influence Map(56), Tactical Cover(57), Squad Coordination(58), Grid Field-of-View(61) and Hex Grid(62) now have saved native scenes and reviewed15-case implementations on feat/native-tactical-five. Counts:35 native implementations locally,30 merged systems and30 live browser lessons; do not count the new five as merged/released. Next: review this batch and retain older native-quality carryover. Behavior Tree, Knowledge Store, GOAP, Reservation and Task Allocation are now implemented with their recorded bounded checks. Navigation costs, fields/terrain, FSM, Utility AI and contact/constraint foundations already exist; retain their individual limitations.
- Later batches: authoring/data, rendering/audio, performance, multiplayer, tooling. Order additions within these groups according to dependencies and user feedback.
- Parallelize independent model/scenario work when authorized; serialize shared registry and native scene switching. Keep no more than two new integrations active to bound review cost.
- Every project: three distinct applications, meaningful tunables, fixed evidence, repeatable stress input, learning task, use/avoid guidance, Unity mapping, saved native scene and faceless video brief. Actual Unity Editor controls and visual validation remain required.
- Use a milestone ledger: proposed → models/scenarios implemented → native import/Play/controls/visuals reviewed → approved for publication. Only the final gate earns release-ready status.
- Reassess sustainable throughput after each batch against the 25-per-month target. The four-month dates below are planning checkpoints, not a completion guarantee. Acceleration is not authorization to publish, merge future PRs or skip review.

## Active cadence and first-week target

The first-25 target was completed on December 7, one day after the December 6 target: 25 projects merged and 25 browser lessons published. Continue toward the next 25 while closing explicit native Editor quality carryover. A published lesson or passing model test does not establish complete Unity validation.

Planning assumption: “four months” means rolling monthly windows beginning November 30, rather than four named calendar months. This gives the following review checkpoints; confirm/revise these dates if the user chooses calendar-month reporting.

| Planning window | Cumulative project target | Work accounting |
|---|---|---|
| Nov 30–Dec 29, 2026 | 25 | Includes existing projects; pull the implementation target forward to Dec 6, then close review/validation carryover |
| Dec 30, 2026–Jan 29, 2027 | 50 | Next 25 distinct projects, plus explicit validation carryover |
| Jan 30–Feb 27, 2027 | 75 | Next 25 distinct projects, plus explicit validation carryover |
| Feb 28–Mar 29, 2027 | 100 | Final 25 target; report actual validated coverage and remaining backlog |

These windows do not expand the recurring check-in schedule or authorize publication. Track four separate totals at every checkpoint: working implementations, native-reviewed projects, exported-player-checked projects and approved releases. Keep the same experiment standard for each; if the target slips, record the gap instead of reducing scope or counting variants.

## Proposed first 25 in dependency order

Numbers below are **catalog/sequence positions**, not the immutable proposal IDs in the additional-systems table. Reordering existing concepts does not add or remove any of the 100 projects.

| Sequence | Project | Dependency / current status |
|---|---|---|
| 1 | Spring Physics Lab | Implemented; retain existing validation scope |
| 2 | Scene Health Inspector | Implemented; retain existing validation scope |
| 3 | Vehicle Suspension Simulator | Implemented; spring foundation |
| 4 | Modern Spline Editor | Implemented; curve foundation |
| 5 | Scene Placement Toolkit | Implemented; placement foundation |
| 6 | Ballistics Lab | Implemented; motion/aiming foundation |
| 7 | Steering Behaviors | Implemented; movement foundation |
| 8 | Flocking Lab | Implemented; neighbor behavior foundation |
| 9 | Camera Composition Rig | Implemented; framing foundation |
| 10 | Visibility & Occlusion Toolkit | Implemented; query/perception foundation |
| 11 | Pathfinding Lab | Implemented; native review performed; exported-player checks excluded |
| 12 | Finite-State Machine Workbench | Editor/browser reviewed and published |
| 13 | Utility AI Sandbox | Editor/browser reviewed and published |
| 14 | Navigation Cost Field Debugger | Browser/Editor reviewed and published; movement classes and cost semantics |
| 15 | Noise & Field Explorer | Browser/Editor reviewed and published; seeded scalar/vector fields before terrain consumers |
| 16 | Procedural Terrain Lab | Browser/Editor reviewed and published; coastal sites, grading and connected storage |
| 17 | Flood Fill & Regions | Browser/Editor reviewed and published; paint selection, room repair and patch filtering |
| 18 | Procedural Dungeon Builder | Browser/Editor reviewed and published; rooms, cave survey and key–lock progression |
| 19 | Wave Function Collapse Lab | Browser/Editor reviewed and published; hard pins, local sockets and separate access/material audits |
| 20 | Coordinate Space Lab | Browser/Editor reviewed and published; affine points, sockets and camera-relative movement |
| 21 | Quaternion Rotation Lab | Merged and browser published; bounded tracking, craft banking and camera handoff; native scope recorded in PROGRESS.md |
| 22 | Inverse Kinematics Lab | Merged and browser published; coordinate spaces and rotations; native quality carryover remains |
| 23 | Animation Blending Workbench | Merged and browser published; native engine/model and control checks recorded in PROGRESS.md |
| 24 | Rope & Cable Dynamics | Merged and browser published, including three-method comparison; bounded constraint solver |
| 25 | Collision Response Lab | Merged and browser published; ideal contact laws; native review scope in PROGRESS.md |

The first25 are now merged and browser-published, with individually recorded native acceptance scopes. Advance only after the preceding dependency is usable. Independent model work may run in parallel when authorized; native integration and review stay bounded. The remaining original concepts and all 48 expansion ideas remain in the same 100-project backlog.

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

## Native acceptance scope — November 30 user clarification

The user explicitly opted out of exported-player checks for all projects. Do not build or launch macOS/WebGL players as a completion gate. Validate native projects in the Unity Editor: actual scene import/compilation, model and Play checks, physical controls, desktop/compact visual review, failure/retry and scene switching. Keep browser JavaScript checks separate. Previous export failures are historical evidence, not required carryover under this new scope. Publication and merge still require their own authorization.

## December 3 checkpoint

The December 1 Quaternion/source and direct-link releases are complete: 21 projects are merged and live. Inverse Kinematics Lab now has a reviewed browser/native implementation with its actual checks in `validation/ik-2026-12-03/results.md`; it remains a feature-branch review, without merge or publication approval inferred. Current counts: 22 reviewed implementations, 21 merged, 21 live. Three implementations remain toward 25 by December 6: Animation Blending Workbench, Rope & Cable Dynamics and Collision Response Lab. The date is a delivery target, not a reason to skip acceptance.

December 3 merge update: PR #21 is now merged at a986695. Current count is 22 reviewed/merged and 21 live. IK remains unpublished. Practical onboarding repairs are in review after user feedback; Animation Blending Workbench remains the next new implementation.


December7 carryover: the December6 first-25 delivery target was not achieved. The user explicitly requested 25 merged/live today. Keep the monthly target and quality standard; record actual source merges, live lessons and native review scopes separately. New rope comparison modes add depth to project24 and do not increase the project count. Do not describe the four new wrappers as four live lessons until their embedded content is actually deployed and checked.


## December 8 — Knowledge Store candidate

Blackboard & Knowledge Store (existing proposal ID55) now has three implemented applications: last-seen expiry, delayed squad-report ordering and abandoned resource leases with authoritative collection. It is the second unmerged review candidate alongside Behavior Tree Debugger (PR28); 25 projects remain merged/live. Together these are implementation candidates26–27, not approved releases. The Knowledge branch is independently based on main; preserve both new scene registry/build-settings entries when integrating the two PRs. Actual Editor/browser evidence and remaining native acceptance scope are in PROGRESS.md and validation/blackboard-2026-12-08. GOAP Planner (ID54) is the next proposed new system after this bounded review milestone.


December14 next checkpoint: PR32 is authorized and merged (78cdf7c1). Five further native geometry systems (proposal64/65/66/68/69) have saved scenes and bounded Editor review on feat/native-geometry-five:40 local native /35 merged /30 live browser lessons. See NATIVE-GEOMETRY-FIVE.md and its evidence for exact scope. The initial SDF design was rejected and rebuilt; owner visual acceptance and older scene retrofits stay open. Website release work follows the native batch; there are not40live lessons yet.


December 15 native checkpoint: proposal 67 Mesh Simplification and 70 Voronoi & Delaunay now have three practical native applications each, on `feat/native-mesh-voronoi` as implementation positions 41–42. Counts:42 local /40 merged native /35 live browser lessons. See [native guide](NATIVE-SPATIAL-CRAFT.md) and `validation/native-mesh-voronoi/results.md` for actual Editor/model/physical review and limits. These two candidates are unmerged, native-only; preserve the five previous geometry browser counterparts as carryover. Do not count these as live browser pages or new roadmap IDs. Resolve review/quality carryover before starting a third integrating project. Owner aesthetic acceptance remains separate. Next new proposal can follow the geometry dependency chain after this pair is reviewed.

December21 website carryover: five merged geometry systems now have15browser application candidates on feat/web-geometry-40.313local tests, C#primitive parity, TypeScript and standard/embed builds pass. Browser physical/desktop/mobile acceptance, five actual Portfoliobox wrappers, public-route wiring and deployment remain pending.35last-verified live /40local browser candidates;42native implemented /40merged. See validation/web-geometry-40/results.md. Do not restart the five adapters or count them as published.


December21 browser QA follow-up:full access restored shell GitHub push. Final localhost embed passes30desktop/mobile failure/repair flows with empty console/page errors, plus direct pointer/keyboard/slider controls, selected corners, edited SDF probe presets and trial step/play/pause/reset/blur/offscreen checks. Fixed SVG hydration/coordinate serialization and probe presets after collar edits. Reviewed captured task diagrams at1280px and390px. Source branch is pushed; actual five Portfoliobox pages, exact public URL registration, source/artifact release approval and parent-domain checks remain pending because authenticated Chrome control is still absent. Temporary QA servers stopped. Live count remains35; candidate count40. See validation/web-geometry-40/results.md.


December 23 native checkpoint: proposals 71–75 now have five saved native scenes and fifteen distinct practical applications on `feat/native-worldbuilding-five`, stacked on PR #38. Implementation positions 43–47; 47 local /40 merged native /40 live browser lessons before pending merges. See [native guide](NATIVE-WORLDBUILDING-FIVE.md) and `validation/native-worldbuilding-five/results.md` for actual checks and review limits. Browser counterparts for native positions 41–47 remain backlog. The owner requested both native PRs merge after passing checks, but the owner-bypass approval is unresolved; do not count them as merged or live. Video briefs are planned, without recorded footage.
