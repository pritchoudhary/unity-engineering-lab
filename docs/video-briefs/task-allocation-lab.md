# Task Allocation Lab — faceless video brief

Status: planned shots only. No video/GIF footage has been recorded for this project. Native stills are in `validation/operations-2026-12-08/`; browser screenshots are separate JavaScript demonstrations. No export, upload or publication.

Viewer question: **Which worker should take which job?** Assumes basic game development, not the solver’s terminology.

Visual hook: A locally cheap assignment strands the only remaining specialist, while a global matching serves everyone.

Plain-language explanation: Assign three workers to three tasks once each. You control greedy/global policy, hard route availability and repair lateness penalty. The solver compares complete matchings. A useful result serves all tasks legally; incomplete greedy lines are explicitly not success.

Analogy: allocating preparations, rooms or jobs before acting. Its limit: these are small authored deterministic worlds, not production logistics or emergency planning.

## Applications and controlled comparison

| Application | Practical job | Controlled evidence |
|---|---|---|
| Courier dispatch | Minimize the team’s total Manhattan delivery travel | Greedy costs 6; complete global reference costs 4 |
| Urgent repairs | Minimize travel plus weighted positive late completion | Penalty 4: greedy objective 37 / lateness 7; global 29 / lateness 5 |
| Specialist harvesting | Preserve scarce skill eligibility so the last worker is not stranded | Greedy is incomplete; reference finds objective 18 with 2 legal matchings. Close Worker 3→Task 1: both report no complete matching |

Reproducible shot sequence: Courier 6 versus 4; repairs at penalty 4 show 37/7 versus 29/5. Change only penalty to 0, then specialist policy repair and blocked Worker 3→Task 1. Show lines, labels and complete/incomplete status before rehearsal.

Failure/recovery: Prepare failure for all three jobs; compare complete mappings and evidence. Repair the specialist case, click Worker 3 then Task 1 in native (or select that route in browser) to make the matrix impossible. Restore it. In repairs, compare penalty 4 with 0: reference objective changes 29→9 and total lateness 5→7; its mapping changes too. Reset/Step/Run remain deliberate. Native Inspector exposes the penalty only for repairs; it is disabled elsewhere.

Viewer challenge: Can you explain why choosing the nearest task for the first worker makes the whole team worse off?

## Screen and narration plan

1. Show the practical job and ask the viewer to predict the result. Keep the screen paused.
2. Show the same inputs under each named policy and call out the measurable trade-off in one short sentence.
3. Change one rule; step, pause and inspect the consequence. Use a simple diagram for the constraint that changed.
4. Transfer to the other two applications, explaining their different inputs and constraints.
5. Show the failure and recovery, state the limits, then pose the viewer challenge.

Use large labels/cursor highlights, screen recordings and diagrams; optional voice-over, no face camera. A muted version must remain understandable. Narration method and upload cadence remain undecided; plan for the post-April review. Record exact capture paths and commit only after footage exists.

Scope/attribution: original lab models, props and materials. No external art/music required. Do not capture credentials, private editor panels or unrelated work. Limits: Use for very small simultaneous dispatch or skill assignment. Avoid six-permutation enumeration for large teams, arbitrary pathfinding/obstacles, multi-job scheduling, shared-stock arbitration, fairness or hard-deadline guarantees. A scalar score never proves zero lateness. Actual native picking uses Colliders; routes are fixed Manhattan fixtures and workers use Transforms, not navigation agents.

Validation identity: Unity 6000.5.2f1 Editor and separate local production browser build, evidence under `validation/operations-2026-12-08/`. Source hashes there identify checked assets; no native recording is claimed from browser evidence.
