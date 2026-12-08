# Behavior Tree Debugger

Review route: /review/behavior-tree-debugger/ . Native saved scene: Assets/Scenes/BehaviorTreeLab.unity . Not in the published catalog yet.

Three distinct jobs demonstrate reactive priority selection, a sequence with changing prerequisites, and a bounded retry decorator. The original JS/C# interpreters use Success, Failure and Running; an abandoned running leaf is marked Aborted and its progress is cleared. An unvisited composite loses stale memory. Completed effects are not rolled back. Rescue/repair terminal results are latched until an explicit reset. Patrol remains continuous.

Reactive starts from child zero; memory resumes the child that returned Running. Here, a sequence restarts after child Failure: the phrase memory sequence refers to remembering the Running child, not a library-specific SequenceWithMemory that may also resume failures. Conditions must be kept distinct from actions with side effects. Repeated AcquireKit/IsolatePower operations are idempotent in this fixture. Real tasks need deliberate cancellation/ownership and their own guards.

Reference: same world events, confirmation/treatment/fault settings and decision clock; reactive composites and three maximum repair attempts. A fault count greater than the reference budget can defeat both. Run presents two decision ticks per wall-clock second. This is discrete stepping, not frame timing or a performance benchmark.

The calibration retry uses two ticks per attempt and yields between failed attempts. There is no backoff, real hardware operation, networking, NavMesh or asynchronous task scheduler. Native actors use Transform fixtures and viewport-normalized Collider ray picking; props are staged independently of route coordinates. No third-party behavior-tree package is included or copied.

Read further: [official fallback semantics](https://behaviortree.dev/docs/nodes-library/FallbackNode/), [sequence variants](https://behaviortree.dev/docs/nodes-library/SequenceNode/), [decorators](https://behaviortree.dev/docs/nodes-library/DecoratorNode/). These are conceptual references, not claims that this teaching interpreter matches a particular framework's reset/retry scheduling.

## Open and repeat

Browser: `npm run dev`, then `/review/behavior-tree-debugger/`. This deliberately stays out of the public catalog until release review.

Unity: open `Assets/Scenes/BehaviorTreeLab.unity` and enter Play. It starts held. Buttons or keys: Space steps, P runs/pauses, R resets; 1/2/3 select jobs. Click the sensor or kit locker in the scene; equivalent named controls are in the inspector. Changes to policy/tunables reset both trials so comparisons share initial conditions. The inspector scrolls independently. All labs switches saved scenes.

- Alarm: Try failure → Step once → click sensor → Step four times. Inspect the reference tree to see patrol cancellation.
- Kit: Try failure → Step twice → click kit locker → Step eight times. Orange reaches a guarded failure; mint reacquires the kit and completes.
- Calibration: Try failure → Step six times. One attempt fails; reference succeeds on attempt3. Repair policy resets to three attempts; Run completes both.

Scene props are original primitive teaching art. Route progress is staged at0.8world units per model position unit to keep actors visible beside stations. These are decision fixtures, not navigation or healthcare/hardware simulations. Calibration uses two fixed faults in native controls; the browser also exposes0–5 faults.

Validation evidence: [December8 record](../validation/behavior-tree-2026-12-08/README.md). No exported player, WebGL build, gameplay footage or performance benchmark is claimed.
