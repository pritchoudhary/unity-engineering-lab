# Unity Engineering Lab — 100-project roadmap

Updated November 30, 2026. **User target: reach 25 total projects this week (November 30–December 6), then maintain a target of 25 projects per month to reach 100 over four months.** The first 25 are cumulative and include existing projects; they are not 25 additional projects. This replaces the old 52-project/two-per-week cadence and the intermediate 50-project request. Monday/Thursday remain continuation checkpoints, not a cap on work between sessions. These are delivery targets, not guarantees or automatic publication approval.

The original 52 concepts below remain the foundation backlog. The additional 48 proposed concepts are in [ROADMAP-100.md](ROADMAP-100.md). Dates in the original table are historical sequencing anchors, not the current delivery promise. Count distinct reusable systems, not cosmetic applications. Every project still needs three working applications, a saved intuitive Unity scene, evidence and a video brief.

Accelerate through dependency-based batches: reuse shared UI/testing/export infrastructure, implement independent projects in parallel when authorized, and validate integration in sequence. Keep at most two new projects actively integrating at once; carry native/player quality gaps explicitly rather than silently marking them complete. Review actual throughput and remaining validation work after each batch; carry missed work forward honestly against the four-month target.

Current checkpoint, December 8: **this source revision contains 30 distinct implemented teaching systems; 30 browser lessons are live.** Behavior Tree Debugger (proposal53, position26) and Knowledge Store (proposal55, position27) merged via PR28 and PR29. The user explicitly authorized the batch to 30 today: GOAP Planner (proposal54, position28), Reservation Scheduler (proposal59, position29) and Task Allocation Lab (proposal60, position30) are included in this change with three practical applications each. Their exact checks and bounded native review are recorded in `validation/operations-2026-12-08/`. The December 10 approved release published the five new systems through matching Portfoliobox pages; see the release evidence. Older native quality-reset carryover remains, and exported-player checks are excluded by user instruction.

December 14 native checkpoint: five additional saved scenes—Influence Map, Tactical Cover, Squad Coordination, Grid Field-of-View and Hex Grid—have actual Editor import, Play, control and bounded desktop/compact visual checks. This makes 35 locally implemented native systems, with 30 source systems merged and 30 browser lessons live. The five remain on a review branch; owner aesthetic acceptance remains open. See [native batch guide](NATIVE-TACTICAL-FIVE.md) and [review evidence](../validation/native-tactical-five-2026-12-14/README.md). These use existing backlog IDs 56, 57, 58, 61 and 62, preserving the 100-system target.

This is a proposed working backlog, not a claim that all titles were previously agreed or completed. The first four preserve the established sequence; later titles expand it for the new cadence. Reorder based on dependencies and actual progress. A missed target carries forward explicitly; do not trade away the learning standard or count variants as separate finished projects.

Every project must satisfy [EXPERIMENT-STANDARD.md](EXPERIMENT-STANDARD.md): at least three working use cases, meaningful tunables, repeatable experiments, measurable evidence, use/avoid guidance, and honest Unity validation status. The examples below are intended scopes, not implemented features. Each project should include a focused reusable core and three small demonstrations, rather than three unrelated full products.

