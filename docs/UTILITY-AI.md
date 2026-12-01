# Utility AI Sandbox — project 13

Three applications share one decision principle: score the eligible choices, then compare a candidate with the current choice before switching. Scores are authored preferences on a 0–1 scale, not probabilities or success guarantees. This project selects an action; its presentation does not establish tactical, scheduling or physiological simulation.

| Application | Inputs | Choices and guards | Tunable policy |
| --- | --- | --- | --- |
| Combat triage | health, incoming threat, target distance | Attack needs target distance ≤0.8 and health >0.1; Heal needs a kit and health <0.95; Retreat remains eligible. | Recovery weight scales missing-health value for Heal. |
| Maintenance dispatch | damage urgency, haul backlog, fatigue | Repair needs a part and damage >0.02; Haul needs backlog >0.02; Rest remains eligible. | Repair weight scales damage urgency. |
| Expedition needs | thirst, hunger, weather exposure | Drink needs water and thirst >0.02; Forage needs exposure <0.9; Shelter remains eligible. | Hydration weight scales thirst urgency. |

All inputs are normalized 0–1. The resource control represents availability: values ≥0.5 mean a kit, part or water is available. It does not track inventory consumption. Policy weights span 0.5–2; switch margin spans 0–0.5.

## Make a fair comparison

The named fixed reference uses weight **1** and switch margin **0.15**. Change one control and retain the same input sequence. A higher margin can stop near-tie flicker, but an excessive margin can delay a useful response. Eligibility always takes precedence: losing a resource must immediately disqualify the old action, regardless of margin.

The highest eligible score is `best`. If an eligible current action is within the margin of that best action, the controller retains it; otherwise it switches. Exact ties use the listed action order. A gap exactly equal to the margin retains the old action. `retained` means a lower-scoring eligible current action was kept by hysteresis; it is false when the current action already has the highest score. `gap` is best minus eligible current score, or best minus the runner-up when no eligible current exists.

The eight-frame stress sequence deliberately contains alternating near-ties, a hazard spike, a new urgent need and resource loss. Actual model results at weight 1: **7 switches with zero margin versus 4 at margin 0.15**, for each application. Initial selection does not count as a switch. This measures decision changes in the authored sequence; it is not a frame-rate or performance benchmark, and fewer switches alone does not prove better decisions.

## Open and use

Browser route: `/projects/utility-ai-sandbox/`. The browser is JavaScript, using the same scored decisions as the compiled C# model. Choose an application, set the normalized inputs and inspect eligibility, scores and decision evidence. Use its repeatable input sequence for fixed-reference comparisons.

Native scene: `unity/Assets/Scenes/UtilityLab.unity`, opened through **Tools → Engineering Lab → Open Utility AI Lab**. The native scenario controls context separately from the explicit decision action. The challenge asks for a stable response to near-ties, a necessary hazard reaction and a legal fallback when a resource disappears. Retry resets the challenge. Policy edits reset the context; editing context itself does not decide automatically.

Use this principle for a bounded set of competing priorities with inspectable scoring. Use another system for action execution, navigation, aiming, worker allocation, resource reservation or concurrent behaviors. Utility selection can feed an FSM or behavior tree; it does not replace their lifecycle management.

## Evidence and scope

- **131 compiled C# pure-model checks passed**, using the installed Unity Mono compiler/runner. They cover resource and range/exposure guards, deterministic ties, margin boundaries, hazard/resource changes, repeatability, bias isolation, bounded input corners and invalid controls.
- **216 compiled C#/JavaScript decision frames agree**: three applications × three weights × three margins × eight frames. Every row score and eligibility flag, selected/best action, retention flag and gap is compared.
- The retained fixture is `tests/fixtures/utility-csharp-parity.txt`; its C# producer is `scripts/utility-csharp-parity.cs`; `tests/utility-parity.test.mjs` checks the current browser model against that actual compiled output.
- The actual native Editor suite passed **39 scenario assertions** at desktop and compact sizes. Physical controls completed all three challenges; failure/retry, visual review and Utility → FSM → Utility switching passed. See [the review evidence](validation/utility-ai-2026-11-30/results.md).

Validation scope is browser plus Unity Editor, following the user's instruction to skip exported-player checks. Exported players are intentionally excluded rather than treated as a pending acceptance gate.

To reproduce the pure C# checks and fixture from the repository root:

```sh
UNITY_SCRIPTING=/Applications/Unity/Hub/Editor/6000.5.2f1/Unity.app/Contents/Resources/Scripting
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" "$UNITY_SCRIPTING/MonoBleedingEdge/lib/mono/4.5/csc.exe" -nologo -out:/tmp/utility-csharp-parity.exe unity/Assets/UtilityAI/UtilityModel.cs unity/Assets/UtilityAI/UtilityChecks.cs scripts/utility-csharp-parity.cs
"$UNITY_SCRIPTING/MonoBleedingEdge/bin/mono" /tmp/utility-csharp-parity.exe > /tmp/utility-csharp-parity.txt
```

The stderr marker reports 131 executed model checks. Compare stdout with `tests/fixtures/utility-csharp-parity.txt`. Running the console model does not establish saved-scene import, visual clarity or physical input mapping; those require actual Unity Editor checks.
