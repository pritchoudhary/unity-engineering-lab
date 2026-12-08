# Behavior Tree Debugger — planned faceless explanation

Viewer question: Why did my agent keep doing its old task when something more important happened?

One idea: A tree decides which task gets a turn. Whether it starts checking from the beginning or remembers its running child changes what can interrupt it. A checklist analogy helps with ordering but does not model concurrent work or undo completed side effects.

Hook: Let a guard patrol, activate a sensor, and compare a still-patrolling memory selector with a reactive guard answering the alarm. Show the node visit trace only after the visible problem.

Applications and reproducible input:
1. Warehouse alarm: Prepare failure; Step once; activate sensor; Step four times. Same confirmation1tick; only composite policy differs. Reference raises alarm, the long-running memory patrol does not. Clear sensor to inspect cancellation.
2. Medical handoff: Prepare failure; Step twice; remove kit; Step eight times. Reference returns for a kit and treats; cached sequence reaches a guarded failure. Leaf safety checks remain active in both. Treatment1–4ticks changes the interruption window.
3. Calibration: Prepare failure; Step six times. Two deterministic calibration failures, two ticks per attempt. One-attempt budget stops; fixed three-attempt reference succeeds. Restore policy and replay. Five seeded failures defeats the reference too; no universal success claim.

Controlled comparison: identical events and clocks; reference rechecks composites every tick, with fixed3repair attempts. Other tunables match. Decision ticks are not measured seconds. Native actors map route progress to staged Transform positions at0.8world units per model position unit, staying clear of props; no NavMesh or asynchronous jobs.

Failure case: A parent cannot guarantee an unsafe action is prevented. Show leaf guards blocking treatment without a kit and calibration with live power. A retry budget prevents one root run from retrying forever; explicit Reset starts another run.

Viewer challenge: respond to an alarm without abandoning a brief false-positive check; recover a kit during treatment; find the smallest retry budget for two repeatable faults.

Planned recording: screen captures of three saved Unity stages; browser trace close-ups; one simple branch/cancellation diagram. Optional voice-over follows action → consequence → node explanation. No face camera. No narration provider, upload cadence or social publishing assumed.

Capture status: no footage recorded. Still/validation evidence belongs in validation/behavior-tree-2026-12-08; record actual paths only after capture. Browser and actual Unity Editor evidence remain separate. Exported players are excluded.

Original implementation and original primitive scene artwork. Semantic reading: BehaviorTree.CPP official fallback, sequence and decorator documentation. This bounded interpreter does not claim API or scheduling compatibility with that library; its retry yields between failed attempts, its rescue/repair root result is latched until reset, and its local blackboard is not a general shared-knowledge store.
