# Native IK spatial studio

Open **Tools → Engineering Lab → Open IK Practice Scene**, or `Assets/Scenes/IKStudio.unity`, then press Play. The shared lab selector now enters this 3D scene. **Analysis** opens the retained planar workbench; its scenario/lab selector returns to the spatial studio. Nothing moves or solves on entry.

## Three practical jobs

| Job | Direct action and tunables | Reference and useful evidence |
| --- | --- | --- |
| Character reaches a cupboard handle | Drag orange to pose the shoulder/elbow; drag mint or flip the elbow guide. Live drag can be disabled for manual Solve. | Pink x-ray uses a fixed +Z guide, the same target and bone lengths. Both elbow solutions can reach. Gap ≤2 cm passes the task. Moving the handle too far keeps the bones rigid and leaves a visible gap. |
| Hiker steps onto an adjustable ramp | Click/drag the contact on the actual ramp; move the knee guide; choose 0°, 15° or 30° slope and aligned/level sole. | Unity collider raycast supplies point and normal. Pink is a level sole at the same ankle. Read sole angle and both signed edge clearances: negative means penetration. Reach ≤2 cm, angle ≤2° and edge clearance ≥−0.5 cm are required. |
| Assembly arm reaches a workpiece | Drag the part in the XY work plane; compare ±20° and ±125° local hinge stops. | Pink repeats the same target and starting pose with fixed ±125° stops / 32 sweeps. A tight-stop failure remains above the deck; reopening the stops repairs the reach. Gap ≤2 cm passes. |

**Check task** evaluates actual state; it never advances the scenario automatically. Reset restores defaults and clears measurements. Editing a solved state clears task acceptance; manual mode also hides stale comparisons. Reference visibility changes only the display.

## Controls

- Drag an orange destination or mint bend guide. In the foot scenario, the destination follows the collider surface; outside the ramp no new contact is committed. Robot dragging stays on its hinge plane.
- Drag empty space to orbit, or use Q/E. Right-drag is also implemented. Wheel or −/= changes zoom; H / Frame restores the scenario view. Camera bounds prevent going behind the setting.
- Arrow keys step the target by 5 cm. Foot arrows move on X/Z and resample height. Page Up/Down changes depth for character/foot; robot depth requests explain its planar restriction.
- R solves once. Escape dismisses help/navigation. How/why gives the mechanism, applications and limits. All labs pauses interaction while navigating.
- Losing focus, leaving the input window or resetting cancels pointer interaction. Inputs do not drive a timed background animation.

## Implementation boundary

Original articulated mannequin/robot geometry, a saved generated torso mesh, native lighting/materials, real Transform hierarchies, Quaternion rotations, collider picking, surface raycasts and LineRenderer diagnostics. Pink diagnostics intentionally render through geometry and are labelled **x-ray**. The robot's local +Y links and Z hinges use absolute local rotation stops; these are distinct from the planar workbench's original seed conventions.

This is an original solver demonstration. It does not use an installed Animation Rigging package, Animator, skinned humanoid, balance simulation, walking animation, collision-aware grasp planner or global robot optimizer. Body position stays fixed. The single foot contact is a planar-ramp sample; irregular/narrow supports need more samples and support tests. The staged grasp is visual articulation, not finger collision/contact simulation.

Actual import, saved references, geometry, Play checks, physical inputs, visual captures and profiling are recorded separately in [the native review](../validation/ik-native-polish-2026-12-03/results.md). The implementation is prepared for owner review; execution tests do not establish the owner's aesthetic approval.


## December 7: composition and artwork revision

Pritish rejected the full-floor framing result. The replacement uses a large actor-focused viewport and compact right inspector, with one primary action, explicit live-solve/comparison states, scrollable guidance and a visible Fit view control. Three scenarios retain different practical interactions. The procedural mannequin has connected limbs and refined original meshes; cabinet, ramp and arm use beveled industrial props and a cohesive material palette. The background platform can crop; primary interaction geometry must fit.

Clearing pixels outside the camera viewport fixes accumulated hint glyphs and stale margins after switching or resizing. Failure presets and joint-limit buttons deliberately reframe the failed pose; normal dragging preserves the chosen view. Desktop and compact views were inspected in the actual Editor. Final 57 Play checks, 920 primary-corner framing checks at both sizes and saved-scene reference validation pass. This revision is reviewable; aesthetic acceptance remains Pritish’s decision. Broader scene navigation/profile checks are still tracked in the quality ledger. Evidence: [December 7 Editor review](../validation/native-visual-2026-12-07/results.md).