| Week | Dates (2026 unless marked) | Project A — example applications | Project B — example applications |
|---|---|---|---|
| 01 | Nov 2–8 | **Spring Physics Lab** — suspension lesson, interface motion, camera tracking, impact recovery | **Scene Health Inspector** — missing scripts, broken references, inactive-object review |
| 02 | Nov 9–15 | **Vehicle Suspension Simulator** — rough-road comfort, braking pitch, uneven-ground wheel contact | **Modern Spline Editor** — camera rails, patrol paths, road authoring |
| 03 | Nov 16–22 | **Scene Placement Toolkit** — grid layouts, surface-aligned props, scatter with spacing | **Ballistics Lab** — projectile aiming, grenade arcs, moving-target interception |
| 04 | Nov 23–29 | **Steering Behaviors** — arrive, obstacle avoidance, pursuit/evade | **Flocking Lab** — bird flock, fish school, agent crowd |
| 05 | Nov 30–Dec 6 | **Camera Composition Rig** — platformer framing, racing look-ahead, inspection orbit | **Visibility & Occlusion Toolkit** — camera obstruction, enemy line of sight, interactable visibility |
| 06 | Dec 7–13 | **Finite-State Machine Workbench** — patrol/alert AI, door lifecycle, ability states | **Utility AI Sandbox** — combat choices, worker priorities, survival needs |
| 07 | Dec 14–20 | **Pathfinding Lab** — grid navigation, weighted terrain, changing obstacles | **Navigation Cost Painter** — danger zones, preferred roads, movement-class restrictions |
| 08 | Dec 21–27 | **Procedural Terrain Lab** — islands, rolling hills, ridged mountains | **Noise & Field Explorer** — terrain fields, wind variation, material masks |
| 09 | Dec 28–Jan 3, 2027 | **Procedural Dungeon Builder** — rooms/corridors, cave layouts, key-lock progression | **Wave Function Collapse Lab** — tile rooms, village streets, decorative patterns |
| 10 | Jan 4–10, 2027 | **Inverse Kinematics Lab** — foot placement, hand reach, turret alignment | **Animation Blending Workbench** — locomotion, aiming layers, hit reactions |
| 11 | Jan 11–17, 2027 | **Rope & Cable Dynamics** — hanging cable, swinging rope, tether | **Soft-Body Approximation Lab** — jelly prop, deformable bridge, elastic surface |
| 12 | Jan 18–24, 2027 | **Buoyancy Lab** — floating crate, raft balance, waves | **Aerodynamic Motion Lab** — glider, falling leaf, drag-limited projectile |
| 13 | Jan 25–31, 2027 | **Collision Response Lab** — bouncing ball, sliding crate, stacked objects | **Destruction & Fracture Prototype** — breakable wall, glass panel, breakable connections |
| 14 | Feb 1–7, 2027 | **Audio-Reactive Systems** — spectrum bars, beat-driven lighting, reactive props | **Spatial Audio Playground** — distance falloff, obstruction, room transitions |
| 15 | Feb 8–14, 2027 | **Shader Interaction Lab** — dissolve, proximity highlight, impact ripple | **VFX Parameter Workbench** — sparks, smoke, magic trail |
| 16 | Feb 15–21, 2027 | **Texture & Material Inspector** — oversized textures, duplicate materials, import-setting comparison | **Mesh Analysis Toolkit** — triangle budgets, normals inspection, collider comparison |
| 17 | Feb 22–28, 2027 | **Object Pooling Benchmark** — projectile bursts, VFX bursts, UI notifications | **Frame Budget Explorer** — many updates, physics load, rendering load |
| 18 | Mar 1–7, 2027 | **Job System Comparison Lab** — batch movement, proximity queries, field sampling | **Spatial Partitioning Lab** — neighbor searches, projectile broad phase, area queries |
| 19 | Mar 8–14, 2027 | **Save-State Toolkit** — checkpoints, inventory state, settings migration | **Replay & Input Recording Lab** — ghost runs, bug reproduction, deterministic input playback |
| 20 | Mar 15–21, 2027 | **Inventory Rules Sandbox** — weight limits, grid packing, equipment slots | **Ability Composition Toolkit** — dash, area effect, charged attack |
| 21 | Mar 22–28, 2027 | **Interaction System** — hold-to-use, contextual action, drag-and-place | **Accessible UI Motion Toolkit** — reduced motion, focus feedback, timing alternatives |
| 22 | Mar 29–Apr 4, 2027 | **Network Interpolation Sandbox** — remote avatar, moving platform, vehicle transform | **Prediction & Reconciliation Lab** — player movement, dash correction, input buffering |
| 23 | Apr 5–11, 2027 | **Procedural Locomotion Lab** — stepping over obstacles, gait speed changes, uneven terrain | **Crowd Flow Sandbox** — doorway bottleneck, crossing streams, evacuation routing |
| 24 | Apr 12–18, 2027 | **Editor Workflow Recorder** — repeated setup, batch renaming, repeatable asset operations | **Build & Asset Audit Tool** — unused-asset candidates, dependency tracing, platform budget comparison |
| 25 | Apr 19–25, 2027 | **Gameplay Telemetry Viewer** — movement heatmaps, failure hotspots, timing distributions | **Automated Playtest Harness** — scripted traversal, interaction regression, repeatable performance runs |
| 26 | Apr 26–May 2, 2027 | **Physics Puzzle Assembly Kit** — lever puzzle, rope puzzle, buoyancy puzzle | **Interactive Systems Showcase** — physics exhibit, AI exhibit, editor-tool walkthrough |

