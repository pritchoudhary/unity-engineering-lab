# Coordinate Space Lab — actual acceptance, December 1, 2026

Project 20 was reviewed as three distinct browser applications and three corresponding manual Unity Editor scenarios. This milestone brings the individually reviewed total to **20**, with **19 merged** and **18 published**. Coordinate Space remains a feature-branch change; no publication or merge is inferred from acceptance.

## Automated and compiled evidence

- **178 repository Node tests pass**, including independent affine point/inverse checks over 1,000 cases, 800 nonuniform/reflected socket poses, camera yaw/pitch cases and failure guards. See `node-test-summary.txt`.
- **1,208 actual compiled C# model assertions pass**, using mcs/mono. See `model-checks.txt`.
- **28 actual compiled C#/JavaScript parity cases pass** for validity, task acceptance and application-specific geometry/evidence. Irrelevant result fields are excluded; heading comparison tolerance is 1e-5 degrees. Regenerate using `scripts/coordinate-parity.cs`; the recorded fixture is `tests/fixtures/coordinate-parity.txt`.
- Full repository Unity C# compilation against the installed Unity 6000.5.2f1 assemblies passes. The existing CS1701 assembly-reference warning remains; see `native-compile.txt`. This is not a warning-free-project claim.
- The final production static/TypeScript build passes, including 20 project routes. Build transcript was produced at `/private/tmp/coordinate-build-final.txt`.

## Actual Unity Editor checks

The native Editor model menu passed **1,208 pure checks plus 378 actual Unity Transform comparisons**. These compare point, vector, direction and inverse-point operations, nested socket position and geometric socket tangent across rotated, unequal and mirrored parent scales. Saved-scene validation found one controller and no missing saved scripts.

Final Play validation passed **42 scenario checks at 900 × 650 and 1920 × 1080** after importing the last presentation fix through Assets Refresh. `editor-markers.txt` retains the actual markers, including earlier pre-fix passes as history. The final passes supersede those earlier presentation checkpoints. Root's final active Editor-log review found no exceptions or C# errors after the Coordinate model marker. This does not certify unrelated historical logs or eliminate the existing warning noted above.

Physical control acceptance:

- **Crane:** I expresses the fixed world pad in local coordinates; R applies; F lowers; Space accepts. The solved point reaches the pad. Deliberate operation stages stay separate, with no automatic movement.
- **Dock:** R → F → Space accepts the full pose. Actual pointer interaction relocated the world receiving port, after which reapplication and placement passed. Position-only and mirrored-parent failures are covered by scenario checks and browser review.
- **Courier:** R → W → F → F → Space reaches all three pads and passes. Each directional command moves one route segment. World-axis movement misses the first pad and rejects at 0/3; retry restores the task.
- **Scene switching:** Coordinate → Spring → Coordinate through the 20-scene selector returns to awaiting Apply, with no automatic replay.

Actual visual review found overlapping compact courier pad labels. The final revision uses separate numbered badges, leader lines and brighter unlit route/pad lines. `unity-courier-before-label-fix.jpg` is an intentionally retained failure capture. `unity-courier-final-compact.jpg` records the final compact presentation. Crane/dock compact captures retain the pre-brightness presentation; the crane final desktop capture shows the final brighter lines. The final physical courier capture and final desktop crane capture supersede their earlier visual checkpoints. The earlier `unity-courier-desktop.jpg`, `unity-crane-desktop.jpg` and `unity-dock-desktop.jpg` precede the compact label refinement; do not present them as proof of the last visual revision. Final scripted 42-check passes at both sizes occurred after that import.

## Actual browser acceptance

- **Crane:** original point placement rejects at 2.049 m error; entering local (4.26, 0.51) places the tool within approximately 0.001 m. Keeping those coordinates and choosing Vector rejects at 2.236 m. Singular-scale stress produces an explicit invalid result rather than accepted zero metrics.
- **Dock:** position-only placement rejects for facing; full pose passes. Mirrored stress rejects at 86.03° heading error; full pose repairs it to approximately 0°. Keyboard movement of the receiving port clears stale evidence.
- **Courier:** unclamped diagonal input travels 5.657 m at a 1.414× speed ratio; normalized input under the same 4 m budget travels 4 m at 1.000×. Vertical-view stress rejects with an explicit ground-projection error.
- **Responsive review:** 390 px and 768 px viewports had no observed horizontal overflow in the checked lesson. Captured browser warning/error logs were empty. This is a bounded local browser check, not a mobile hardware benchmark or universal performance guarantee.
- **Final control precision:** Connector local X uses a 0.05 step; its DOM value 1.2 now matches the displayed 1.20 and model default. The earlier 0.25 step rounded the browser slider to 1.25 while the model retained 1.2; that mismatch is fixed.

The landing introduction was also corrected in this branch after the user found prediction selection unclear. Selecting a prediction now displays a checked choice and explicit instruction to test it. The actual selection → Test sequence reports 44.4% overshoot for the tested bouncy setup; changing the guess pauses and resets the run. This is a browser introduction result, not a suspension or native cargo measurement. Evidence includes `landing-prediction-selected.jpg` and its DOM snapshot.

## Boundaries and retained evidence

The browser is JavaScript and is not a Unity WebGL build. Native scope is Unity Editor import, saved scene, model/Play checks, physical controls, visual review and scene switching. Exported-player checks are excluded by the user's standing instruction. The transform lesson is planar and does not certify collision, mesh clearance, arbitrary 3D decomposition or general shear handling.

Scene: `unity/Assets/Scenes/CoordinateSpaceLab.unity`. Model/usage notes: `docs/COORDINATE-SPACE.md`. A planned faceless video brief is provided separately; these stills are not footage. No LinkedIn or YouTube upload occurred as part of this validation. No domain, Portfoliobox admin or public deployment change was made for project 20.
