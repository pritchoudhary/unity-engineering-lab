# GOAP Planner — faceless video brief

Status: planned shots only. No video/GIF footage has been recorded for this project. Native stills are in `validation/operations-2026-12-08/`; browser screenshots are separate JavaScript demonstrations. No export, upload or publication.

Viewer question: **What has to happen before the goal is possible?** Assumes basic game development, not the solver’s terminology.

Visual hook: Crate purchase costs more than gathering four actions; then a missing prerequisite stops an apparently valid plan.

Plain-language explanation: Choose legal actions to satisfy a goal, and compare a short plan with a cheaper plan. You control direct-action effort, manual workstations, execution and removal of a prerequisite; the solver searches complete state paths.

Analogy: allocating preparations, rooms or jobs before acting. Its limit: these are small authored deterministic worlds, not production logistics or emergency planning.

## Applications and controlled comparison

| Application | Practical job | Controlled evidence |
|---|---|---|
| Workshop crafting | Build a cargo crate with gathered timber and a saw, or buy it ready | Direct-buy effort 10: fewest-actions plan costs 10 in 1 action; least-effort costs 6 in 4 actions |
| Battery resupply | Collect/charge/install an empty battery or purchase one charged, then launch | Effort 10: fewest-actions costs 12 in 3 actions; least-effort costs 4 in 4 actions |
| Rescue preparation | Clear a route, acquire a kit and secure a casualty before road evacuation, or use air transport | Effort 10: direct air route costs 10; prepared road route costs 6 |

Reproducible shot sequence: At direct effort 10, show the two complete plans. Repair, Step twice, F, Step (blocked), E, then Step until goal complete. Include battery consumption and road prerequisites as transfer examples.

Failure/recovery: Prepare failure and compare cost. Repair; execute two actions; remove the next prerequisite, then execute once. Both stale plans reject that action. Replan from current state and execute to completion. Repeat all three jobs. Change direct effort from 10 to 2; predict when the direct route becomes economical. A stress action before collecting anything may change no state; apply it after two steps.

Viewer challenge: Can you make the one-action crate purchase also be the cheapest plan?

## Screen and narration plan

1. Show the practical job and ask the viewer to predict the result. Keep the screen paused.
2. Show the same inputs under each named policy and call out the measurable trade-off in one short sentence.
3. Change one rule; step, pause and inspect the consequence. Use a simple diagram for the constraint that changed.
4. Transfer to the other two applications, explaining their different inputs and constraints.
5. Show the failure and recovery, state the limits, then pose the viewer challenge.

Use large labels/cursor highlights, screen recordings and diagrams; optional voice-over, no face camera. A muted version must remain understandable. Narration method and upload cadence remain undecided; plan for the post-April review. Record exact capture paths and commit only after footage exists.

Scope/attribution: original lab models, props and materials. No external art/music required. Do not capture credentials, private editor panels or unrelated work. Limits: Use for small, discrete crafting or preparation chains. Avoid treating this bounded planner as a production inventory, perception, reservation, pathfinding or async action framework. Native workers are staged Transforms, not NavMesh agents. Rescue is an authored game scenario, not emergency guidance.

Validation identity: Unity 6000.5.2f1 Editor and separate local production browser build, evidence under `validation/operations-2026-12-08/`. Source hashes there identify checked assets; no native recording is claimed from browser evidence.
