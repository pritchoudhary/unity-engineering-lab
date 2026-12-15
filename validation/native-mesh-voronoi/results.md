# Native spatial craft validation — December 15, 2026

Scope: two native Unity Editor experiments, six practical applications. Review project: `outputs/inverse-kinematics-source/unity`; source branch: `feat/native-mesh-voronoi`, based on main `03b2819fa93320700e84d3ac947a31b77ef001dc`. Only new SpatialCraft files, their saved scenes/assets and the verified matching scene registry were synchronized. Existing review-checkout work was preserved. Source/review C# bytes match; reviewed source hashes are recorded alongside this report.

## Checks actually run

- Unity 6000.5.2f1 actual import and script/shader compilation. The first import caught `Editor` resolving to an existing namespace; qualified `UnityEditor.Editor`, refreshed and verified the final import. Marked the nonserialized planar probe explicitly. Standalone compiler smoke logs predate subsequent UI polish; actual final Editor execution is the stronger evidence.
- Actual scene generation and saved-reference checks: MeshSimplificationLab **320**; VoronoiDelaunayLab **358**. No missing scripts, material references or mesh assets in those scenes. Source metadata/GUID audit: **110 files**, zero unresolved asset GUIDs or duplicate GUIDs.
- Pure C# model suite: **42,452 assertions**. Independent checks include analytical closest points, preserved samples, real opening clearance, cell area/half-plane coverage, hull/triangle area equality, empty circumcircles, connected graph fixtures and exact affine interpolation. Duplicate, collinear, cocircular and outside-hull cases are explicit.
- Full repository Node suite: **307 pass, zero failures/skips**. The new test compiles/runs the pure C# models using installed Unity Mono; this is separate from the actual Editor checks.
- Actual scripted Play checks at **1920×1080** and **900×650**: Mesh **269** and station **115** per size. Cover held reset, failure/repair, preserved inputs, same-rule agreement, preview switching, stress/undo, framing and camera/UI separation. The arch checks actual Physics.SphereCast blocking the coarse MeshCollider and passing the protected opening, plus the separate custom courier stop/completion flow. A final Full HD Play pass was also run after the explicit replay-button change.
- Actual failure/reference stills for all six tasks at both sizes: **24 PNGs**, with hashes. ScreenCapture is deferred to frame end; the first capture attempt changed state too soon. The retained set comes from the corrected runner, which leaves a full update interval before changing state. Earlier exploratory captures remain only in the local review checkout, not this retained set. The replay-button wording/action was added afterward; its physical check is recorded below.
- Final filtered Editor interval (last saved-scene generation through final stopped Play): **zero compile/shader errors, exception diagnostics or stopped review batches**. Older project warnings remain historical; this does not claim all old scenes are warning-free.

## Physical controls and visual review

Used actual mouse/keyboard in the Editor, at Full HD and compact size. Reviewed all three tasks in each scene, readable task labels, selected states and the separated camera/world/instrument/footer regions. Reviewed text at Game-view **1x**; the Editor automatically chose 2x after resolution changes, which magnifies pixels. Final state restored Full HD 1x, Play stopped. Runtime text is direct IMGUI at screen resolution, with 27px body text at Full HD and 18px in the compact fixture; no intermediate low-resolution render texture.

Observed station A move from (-3.8,-1.3) to approximately (-2.9,-1.8) through dragging and an arrow nudge; cells changed with it. Selected stations via buttons/keys, used coordinate sliders, dragged the temperature probe (e.g. 18.42°C with 0.000°C affine-field error), switched graph failure/reference, and exercised the collinear diagnostic. Scrolled the compact explanation/limits without covering the world. Camera Plan/Angled/zoom/reset controls responded.

Observed mesh grid slider change 1.60m to about0.76m, increasing usable shape detail. Inspected the terrain gap and repaired seam; the raised gold inspection handle stays above the terrain. Ran the courier physically: blocked under the coarse rule, then completed the same lane after repair. Checked compact tuning, world picking, failure/repair and Space stepping. The final explicit Replay delivery button restarts the courier and changes Test to Pause delivery.

The scene-menu overlay initially let underlying controls intercept clicks. Fixed early modal drawing and verified actual runtime switches from station to mesh at both sizes. Added station labels with overlap suppression, axis labels, large slider thumbs, complete toolbar background redraw and dark label colors in every hover/focus state. Pointer-over-result text was rechecked after the color fix. Primary controls precede long diagnostics. New scenes open held; no task auto-cycling.

This is a bounded agent review, not owner aesthetic acceptance, a beginner usability study or a guarantee against every occlusion after arbitrary camera/input edits. The project does not include browser counterparts or exports. Existing older-scene quality-reset carryover is still open.

## Observed synchronous edit CPU cost

Actual Unity Editor measurements: 5 warmups then 40 Refresh calls/task, latest run shown. These include the synchronous model/mesh/evidence refresh, not a continuous input-to-photon trace, memory-allocation profile, frame time or standalone-player FPS.

| Scene/task | Median ms | p95 ms | Max ms |
|---|---:|---:|---:|
| Mesh/beacon (default 0.75m) |13.114|14.578|15.282|
| Mesh/terrain |4.994|6.026|6.809|
| Mesh/arch |0.714|0.842|0.865|
| Stations/territories |0.089|0.119|0.150|
| Stations/links |0.105|0.135|1.941|
| Stations/temperature |0.079|0.087|0.227|

The beacon's sampled error calculation is deliberately exhaustive on this small fixture; this is not a production decimator performance claim. No FPS or universal no-lag guarantee is made.

## Limits and handoff

Vertex clustering is not QEM and does not preserve production UV/skin/material/topology attributes. Source-vertex error is not a complete surface/silhouette guarantee. Delaunay neighbors are not obstacle routes or a minimum cable network. Affine field agreement is a fixture property, not real weather accuracy. Custom courier clearance is not Rigidbody simulation. See `docs/NATIVE-SPATIAL-CRAFT.md` for full applicability and controls.

Counts remain **40 merged native systems /35 live browser lessons**, with **two additional native review candidates**. No merge, public website change, preview server, exported player, WebGL check, GIF, social post or YouTube footage. New video briefs contain planned shots only. Unrelated LinkedIn history and node_modules were excluded from the change.

Unity-generated YAML/metadata trailing whitespace was normalized after review; GUIDs and serialized values were preserved. Source/evidence hashes reflect that formatting normalization.