## November 20 checkpoint

Week 3: Scene Placement browser and native workflow milestones are recorded in PROGRESS.md. Ballistics now has its three-use-case native lesson and browser companion, with native model/Play checks, 900-case C# parity evidence and browser interaction QA. Both Week 3 implementation milestones are reviewable. Native physical control QA, Rigidbody comparison and player/export validation remain explicit carryover; complete the relevant quality gates before calling the projects release-ready. Week 4 originally targeted Steering Behaviors and Flocking; both were later brought forward as recorded below.

## November 23 checkpoint

Monday’s Steering Behaviors milestone has working arrival, local avoidance and pursuit studies in the browser and the saved native SteeringLab scene. Native model and scripted Play checks plus browser interaction checks passed. Evasion remains future scope, and the bounded bypass rule is not general navigation. Ballistics closing-target visual verification is now complete in browser and native Play. Thursday’s next proposed project remains Flocking; hardware-input, physics/NavMesh and player/export checks remain tracked carryover.

## November 24 accelerated batch and presentation work

At the user’s request, Flocking, Camera Composition and Visibility were brought forward to make ten implemented browser projects. Each new project has three analytical applications, saved native scenes and a separate input-driven mission. The new native models passed 98 checks; mission completion/control checks and visual review are recorded separately in PROGRESS.md. This acceleration does not complete the remaining release checks or the new presentation standard.

The user rejected the prototype Unity appearance and requested a professional visual pass across all ten. The shared studio presentation is being validated. The Portfoliobox creativity/performance plan is in EXPERIENCE-REDESIGN.md; planned responsiveness targets are not measured results. Resolve the visual/input review and publishing milestone before starting Week 6. Retain hardware/player/export carryover and later roadmap dependencies.

## Scope boundaries and weekly workflow

- Monday/Thursday: review carryover and continue the active dependency-based batch; the old one-project-per-session split is superseded by the monthly target.
- Between checkpoints, continue user-requested work toward the same batch. Finish FSM native implementation/validation before beginning Utility AI integration.
- Use previous systems as dependencies, but demonstrate a distinct new capability. For example, the spring lesson has a prescribed wheel position; the vehicle project adds wheel contact and coupled body behavior. The camera rig adds composition and visibility beyond scalar spring following.
- Advanced items such as networking, soft bodies, and destruction are bounded educational prototypes. State exclusions and keep production-readiness claims proportional to evidence.
- Planned titles stay marked planned until built. Browser demonstrations do not establish Unity or WebGL validation. Public deployment remains separately authorized.
- At each checkpoint record actual tests, working examples, limitations, blockers, and carryover. Twenty-five per month is the delivery target, not an automatic completion label; this week targets 25 cumulative projects.

## After April: faceless YouTube release phase

Beginning in May 2027, turn completed experiments into simple visual explanations, using screen recordings, diagrams, captions, and voice-over without a face camera. Prepare video briefs and repeatable capture recipes during development so the launch phase has source material ready. See [YOUTUBE-PLAN.md](YOUTUBE-PLAN.md) for episode structure, initial ideas, capture requirements, and unresolved release decisions. The old final batch date of May 2 is historical; choose the May video launch batch based on actual readiness under the accelerated plan. No upload cadence or public publication is committed yet.

## Native acceptance scope — November 30 user clarification

The user explicitly opted out of exported-player checks for all projects. Do not build or launch macOS/WebGL players as a completion gate. Validate native projects in the Unity Editor: actual scene import/compilation, model and Play checks, physical controls, desktop/compact visual review, failure/retry and scene switching. Keep browser JavaScript checks separate. Previous export failures are historical evidence, not required carryover under this new scope. Publication and merge still require their own authorization.

## December 3 checkpoint

