# Utility AI Sandbox — faceless video brief

Viewer question: Why does an AI keep changing its mind, and when should it change immediately?

Visual hook: replay the same near-tie input sequence twice. The zero-margin agent alternates jobs while the fixed-margin agent stays committed. Then remove its required resource: the committed agent must still switch. These are planned shots; no video footage exists yet.

Plain explanation: give each legal choice a preference score. A small advantage may not justify changing jobs; a missing resource makes a job illegal regardless of its score. Analogy: keeping your place in a queue unless another option is meaningfully better. Limitation: a simple switch margin does not model the time, cost or fairness of a real queue.

## Three applications

1. **Combat triage:** compare Attack, Heal and Retreat. Hold target distance fixed, change incoming threat, then remove the kit. Explain that scoring a retreat does not calculate a safe path.
2. **Maintenance dispatch:** compare Repair, Haul and Rest. Alternate small repair-urgency changes around a near-tie, then raise fatigue or remove the repair part. Explain that picking one job does not allocate a whole workforce.
3. **Expedition needs:** compare Drink, Forage and Shelter. Change thirst urgency, then introduce severe exposure and unavailable water. Explain normalized needs as authored teaching inputs, not physiological predictions.

## Controlled comparison and reproducible plan

Use the eight-frame `stressInputs` sequence for the selected application. Keep weight 1; compare margin 0 against fixed reference margin 0.15. The actual pure-model result is **7 versus 4 switches** in each application, excluding initial selection. This is evidence about this input sequence, not a general quality or performance score. Change policy weight only in a separate take: 0.5 versus 2 scales Heal, Repair or Drink while other action formulas stay fixed.

Capture the exact source commit, input-frame index, policy values and viewport when actual recording is made. Label browser footage JavaScript and native footage Unity Editor Play mode. Validation does not include exported players, per the user's instruction. No completed footage or capture path is claimed here.

## Planned shots and narration

- Show a visible action change, then ask the viewer whether the decision actually needed to change.
- Freeze one frame; label eligible actions, their scores and the current choice.
- Replay near-ties with margin 0 and 0.15. Use matching frame indices and a switch counter.
- Introduce the hazard spike. Explain why “never change” would also fail.
- Remove the kit, part or water and highlight the eligibility reason.
- Transfer the same score-and-guard principle across all three scenes.
- Finish with a viewer challenge: increase margin until a useful hazard response is delayed, then explain whether the failure came from preference, commitment or eligibility.

Optional voice-over; no face camera. Use large labels, cursor focus and captions, with state freezes instead of decorative motion. The explanation must remain understandable muted. Keep equations secondary to the visible decision.

Failure case: an excessive margin can keep a legal but unhelpful action through a hazard; a preference score must never make an unavailable action legal. Also show that a higher urgency weight can monopolize decisions without proving a better overall outcome.

Capture status: planned screen recordings and diagrams only; **no video footage exists**. Pure C# model checks and the retained 216-case parity fixture are model evidence, not recordings. Native physical/visual evidence must come from the actual review record before choosing recording settings.

Original code and primitive/SVG presentation. No third-party music, art or narration service selected. Exclude account details, private files and unrelated work from future capture. Narration method, upload cadence and launch eligibility remain undecided; no upload or publication is authorized.

Actual review stills and reproducible native controls are now recorded in `docs/validation/utility-ai-2026-11-30/results.md`. Use weight1/margin0.15 and the documented seven-decision challenge, or the fixed eight-frame comparison. These PNGs are review evidence, not captured video footage.
