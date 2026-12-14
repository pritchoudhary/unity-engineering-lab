# 35-lesson browser candidate — December 14, 2026

Adds Tactical Cover, Squad Coordination, Grid Field-of-View and Hex Grid to the already merged Influence Map milestone. Each has three different practical applications, same-input named shortcut/reference comparisons, useful tunables, manual inspection, prepared failure/repair, challenges, use/avoid guidance and a Unity mapping. These are JavaScript/SVG counterparts, not new Unity builds or WebGL exports.

## Actual checks

- Full local suite: **306 tests passed, zero failed or skipped** (`all-tests.txt`).
- Installed Unity Mono compiled the existing C# tactical model and a generated oracle driver: **1,626 snapshots** match the four browser counterparts, including chosen shelters, legal routes, body samples, formation positions, prerequisite flags, current/known visibility, remembered target positions, hex paths and negative-coordinate picking. The suite also contains the earlier Influence Map's 324 native snapshots. Native model agreement does not establish a new Editor visual pass.
- Independent domain assertions cover inflated-wall route clearance, no valid shelter, readiness versus timing, centroid premature release, smoke and conservative corners, hidden-target memory, terrain-cost routing, blocked exclusions and nearest-centre picking.
- Production build (`build.txt`), final embed build (`embed-build.txt`) and TypeScript check passed. The final embed build includes subsequent presentation fixes; the standard build was run earlier in the same review.
- `static-audit.json`: **35 compiled lesson routes**, no Unity/source/log/environment/source-map files in the artifact and no missing hashed assets. URL-encoded asset references were decoded before matching filesystem paths. This audits old-route generation, not a full control regression of the original thirty lessons.
- Actual compiled-browser review: **12 tasks at each of 1280×900 and 390×900**, 24 failure/repair flows. No page-level horizontal overflow; workbench buttons at least 44 CSS pixels high. Eight actual world/caption screenshots saved alongside `browser-checks.json`. Final captured console warning/error list empty.
- Pointer courtyard input, keyboard observer/scout/heading/hex controls, range controls, one-tick stepping, deliberate replay advancing to tick 20, pause and offscreen pause checked. Blocked hex destination explicitly reports **no route / unavailable**, not zero-cost travel.
- Visual review found coincident squad badges and a hex legend overlapping bottom tiles. Linked, separated badges preserve exact underlying positions; the legend now lives in the HTML caption. Rebuilt and repeated all 24 browser flows after those fixes.
- Temporary preview **3295 stopped**, created test tab closed and viewport override reset.

## Reproducible comparisons

| Application | Prepared shortcut | Same-input reference |
|---|---|---|
| Cover / two angles | Shelter 1, 3/6 samples exposed | Shelter 3, 0/6 |
| Cover / useful peek | Shelter 1, no peek | Shelter 2, useful peek |
| Cover / fallback | Shelter 1, no route | Shelter 2, route found |
| Squad / 90° formation, tick 10 | 2.40-cell maximum slot error | 0.00 |
| Squad / gate, tick 2 | Unsafe attempt recorded | No unsafe attempt |
| Squad / rally radius 1.2, tick 10 | Released with 2/3 inside | Waits for all three |
| Sight / corners | 88 visible cells | 57 |
| Sight / smoke opacity 0.4 | Target visible | Target hidden |
| Sight / observed 47, then hidden 85 | Memory follows hidden 85 | Last seen remains 47 |
| Hex / destination (3,0) | 6 edges, 15 movement points | 9 edges, 14 points |
| Hex / budget 8 | 61 promised cells, 30 false promises | 31 affordable cells |
| Hex / point (0.8,0.7) | Selects (0,0), distance 1.063 | Selects (0,1), distance 0.803 |

Use each application's **Load failure example** to reproduce. Then **Apply reference rule**: both methods should agree. Squad inputs use decision ticks, not seconds; grid coordinates are cell units; hex costs are authored movement points.

## Publication remains separate

The last verified public site still serves **30** lessons. This is a prepared **35**-lesson build; source now has **40** merged native systems. Five actual Portfoliobox wrappers and corresponding registered public routes remain pending. No empty wrapper, website deployment, domain edit, GIF or motion-footage recording was performed. The five geometry browser counterparts remain backlog. Existing native owner aesthetic acceptance is separate from these browser checks.