The December 1 Quaternion/source and direct-link releases are complete: 21 projects are merged and live. Inverse Kinematics Lab now has a reviewed browser/native implementation with its actual checks in `validation/ik-2026-12-03/results.md`; it remains a feature-branch review, without merge or publication approval inferred. Current counts: 22 reviewed implementations, 21 merged, 21 live. Three implementations remain toward 25 by December 6: Animation Blending Workbench, Rope & Cable Dynamics and Collision Response Lab. The date is a delivery target, not a reason to skip acceptance.

December 3 merge update: PR #21 is now merged at a986695. Current count is 22 reviewed/merged and 21 live. IK remains unpublished. Practical onboarding repairs are in review after user feedback; Animation Blending Workbench remains the next new implementation.


## December 8 — Knowledge Store candidate

Blackboard & Knowledge Store (existing proposal ID55) now has three implemented applications: last-seen expiry, delayed squad-report ordering and abandoned resource leases with authoritative collection. It is the second unmerged review candidate alongside Behavior Tree Debugger (PR28); 25 projects remain merged/live. Together these are implementation candidates26–27, not approved releases. The Knowledge branch is independently based on main; preserve both new scene registry/build-settings entries when integrating the two PRs. Actual Editor/browser evidence and remaining native acceptance scope are in PROGRESS.md and validation/blackboard-2026-12-08. GOAP Planner (ID54) is the next proposed new system after this bounded review milestone.


December14 next checkpoint: PR32 is authorized and merged (78cdf7c1). Five further native geometry systems (proposal64/65/66/68/69) have saved scenes and bounded Editor review on feat/native-geometry-five:40 local native /35 merged /30 live browser lessons. See NATIVE-GEOMETRY-FIVE.md and its evidence for exact scope. The initial SDF design was rejected and rebuilt; owner visual acceptance and older scene retrofits stay open. Website release work follows the native batch; there are not40live lessons yet.


December 15 native checkpoint: proposal 67 Mesh Simplification and 70 Voronoi & Delaunay now have three practical native applications each, on `feat/native-mesh-voronoi` as implementation positions 41–42. Counts:42 local /40 merged native /35 live browser lessons. See [native guide](NATIVE-SPATIAL-CRAFT.md) and `validation/native-mesh-voronoi/results.md` for actual Editor/model/physical review and limits. These two candidates are unmerged, native-only; preserve the five previous geometry browser counterparts as carryover. Do not count these as live browser pages or new roadmap IDs. Resolve review/quality carryover before starting a third integrating project. Owner aesthetic acceptance remains separate. Next new proposal can follow the geometry dependency chain after this pair is reviewed.

December21 website carryover: five merged geometry systems now have15browser application candidates on feat/web-geometry-40.313local tests, C#primitive parity, TypeScript and standard/embed builds pass. Browser physical/desktop/mobile acceptance, five actual Portfoliobox wrappers, public-route wiring and deployment remain pending.35last-verified live /40local browser candidates;42native implemented /40merged. See validation/web-geometry-40/results.md. Do not restart the five adapters or count them as published.


December21 browser QA follow-up:full access restored shell GitHub push. Final localhost embed passes30desktop/mobile failure/repair flows with empty console/page errors, plus direct pointer/keyboard/slider controls, selected corners, edited SDF probe presets and trial step/play/pause/reset/blur/offscreen checks. Fixed SVG hydration/coordinate serialization and probe presets after collar edits. Reviewed captured task diagrams at1280px and390px. Source branch is pushed; actual five Portfoliobox pages, exact public URL registration, source/artifact release approval and parent-domain checks remain pending because authenticated Chrome control is still absent. Temporary QA servers stopped. Live count remains35; candidate count40. See validation/web-geometry-40/results.md.


December 23 native checkpoint: proposals 71–75 now have five saved native scenes and fifteen distinct practical applications on `feat/native-worldbuilding-five`, stacked on PR #38. Implementation positions 43–47; 47 local /40 merged native /40 live browser lessons before pending merges. See [native guide](NATIVE-WORLDBUILDING-FIVE.md) and `validation/native-worldbuilding-five/results.md` for actual checks and review limits. Browser counterparts for native positions 41–47 remain backlog. The owner requested both native PRs merge after passing checks, but the owner-bypass approval is unresolved; do not count them as merged or live. Video briefs are planned, without recorded footage.
