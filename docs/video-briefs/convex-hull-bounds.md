# Convex Hull & Bounds — planned faceless video

Viewer question: How much empty space does your bounding box include?

Visual hook: show the prepared orange failure beside the mint reference, then repair while retaining the same input.

Plain explanation: Sorted monotone-chain hull; candidate boxes along hull-edge orientations; convex separating-axis test.

Applications:
- Placement envelope: move sample points; compare the convex hull with the world-aligned envelope. F moves an outlier. Challenge: enclose every point with less empty area.
- Oriented crate: rotate the footprint with Q/E, compare axis-aligned bounds with minimum-area hull-edge bounds. F changes the footprint. Challenge: reduce the box area while retaining containment.
- Broad-phase collision: drag the small pallet; compare box overlap with convex SAT. F moves the pallet nearer. Challenge: find an AABB candidate that is not an actual polygon contact.

Controlled comparison: use the scene's default case, keep its input fixed, open Show failure, then Repair / compare. Record the visible parameter and reset before each take. Explain one change at a time.

Failure/limits: A hull fills concavities. SAT here requires convex polygons and does not resolve rigidbody contacts.

Viewer challenge: complete the per-application task above and explain why the reference differs.

Planned capture: native Editor Game view at 1920×1080, Scale 1, manual input and camera; one action/result shot per case plus a diagram of the core rule. Optional voice-over; no face camera. Browser recordings would be separate evidence.

Footage: none recorded for this brief. Actual stills, when captured, are listed under validation/native-geometry-five-2026-12-14/captures; a still is not video footage. Reproducible scene/control defaults live in GeometryLab.Select and the native batch guide. Narration/cadence undecided; no upload authorized.


### December14 native presentation revision

Plan recording with the named task, Plan/Angled camera and Detail/Overview controls. Keep the task panel and camera strip outside the captured lesson area; introduce the current and reference method names before comparing. Use repeatable task-card settings and show one intentional failure and its repair. Native Game-view stills are review evidence only; no new motion footage, GIF or exported-player validation is claimed. Prefer the final captures in `validation/native-clarity-ten-2026-12-14` when planning a faceless recording. Owner visual acceptance remains open.


### Browser counterpart candidate

Three browser applications now exist in the geometry40 candidate. Planned browser shot: keep the edited inputs fixed, load the named shortcut, then apply the reference rule; show one stress case and a viewer challenge. Browser controls/visual acceptance and publication are pending. No browser footage, GIF or MP4 was recorded. Keep future browser captures separate from the existing native stills and Unity Editor evidence.
