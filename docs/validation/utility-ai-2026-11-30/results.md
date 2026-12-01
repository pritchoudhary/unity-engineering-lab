# Utility AI review — November 30–December 1, 2026

Actual Unity 6000.5.2f1 Editor and local production browser review. Exported-player checks are excluded by user instruction.

## Executed checks

- Saved UtilityLab scene imported: exactly one controller, no missing saved scripts.
- Native Editor model menu: 131 checks passed.
- Native Play menu: 39 scenario assertions passed at 1920×1080, then rerun on final presentation source at 900×650. Retained actual markers are in editor-markers.txt.
- 216 compiled C#/JavaScript frames agree across three applications, three weights, three margins and eight stress inputs; compare every score, eligibility flag, selection, best action, retention and gap. Retained fixture and producer live under tests/fixtures and scripts.
- All 109 repository Node tests passed; production static build with TypeScript passed.

## Physical native review

Combat: baseline Heal, three N/Space near-tie decisions retained Heal, direct threat beacon selected Retreat, direct urgency monitor selected Heal, kit removal selected Retreat. Seven decisions, three switches, challenge verified.

Worker: baseline Repair, three near-tie decisions retained Repair, rest berth selected Rest, pump urgency selected Repair, missing spare part selected Haul. Seven decisions, three switches, challenge verified.

Expedition: baseline Drink, three near-tie decisions retained Drink, weather mast selected Shelter, thirst monitor selected Drink, missing water selected Forage. Seven decisions, three switches, challenge verified at compact 900×650.

Set zero switch margin through the compact policy control: the first noisy challenger caused the intended failure. Retry restored objective one, baseline context and editable controls. Scroll revealed score reasons, policy presets and all seven evidence rows. Utility → FSM → Utility loaded successfully; return reset to Combat, awaiting an explicit decision. Stopped Play after review.

Desktop screenshots cover combat and worker; compact screenshots cover expedition, all challenge outcomes, failure/retry and navigation. A compact combat label collision was discovered and fixed using two separate status columns; compact-combat-final.png and final-play-checks.png show the imported final source. Older screenshots record earlier review states, not a claim every frame uses final label placement.

An attempted Play-menu invocation in Edit mode rejected correctly with “Enter UtilityLab Play mode first.” Entered Play and reran successfully; this was a test precondition error, not a runtime acceptance failure.

## Browser review

Actual production preview at /projects/utility-ai-sandbox/. All three scenario tabs, repeated stress inputs, Immediate policy and unavailable-resource presets exercised. Every sequence measured 7 switches versus reference 4. Guards visibly blocked Heal/Repair/Drink and selected legal alternatives. Previous/next checkpoint controls and keyboard ArrowRight slider editing exercised; edits showed a pending preview until Apply. Desktop 1440×1000 and mobile 390×844 reviewed; document width 390 matched viewport 390. No captured console warnings/errors. Homepage contains 13 experiments; AI filter shows five including FSM and Utility. Temporary localhost server stopped after checks.

These are decision snapshots, not action execution, navigation or a claim of general AI performance. Scores are preferences, not probabilities. Screenshots are actual review stills; no video footage recorded.

## Portfoliobox preparation

Logged-in admin inspected in Chrome. Existing Engineering Lab iframe points to https://pritchoudhary.github.io/ and currently contains 11 live experiments. The reviewed static output adds FSM and Utility to that same collection; no duplicate Portfoliobox experiment pages are needed. Source PR merge and generated-site publication require Pritish’s approval before the live embed changes. No admin mutations or publication performed.
