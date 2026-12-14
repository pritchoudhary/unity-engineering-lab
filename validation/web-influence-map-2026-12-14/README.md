# Influence Map website review

Actual compiled browser lesson, not a Unity WebGL export or public deployment. Candidate branch `feat/web-native-ten`; native PR33 has merged separately. Live site remains 30 lessons; this branch builds 31.

- Node suite: 293 passed, 0 failed/skipped. Includes 324 exact-route C# parity snapshots across all applications, beacon corners/centre, weights, shortcut policies and gate states; numeric comparisons tolerate 1e-9.
- Typecheck, standard production build and Portfoliobox embed build pass. Static audit finds 31 project HTML pages with titles and no exported C#/Unity/project-log files.
- Actual browser checks: delivery shortcut 10 steps/peak 1.00 versus 18/0.00; stale resource report selects 0 actual items versus 5; closed-gate shortcut 14/.74 versus 16/.21; repair produces expected matching results. Keyboard movement changes the beacon coordinate; manual step, deliberate playback/pause and repeatable failure loading work.
- At 390px: document width 390px, lab width 346px and no buttons shorter than 44px. At 1280px: document width 1280px, workbench width 1152px. No horizontal overflow; final captured warning/error log empty. These are desktop browser viewport checks, not physical-device or live-embed certification.
- Original browser screenshots: `delivery-desktop.jpg` (1152×669 workspace crop), `delivery-mobile.jpg`. They are actual captures, not illustrative renders.
- Isolated Node solver benchmark: 1000 samples, mean .025 ms/p95 .031 ms/max .094 ms. This measures only the 99-cell synchronous model, not browser latency, rendering or FPS. Playback reuses precomputed routes rather than rerunning search on animation ticks.

Model weights are authored preferences. The radial danger field does not model occlusion, probability of damage, physical safety or crowd avoidance. Resource scores do not provide atomic ownership. The three applications distinguish routing, resource eligibility/selection, and hard traversal restrictions.

The new public-domain wrapper is pending. No Portfoliobox admin write, artifact publication, domain change or social upload occurred. Temporary server 3294 was stopped after review. Nine further browser lessons remain in the 40-lesson rollout.
