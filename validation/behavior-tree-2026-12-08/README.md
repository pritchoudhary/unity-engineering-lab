# Behavior Tree Debugger — December8 review evidence

Source: feature branch feat/behavior-tree-debugger, based on merged product main c9f2b809. Review route only;25 public lessons remain unchanged.

## Automated checks actually run

- `npm test`:263 pass,0 failed,0 skipped. The native parity test compiles the original C# interpreter with installed Unity Mono:37 model assertions and648 JS/C# state snapshots across3jobs×2policies×3fault-counts×3retry-budgets×12ticks.
- `npm run typecheck`: passed.
- `npm run build`: passed, including the noindex review route.
- Actual Unity6000.5.2f1 Editor:37 model checks,108 saved renderers with references/materials,21 Play checks. [Sanitized verdicts](editor-verdicts.txt) and [validated source hashes](source-sha256.txt). The review bridge invoked normal Editor methods after import and was removed; it is not shipped.

## Physical browser checks

Production static preview on127.0.0.1:3294. Prepare failure + prescribed events:

| Job | Your result | Reference result |
|---|---|---|
| Alarm: Step1, sensor, Step4 | No alarm, patrol continues | Alarm,1 aborted patrol |
| Kit: Step2, remove kit, Step8 | No treatment,1 blocked attempt | Treatment complete,1 abort |
| Calibration: Step6, budget1/faults2 | Failure after1 attempt | Success after3 attempts |

Restore policy + Run completed calibration for both. Final390×844 inspection: document width390, no horizontal overflow, both captions14px. Captured console warnings/errors: none. [Mobile screenshot](browser-mobile.png). These are browser results, not Unity builds.

## Physical Unity Editor review

Same three recipes exercised with buttons, Space and clicked3D sensor/kit locker. Observed orange patrol continuing while mint raises alarm; kitless orange treatment blocked while mint reacquires kit; one-attempt calibration failure versus successful3-attempt reference. Repair policy + Run completed at tick6 with3 attempts. Step buttons advanced exactly one tick. Three tabs changed visible props and reset clock; runtime Alllabs switched BehaviorTree→Rope→BehaviorTree and returned held at tick0. Compact inspector scrolled independently. No overlap observed at1920×1080 or900×650 atScale1; smaller or portrait native views are not certified. Idle trace contrast subsequently increased and final actual Editor/Play checks rerun.

[Desktop final screenshot](unity-desktop.png). [Compact review screenshot](unity-compact.png) predates only the idle-text contrast increase; all layout/interaction code is identical.

The historical review-project log contains earlier unrelated Animation-module errors; these predate this test window. Latest BehaviorTree generation→model→saved-scene→Play verdicts completed without an error in that window. Switching to existing Rope emits its known disabled-Audio-module warning; this experiment does not add audio.

No exported player or WebGL check, filmed demonstration or performance measurement. New project remains unmerged/unpublished. Task preview stopped after QA.
