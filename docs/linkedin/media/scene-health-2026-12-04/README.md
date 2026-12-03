# Scene Health Inspector — LinkedIn visual preparation

Prepared December 3 for Pritish’s intended December 4 manual post. **Status: shot plan and verified model states only. No GIF, MP4, screen recording or new native capture has been produced.** Nothing has been uploaded or scheduled.

Follow [the standing GIF standard](../../GIF-STANDARD.md): 3840×1440, 20 fps, 3–5 seconds (plan 4 seconds/80 frames), cream/dark-green/rust palette, scenario title upper left, `#UnityEngineeringLab` upper right, synchronized side-by-side comparisons and no bottom explanation panel. Retain MP4 exports as well as individual downloadable GIFs after capture.

These are discrete inspection tasks, not physical simulations. Label their clock **Replay time · 1×**, representing presentation time. Do not call it simulated seconds, imply realtime scanning speed, or invent animated failure footage. Keep matching fixture snapshots on both sides at every comparison stage.

## Common capture conditions

- Browser lesson: https://www.pritishchoudhary.com/unityengineeringlab-scenehealthinspector.
- Select the named lesson and use **Reset exercise** before every comparison.
- Keep selected object, original fixture and remaining scan settings fixed. Only the named scan option differs between panels.
- Show a compact hierarchy/field view, the visible finding count, objects scanned/total, and full-scene errors. These values are part of the evidence, not bottom explanatory captions.
- Capture actual browser states after applying the documented controls. If designing a high-resolution diagram from the model output, identify it explicitly as a source-derived browser-model diagram and keep it faithful to those states. Do not upscale low-resolution page screenshots or label them native Unity footage.
- The plan uses a fixed-reference left panel; the right panel applies one controlled setting change. A short focus highlight can identify a field, but it must not invent state changes.
- Parent/root is handling engineering/browser/native review. Coordinate before taking computer control. Existing native stills are historical references, not new video footage.

## 1. Scope: “What did you actually scan?”

Fixture `prefab-migration`; selected object **Migrated door**. Keep Include inactive and Report inactive state on, Minimum severity at Information + warnings + errors.

| Left reference | Right comparison |
| --- | --- |
| Scope Whole scene | Scope Player subtree |
| 3/3 objects scanned | 1/3 objects scanned |
| 1 visible finding | 0 visible findings |
| 1 full-scene error | 1 full-scene error |

**4-second replay:** 0.00–0.70 show matching whole-scene baseline on both sides; 0.70–1.20 apply Player subtree on the right; 1.20–3.20 hold the true comparison, emphasizing the door’s unchanged missing-script slot and the right panel’s reduced scope; 3.20–4.00 return the right side to Whole scene for a clean loop. Both sides remain the same unmodified fixture throughout. Setting bars must update in sync with the actual change; never display the Player subtree label while showing baseline whole-scene counts.

Do not show the optional empty chime as an error. Do not suggest the tool guessed the missing script’s identity. An actual repair is available in the lesson but is not part of this scan-setting comparison.

## 2. Severity: “Which evidence did you hide?”

Fixture `dependency-handoff`; selected object **Player**. Scope Whole scene; include/report inactive on. Highlight required `spawn`, optional unresolved `optionalSound`, and valid camera context without overcrowding.

| Left reference | Right comparison |
| --- | --- |
| Minimum severity Warnings + errors | Minimum severity Errors only |
| 2 visible findings | 1 visible finding |
| 0 findings hidden by severity | 1 finding hidden by severity |
| 3/3 objects scanned | 3/3 objects scanned |
| 1 full-scene error | 1 full-scene error |

**4-second replay:** 0.00–0.70 matching Warnings + errors baseline; 0.70–1.20 select Errors only on the right; 1.20–3.20 hold the comparison with the same required spawn error visible on both sides; 3.20–4.00 return right-side severity to Warnings + errors. Frame the warning as hidden, not repaired. `runtimeService` is intentionally runtime assigned and should not become a false error. The model has no informational findings here, so Information + warnings + errors gives the same baseline count, but use the named filter consistently.

## 3. Hierarchy: “Which objects did you exclude?”

Fixture `inactive-hierarchy`; selected object **Pooled enemy**. Scope Whole scene; Minimum severity Information + warnings + errors; Report inactive state on.

| Left reference | Right comparison |
| --- | --- |
| Include inactive objects on | Include inactive objects off |
| 4/4 objects scanned | 2/4 objects scanned |
| 3 visible findings | 0 visible findings |
| 0 excluded as inactive | 2 excluded as inactive |
| 1 full-scene error | 1 full-scene error |

**4-second replay:** 0.00–0.70 matching Include inactive on baseline; 0.70–1.20 turn Include inactive off on the right; 1.20–3.20 hold with the inactive Pool and locally active child still shown in the selected-object view, highlighting the missing required `patrolRoute`; 3.20–4.00 turn inclusion back on. The hierarchy and required reference remain unchanged. Do not enable the pool or claim that the enemy became healthy.

## Required checks before delivery

1. Record actual browser/source version, control values, capture paths and model-state timing in a new capture manifest; preserve source hashes. Existing `verified-model-states.json` is preparation evidence, not a capture manifest.
2. Inspect each panel’s counts against the verified model states. Full-scene errors stay one through all three filter-only comparisons.
3. Export each clip at 3840×1440/20 fps/4 seconds, then fully decode it and verify 80 frames, dimensions and duration. Do the same duration check for MP4.
4. Visually inspect decoded first/middle/final frames for readable labels, synchronization, intact hashtag, clipping, accurate setting transitions, no footer explanation and a clean loop.
5. Add actual GIF/MP4 paths and file hashes only after the exports exist. Present three separate downloadable files and inline previews for review. No social posting/upload is authorized by this preparation request.

## Prepared evidence

- [Verified model states](verified-model-states.json): executed fixture comparisons and documented repairs.
- [Source provenance](source-provenance.json): hashes of files used for this factual review.
- Focused existing suite executed December 3: `node --test tests/scene-health.test.mjs`, **12 passed, 0 failed**.
