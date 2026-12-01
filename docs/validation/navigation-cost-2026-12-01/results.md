# Navigation Cost Field Debugger — actual review, December 1, 2026

Scope: JavaScript browser teaching model and Unity6000.5.2f1 Editor. Exported-player checks excluded by the user. No publication or merge of project14.

## Automated/model evidence

- 118 repository Node tests passed, including8 Navigation model tests and1 compiled-output parity test.
- Actual native saved-scene menu: one CostLab controller, no missing saved scripts.
- Actual native model menu:436 checks passed.
- Actual native Play menu:59 scenario assertions passed at900×650, then59 passed on the final imported source at1920×1080. Includes domain-specific dispatch preconditions, stale result rejection, menu gating, all3 completions and prevention of skipping the initial domain brief or disconnection diagnosis.
- 108 actual compiled C#/JavaScript cases agree across10,368 field values, both routes/costs and hard guards. Producer, retained fixture and test in scripts/ and tests/.
- Production Next.js static build and TypeScript passed. An initial build found the browser type import mismatch (CostMap versus Map); corrected to a type alias, then built successfully.

## Actual browser controls and layouts

Terrain baseline: weighted13steps/13.6cost versus shortest-distance9steps/21activecost. Zero penalty + recompute gives9steps/9cost for both. Painting the upper C6/R3 intensity to0.75 hides stale results; recompute gives15cost versus21reference. Stress barrier produces no route; Enter on Wall tool at C7/R3 then recompute restores13steps/13.6 for both routes.

Traffic: zero penalty + wide carrier gives13steps/13cost for both routes; narrow C6/R5 is explicitly blocked despite zero congestion penalty. Hazard: keyboard-set threshold0.05 disconnects origin/goal; threshold0.50 excludes the0.75 direct crossing while preserving the detour. Inclusive threshold and arbitrary painted cases also covered by model tests.

ArrowRight changes selected cell; keyboard Enter applies the wall tool. Desktop1280×900, tablet768×1024 and mobile390×844 reviewed. Page scrollWidth matched768 and390 respectively. The mobile field intentionally scrolls within its own region; selecting the goal moved that region to scrollLeft68.5 (client346/content462) without page overflow. The complete board/inspector was visually reviewed. Captured browser console warning/error log empty. Local homepage shows14cards including this route. Preview server stopped after review. No latency or cross-device performance guarantee claimed.

## Actual Unity physical/visual review

All3 applications completed at900×650 through pointer/keyboard controls:

- Terrain: R builds, direct muddy C6/R5 inspection, Space one-edge advance and Complete dispatch. Sealed gate + R shows disconnected origin and infinity. Enter clears selected gate C7/R3; R and dispatch complete Verified. Initial weighted/reference cost13.6/21,13/9edges; repaired route13.6/13.6,13/13edges.
- Carrier: choose Wide carrier, R, inspect restricted bridge and step/dispatch. Narrow cells show forbidden; both policies obey the same class access. Seal, diagnose, restore button, rebuild and dispatch complete Verified; cost14.44 for the legal upper route.
- Hazard: select0.50 cutoff, R, inspect forbidden C6/R5, step/dispatch; direct0.75 cells show exclusion marks. Seal, diagnose, restore, rebuild and dispatch complete Verified; cost14.8 for the upper route.

Retry after completion resets the hazard scenario; Space before rebuilding causes the expected Dispatch rejected/stale-field failure. Retry restores editable controls. P plus a direct upper-cell click paints a wall and invalidates the field. Scrollable instruments, policy presets and use/avoid text reviewed. Initial gate buttons were buried below metrics; moved phase-specific Seal/Restore actions beside Rebuild, reset instrument scroll on objective transitions and modestly brightened tiles. Final controls visibly available at each compact step.

All three compact scenarios reviewed; the final hazard/field presentation reviewed at1920×1080. NavigationCostLab → UtilityLab → NavigationCostLab roundtrip works through the14-entry selector. Return starts in terrain awaiting rebuild with no automatic movement. Unity stopped in Edit mode after review. Actual captures are adjacent PNGs; unity-terrain-initial.png records the earlier pre-polish state, while completion/final-check images use final imported source.

## Boundaries

Authored entry costs are not travel time, crowd prediction, physical clearance or real-world safety estimates. Static four-neighbor snapshots; movement class is an explicit narrow-cell rule. The shortest-distance reference respects identical hard guards and is evaluated under identical active costs. Cell labels round remaining cost while inspector retains decimals. No footage recorded; video brief contains planned shots. Project13 remains the newest published project until separate approval for14.
