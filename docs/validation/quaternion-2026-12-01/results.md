# Quaternion Rotation Lab — actual acceptance, December 1, 2026

Project 21 has three distinct applications: rate-limited turret tracking, craft-local banking and authored inspection-camera orientation handoff. Browser lessons and the native Unity Editor implementation have separate recorded review scopes. Current totals are **21 reviewed, 20 merged, 20 live**. Project21 remains unmerged and unpublished; next is Inverse Kinematics Lab, with four implementations remaining toward25.

## Automated and compiled checks

- **188 repository Node tests pass.** New rotation tests include1,000 independent axis-matrix cases,500 Rodrigues-vector cases, look-direction grids, shortest-SLERP progress/sign invariants,180 bounded turret traces and400 local-bank compositions.
- **1,259 actual compiled C# assertions and77 compiled C#/JavaScript parity cases pass.** The fixture includes endpoint quaternions, rotated basis vectors, validity/acceptance, metrics and sampled traces. Regenerate with `scripts/quaternion-parity.cs`.
- All102 repository Unity C# source files compile against installed Unity6000.5.2f1 assemblies. The existing CS1701 reference warning remains; see `native-compile.txt`. This is not a warning-free-project claim.
- Production static build and TypeScript pass for21 project routes after rebasing onto merged main24687f5. The final native-only validation-oracle qualification does not alter the browser build.

## Actual Unity Editor review

Saved-scene validation found one RotationLab controller and no missing saved scripts. Final model validation passed **1,259 pure checks plus1,200 actual Unity Quaternion comparisons**. Play validation passed **36 scenario checks at1920×1080 and900×650**. Actual markers are retained in `editor-markers.txt`; the count is36, not the earlier planned estimate.

An initial model-menu run failed its equivalent-sign SLERP comparison. Actual diagnostic identified case90: endpoint dot≈2.78e−17, exact180° separation, with a180° midpoint difference between float Unity and the double model. At this nonunique tie there are two equally short arcs. The final oracle keeps strict path-orientation equality outside |normalized dot|<1e−6. Only that narrow tie checks unit length and angular distance to both endpoints at the same progress; RotateTowards uses the corresponding angular budget. The model/browser behavior was not changed, no checks were removed, and the count remains1,200. Root refreshed the actual Editor and reran the model menu successfully after this correction. The initial failure remains historical evidence; final success does not erase it.

Physical controls and visual review:

- Turret R → ten separate F commands → Space completed the task. The first F advanced0.1s with17.84° remaining, demonstrating an increment rather than a full-turn teleport. A bearing-arrow command changed−170° to−165° and cleared prior progress.
- Banking R → three F commands → Space completed all three orientation gates. The UI distinguishes base course heading from the currently exercised gate heading.
- Handoff S negated the target quaternion representation; R → three F samples → Space completed the task. The UI distinguishes preview weight from the exercised sample weight. At900×650 the raw rule rejected, then Retry and shortest-SLERP repair completed the same exercise.
- Quaternion → Spring → Quaternion through the21-scene selector returned paused and awaiting Apply. Play was stopped after review.

Actual captures include desktop turret/bank/handoff, the first turret increment, compact handoff failure/repair and the scene return. The reference ghost advances at the same elapsed turret time through local-space renderers; craft geometry uses its forward axis consistently. These are Editor stills, not exported-player or WebGL footage.

## Actual browser review

- Turret shortest rotation reached0° final gap with45°/s peak rate. Raw unwrapped component stepping missed by about65° and reached63.64°/s spatial rate. Reducing the limit to5°/s left17.34° gap. Vertical90° aim explicitly rejected the ambiguous world-up basis. Manual0.1s inspection was exercised.
- World-axis banking differed by30.63° in orientation,26.41° at the nose and30.58° at the up axis. Craft-local banking matched the reference. A keyboard bank change30° →35° hid stale evidence.
- Raw handoff differed by180° at the default intermediate pose; the raw mixture length was about0.186. Shortest-SLERP matched the reference. Negating the endpoint representation retained21.39° progress for the reviewed nonambiguous pair. Antipodal raw zero rejected; shortest-SLERP repaired the same-orientation request.
- Responsive review measured content width matching actual viewport width at1280,768 and390px; no horizontal overflow was observed. Mobile handoff Apply passed with0° mismatch. Captured warning/error logs were empty. This is a bounded local review, not mobile-hardware performance certification.

Capture dimensions are retained honestly: `browser-bank-1280-actual.jpg` is1280×900, `browser-bank-768.jpg` is768×540, and `browser-handoff-390.jpg` is390×844. Earlier viewport override attempts did not apply: the former misleading1280/desktop filenames have been renamed `browser-bank-538-attempt.jpg` and `browser-bank-538-initial.jpg`; both are538×768. They do not establish1280px review. Temporary overrides were reset and the user's public-site tab restored.

## Boundaries

The raw component-mix comparison is deliberately uncorrected and is not Unity Quaternion.Lerp. World-axis roll is valid when that is the intended frame; it fails this craft-local brief. Turret rotation omits servo acceleration, joints, interception and ballistics. Craft orientation does not simulate aerodynamics or clearance. Camera handoff blends orientation only and does not solve camera translation/collision. Exact180° endpoint pairs require an authored route preference if a unique turn direction matters.

The browser is JavaScript, not a Unity WebGL build. Native acceptance is Unity Editor import, saved scene, actual API/model/Play checks, physical controls, visual review and scene switching. Exported-player checks remain excluded by user instruction. No project21 video footage, upload, public deployment or domain/admin change occurred. Preview server stopped; Unity left in Edit mode.
