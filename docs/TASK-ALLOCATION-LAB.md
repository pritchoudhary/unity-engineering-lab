# Task Allocation Lab

Source milestone 60 from the existing 100-project backlog. Browser review route: `/review/task-allocation-lab/`; saved Unity scene: `unity/Assets/Scenes/TaskAllocationLab.unity`. It is separate from the 25 published lessons and is not a Unity WebGL build.

## The practical job

Assign three workers to three tasks once each. You control greedy/global policy, hard route availability and repair lateness penalty. The solver compares complete matchings. A useful result serves all tasks legally; incomplete greedy lines are explicitly not success.

| Application | Job and constraint | Repeatable evidence |
|---|---|---|
| Courier dispatch | Minimize the team’s total Manhattan delivery travel | Greedy costs 6; complete global reference costs 4 |
| Urgent repairs | Minimize travel plus weighted positive late completion | Penalty 4: greedy objective 37 / lateness 7; global 29 / lateness 5 |
| Specialist harvesting | Preserve scarce skill eligibility so the last worker is not stranded | Greedy is incomplete; reference finds objective 18 with 2 legal matchings. Close Worker 3→Task 1: both report no complete matching |

## Method and reference

The fixed reference enumerates all six permutations under hard skill and route eligibility. The failure policy greedily chooses each worker’s cheapest remaining legal task in fixed row order. Cost is Manhattan travel plus penalty × positive lateness for the repair job. Lateness includes authored service duration against authored deadlines; scores are model units. Feasible-matchings count in the reference is all legal complete permutations; greedy reports 0/1 complete outcome, not the total solution count. Native route motion and browser moving markers only rehearse the selected matching.

## Try, break, recover

Prepare failure for all three jobs; compare complete mappings and evidence. Repair the specialist case, click Worker 3 then Task 1 in native (or select that route in browser) to make the matrix impossible. Restore it. In repairs, compare penalty 4 with 0: reference objective changes 29→9 and total lateness 5→7; its mapping changes too. Reset/Step/Run remain deliberate. Native Inspector exposes the penalty only for repairs; it is disabled elsewhere.

Challenge: Can you explain why choosing the nearest task for the first worker makes the whole team worse off?

## Unity operation

Open the saved scene in Unity 6000.5.2f1 and enter Play. Everything starts held; choose an application with tabs or 1/2/3. Space steps, R resets, F applies stress, I shows optional diagnostics, M opens all labs (arrows/Enter navigate). GOAP E replans; the other labs use P to run/pause at two model slots per second. World consoles offer Step/Stress/Repair. GOAP station Colliders apply actions with prerequisite checks. Allocation lets you click worker then task to toggle its route. Focus loss pauses rehearsal; selecting a scene or case does not auto-run.

Original scene props/materials, Camera framing, Transform staging, Collider raycasts and LineRenderers are used. Runtime text draws at actual pixel sizes, without a scaled GUI matrix. Compact GOAP stations use numbered tags with an explicit legend; advanced information scrolls on request. Saved assets can be recreated through Engineering Lab → Operations → Create three saved labs (this overwrites those authored sample scenes; save personal edits separately). Model/saved/Play checks are available in the same menu.

## Use and avoid

Use for very small simultaneous dispatch or skill assignment. Avoid six-permutation enumeration for large teams, arbitrary pathfinding/obstacles, multi-job scheduling, shared-stock arbitration, fairness or hard-deadline guarantees. A scalar score never proves zero lateness. Actual native picking uses Colliders; routes are fixed Manhattan fixtures and workers use Transforms, not navigation agents.

## Validation and remaining scope

See [actual December 8 evidence](../validation/operations-2026-12-08/README.md). Models, saved references, actual Editor Play, physical controls, desktop/compact text/layout slices and runtime switching were checked. These are bounded teaching implementations; broad aesthetic acceptance of every older scene remains separate carryover. Exported-player/WebGL checks are excluded by user instruction. No publication or social footage is claimed.
