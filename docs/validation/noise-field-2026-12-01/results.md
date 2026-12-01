# Noise & Field Explorer — actual review, December 1, 2026

Scope: JavaScript browser teaching model and Unity 6000.5.2f1 Editor. Exported-player checks excluded by user instruction. Project 15 is reviewed, not merged or published. PR9 (project 14) merged at 6e862f2 with explicit authorization; the website remains at the approved 13-project release.

## Automated evidence

- 129 repository Node tests passed: ten new behavior tests and one 36-case compiled-output parity test.
- Actual Unity model menu: `FIELD_MODEL_PASS 4698 checks`.
- Saved-scene menu: `FIELD_SCENE_PASS one controller, no missing saved scripts`.
- Actual Unity Play menu: `FIELD_PLAY_PASS 43 scenario checks; Game=1920x1080` and `Game=900x650`. Checks cover all three success/failure paths, stale results, controls, reference reset, anti-cheat gain/wind strength, mask spacing, retry and camera presence.
- Compiled C#/JS parity compares 69,120 field numeric values, 13,824 mask flags, 12,996 trajectory points and all metrics. Actual compiled fixture retained in tests/fixtures; producer in scripts/.
- Production static build and TypeScript passed. Native runtime/Editor compile passed; reference-assembly CS1701 warnings remain from the installed compiler environment.
- No new field compile/shader error or runtime exception appears in the review log. An older unrelated Utility validation invocation error precedes the field import and is not represented as a field failure.

## Browser physical controls and visual review

Terrain: keyboard gain 0.50, Apply gives roughness 0.073 versus 0.145, maximum sampled slope 1.322 versus 2.643 and height span 0.738 versus 1.475. ArrowRight changes probe. Editing hides stale field/evidence. High-frequency stress and Apply gives roughness 0.313, maximum slope 3.385.

Wind: keyboard heading −15°, Apply gives dock error 0.492 versus 1.074, while wind RMS remains 0.376. Flight inspection End reaches 3 seconds at (2.56, −0.21); reference (1.97, 0.30). Arrow keys scrub time; direct map selection chooses the nearest stored flight point. Nothing auto-plays.

Mask: threshold 0.48 plus Apply gives 36.5% coverage versus 16.4%, 9 regions versus 13. Seed 23 plus Apply changes both field and same-seed reference. Selected versus excluded cells have explicit evidence.

Reviewed desktop 1280×900, tablet 768×1024 and mobile 390×844. Page scrollWidth equals 768 and 390 at those viewports. Final wind legend reviewed after rebuild. Captured browser error/warning log empty. Homepage has 15 studies and the new route. No measured frame-rate or cross-device performance guarantee.

## Unity physical controls and visuals

Terrain relief mesh/vertex colors reviewed at 1920×1080, all three scenarios at 900×650. Instruments scroll without blocking stage interaction. Distinct relief/plinth/pins, drone deck/dock/arrows, and coating tray/nozzles/binary patches render correctly. Controls remain manual.

- Terrain: R applies; arrow inspection selects C16/R1, slope 0.062, Space completes survey. Retry + R + direct relief click selects C14/R12, slope 0.275; Space correctly rejects against 0.250 limit. Selection marker matches the picked relief point.
- Wind: R + Launch at heading 0 rejects with 1.074 dock error. Retry; A three times gives −15°; R + Space advances exactly 0.25 model seconds. Launch completes Verified with 0.492 error inside 0.60 radius, wind strength 1 and RMS 0.376. Teal path/drone and amber reference remain visible.
- Coating: choose cutoff 0.50, R gives coverage 31.0% versus 16.4%, 14 regions versus 13. Arrow keys select C3/R1 and Space stamps. Direct pointer selects C12/R1 and Space adds second stamp. Eight Right inputs select C20/R1; Space completes Verified with three separated active sites.
- Final 43 scenario assertions rerun at compact size. Noise → NavigationCost → Noise roundtrip works through the 15-entry selector. Return starts terrain awaiting Apply, with no automatic time advance. Unity stopped in Edit mode.

Fixed before final review: upward triangle winding, correctly transformed wind-arrow sampling, flat binary coating cells, and stale-field hiding/dimming without rebuilding the full stage on pending edits. These corrections are included in the recorded source hashes.

## Captures and limits

Adjacent PNGs are actual review stills. `unity-terrain-desktop.png` is the desktop relief view; terrain/wind/mask completion and rejection stills show physical controls. `unity-play-compact-pass.png` records the compact suite; navigation-switch and return-noise show the roundtrip. Browser field/mobile/tablet images show inspected layouts. No video footage exists; planned shots/settings are in the project video brief.

This is authored value noise, not Perlin noise, weather/fluid simulation, a terrain stability assessment or material resource/performance analysis. Grid samples may alias high frequency; finite-difference slopes do not certify intervening terrain. Wind is a fixed-step kinematic point model without inertia/collision. Browser output is JavaScript, not Unity WebGL. Temporary preview server stopped after review. No deployment, domain change or exported-player execution.
