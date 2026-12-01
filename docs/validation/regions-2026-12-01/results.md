# Flood Fill & Regions — actual review, December 1, 2026

Scope: JavaScript browser lesson and Unity6000.5.2f1 Editor. Exported-player checks excluded by user instruction. PR11/12 explicitly merged ataf30765/f00050a. Project17 reviewed, not merged or published; website remains13live projects.

## Automated/model evidence

148repository Node tests pass. Ten new region tests include9behavior tests and18-case compiled-output parity. Actual C# model compilation/execution passed21,233assertions. Editor menu returned REGIONS_MODEL_PASS21233 and REGIONS_SCENE_PASSonecontroller/no missing saved scripts. Final Play menu returned REGIONS_PLAY_PASS40scenario checks at900×650 and1920×1080. Includes stale rejection, all3completions, paint leakage/seed guards, closed-room/diagonal rejection, habitat distinct-label survey, bad fragment membership, retry, reference edits and camera checks.

18actual compiled C#/JS cases compare3,456scalarvalues,10,368maskflags,3,456labels,36componentsizes,821exacttraversalids and allmetrics. Independent union-find oracle checks component membership and sizes; seed-relative/non-creeping tolerance, diagonal edge cases, blocked-source stress and invalid input covered. Actual compiled fixture retained in tests/fixtures. Production static build/TypeScript pass; native runtime/Editor compile passes with existing CS1701 compiler-reference warnings. No timing benchmark claimed.

## Browser physical controls and presentation

Paint: default48connectedcells/0leaks. Stress0.60tolerance gives105connected/57leaked cells and rejection. Final zero-tolerance case selects only8cells and correctly rejects incomplete coverage, even without leakage. Reset0.10 and Check confirms all48. Source-button/arrow and direct map inspection work. Edits hide previous regions/evidence until Apply.

Rooms: original target disconnected with70reachable cells/2floor components. Toggle centralgate88 then Apply gives131reachable/1component and connected target. Check confirms graph access; reference remains the original sealed floorplan. Arrow inspection changes the selected floor cell. Connectivity rules explicitly permit diagonal corner contacts without physical clearance checks.

Habitat: minSize1 retains25cells/removes0 and rejects separation goal; minSize8 retains18cells in2nine-cellpatches, removes7 and passes. Final UI reports the exact target. Direct map/arrow probes inspect component identifiers, size and exclusion. Original fixture reference is named; it retains the active source but resets edits/policy, so this is an authored before/after comparison rather than a claim of identical edited inputs.

Actual desktop1280, tablet768×1024 and mobile390×844 layouts reviewed. Document scrollWidth equals768/390 at corresponding viewports. Final mobile paint map/inspector and tablet habitat map captured; all three presentations use distinct artboard, floorplan and labeled-patch imagery. Browser error/warning log empty. Source static output includes17projects; no release claim. No measured frame-rate, full accessibility or universal device certification.

## Unity physical controls and visuals

Paint: R evaluates, Right/Left inspects source68, N reveals exactly8/48stored visits. Space commits a complete48/0leak result. At0.60tolerance, R+inspection+Space rejects105/57. Retry/switch works. Reveal is manual inspection of a completed solver result, not live algorithm performance.

Rooms: closed baselineR+inspection+Space rejects unreachable exit. Retry, toggle door88, R and direct selected-door inspection plus Space verifies131reachable versus70reference. Final compact review also used P+pointer on C9/R6 to edit the door, P to return to inspection, R and arrow inspection before commit. Pointer selection aligns with the highlighted physical tile.

Habitat: R+Right/Left inspects source34, Space records first retained region; Right×6 selects40 in the other nine-cell component; Space completes the two-region survey. Labels inspected independently; repeated commit in one region does not count twice. Final compact board and controls show useful regions, removed fragments and excluded water separately.

All3scenarios reviewed at compact900×650; desktop1920×1080 presentation and final40assertions pass. Improved board lighting with one stage-owned directional key and shortened footer to prevent compact clipping; final images are named unity-*-final-compact.png and unity-final-desktop.png. Older milestone images record pre-lighting appearance. Regions→ProceduralTerrain→Regions through17-scene selector works and returns to manual awaiting evaluation. Unity stopped in Edit mode after checks. During development, a model script recompile cleared transient Play state; stopping and restarting restored it. Final acceptance followed completed imports; hot-reload persistence is outside this milestone.

## Boundaries and captures

Intensity is one authored scalar, not perceptual RGB distance. Rooms are a discrete graph without collision/character size/NavMesh costs. Habitat cell count is sampled area, not ecological viability or guaranteed placement capacity. Four-neighbor and eight-neighbor semantics are explicit. Screenshot PNGs are actual review stills; no video footage recorded. Planned shots/settings remain in the video brief. Browser is not a Unity WebGL build. Preview server stopped; no deployment/admin/domain changes or exported-player execution.
