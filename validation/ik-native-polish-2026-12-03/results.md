# IK spatial studio — native polish and controls

December 3, 2026. Actual Unity **6000.5.2f1**, existing review project `outputs/inverse-kinematics-source/unity`; canonical branch `fix/ik-practical-guidance`. `reviewed-source.json` records byte equality and SHA-256 for the scripts, saved scene, materials, shader, original torso mesh and scene registry/settings. The Editor generated the scene/art and reopened it; scene YAML was not authored manually.

## Result

Three recognisable, directly operated native contexts replace the default planar entry: character/cupboard reach, a hiker stepping onto a queried ramp, and an assembly cell. Original articulated geometry, purposeful stage dressing, perspective framing, lit materials, screen-space drag labels, x-ray comparisons, explicit task evidence, live/manual input and scrollable how/why/use/avoid guidance are implemented. The old analytical workbench remains available separately.

The Editor menu and shared selector enter `IKStudio`, still one IK project. Both saved scenes remain registered. No website change or exported-player validation.

## Actual automated checks

- **200 Node tests pass**, 0 failures; actual runner summary: 200 tests, 3908.121208 ms, exit 0. Browser implementation was not changed in this native milestone.
- **240 actual Transform geometry checks** /120 rotated/coincident/collinear/inner/outer reach cases pass.
- **57 actual Editor Play checks** pass at **900×650** and **1920×1080** after final import. Cover deliberate start, rigidity, live/manual edits, no stale acceptance/reference, menu gating, distinct same-target elbow reference, sole/edge contact, constrained and fixed-reference robot reach, failures/recovery, camera bounds/reset, focus cancellation and planar depth restrictions.
- Saved-scene validation after reopening: **480 components /149 renderers**, no missing scripts/rig references and supported saved materials/shader. Final inspected log interval has no observed C# compile errors, shader errors, NullReferenceException or MissingReferenceException.

Editor menu calls can report another Editor surface through raw Screen.width/height. Fixed the validation/runtime framing to use Game-view dimensions captured by OnGUI. The early `1744×927` verdict is superseded by the explicitly recorded 900×650 and1920×1080 runs; it is not counted as either size.

## Physical review

| Action | Observed result |
| --- | --- |
| Character destination drag, compact/desktop | Actual hand follows deliberate dragging; gap0.0 cm. Compact target moved (.520,1.400,.320)→(.250,1.344,.216). |
| Elbow guide drag / flip | Hint moves independently; hand destination stays fixed while the elbow changes. Pink fixed +Z solution remains available. |
| Live off → edit → R | Target moves while hand holds prior pose; measurement/reference clear. R moves the hand and restores valid evidence. |
| Empty-space camera drag | First pass exposed zero Event.delta. Absolute pointer differences fix it: yaw−18→−4°, pitch15→19.8°. Release freezes the view. |
| Wheel, Q/E, minus, H; arrows and Page Up | Zoom/orbit respond; H restores the exact view. Target advances5cm per key; depth requests work for the character. |
| Reach failure/reset | Far handle leaves61.5cm residual; reset restores a reachable destination without auto-solving. |
| Ramp click/drag, compact/desktop | Contact is placed on the actual collider; live solve tracks it. Arrow Up advances foot depth .300→.350m and resamples ground height. |
| Foot failure/repair | 30° ramp with level sole leaves about+11.0/−8.0cm edge clearance. Enabling alignment produces0.0° sole angle and clear edges; Check task accepts. |
| Robot target drag | Part moves within XY; observed endpoint error0.06–0.07cm. Tight ±20° stop fails (default92.6cm gap) while fixed ±125° reference reaches; reopening stops repairs it. |
| Reference toggle, help and Escape | Reference hides/reappears without moving the pose. Help scrolls to limitations; Escape closes it. |
| Focus/return | Hub/app switching and Command-Tab were exercised; subsequent native state records additional focus-loss callbacks and no retained capture. Controlled focus cancellation is separately tested by the Play suite. A held right-button drag through an OS focus change was not physically exercised. |
| Scene switching | IK→Spring→IK through actual runtime selectors at both sizes returns to job0, unsolved, no capture. Desktop IK→Analysis→IK also returns cleanly. Spring enters paused at0.00s. |

Primary mouse orbit was physically tested through empty-space left-drag and Q/E. The alternative right-drag path shares the handler but was not physically held through the CUA tool. These limits do not turn scripted checks into physical evidence.

## Visual review and corrections

Reviewed the actual compact and desktop Game views. Corrected mirrored signage, small text, HUD overlap, ambiguous control context, invisible comparison lines, stale manual measurements, an unresponsive orbit delta and a robot failure pose passing through the deck. The final robot uses local +Y links with a ±20° failure preset; x-ray overlays intentionally expose reference geometry through props. Captures show the final supported contexts, readable evidence and explicit next actions. Owner aesthetic approval remains separate from this review.

Final compact captures: `compact-reach-drag.png`, `compact-foot.png`, `compact-robot.png`, `compact-robot-stops.png`, `compact-foot-failure.png`, `compact-foot-repaired.png`, `compact-return-ready.png`. Desktop: `desktop-reach.png`, `desktop-foot.png`, `desktop-robot.png`, `desktop-return-ready.png`. `spring-switch-paused.png` records the old Spring presentation during the switch check. These are still images, not recorded footage.

## Measured solve cost

One warm Editor sample of **1,000 synchronous controller solves** per job, including reference solving and applicable raycasts/normal queries:

| Job | Total elapsed | Allocated bytes on calling managed thread |
| --- | --- | --- |
| Character | 2.003ms | 0 |
| Foot | 0.589ms | 0 |
| Robot | 10.309ms | 0 |

These are observed controller microbenchmarks, **not FPS**, frame-time percentiles, GPU profiling or allocation measurements for rendering/IMGUI. No whole-scene performance guarantee is inferred. Verdicts and physical snapshots are in `native-verdicts.txt`.

Implementation/Editor review is complete for this bounded IK pass. Owner review, later scene retrofits and whole-frame profiling remain separate work. No merge, publication, server, WebGL build, exported player or footage upload. All fixes stay on the existing PR22 branch.
