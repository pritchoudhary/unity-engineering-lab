# FSM native implementation and Editor validation — November 30, 2026

## Implemented

Replaced the initial primitive workbench shell with three intentionally different native stages and explicit player challenges. Shared custom controls, readable state/objective feedback, direct object input, pause/manual time, retry, named timing presets, fixed reference, event evidence and a dedicated scrollable scene selector are implemented. No scene starts running or auto-cycles. Material rendering uses the existing original Studio shader; no new external assets.

- Warehouse watch: click the beacon / E to reveal and hide observations. Reject a brief sighting, confirm a sustained one, lose sight and finish the search.
- Door interlock: open, begin closing, click cargo / E to obstruct, wait for reversal, clear and close. Obstructed requests are rejected. Missing the intervention fails the challenge.
- Pulse range: hold the core / F while the explicit clock runs, release a charged shot, recover, then interrupt a second charge / X and recover without another shot. An early release fails; Retry restores a clean attempt.

These are bounded lessons in event policy. Watch input is a staged observation, not a visibility/NavMesh query. Door motion is illustrative, not safety control or collider-clearance proof. The pulse marker is firing evidence, not a ballistics simulation. Timer controls are deliberately coupled within each lesson for a single-variable comparison.

## Actual executed validation

Unity Editor 6000.5.2f1 / macOS / Metal:

- Saved scene imported; exactly one FSM controller and no missing saved scripts.
- **80 native model checks pass.** Boundary audit found timers could fire up to 1 ns early because of an epsilon; removed that tolerance in both C# and JavaScript. Existing17 model checks retained and expanded.
- **26 final scenario checks pass**, including all three completions, failures/retry, tuning reset, fixed reference, stress sequences, active-camera isolation, and menu pause/no-auto-resume. Menu reports actual Game render dimensions **1920×1080**.
- **98 Node tests pass**, including compiled C# parity for15 stress cases. Production static build/typecheck passes.
- Direct native runtime/Editor assembly compilation passes with existing installed-reference CS1701 warning. Actual Unity build reports five warnings (runtime model serialization annotations, including existing Pathfinding warnings); this is not a clean-warning claim.

Actual physical CUA review at the fixed900×650 Game preset (2× display magnification):

| Check | Observed outcome |
| --- | --- |
| Beacon pointer + E | Brief0.25s sighting cancelled; sustained sighting confirmed; E hides it; search finishes and challenge verifies at4.25s. |
| Guard failure/retry | Holding the first sighting to2s fails with a reason. Retry restores start. |
| Door pointer + E | Clicking cargo during closure reverses it; blocked close is rejected; E clears sensor; final closure verifies at6.25s. |
| Mouse hold | After starting the clock and confirming RUNNING, holding the core about1.9s then releasing fires one pulse. |
| Space / X | Space pauses (observed16.94s); X interrupts the next charge. Manual time finishes recovery and verifies the challenge. |
| Paused-time behavior | Manual increments work without starting animation; repeat screenshot/read preserves time while paused. |
| Native selector | FSM → SpringLab → FSM roundtrip opens actual scene windows; return resets to Patrol at0s, paused, without old stage props. |
| Narrow controls | Objectives wrap; lower controls/evidence accessible by scroll. Scene selector has a dedicated view after an early review found it buried beneath controls. |

All three final stages were visually reviewed at FullHD1920×1080; no pink/missing stage rendering or overlapping object callouts observed. Initial callout placement obscured the direct-input beacon, so it was moved above the object and physically retested. Existing compact completion stills precede the selector-only/disabled-control polish; final desktop stills and final-compact-selector show that correction. The launcher initially failed a hold attempted while the clock had remained paused; retry explicitly verified RUNNING before the successful hold. No successful hold was inferred from that failed attempt.

## Native exported player — built, execution not yet validated

Targeted FSM-only macOS development player built successfully: **0 build errors,5 warnings**,279548519bytes in the final recorded build. See macos-build-result.json. This does not validate a combined12-scene exported player or WebGL.

The opt-in harness can run80 model and28 controller assertions and capture all three stages. It runs only with `-fsm-validation-output <absolute directory>` or by clicking the validation-only player's **Run native validation** button. The default output is Builds/FsmReview/evidence beside the app. Ordinary builds exclude this harness.

Actual CLI launch aborted before Unity log output; macOS diagnostic shows SIGABRT in application registration (_RegisterApplication/GetCurrentProcess), before application-level evidence. The native-control app launch timed out and produced no result JSON or player screenshots. A manual launch was requested; do not report the expected28 player assertions as executed. No security protection was disabled. The raw system diagnostic and full licensing logs are not committed.

## Evidence and follow-up

All PNGs here are actual Editor screenshots, not exported-player frames or video. Source identities are in source-hashes.json; relevant sanitized markers in native-markers.txt. Native player output, WebGL execution, performance profiling, exhaustive accessibility and user aesthetic approval remain separate gates. No website publication, merge, footage or temporary preview server in this milestone. Editor was left in Edit mode before export.

## User resolution

After the launch failure, Pritish explicitly instructed: “skip exported player check always.. just make sure Unity runs without issues”. Exported-player testing is therefore excluded for future projects. The temporary validation-only exporter/harness source was removed before commit; the local built artifact and retained build result are historical evidence only. No player test succeeded and none is required under the new scope. FSM's native acceptance is the completed Unity Editor import/model/Play/physical/visual/scene-switch review above. Aesthetic feedback remains welcome; this does not claim universal hardware performance.
