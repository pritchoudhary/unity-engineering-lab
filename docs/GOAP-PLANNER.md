# GOAP Planner

Source milestone 54 from the existing 100-project backlog. Browser review route: `/review/goap-planner/`; saved Unity scene: `unity/Assets/Scenes/GoapLab.unity`. It is separate from the 25 published lessons and is not a Unity WebGL build.

## The practical job

Choose legal actions to satisfy a goal, and compare a short plan with a cheaper plan. You control direct-action effort, manual workstations, execution and removal of a prerequisite; the solver searches complete state paths.

| Application | Job and constraint | Repeatable evidence |
|---|---|---|
| Workshop crafting | Build a cargo crate with gathered timber and a saw, or buy it ready | Direct-buy effort 10: fewest-actions plan costs 10 in 1 action; least-effort costs 6 in 4 actions |
| Battery resupply | Collect/charge/install an empty battery or purchase one charged, then launch | Effort 10: fewest-actions costs 12 in 3 actions; least-effort costs 4 in 4 actions |
| Rescue preparation | Clear a route, acquire a kit and secure a casualty before road evacuation, or use air transport | Effort 10: direct air route costs 10; prepared road route costs 6 |

## Method and reference

Uniform-cost search over 16 bitmask states with positive authored effort is the fixed reference. The failure policy is breadth-first search minimizing action count. Actions have prerequisites, added effects and consumed effects. Identical rules and initial state feed both policies. Report cost, action count, expanded states, goal completion and rejected execution attempts. Costs are authored effort units, not milliseconds. After replanning, cost is the remaining planned effort.

## Try, break, recover

Prepare failure and compare cost. Repair; execute two actions; remove the next prerequisite, then execute once. Both stale plans reject that action. Replan from current state and execute to completion. Repeat all three jobs. Change direct effort from 10 to 2; predict when the direct route becomes economical. A stress action before collecting anything may change no state; apply it after two steps.

Challenge: Can you make the one-action crate purchase also be the cheapest plan?

## Unity operation

Open the saved scene in Unity 6000.5.2f1 and enter Play. Everything starts held; choose an application with tabs or 1/2/3. Space steps, R resets, F applies stress, I shows optional diagnostics, M opens all labs (arrows/Enter navigate). GOAP E replans; the other labs use P to run/pause at two model slots per second. World consoles offer Step/Stress/Repair. GOAP station Colliders apply actions with prerequisite checks. Allocation lets you click worker then task to toggle its route. Focus loss pauses rehearsal; selecting a scene or case does not auto-run.

Original scene props/materials, Camera framing, Transform staging, Collider raycasts and LineRenderers are used. Runtime text draws at actual pixel sizes, without a scaled GUI matrix. Compact GOAP stations use numbered tags with an explicit legend; advanced information scrolls on request. Saved assets can be recreated through Engineering Lab → Operations → Create three saved labs (this overwrites those authored sample scenes; save personal edits separately). Model/saved/Play checks are available in the same menu.

## Use and avoid

Use for small, discrete crafting or preparation chains. Avoid treating this bounded planner as a production inventory, perception, reservation, pathfinding or async action framework. Native workers are staged Transforms, not NavMesh agents. Rescue is an authored game scenario, not emergency guidance.

## Validation and remaining scope

See [actual December 8 evidence](../validation/operations-2026-12-08/README.md). Models, saved references, actual Editor Play, physical controls, desktop/compact text/layout slices and runtime switching were checked. These are bounded teaching implementations; broad aesthetic acceptance of every older scene remains separate carryover. Exported-player/WebGL checks are excluded by user instruction. No publication or social footage is claimed.
