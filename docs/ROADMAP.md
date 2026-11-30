# Unity Engineering Lab — 100-project roadmap

Updated November 30, 2026. **User target: 100 distinct engineering projects, accelerated beyond the original two-per-week plan.** This supersedes the 52-project target; the brief intermediate 50-project request was corrected to 100. The existing Monday/Thursday schedule remains a continuation checkpoint, not a cap on work requested between sessions. No new completion deadline or automatic publishing cadence has been agreed.

The original 52 concepts below remain the foundation backlog. The additional 48 proposed concepts are in [ROADMAP-100.md](ROADMAP-100.md). Dates in the original table are historical sequencing anchors, not the current delivery promise. Count distinct reusable systems, not cosmetic applications. Every project still needs three working applications, a saved intuitive Unity scene, evidence and a video brief.

Accelerate through dependency-based batches: reuse shared UI/testing/export infrastructure, implement independent projects in parallel when authorized, and validate integration in sequence. Keep at most two new projects actively integrating at once; carry native/player quality gaps explicitly rather than silently marking them complete. Review throughput after each batch before setting a date for 100.

Current next batch: **Finite-State Machine Workbench (#12 in implemented catalog), then Utility AI**. They feed later ability, interaction and worker systems. Existing Pathfinding player/WebGL checks remain carryover. Implementation counts and release-ready counts must be reported separately.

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

- Monday: review carryover, implement and validate the first project; establish the second project's shared core and demonstrations when feasible.
- Thursday: implement and validate the second project; close gaps in the pair and record next steps.
- Use previous systems as dependencies, but demonstrate a distinct new capability. For example, the spring lesson has a prescribed wheel position; the vehicle project adds wheel contact and coupled body behavior. The camera rig adds composition and visibility beyond scalar spring following.
- Advanced items such as networking, soft bodies, and destruction are bounded educational prototypes. State exclusions and keep production-readiness claims proportional to evidence.
- Planned titles stay marked planned until built. Browser demonstrations do not establish Unity or WebGL validation. Public deployment remains separately authorized.
- At each checkpoint record actual tests, working examples, limitations, blockers, and carryover. Two per week is the delivery target, not an automatic completion label.

## After April: faceless YouTube release phase

Beginning in May 2027, turn completed experiments into simple visual explanations, using screen recordings, diagrams, captions, and voice-over without a face camera. Prepare video briefs and repeatable capture recipes during development so the launch phase has source material ready. See [YOUTUBE-PLAN.md](YOUTUBE-PLAN.md) for episode structure, initial ideas, capture requirements, and unresolved release decisions. The final project batch ends May 2; choose the launch batch based on actual readiness. No upload cadence or public publication is committed yet.
