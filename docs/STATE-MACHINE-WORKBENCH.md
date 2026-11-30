# Finite-State Machine Workbench — project 12

An explicit event/timer controller supports three distinct jobs:

1. **Warehouse watch:** Patrol → Alert after a sighting; a confirmation timer leads to Chase. Losing sight before confirmation returns to Patrol; losing it during Chase creates Search, which expires or ends on reaching the last position. This separates a brief sighting from a sustained threat.
2. **Loading-bay interlock:** Closed → Opening → Open → Closing. A latched obstruction rejects closure and reverses an existing close. Clearing the sensor permits a new request; clearing it alone does not resume motion.
3. **Pulse launcher:** Ready → Charging → Cooldown. Releasing before the minimum charge rejects the shot; releasing at/after the boundary fires once. Interrupt cancels into cooldown. A trigger press during cooldown cannot queue a second shot.

Every input has a timestamp, previous/next state and reason. The tunable timing policy spans 0.25–4 seconds; named quick/reference/deliberate presets change one variable. The fixed reference always uses 1.5 seconds with identical input order. Guard confirmation/search and ability charge/cooldown deliberately share one timing control to keep the first lesson small; do not imply these durations must be coupled in production.

## Try it

Browser: choose a scenario, send inputs and explicitly advance time. Load the repeatable stress sequence and compare 0.5 versus 3 seconds. Inspect earlier input checkpoints; a new input replaces the later branch. Changing timing replays the retained inputs under the new policy. No autoplay, background timer or motion is needed.

Native source: open `Assets/Scenes/StateMachineLab.unity` through **Tools → Engineering Lab → Open State Machine Workbench**. The source prepares three different primitive stages and manual controls, event evidence and a fixed reference. Timing edits reset native inputs; the stress comparison replays a fixed recipe. Native parity is model-level, not identical browser UI behavior.

The corresponding Editor menu includes pure-model and scripted Play checks. The scene is source-authored and has **not yet been imported or visually accepted in Unity**. The native presentation is an initial workbench, still pending the user's polished-playable-scenario standard, direct scene interactions and goal/failure/retry review. Do not count it as a finished native mission.

## What this teaches and when to avoid it

Use explicit state machines for a small set of mutually exclusive phases, legal actions and lifecycle guards. Use utility decisions for competing graded needs, behavior trees for structured task execution, or hierarchical orchestration for concurrent/nested behavior. The watch does not navigate or perform visibility queries; its inputs represent already-observed events. The door is a discrete lifecycle illustration, not a physical model or safety controller. Charging is an input policy, not an animation/energy simulation.

Timers transition at their exact threshold and preserve elapsed remainder. Inputs at the same timestamp keep their arrival order. One external input makes at most one transition. Rejected inputs do not reset state age. No implicit queued trigger, hidden observation or automatic restart is allowed.

## Validation

See `validation/state-machine-2026-11-30/results.md`. Current evidence: 97 Node tests, 17 compiled C# model checks, 15 C#/JavaScript stress-case comparisons, production static build with type checking, direct native source compilation, and actual browser control review at a narrow viewport. Actual Unity import/Play, native visual/physical checks and player/WebGL exports remain open.

Reproduce compiled C# cases using the installed Unity Mono compiler and runner:

```sh
UNITY_SCRIPTING=/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" "$UNITY_SCRIPTING/MonoBleedingEdge/lib/mono/4.5/csc.exe" -nologo -out:/tmp/state-machine-check.exe unity/Assets/StateMachines/StateMachineModel.cs unity/Assets/StateMachines/StateMachineChecks.cs scripts/state-machine-check.cs
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" /tmp/state-machine-check.exe
```

The stdout JSON should match `tests/fixtures/state-machine-csharp.json`. The stderr marker reports the executed check count. Never replace actual native Play/export evidence with this console executable.
