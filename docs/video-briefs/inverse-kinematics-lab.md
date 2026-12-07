# Inverse Kinematics Lab — planned video brief

Viewer question: **If the hand reaches, why does the pose still look wrong?**

Visual hook: put a foot’s ankle exactly on its solved target while its horizontal sole cuts through a 30° slope. Freeze the zero ankle gap beside +12.5 cm heel / −12.5 cm toe gaps, then match the ground orientation and repeat. This is a static geometric demonstration, not gait or balance.

Plain explanation: forward kinematics starts with joint angles and finds the tip. Inverse kinematics starts with a desired contact and works backward. Bone lengths, bend choices, contact orientation and joint stops still matter. More iterations are a work budget, not a guarantee.

Three applications and controlled comparisons:

1. Handle reach: root (0,0), target (1.4,1.2) m, links 1.1/0.9 m. Compare bend +1/−1 with everything else fixed. Both reach; only one meets the marked elbow guide. Move target to (2.5,1.5) to expose the outer reach limit without stretching.
2. Foot contact: hip 1.8 m, sole contact x=.6 m, ground base y=0, slope 30°, two 1 m links, ankle offset .12 m, sole length .5 m. Compare horizontal versus ground-aligned sole; do not change the contact or leg solve between shots. Show signed perpendicular gaps.
3. Tool chain: lengths 1/.8/.6 m, initial local angles 20°/55°/−35°, target (1.3,1.1) m, local stops ±110°. Scrub sweep zero through the bounded eight-sweep solve against the same-seed 80-sweep reference. Tighten stops to ±15° as the repeatable failure. State that the higher-budget reference is local, not a global optimum.

Viewer challenge: make both sole gaps smaller than 2 cm without hiding a positional reach error; then explain why changing a solver budget cannot remove a mechanical stop.

Planned format: screen recordings and close diagrams, captions and optional voice-over; no face camera. Label browser footage and native Unity Editor footage separately. No macOS/WebGL player validation or footage is implied. Narration and publication cadence remain undecided.

Actual material: validation/ik-2026-12-03 contains browser/native stills and test evidence. No animated footage has been recorded. Any future LinkedIn GIF must follow the saved 3840×1440, 20 fps, 3–5 second standard with #UnityEngineeringLab and no bottom explanation panel.

Unity mapping reference: [Unity Animation Rigging Two Bone IK](https://docs.unity.cn/Packages/com.unity.animation.rigging@1.3/manual/constraints/TwoBoneIKConstraint.html). The package mapping is guidance; this lab uses an original planar analytic/CCD solver and does not claim package equivalence or an installed Animation Rigging constraint.


December3 native redesign carryover: a separate IKStudio prototype now demonstrates actual3D Transform reaches, collider-normal foot placement and hinge-constrained tool reach. Plan future shots around moving the handle/bend hint, changing the ramp slope and relaxing a robot stop. Keep target/input fixed for comparisons. These are plans; the current validation folder contains stills only. No production character animation, Animation Rigging package, Unity player or WebGL footage is validated. Finish art, comparison instruments, physical review and the native quality gate before recording.


Native polish checkpoint: IKStudio now includes the three directly operated3D contexts, fixed same-input x-ray comparisons and task evidence. Native stills/control/profiling evidence exists in validation/ik-native-polish-2026-12-03. Planned shots: handle + mint hint with fixed+Z reference; level/aligned sole on30° ramp; ±20°/±125° robot stops with identical target and32sweeps. No footage has been recorded. Keep original browser footage and this Unity Editor implementation clearly distinguished; no exported player/WebGL validation. Owner visual review remains open.
