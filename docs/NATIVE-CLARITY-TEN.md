# Ten-scene clarity and camera revision

December 14, 2026. Review branch: `feat/native-geometry-five`, PR33. Pritish chose **stylized game environments with a more playful look**, then explicitly rejected small Full HD objects, awkward camera angles and scene/UI occlusion. This is a revision of ten systems, not ten additional projects. Owner visual acceptance remains open.

## Interaction and composition

- First view shows one controllable scenario. Comparing is an explicit action with named methods. Applying the reference explains why matching results are expected.
- Thirty practical application cards state the goal, first action, observable result and repeatable difficulty case. Guides retain use/avoid boundaries and Unity mapping.
- Task, results and tunables live in a scrollable side panel. Camera controls occupy their own strip. Actions occupy a separate footer. These regions do not overlap the camera viewport.
- Full HD uses a 1280×720 logical canvas, giving 27px body text, 24px button text and 63px primary buttons at 1920×1080. Compact views use their native canvas size. These values describe rendered UI sizing, not owner approval of typography.
- Plan, Angled, zoom, Detail/Overview and Reset view are visible controls. Defaults vary between planar geometry, deformation and fabrication. Detail fixes its camera centre when entered, so dragging does not drag the camera along with it.
- Original meadow/workshop islands, houses, trees, timber structures and task props provide context. Decorative props do not control the mathematical model. Comparison results are labelled, rather than relying on coral/blue colour alone.
- Geometry handles are larger. Corner selection preserves the grab offset. Aiming starts away from target bodies. Seven contour lines follow the actual deformation vertices so changes in shape remain visible.
- Shelter buttons supplement collider picking. C compares methods; V inspects the next shelter. These keys no longer trigger two actions together.

## Review scope

The real Editor runner lives under **Engineering Lab → Ten scene review**. `Create all ten` authors the scenes. `Run camera checks and captures` opens each saved scene, enters Play, checks all three applications, named comparison/fix/focus, held start, finite geometry, viewport framing, camera modes and non-overlap of the viewport with fixed UI regions. It stops on the first failure. Captures are actual Unity Game-view frames.

Evidence is recorded in `validation/native-clarity-ten-2026-12-14`. Preliminary entries that reported 3024×1558 were reading `Screen` from an Editor menu/update callback; their PNG headers are 1920×1080. Subsequent results use the pixel dimensions cached during runtime OnGUI. Use the final resolution-labelled passes and PNG headers, rather than interpreting those preliminary callback values as a separate tested resolution.

A capture is not a complete visual audit or proof that arbitrary user edits cannot place objects over one another. Fixed UI/viewport separation is tested; intentional cover, collision, deformation and field intersections remain part of the lessons. Remaining visual concerns and physically reviewed controls must be stated separately from model/mesh assertion totals.

No exported players, public website release or owner acceptance is implied. The website remains 30 live browser lessons, main remains 35 merged systems, and this branch implements 40 native systems.

## Editor reload regression

A real script recompile during Play exposed a null tactical evidence model after nonserialized state was cleared. Tactical OnEnable now reconstructs the selected application, and Geometry OnEnable restores its editable fixture. Lesson-flow checks explicitly clear nonserialized model/point state and exercise re-enable recovery. Scenario changes return the task scroll to its beginning; guide scroll bounds follow the actual laid-out content instead of a fixed blank height. See the final 31-check tactical and 37-check geometry flow records for this regression, rather than earlier 30/36-check runs.

Subsequent owner instruction explicitly authorized merging PR33. Both GitHub checks passed on `0acb70ae295849f2edc6eb6dad8a9a46a35634fd`; PR33 merged as `188edc656fef4c91cc0b56b29f96d6d60cdd6a56`. Website additions continue separately on `feat/web-native-ten`. The merged source count is now 40; the public browser catalog remains 30.
