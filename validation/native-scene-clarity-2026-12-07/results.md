# Non-Spring native clarity batch — December7,2026

Prepared for root integration into existing PR22. No commit, push, Editor import, UI operation, player build/launch or publication was performed by this agent. This is a bounded typography/layout correction, not completion of the22-scene native redesign.

## Implemented scope

1. **IKStudio:** remove fractional GUI.matrix text magnification; request24/16/14/15px base heading/body/diagnostic/action fonts at actual render scale; submit rounded physical rectangles; enlarge footer195→218layout units to accommodate readable diagnostics; shorten the controls hint; clamp and offset world tags to reduce overlap. Existing direct scene picking, solve/reference models, camera controls and model values remain intact. Footer-camera viewport changes require actual native revalidation.
2. **FSM:** native-pixel labels, panels and GUILayout areas; actual-size28px heading,17px body,14px eyebrow and16px controls at scale. Scale padding and button hit rectangles with fonts. Existing scenario state model, scene geometry and event/timing semantics stay intact. The exact old development-player validation overlay from the user's screenshot is absent from current source; no invented overlay-removal fix or exported-player validation claim.
3. **Shared NativeMission HUD:** replace fractional matrix magnification with native-pixel label/action/card/field/slider/scroll/window submission across HUD, scene selector, delivery/flock controls, ballistics controls, workspaces and camera/visibility field controls. Native held-direction buttons now explicitly use the same physical rectangles for hover/capture/drawing. Scroll positions remain stored in logical units and are converted only at the GUI boundary. Tag width/height derives from the actual font measurement converted back to logical units; tags clamp to the scene viewport and try alternate rows to reduce collisions. This fixes rendering infrastructure used by the earlier ten missions; it does not make those art/scenarios accepted.
4. **Legacy LabStage:** readable16px body/14px small text, local15px controls with wrapping and minimum rather than fixed height, scrollable results to avoid clipping long evidence, cached label styles, and no mutation of global GUI.skin.button. Covers its Scene Health/Vehicle/Spline/Placement analytical lesson presentation; it is not their full3D retrofit.

## Checks actually run

- Full-source standalone compilation of75runtime and40Editor scripts against installed Unity6000.5.2f1 APIs:both exit0. Final log in `compile.txt`; two existing IK FindObjectsByType deprecation warnings, no errors.
- `git diff --check` passed.
- Source inspection confirmed no GUI.matrix scaling remains in IKStudio, FSM or NativeMission HUD paths touched in this batch. Camera viewport and model rectangles were not mistakenly passed through the pixel conversion helper.
- Fixed-width controls were checked against their existing logical allocations. IK footer hint was shortened; LabStage scenario buttons use automatic wrapped height; HUD tag size uses font metrics / scale. These are code checks, not actual raster/click QA.

`files.txt` enumerates the10 touched source files; `prepared-source.json` records exact SHA-256. The agent did not copy them into the active review project. Root must integrate and inspect actual Editor output before marking sharpness or overlap resolved.

## Mandatory native checks still open

Restart/import in actual Editor; inspect900×650 and1920×1080 at1× display scale, actual typography/focus/selection/disabled states, long wrapped feedback, footer extents, close target/guide tag placement, all IK drag/orbit/key paths, FSM scenario controls and scroll, shared HUD text fields/sliders/presets, held-direction press/drag-out/release/focus, navigation modal scrolling and mission/analytical switching. Repeat actual model/Play/failure/scene-switch checks relevant to these layouts. No new screenshot, Play verdict, physical control result, aesthetic acceptance or whole-frame performance measurement is claimed here.

## Remaining native text/layout backlog

- UtilityLab, CostLab, FieldLab, TerrainLab, RegionsLab and DungeonLab still have fractional-matrix presentation paths requiring their own bounded native-pixel pass and real review.
- PathfindingLab, CoordinateSpaceLab, QuaternionLab, WaveCollapseLab and the old analytical IKLab/BallisticsDemo/SpringDemo need a per-scene typography/picking/framing audit; matrix presence alone is not a full visual audit.
- Every remaining scene still needs its distinct practical setting/interaction/art/learning gate in NATIVE-QUALITY-RESET. Shared HUD changes do not satisfy the requirement for3distinct native applications or owner visual approval.
