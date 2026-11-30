# State Machine Workbench milestone — November 30, 2026

Implemented three deterministic scenarios, browser controls and event evidence, C# equivalent models, saved companion scene, Editor menus and twelve-scene registry/build entries. Preserved the existing mission indices; Pathfinding remains index 10 and FSM appends at index 11. This is an implementation milestone, not a completed native release.

## Actual checks

- 97 Node tests pass, including 7 new behavioral tests and 15 compiled C#/JavaScript case comparisons in a separate parity test.
- Unity-installed Mono compiler/runner executes `StateMachineChecks.Run`: **17 model checks pass**. Covers brief/sustained sightings, timer boundary/remainder, obstruction rejection/reversal, early charge, cooldown blocking, interruption, repeatability and invalid timing.
- All runtime/Editor source, including new scripts, compiles against installed Unity assemblies via Roslyn. Existing CS1701 installed-reference unification warning remains; no compiler errors.
- Production Next.js static build and its TypeScript check pass; new route exported. The default ChatGPT bundled Node could not load the SWC native addon and could not create its fallback cache; reran successfully using the existing Node v22.17.1 installation. No dependency install or security changes were made.
- Browser actual control checks: sight → two 1-second advances gives Chase at clock 2.00 with state age 0.50; opening then blocking/closing leaves Open and reports one rejected obstruction request; early 0.25-second release rejects, later 2-second charge fires exactly once. Changing policy to 3 seconds replays the same inputs and yields 0 tuned shots versus 1 reference shot.
- Narrow actual screenshot is 538×768. Controls stack and wrap, readable labels and state feedback observed. Only this viewport was visually reviewed; no exhaustive breakpoint/accessibility or performance measurement claim.
- `browser-pulse.png` is an actual browser still. `browser-interaction.txt` retains final visible state/evidence. No video captured. Temporary localhost preview was stopped after checks.

## Pending gates

Unity Editor was not running in the current CUA inventory. The new scene is source-authored, not imported or reserialized by Unity yet. The model console executable and native assembly compilation do not prove scene rendering, physical control mapping, native scene switching, or player/WebGL execution. The new native workbench still needs polished direct scene interactions, explicit challenge/failure/retry and visual acceptance before meeting the playable-scenario standard. Browser desktop review and broader keyboard/inspection checks remain pending too.

Next: native import, model/Play menu execution, three-stage visual/control review, then Utility AI integration. Carry the Pathfinding exported-player gate forward explicitly. Source remains on a review branch; no merge or publication is authorized by “continue”.
