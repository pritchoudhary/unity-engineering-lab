# Geometry browser release candidate — December 21, 2026

Current public catalog:35. Candidate catalog:40. Five new browser counterparts implement the already merged native Geometric Queries, Convex Hull & Bounds, Polygon Triangulation, Runtime Mesh Deformation and Signed Distance Fields. Native PR38 (Mesh Simplification / Voronoi) remains independent and unmerged; this work adds no distinct new engineering systems.

## Actual checks

-313local Node tests passed with zero failures/skips. Seven new tests cover analytical query/contact cases, convex containment/bounds, convex SAT false positives, concave floor area and cutouts, invalid polygon rejection, pinned rest-space deformation, localized sculpting, distance signs/bore/band, rover clearance, determinism and source-input immutability.
-151controlled primitive input sets compared with the merged C# GeometryModels using installed Unity Mono:2,567numeric comparisons, tolerance1e-7. This is model parity, not a new Unity Editor execution or complete native UI/application parity.
-TypeScript no-emit check passed. Standard production and final embed builds passed;40project routes generated. Final static export audit found72referenced assets, no missing hashed assets after decoding URL-encoded paths, and no forbidden Unity/C#/PDF/environment/source-map/database exports. Candidate export size6,840,350bytes. Static inspection is not an HTTP/browser interaction check.
-Model edit costs measured over100Node evaluate calls per task after8warmups, saved in model-cost.json. These are Node model costs only; browser rendering/input latency, allocation and FPS are unverified.
-Headless Chrome on the final localhost static embed export:30failure/repair flows (15tasks ×1280px/390px), same-input repair, invalid-outline rejection, no horizontal overflow and buttons≥44px. Final console/page error collection is empty. Captured all15candidate task views at both widths and reviewed the contact sheets; no diagram/control overlap observed in these bounded layouts.
-Additional actual browser checks passed for all five lessons: pointer dragging, coordinate sliders and keyboard nudges; corner selection where available; deformation/rover Step, Play, Pause, timeline, Reset time, blur and offscreen pause. SDF Inside/Edge/Outside presets passed after moving the collar, for both composition applications. These are automated headless browser checks, not manual authenticated Chrome or Portfoliobox checks.
-Fixed a multi-child SVG title hydration failure and rounded serialized SVG polygon coordinates to avoid server/browser floating-point attribute differences. Browser checks also caught hard-coded SDF probe presets becoming incorrect after moving the collar; presets now sample and bisect the current field.
-GitHub shell network access recovered with full access, and the source branch pushed successfully. No source merge, artifact deployment, Portfoliobox page change or public URL registration performed. Temporary local servers were stopped after checks.

## Implemented behavior and deliberate limits

Fifteen tasks provide named shortcut/reference rules on identical edited inputs. Controls include point dragging, selected-corner and coordinate alternatives, tuning, held reset, failure/repair, stress fixtures, guide and challenges. Repair retains input, setting, stress and timeline. Trial controls step/pause/reset and request pause on blur, hidden tab or offscreen workbench. Automated local browser interaction checks are recorded in browser-flows.json and browser-controls.json; authenticated parent-domain checks remain pending.

Browser rail shortcut includes all four endpoints; the older native demonstration shortcut omits the final endpoint in its segment loop. The correct clamped segment projection primitive agrees. Do not describe all legacy shortcut outputs as identical; native cleanup belongs in its own reviewed/Editor-validated change.

The deformation model evaluates825vertices from rest; the SVG display is a sparse mesh for legibility. No FEM/material simulation is implied. SDF contour and area are sampled. Smooth composition is distance-like; rover clearance uses a custom planar gradient guard with a0.30m circular footprint, not Rigidbody response or general navigation. Triangulation supports simple polygons and rejects crossed/duplicate boundaries, not separate holes/GIS robustness. Hull/SAT are planar convex operations.

## Publication gate still open

Computer/browser-control tools are absent from the active session. Plugin discovery found no direct Portfoliobox connector. A cloud browser would require a separate sign-in and cannot reuse the user's existing personal Chrome session automatically. The logged-in local admin has not been inspected or modified.

Before publishing: create five Portfoliobox pages with each page's own generated VERIFY marker; register exact saved URLs; build/review source and compiled artifacts; retain previous immutable assets; update homepage embed version and verify40count/canonical navigation and every new real parent-domain route. Do not infer validation from a model pass or build.

Prepared wrapper fragments and exact pending metadata are in publication/geometry-40. They contain no copied/fabricated VERIFY marker and are not live pages. Source branch is feat/web-geometry-40. Leave the PR draft until publication wiring and parent-domain acceptance are complete. Existing user request authorizes preparing more portfolio projects; keep concrete merge/release review requirements in AGENTS.md visible at the final handoff.

No new Unity Editor, exported player, WebGL, GIF, MP4, YouTube recording or LinkedIn publication claim. Existing video briefs now distinguish this browser candidate and planned recordings from native stills. Preserved unrelated POST-HISTORY.md changes and node_modules symlink.

Reproduction scripts: browser-flows.mjs and browser-controls.mjs. Requires Playwright (installed outside this repo for QA) and installed Chrome, plus a static server for the generated out/ directory at127.0.0.1:3299. Set LAB_PLAYWRIGHT_MODULE to a Playwright ESM entry or install it where Node can resolve it. No personal browser profile is used. An initial controls-script locator error was corrected; the subsequent SDF preset failure was a real product issue and fixed before the final pass. browser-controls.txt and browser-tests.txt contain final successful runs.
