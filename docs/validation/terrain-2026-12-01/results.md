# Procedural Terrain Lab — review, December 1, 2026

Scope: browser JavaScript and Unity 6000.5.2f1 Editor. Exported-player checks excluded by user instruction. Project 16 remains unpublished. PR10 was merged with explicit approval at ad90496; the live site remains at 13 projects.

## Model and build evidence

138 repository Node tests pass, including 8 terrain behavior tests and an 18-case actual compiled C#/JS parity test. Native TerrainChecks.Run executes 14,444 assertions. Actual Unity menus report TERRAIN_MODEL_PASS 14444 and TERRAIN_SCENE_PASS one controller/no missing saved scripts. Parity covers 20,736 numeric array values, 20,736 masks and every metric. Independent analytic grading/earthwork and flood reachability oracles, diagonal disconnection, exact corridor widths and invalid inputs are covered. Production static/typechecked build passes. Native runtime/Editor compilation passes with existing compiler-reference CS1701 warnings.

## Browser interaction evidence

Coastal site marking, sea-level keyboard tuning, explicit rebuild and map arrow selection work. Dry default area is 27.9%; editing hides old evidence until rebuild. Road elevation 1.6 gives cut17.25/fill6.75 versus reference9.33/18.03 and zero longitudinal grade. Exact-width1 corridor visibly occupies one row after the model correction. Pointer map selection and accepted road sample reviewed.

Reservoir level2 gives storage57.27 versus7.55, connected area20.6% versus6.0%. Marking a connected sample succeeds. Stress gives storage270.81,47.4% connected and6 isolated low cells. Arrow navigation to index4/C5R1 reports height2.88 below level3 but isolated; marking correctly rejects. Changing seed to23 hides stale terrain; rebuild shows seed23 and recomputes the same-seed reference.

Actual browser visuals reviewed at desktop1280, tablet768×1024 and mobile390×844; document scrollWidth equals768 and390 respectively. All plots, selected-row profiles, inspector and controls are responsive. Captured browser error/warning log empty. These are observed checks, not measured frame-rate or universal device guarantees. Adjacent browser PNGs are actual stills, not video recordings.

## Native physical milestone

Initial compact42scenario assertions passed. Physical inputs completed all three operations: islandR+Left×4+Space selects index200/dry/slope0.083; road baseline2 is rejected above25moved-unit budget, retry/elevation1.6/rebuild/inspect/Space×6 drives to far marker with24.00moved units; reservoirlevel2/rebuild/directpointer C15R11/Space verifies57.3storage and20.6% flooded. Direct pointer picks track terrain/cell inspection.

Initial visual review caught underwater coastal geometry protruding below its water sheet and reservoir rim overlapping the header. Presentation fixes add a full opaque coastal water volume while preserving terrain/collider/model heights, and reserve UI space when fitting the camera. An intermediate cropped-camera version left GUI text uncleared; final acceptance is recorded below after the correction.

## Limits and readiness

Unit-cell sampled columns estimate cut/fill and water storage; mesh interpolation and a production terrain-volume integration are separate. Island slope does not certify a footprint or foundation safety. Road authoring is not vehicle physics/shoulder construction. Reservoir uses cardinal connectivity from a fixed inlet, without fluids, pressure, erosion or rainfall. Browser is not a Unity WebGL build. Video brief contains planned shots; no footage or public release claimed.


## Final native acceptance

After importing final presentation corrections, 42 scenario assertions pass at900×650 and1920×1080. Coastal site200 completed again with clean header/footer text and an opaque water cutaway hiding submerged edges. Final direct reservoir pick selected C11/R6 (height1.63, depth0.37); Space verified storage57.3 and20.6% connected area. Full reservoir rim is visible below the banner at both sizes. Opaque background repaint prevents old labels accumulating outside the camera rectangle. Terrain→Noise→Terrain roundtrip via the16-entry registry returns to manual awaiting rebuild. Unity stopped in Edit mode and the temporary server stopped.

`unity-island-complete.png`, `unity-reservoir-complete.png` and `unity-road-complete.png` record the initial physical milestone; `unity-island-final.png`, `unity-reservoir-final.png`, `unity-reservoir-desktop.png` and `unity-scene-roundtrip.png` record final presentation. Model/goal behavior is unchanged by the visual fixes. Final source hashes and actual Unity markers are adjacent.
