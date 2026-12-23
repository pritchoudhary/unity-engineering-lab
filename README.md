# Unity Engineering Lab

Pritish Choudhary's Unity Engineering Lab. The browser portfolio is embedded in the existing Portfoliobox site at pritishchoudhary.com. Native Unity scenes are a separate experience; browser lessons are not Unity WebGL builds.

## Try the live experiments

Visit **[pritishchoudhary.com](https://www.pritishchoudhary.com/)** to explore the browser studies and change their controls directly in your browser. No installation, repository download, Unity Editor or local HTTP server is needed.

Portfoliobox hosts the main site and embeds the published browser app served by GitHub Pages. The live website stays available independently of the developer's computer. Native Unity scenes are separate and require the Unity Editor; the browser lessons are JavaScript experiences, not Unity WebGL builds.

Share individual experiments using their Portfoliobox pages, for example **[Spring Physics Lab](https://www.pritishchoudhary.com/unityengineeringlab-springphysicslab)**. All current direct links and the process for adding future pages are in [Experiment URLs](docs/EXPERIMENT-URLS.md).

## Latest published experiments

All 30 browser lessons are published on pritishchoudhary.com, including the five below. Each has a standard project page, a direct Portfoliobox URL and a saved native scene. Native aesthetic acceptance remains separate from browser publication.

| Source position | Experiment | Browser project path | Saved Unity scene / method guide |
|---|---|---|---|
| 26 | Behavior Tree Debugger | `/projects/behavior-tree-debugger/` | `BehaviorTreeLab.unity`; [guide](docs/BEHAVIOR-TREE-DEBUGGER.md) |
| 27 | Blackboard & Knowledge Store | `/projects/blackboard-knowledge-store/` | `KnowledgeLab.unity`; [guide](docs/BLACKBOARD-KNOWLEDGE-STORE.md) |
| 28 | GOAP Planner | `/projects/goap-planner/` | `GoapLab.unity`; [guide](docs/GOAP-PLANNER.md) |
| 29 | Reservation Scheduler | `/projects/reservation-scheduler/` | `ReservationLab.unity`; [guide](docs/RESERVATION-SCHEDULER.md) |
| 30 | Task Allocation Lab | `/projects/task-allocation-lab/` | `TaskAllocationLab.unity`; [guide](docs/TASK-ALLOCATION-LAB.md) |

Scenes are under `unity/Assets/Scenes/`. Use the corresponding custom-domain links in [Experiment URLs](docs/EXPERIMENT-URLS.md) when sharing. [Progress](docs/PROGRESS.md) records the actual check scope and remaining native presentation work.

## Native additions beyond the browser catalog

PRs #32 and #33 bring the merged native catalog to **40 systems**. The newest ten are **Influence Map, Tactical Cover, Squad Coordination, Grid Field-of-View, Hex Grid, Geometric Queries, Convex Hull & Bounds, Polygon Triangulation, Runtime Mesh Deformation and Signed Distance Fields**. Each has three practical applications. The public browser catalog remains **30 lessons**.

Open `unity/` in Unity 6000.5.2f1 and choose a saved scene under `Assets/Scenes/`. Enter Play, choose an application and read its task. **Compare methods** opens the shortcut and named reference; **Use reference rule** applies the correct method to the same inputs. **How / why** opens guidance. **Plan**, **Angled**, **Detail / Overview**, zoom and **Reset view** are visible camera controls. Playback starts only when requested. See the [ten-scene guide](docs/NATIVE-CLARITY-TEN.md) and [actual validation](validation/native-clarity-ten-2026-12-14/results.md). Fixed UI stays outside the world viewport; visual acceptance and broader arbitrary-occlusion review remain separate from test results.

The website rollout has started with **Influence Map Lab**, a review candidate at `/projects/influence-map/`: danger-aware delivery, stock-aware harvesting and escape around a closed gate. This branch builds **31 browser pages**; the new Portfoliobox wrapper is pending, and the other nine browser counterparts remain to be built. See the [40-lesson rollout tracker](docs/WEBSITE-40-ROLLOUT.md). These additions have not been published.

## Contributing and approvals

Changes to `main` go through a pull request and Pritish’s review. See [the contribution workflow](CONTRIBUTING.md). Public access lets you read and fork the source; it does not grant push access.

## Develop and preview locally

This section is only for contributors who want to edit or test the source. Visitors should use the live website above.

Requires Node 22 and npm. From this directory:

```sh
npm ci
npm test
npm run build
python3 -m http.server 3080 --bind 127.0.0.1 --directory out
```

Open [the local preview](http://127.0.0.1:3080/). Stop it with Ctrl+C when finished; this does not affect the published website. The static preview avoids a macOS sandbox FSEvent failure observed with Turbopack's development watcher. Production builds use the supported Webpack option because Turbopack's CSS worker also encountered a sandbox port-binding failure. `npm run dev` is available in an ordinary supported development environment. The build produces `out/`; the Python server is for local review only.

## Native Unity Editor validation

Open `unity/` with Unity 6000.5.2f1 to inspect and run the saved scenes. Native acceptance covers actual import/compile, model and Play checks, physical controls, desktop/compact visual review, failure/retry and scene switching. Per user instruction, skip exported-player checks for all projects. Existing build tooling below is optional historical capability, not a required validation step.

Use `EngineeringLab.Missions.Editor.LabPlayerBuild.BuildMacOS` or `BuildWebGL` for normal players. `BuildMacOSValidation` and `BuildWebGLValidation` compile the opt-in test harness; tests start only with the explicit launch argument or URL query described in [Player testing](docs/PLAYER-TESTING.md). Normal players compile the harness out.

The guide includes complete installed-Editor commands, explicit output paths, architecture choices, local WebGL serving, result collection and validation limits. A desktop application runs directly; a local WebGL export needs HTTP serving. These exports do not replace the published browser studies at pritishchoudhary.com. Build instructions alone are not evidence of a successful export or player test; actual results belong in [Progress](docs/PROGRESS.md).

## Structure

- `app/`: Next.js homepage and generated project detail pages.
- `components/PracticalSpringLab.tsx`: interactive UI, camera-follow, and recoil scenarios with tuning, instant-response comparison, and contextual guidance.
- `components/SpringUseGuide.tsx`: use cases, alternatives, limits, and Unity integration guidance.
- `components/SpringLab.tsx`: underlying oscillator, available in the expandable model section.
- `lib/spring.mjs`: fixed 240 Hz semi-implicit Euler solver, with explicit parameter bounds.
- `tests/`: independent analytic and stability checks for the JavaScript solver.
- `unity/Assets/SpringLab/`: C# source and Editor automation.
- `docs/`: source inventory and durable status for recurring work.
- `.github/workflows/validate.yml`: web checks on pushes and pull requests once placed in a repository; no deployment.

The browser companion is JavaScript, not a Unity WebGL build. Planned project pages are explicitly marked. Existing repository code and media have not been copied into the new implementation. The archive links back to the originals.

## Publication

The authorized portfolio publication keeps Portfoliobox and the existing domain. A separate repository contains generated static browser artifacts; this public repository contains the source. See `docs/PUBLISHING.md`. Further domain migration or repository visibility changes require explicit approval. Actual native/player/WebGL validation is tracked in `docs/PROGRESS.md`.

### Guided suspension lesson
The featured browser lesson now uses a separate SI-unit, one-mass base-excitation model (`lib/suspension.mjs`). Visitors predict the effect of damping, compare against a fixed weak-damper reference, inspect displacement/acceleration traces, and meet two competing design briefs. RK4 integrates at 240 Hz. Tests cover timestep convergence, bump continuity, settling criteria, and achievable brief targets. The targets are teaching constraints, not safety criteria. Wheel/tire dynamics and contact are omitted. This new model is browser-only and has not been ported to the Unity project.

### Multiple applications per experiment
Read `docs/EXPERIMENT-STANDARD.md` before extending the portfolio. The spring application selector includes suspension, interrupted UI highlights, reversing-target camera tracking, and repeated-impulse recovery. The last three share the scalar solver and use deterministic input sequences with fixed-reference graphs, tunable stiffness/damping, task metrics, and manual inspection. Their normalized animation units are intentionally separate from the suspension lesson's SI units.

### Delivery roadmap
Target **25 total projects this week (November 30–December 6, 2026)** and **25 per month over four months to reach 100**. The first 25 include the existing catalog. Twenty-two implementations are merged; twenty-one are live. Three further projects remain toward25, starting with Animation Blending Workbench. The native quality reset currently takes priority: IK’s new3D presentation has passed its bounded Editor/control review, and the other21 scenes remain in the retrofit backlog. Execution checks do not establish owner aesthetic approval. See [the roadmap](docs/ROADMAP.md) and [the 100-project plan](docs/ROADMAP-100.md) for the proposed dependency order, rolling monthly checkpoints and quality gate. Track implementation separately from native validation; exported-player checks are excluded by user instruction. Targets are not completion guarantees. Scheduled continuation checkpoints remain Monday and Thursday, 09:00 Asia/Kolkata, through April 26, 2027.

### Scene Health Inspector browser prototype
Three synthetic lessons cover prefab migration, dependency handoff, and inactive hierarchy. The prototype includes object inspection, scan scope and severity filters, coverage metrics, predictions, reset, and deliberate modeled repairs. Full-scene error counts prevent filters from masquerading as fixes. It does not parse or modify Unity scenes; the separate native Editor tool scans the active scene. See `docs/SCENE-HEALTH-MILESTONE.md` for the manifest contract and verification limits.

### Try the native inspector
Open the `unity/` project with Unity 6000.5.2f1. Select **Tools → Engineering Lab → Create Scene Health Practice Scene**, then **Scan active scene**. The additive, unsaved practice scene includes an intentionally broken script slot, an unassigned required dependency, and an inactive pool. In any other loaded scene use **Tools → Engineering Lab → Scene Health Inspector**. Compare the full error count before and after excluding inactive objects; select a finding to ping its owner. Re-scan after changing a field.

Only direct serialized object fields marked `[RequiredSceneReference]` require an edit-time assignment. Empty optional fields are ignored. Detection of stale references depends on Unity retaining an object identity and is not exhaustive. The scanner never deletes components or enables objects. Run **Tools → Engineering Lab → Validate Scene Health**, or from the repository root:

```sh
unity run ./unity --editor-version 6000.5.2f1 --timeout 120 -- -executeMethod EngineeringLab.SceneHealth.Editor.SceneHealthValidation.Run -nographics -logFile /tmp/scene-health-validation.log
```

### Vehicle Suspension and Modern Spline in Unity
Open **Tools → Engineering Lab → Vehicle Suspension** for the rough-road, brake-dive and wheel-contact comparisons. **Tools → Engineering Lab → Create Modern Spline** creates an editable scene rail for camera, road and patrol studies. See [the native walkthrough and validation command](docs/WEEK-TWO-UNITY.md).

## Unity demonstration scenes

Every Editor tool has a saved demonstration scene. In Unity, choose **Tools → Engineering Lab → Open Demonstration Scenes**, or use **Open demonstration scene** in the tool. Select **START HERE** for instructions and practical tasks. See [Unity demonstrations](docs/UNITY-DEMONSTRATIONS.md) for the scene map and verified status.

Ballistics now has a native lesson at `unity/Assets/Scenes/BallisticsLab.unity`, with three practical applications and manual playback. Open it directly or choose **Tools → Engineering Lab → Open Ballistics Lab**, then press Play. See [Ballistics](docs/BALLISTICS.md). Its browser companion at `/projects/ballistics-lab/` now covers the same three studies. Native physical input, Rigidbody comparison and exported player validation remain pending.

Steering Behaviors adds docking, local obstacle avoidance and courier pursuit at `/projects/steering-behaviors/`. Open `unity/Assets/Scenes/SteeringLab.unity` or **Tools → Engineering Lab → Open Steering Behaviors** for the paused native lesson. See [Steering studies](docs/STEERING.md) for controls, comparisons and verified limits.

## Ten projects and native missions

The three new projects are [Flocking](docs/flocking-lab.md), [Camera Composition](docs/camera-composition.md) and [Visibility & Occlusion](docs/visibility-occlusion.md), each with three practical analytical applications. Their C# models ran 98 native Unity checks. The source includes an exported 27-run Unity fixture for browser parity.

All ten saved scenes include a separate mission layer. In Unity choose **Tools → Engineering Lab → Open Native Mission Selector**, open a scene and press Play. Missions start paused. Use **Open analytical lab** to inspect the original fixed-reference studies. See [native mission controls and scope](docs/NATIVE-MISSIONS.md) and [the visual/teaching/performance plan](docs/EXPERIENCE-REDESIGN.md). Mission validation runs in Play mode through **Validate Ten Native Missions**; it creates a temporary runtime test world and stops Play after success. Use an isolated review project.

The native mission layer is not a production game or an exported player. Keep visual review, physical input, model checks and export validation distinct. Source geometry, studio shader and HUD assets are original; no third-party asset pack or music is bundled.

## Public source and responsive website

As explicitly requested on November 24, this repository is now public: https://github.com/pritchoudhary/unity-engineering-lab. The current/history credential-pattern review examined 847 Git objects / 549 blobs and found no candidate credentials or resume contact details. This is a scoped automated review, not a guarantee against every possible sensitive detail. Historic progress entries describe the visibility at their original dates.

The homepage starts with a lightweight analytic spring comparison; visitors predict, test and inspect the result. It starts paused and respects reduced motion. The full four-application lesson opens on request. Each experiment's main component loads separately. Flocking/Camera/Visibility calculations run in a worker, cache bounded deterministic results, and accept only the latest requested comparison. Controls remain available during calculation; stale measurements are hidden.

For local performance review, append `?labPerf=1` to a route. The hidden `#lab-performance-report` output samples visible requestAnimationFrame cadence, supported Event Timing entries (16 ms threshold), long tasks and observed JavaScript resource sizes. Normal visits do not run this sampler. These are diagnostic samples on the review browser, not universal device or frame-rendering guarantees. No telemetry is sent.


## Spatial pathfinding in Unity (under review)

Open `unity/Assets/Scenes/PathfindingLab.unity` or **Tools → Engineering Lab → Open Pathfinding Lab**. The C# companion has warehouse route search, square-body doorway clearance and event-based sound investigation. It is registered with the native lab selector and player export list. The optional browser grid lessons remain browser-only. Native scene import, visual/physical Play review and scene switching passed. Exported-player checks are excluded by user instruction; browser and Editor evidence remain distinct. See [Pathfinding integration](docs/PATHFINDING-UNITY.md).

### State Machine Workbench (review milestone)

Project 12 adds warehouse sight confirmation, a loading-bay obstruction interlock and a charged pulse ability. The browser route is `/projects/state-machine-workbench/`; native source and the saved companion scene are in `unity/Assets/StateMachines/` and `unity/Assets/Scenes/StateMachineLab.unity`. See [the implementation and validation scope](docs/STATE-MACHINE-WORKBENCH.md). Native import,80 model checks,26 Play scenario checks, physical controls, desktop/compact presentation and scene switching passed. Exported-player checks are excluded by user instruction.

### Utility AI Sandbox
Project 13 compares combat triage, maintenance dispatch and expedition needs through eligible action scores, policy weights and a switch margin. Browser route: `/projects/utility-ai-sandbox/`; native scene: `unity/Assets/Scenes/UtilityLab.unity`. Open through Tools → Engineering Lab → Open Utility AI Lab. Actual 131 C# model checks,216 parity frames,39 Editor scenario assertions, physical challenge controls, compact/desktop visuals and scene roundtrip passed. See [the implementation](docs/UTILITY-AI.md) and [review evidence](docs/validation/utility-ai-2026-11-30/results.md). Thirteen projects were published in the approved December 1 release. Exported players are excluded from acceptance by user instruction.

### Navigation Cost Field Debugger
Project14 exposes terrain effort, congestion/class access and hazard exclusion as three applications of a goal-distance field. Open `/projects/navigation-cost-field/` in the browser or `unity/Assets/Scenes/NavigationCostLab.unity` through Tools → Engineering Lab → Open Navigation Cost Field. Paint/inspect cells, rebuild explicitly and compare both routes under the same active costs. Actual436native model checks,108compiled parity cases and59Editor scenario assertions pass; physical controls, failure/retry, compact/desktop visuals and scene switching reviewed. See [implementation](docs/NAVIGATION-COST.md) and [evidence](docs/validation/navigation-cost-2026-12-01/results.md). Project 14 merged in PR #9; publication remains pending.


## Noise & Field Explorer

Project 15 turns seeded value noise into three practical applications: terrain foundation survey, compensated drone delivery and material coating. Browser: `/projects/noise-field-explorer/`. Unity scene: `unity/Assets/Scenes/NoiseFieldLab.unity`, opened via Tools → Engineering Lab → Open Noise Field Explorer. All actions are manual; compare the same seed before applying a new setting. Actual 4,698 native model checks, 36 compiled parity cases and 43 Play assertions at both 1920×1080 and 900×650 passed. All three native challenges, direct controls, failure/retry, scene switching and responsive browser layouts were reviewed. See [implementation](docs/NOISE-FIELD.md) and [actual evidence](docs/validation/noise-field-2026-12-01/results.md).

Historical project15 checkpoint; see the latest project entry below for current counts. Exported-player checks remain excluded by user instruction.


## Procedural Terrain Lab

Project 16 consumes seeded fields for coastal settlement, road cut/fill grading and connected reservoir inundation. Browser `/projects/procedural-terrain-lab/`; saved scene `unity/Assets/Scenes/ProceduralTerrainLab.unity`, opened through Tools → Engineering Lab → Open Procedural Terrain Lab. Manual rebuild, direct inspection, goals and failure/retry keep the authored constraints visible. Actual 14,444 native model assertions, 18 compiled parity cases and 42 Editor Play assertions at compact/desktop sizes pass. All three physical tasks and scene roundtrip reviewed; 138 repository tests and production static/typechecked build pass. See [implementation](docs/PROCEDURAL-TERRAIN.md) and [evidence](docs/validation/terrain-2026-12-01/results.md).

Historical project16 checkpoint. PR10 merged at ad90496; projects14–16 were subsequently published with the discovery update. Exported players remain excluded.


## Flood Fill & Regions

Project17 demonstrates seed-relative paint selection, room-door connectivity and global habitat-patch filtering. Browser `/projects/flood-fill-regions/`; saved native scene `unity/Assets/Scenes/RegionsLab.unity`, opened through Tools → Engineering Lab → Open Flood Fill and Regions. Evaluate explicitly, inspect a cell, change tolerance/doors/adjacency or minimum patch size, and compare with the named original unedited fixture. Native tasks include direct editing, manual reveal, failure/retry and two-region survey.

Actual148Node tests,21,233C#assertions,18compiledparitycases and40EditorPlayassertions at900×650/1920×1080 pass. Browser/native physical controls, layouts and scene switching reviewed. See [implementation](docs/REGIONS.md) and [actual review](docs/validation/regions-2026-12-01/results.md). Seventeen implementations reviewed and merged; sixteen published; eight remain toward25. Next: Procedural Dungeon Builder. Exported players remain excluded.


## Procedural Dungeon Builder

Project18 adds seeded room connections, cellular cave generation and stateful key–lock progression. Browser route `/projects/procedural-dungeon-builder/`; see [the model and boundaries](docs/PROCEDURAL-DUNGEON.md) and [planned video brief](docs/video-briefs/procedural-dungeon-builder.md). Native scene: `unity/Assets/Scenes/ProceduralDungeonLab.unity`, opened through Tools → Engineering Lab → Open Procedural Dungeon Builder. Actual saved-scene validation,247,420C#model assertions,27compiled parity cases and41EditorPlay assertions at900×650/1920×1080 pass. All three native tasks, direct pointer/keyboard controls and Dungeon→Spring→Dungeon switching reviewed.158repository Node tests and production static/typechecked build pass. See [actual evidence](docs/validation/dungeon-2026-12-01/results.md). Eighteen implementations have individual review scopes; sixteen are published. Seven remain toward25. Next: Wave Function Collapse Lab. Exported-player checks remain excluded.


## Wave Function Collapse Lab

Project19 assembles modular interiors, village roads and categorical mosaics with manual domain propagation, seeded choices and editable hard pins. Browser `/projects/wave-function-collapse/`; saved scene `unity/Assets/Scenes/WaveCollapseLab.unity`, opened through Tools → Engineering Lab → Open Wave Function Collapse. Native tasks survey required room ends, drive a courier one road cell at a time and inspect two material face classes. Local seam compatibility and global access/coverage stay separate.

Actual168Node tests,446717C#model assertions,36compiled parity cases, saved-scene validation and39EditorPlay assertions at900×650/1920×1080pass. Physical tasks, pointer/keyboard pins, compact visuals, desktop review and WFC→Spring→WFCswitching reviewed. Production static/TypeScript build passes. Website also adds three lightweight practical learning paths. See [implementation](docs/WAVE-FUNCTION-COLLAPSE.md) and [actual evidence](docs/validation/wfc-2026-12-01/results.md). Nineteen implementations have individual review scopes; nineteen merged and eighteen published after the approved18-project release and PR15merge. Coordinate Space Lab is the next implementation; six remain toward25. Exported-player checks excluded.


## Coordinate Space Lab

Project 20 covers crane tool placement, affine modular socket docking and normalized camera-relative movement. Browser route: `/projects/coordinate-space-lab/`; saved scene: `unity/Assets/Scenes/CoordinateSpaceLab.unity`, opened through Tools → Engineering Lab → Open Coordinate Space. Native actions are manual: crane I → R → F → Space; docking R → F → Space; courier R then three directional commands and Space. Pointer handles, meaningful failures, retry and same-task correct-rule references are included.

Actual **178 Node tests, 1,208 compiled C# assertions, 28 compiled parity cases and 378 actual Unity Transform comparisons pass**. Saved-scene validation and final **42 Play checks at 900 × 650 and 1920 × 1080** pass. Physical controls, compact/desktop review and Coordinate → Spring → Coordinate scene switching were reviewed. Final production static/TypeScript build passes. The same branch also makes landing prediction selection and its next action explicit. See [implementation and limits](docs/COORDINATE-SPACE.md) and [actual evidence](docs/validation/coordinate-space-2026-12-01/results.md). **20 reviewed, 19 merged, 18 live; five remain toward 25.** Next: Quaternion Rotation Lab. No exported-player validation or publication is implied.


## Quaternion Rotation Lab — December 1

Project21 compares rate-limited turret tracking, local/world craft banking and authored camera orientation handoff. Browser route `/projects/quaternion-rotation-lab/`; saved native scene `unity/Assets/Scenes/QuaternionLab.unity`, opened through Tools → Engineering Lab → Open Quaternion Rotation. R applies, F exercises one turn increment/gate/sample, and Space checks the completed task. Start paused, tune deliberately and use the repeatable failures.

Actual **188 Node tests,1,259 compiled C# assertions,77 compiled parity cases and1,200 Unity Quaternion comparisons pass**. Saved-scene validation and **36 Play checks at1920×1080 and900×650** pass. Physical controls, compact failure/repair, scene switching and browser1280/768/390widths were reviewed. The initial180° oracle ambiguity and its narrowly scoped correction are recorded in [actual acceptance](docs/validation/quaternion-2026-12-01/results.md); see [implementation/limits](docs/QUATERNION-ROTATION.md). **21 reviewed,20 merged,20 live.** Quaternion remains a review change; no merge/publication is implied. Next: Inverse Kinematics Lab.


## Native Unity quality reset — December 3

Every existing and future native scene needs distinct practical settings, direct interaction and purposeful Unity features. See [the22-scene ledger](docs/NATIVE-QUALITY-RESET.md). The first replacement is [IK Spatial Studio](docs/IK-NATIVE.md): character reach, queried ramp contact and a constrained assembly arm. Open **Tools → Engineering Lab → Open IK Practice Scene**, then Play. The shared selector enters the3D scene; Analysis retains the planar workbench.

Actual240 Transform checks,57 Editor Play checks at900×650/1920×1080, saved references/materials, physical controls and scene-switch round trips are recorded in [the native review](validation/ik-native-polish-2026-12-03/results.md). The original articulated art and compact controls are ready for owner review; aesthetic approval and the other21 retrofits remain open. No website release or exported-player check is implied.

Native camera/task revision for the newest ten scenes: [clarity and review guide](docs/NATIVE-CLARITY-TEN.md), including visible camera controls, Full HD sizing and validation limits.


### Native spatial experiments in review

[Mesh Simplification Workshop and Voronoi & Delaunay Field Station](docs/NATIVE-SPATIAL-CRAFT.md) add six practical Unity tasks across two saved scenes. Open them under `unity/Assets/Scenes/`; use Engineering Lab → Spatial Craft for generation and Editor checks. These candidates are native-only and do not add public website lessons. See the guide and `validation/native-mesh-voronoi/results.md` for actual validation and limits.
