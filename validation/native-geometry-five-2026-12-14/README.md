# Five native geometry labs — December 14, 2026

Actual Unity 6000.5.2f1 import, saved scenes, Play, control and bounded visual review in the existing personal lab review project. The five new systems use proposal IDs 64, 65, 66, 68 and 69. ID 63 duplicates the already implemented Regions system and was not counted again; Mesh Simplification (67) remains backlog.

| Scene | Applications | Saved-reference assertions | Final Play/mesh assertions per size |
|---|---|---:|---:|
| GeometricQueryLab | sensor cone; swept drone; rail attachment | 285 | 24 |
| HullBoundsLab | placement envelope; oriented crate; broad-phase rejection | 305 | 108 |
| PolygonTriangulationLab | concave floor; map area; panel hit region | 305 | 240 |
| MeshDeformationLab | supported dent; curved sign; terrain sculpt | 285 | 37,572 |
| SignedDistanceLab | duct adapter; rover clearance; hollow gasket | 337 | 101,494 |

Final matrix: each scene at 1920×1080 and 900×650 Game view, Scale 1. The large counts mostly audit mesh indices, finite vertices and projected mesh framing; they are not thousands of independent gameplay scenarios or aesthetic certification. All three applications per lab exercise prepared failure, manual input/step where meaningful, same-input repair and stress. Query/hull/polygon tools disable meaningless Step/Rehearse actions. Actual native model run passed 6,816 assertions; the full local Node suite passed 287 tests without skips or failures.

Physical review covered cone aiming/angle, sweep endpoint/radius/offset obstacle, rail projection, hull vertex drag, rotation, separated pallet overlap, polygon corner editing and crossed-input rejection, irregular hit region, dent input/load/supports, sign curvature/stress, sculpt brush, SDF collar drag, right-click signed probe and Inside/Edge/Outside presets, safety gap stepping, ghosted impact, gasket thickness and filled-plate failure. Explanation scrolling, camera reset, lab menu and runtime forward/backward switching were exercised. Review is bounded to these inputs, not exhaustive parameter or owner aesthetic acceptance.

## Revisions found during actual review

- Replaced blocky field tiles with interpolated boundaries.
- Detached MeshCollider before clearing/rebuilding a mesh, and disabled it for invalid polygons. Re-tested invalid input with no new Console errors.
- Raised the dent rig above the workbench so the dent surface stays visible; input picking uses the displayed control plane.
- Reserved drawer space and shortened compact comparison labels.
- Repair replays the rover from its common start, preserving inputs and current step.
- Owner rejected the first flat SDF presentation as unclear and unattractive. Replaced it with extruded duct parts with an open bore, physical rover barriers and hollow gaskets, plain job names, signed probe, visible safety gap, and a ghosted unsafe barrier. `SignedDistanceLab-fabrication-*` captures are the revised design. Visual acceptance by the owner remains open.
- SDF uses a sampled 2D field extruded for display. Smooth composition is distance-like; it is not an exact CAD fillet or a 3D distance-volume solver. Rover clearance uses a 0.30 m circular footprint and a custom planar guard, not Rigidbody collision response or route planning.

## Actual performance scope

The menu measures 24 synchronous model/mesh refresh edits per lab. Observed means/maxima (ms): query 0.0446/0.0605; hull 0.0547/0.0636; triangulation 0.0769/0.0926; deformation 0.8133/3.8892; final SDF repeat 4.2526/11.7810. These are bounded Editor measurements, not total frame or standalone performance guarantees. The first SDF repeat was 4.1547/8.2877 ms. Integer edge keys replaced per-edge string/array keys in the extrusion path.

The per-thread managed allocation counter returned zero even on allocating paths. It is unavailable here: early `managed_bytes_mean=0` records must NOT be interpreted as zero allocation. The final helper explicitly reports `unavailable_zero`. Separate 180-frame ProfilerRecorder slices recorded valid Editor-global main-thread/GC counters; they are not lab-exclusive or per-edit allocation measurements. Keep optimization budgets open rather than claiming zero GC or a guaranteed FPS.

Final Console inspection showed zero errors after the collider fix. Metal reported `Ignoring depth surface load/store action as it is memoryless` warnings during scene switches/captures; these remain a graphics-platform warning, not a passing zero-warning claim.

## Evidence and release limits

30 actual Game-view PNG stills cover all 15 applications at both sizes. They are still images, not recorded footage. `engine-results.txt` records actual menu-run successful checks and measurements, including earlier iterations; final counts above supersede earlier versions. `reviewed-files.json` hashes the exact reviewed source/assets/scenes and selected captures. Original generated YAML whitespace is preserved.

Play stopped. No preview server, exported-player/WebGL build, website publication, domain change or social upload. Counts: 40 local native systems, 35 merged source systems after authorized PR #32 merge, 30 live browser lessons. The new five remain on a feature branch for review; older native quality retrofit and owner visual acceptance remain open.
