# Operations trio — actual December 8 validation

Three distinct original systems, each with three practical applications: GOAP Planner, Reservation Scheduler and Task Allocation Lab. Shared presentation/test infrastructure does not make their models interchangeable. Review routes are `/review/goap-planner/`, `/review/reservation-scheduler/`, `/review/task-allocation-lab/`. Public catalog remains 25 lessons; these source additions are not a deployed website release.

## Automated checks

- Full Node suite: **285 passed, 0 failed/skipped**, including the installed Unity Mono C# test. New trio adds 11 test cases to the 274-test integrated base.
- Exact C#/JavaScript parity: **2,148 solver cases** (1,440 GOAP state/cost/policy combinations, 168 reservation rule/delay/policy combinations, 540 allocation penalty/blocked-route/policy combinations). Independent six-permutation oracle and boundary/conflict/infeasibility assertions complement parity; matching implementations alone would not establish correctness.
- Actual Unity 6000.5.2f1 generated and saved all three original scenes, imported/compiled and passed **114 model checks**, **675 saved scene/reference/material checks** across 525 renderers, and **47 Play assertions** (GOAP 18, Reservation 15, Allocation 14). Latest repair fixture is checked explicitly: 37/7 greedy vs 29/5 global at penalty 4.
- `native-results.txt` contains the final actual Editor verdicts and measured 120-frame ProfilerRecorder samples per scene. MainThread/GCAllocatedInFrame counters were valid, scoped to the whole Editor: Allocation mean 1.9372ms / 22,231bytes; GOAP 0.7741ms / 22,362bytes; Reservation 0.7744ms / 20,949bytes. These are observed review-session means, not isolated solver costs, guaranteed frame rates or player benchmarks.
- `source-hashes.json` records exact source/scene/material agreement with the actual checked Editor project. Task-only automatic test bridge/probe removed after acceptance; no probe ships in the source scenes.

## Physical native review

Entered the saved scenes in Play, used tabs/1–3, buttons and keyboard stepping/reset/stress, optional diagnostics, direct Collider selection and the runtime all-labs menu. Navigation exercised Allocation → GOAP → Reservation → GOAP; all 30 menu entries fit. GOAP rejected a removed prerequisite and completed after explicit replanning; clicking the battery cell station changed actual inventory and remaining plan. Allocation worker-then-task picking blocked Worker3 → Task1 and both specialist solvers reported infeasibility. Penalty slider 4→0 changed repair mapping/objective; Run rehearsed route motion and Reset stopped it. Reservation Step console advanced the clock; dock Repair console restored checked policy, delay stress altered waiting, and all three practical settings were viewed.

Reviewed actual Game views at 1920×1080 and 900×650, Scale1. Caught and fixed pale-object text contrast, compact tag crowding and waiting actors stacked at one position. Final compact Allocation tags are abbreviated W/T; GOAP uses numbered stations with a plain legend; both retain 16px actual-pixel text. Panels reserve space for evidence/controls, diagnostics scroll and playback is deliberate. This is physical review of named slices, not exhaustive all-parameter visual certification or Pritish’s aesthetic acceptance. The older native quality-reset backlog remains.

Final visual stills: `goap-native-final.png`, `goap-native-compact.png`, `allocation-native-compact.png`, `allocation-native-skills.png`, `allocation-native-impossible.png`, `reservation-native-bridge.png`, `reservation-native-dock.png`. Other named stills document earlier reviewed slices before the final contrast/context/tag changes; they are not the final appearance baseline. Native stills are not recorded video footage.

## Browser review

Actual production static build served only locally at port3296. Physically exercised all nine applications: failure/repair, GOAP guarded execution/replan, reservation Step and allocation impossible route selection. Expected comparisons: crafting 10vs6, battery12vs4, rescue10vs6; conflicts6/3/2vs0; courier6vs4; repairs37/7vs29/5; specialist incompletevs18, then both infeasible under the blocked scarce route. `browser-results.json` preserves actual rendered evidence; the final urgent-repair entry supersedes the earlier uninformative 28vs28 fixture that was corrected during review.

Allocation rehearsal now moves colored worker markers along the chosen Manhattan routes, rather than only changing a counter. Physically stepped and ran/paused this browser playback; the assignment itself remains fixed. Browser marker motion is an authored illustration, not a navigation or native-motion equivalence test.

At390px: all three lessons had document width390, no horizontal overflow; captions remain14px HTML. Mobile stills reviewed (`goap-mobile.png`, `reservation-mobile.png`, `allocation-mobile.png`); the first two precede final wording/axis-label clarifications. No captured browser console warnings/errors in final review. Temporary viewport overrides reset.

## Limits and next actions

Exported-player/WebGL validation remains excluded by user instruction. No social footage recorded and no YouTube/LinkedIn upload. Browser routes are noindex review pages and separate JavaScript implementations. Source merge does not change the 25-lesson deployed gallery or Portfoliobox wrappers. Stop the temporary preview after checks. Further native art/interaction refinement stays visible in the quality backlog.

Final presentation follow-up imported/compiled in the actual Editor: specialist Inspector explicitly lists hard skill eligibility, and greedy completion is labeled separately from the reference’s legal matching count. The final skills still records that state. No solver changes followed the passing model/Play run.

Final TypeScript and production static build passed. Verified all30 registered scenes exist and match enabled build-settings GUIDs. Final specialist browser text/mobile width390 reviewed without captured console warnings/errors; `allocation-mobile-final.png` includes explicit hard-skill rules. Local preview3296 and Unity Play stopped after checks.
