# Native spatial IK prototype — not final visual acceptance

Unity 6000.5.2f1, actual open Editor project `outputs/inverse-kinematics-source/unity`. Canonical implementation is on `fix/ik-practical-guidance` in `outputs/ik-guidance-source`. The new scripts were copied to the open review project. The Editor imported them, generated and saved `IKStudio.unity`, its material assets and scene registration. Byte equality and SHA-256 hashes of tested scripts, scene, materials and settings are in `reviewed-source.json`. No scene YAML was authored manually.

## What runs

- A perspective-lit 3D character rig reaches an editable handle and follows a separate elbow hint through actual Transform rotations.
- A leg queries an actual collider ramp, solves the ankle position and optionally aligns the sole to its hit normal. This is raycast-driven placement, not dynamic balance, walking animation or collision-safe locomotion.
- An assembly rig rotates three actual hinge Transforms with local stops and a bounded CCD search. Its hinges share a plane; this is not a six-axis industrial manipulator or global optimization.
- Orange targets/mint guides support scene picking. Camera orbit and zoom are implemented, with target arrow/depth keys. Nothing solves or advances a lesson automatically. The analytical lab stays separate and remains the default until replacement acceptance.

These are custom native solvers using Unity Transform/Quaternion and Physics APIs. No Animator, humanoid Avatar, Animation Rigging constraint or production character animation has been installed or validated. Original primitive-based placeholder art is not the finished character/scene quality target.

## Actual checks

- Editor import compiled the three new scripts and exposed their menu actions.
- **240 actual Transform checks** across 120 rotated bases, coincident destinations, collinear hints, inner annulus and outer reach cases. Checks cover expected residual distance, finite results and rigid lengths.
- **23 Editor Play checks**, rerun after the last viewport fix at **1920 × 1080** and **900 × 650**. Cover deliberate start, default reach for all three jobs, unchanged link lengths, queried normal alignment, hinge stops, controlled failures and reset clearing measured evidence. `native-verdicts.txt` contains actual logged verdict lines.
- Physically selected each job and pressed its action: character/foot reported 0.0 cm, sole 0.0°, robot 0.1 cm. Desktop captures are `reach-editor.png`, `foot-editor.png`, `robot-editor.png`; compact initial view is `compact-editor.png`.
- Physically dragged the handle after solving: it moved independently, the arm held its previous pose, and the measured result changed to awaiting solve. **This check preceded the final camera-viewport adjustment; recheck final pointer mapping before acceptance.**
- Physically used the compact Analytical lab action: the actual scene changed to `IKLab`, awaiting input. Stopped Play and reopened saved `IKStudio` through its menu, then saved the project. Editor is left in Edit mode.

The first visual pass caught undersized text, a mirrored world label and head/foot intrusion into HUD space. Typography now scales; the label faces the camera; the camera reserves the HUD bands. Final captures show the corrected framing. The scene remains too sparse and the character art is still a placeholder; there is no final aesthetic approval.

## Carryover before replacing IKLab

- Replace placeholder art and improve environment composition and camera framing across all three jobs; make the foot scenario a convincing contact context.
- Add controlled same-input native comparison/ghost views, reach envelope, clearer bend/normal/joint-limit instruments, learning challenges and in-scene use/avoid explanations. Earlier analytical coverage is retained but does not make the new studio complete.
- Physically check final target/hint dragging, orbit/zoom, keyboard/depth alternatives, focus loss, failure/retry and full scene-switch return cycle at both sizes. Automated transform checks do not certify these controls.
- Validate saved references after reopening and complete actual interaction/allocation profiling. No FPS or allocation result is claimed.
- Only then decide how the shared scene selector enters the replacement. Keep one experiment count for IK; an additional review scene is not project 23.

No browser change, preview server, exported player, WebGL build, footage recording, merge or publication was performed for this milestone. The existing website remains unchanged.
