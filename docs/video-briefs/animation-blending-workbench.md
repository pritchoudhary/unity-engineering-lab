# Animation Blending Workbench — planned video brief

Status: browser review and native source implementation; native Editor controls/visual review still pending. No video/GIF, narration or native footage exists. No capture paths are claimed.

Viewer question:why can a layer point the arm correctly while making the character’s legs stop walking?

Visual hook:put the same walking figure beside two upper-body aiming layers. Both point in the requested direction, but the unmasked override replaces the walking feet with a neutral stance.

Plain-language explanation:a mixer combines values at selected times. A mask decides which parts can change. An additive layer describes a difference from a reference pose; an override describes an absolute pose. Correct numbers can compose the wrong motion if sampling, scope or meaning differs.

Analogy:mixing two recordings works differently when their beats line up, when only some tracks are replaced, and when a correction is added to an existing signal. Limit:body channels are related by rig/contact constraints; independent teaching channels do not establish a valid physical or humanoid pose.

## Planned three-application sequence

1. **Walk/run cycle blend:**keep weight0.50, walk duration1.0s and run duration0.6s. Compare shared normalized phase against independent clocks during the same0–1s rehearsal. Inspect maximum lower-body endpoint difference; do not call it foot sliding or root-motion speed.
2. **Aim while walking:**keep angle40°, weight1.00 and identical walk. Disable/enable only the lower-body protection mask. Show aim direction and foot/hip differences separately. Reference always uses a full-weight upper-body-only aim layer.
3. **Hit reaction on a lean:**keep base lean20°, kick−30° and weight0.80. Compare additive delta versus overriding with the same values. Inspect0.15s peak,0.75s release and1.00s recovery. The override’s16° recovery bias illustrates loss of the base lean.

Failure cases:independent gait clocks, unmasked aim and absolute reaction override. Recovery:change only the suspect rule, evaluate again and compare the same inspected times. Viewer challenge:meet all three actual learning briefs, then explain why a zero reaction or a pure endpoint gait clip does not satisfy the mixed-layer exercise.

## Recording plan and limits

Screen recordings, simple channel/mask diagrams and optional voice-over; no face camera. Start each shot paused. Show the actual UI and controls used, retain input settings and commit identity in the future capture manifest, and identify the footage as browser teaching-model output. No realtime performance claim follows from encoded playback.

Native source now provides authored Unity AnimationClips, AnimationMixerPlayable /AnimationLayerMixerPlayable, actual AvatarMask/additive comparison and a saved-scene generator. Native episode material must wait for executed Editor parity/control/visual review. Do not label the current browser channel mask as validated Unity behavior. No player exports, uploads or publication are authorized.
