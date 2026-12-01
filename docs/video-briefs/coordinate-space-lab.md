# Coordinate Space Lab — planned faceless explanation

Status: shot list and reproducible settings prepared. No footage has been recorded. Browser lesson is JavaScript; native Unity Editor evidence must be recorded separately. Exported-player checks are excluded by user instruction. No upload or publication is authorized by this brief.

## Viewer question and hook

“Why does the same coordinate put an object in the wrong place?” Assumes familiarity with moving an object, not matrices. Start with a crane tool apparently missing a receiver despite plausible inspector numbers; reveal the rotated parent axes. Then show a connector reaching its port while pointing the wrong way, and a diagonal courier command travelling too far.

Plain explanation: a coordinate is an address in a particular frame. A point carries an origin; a displacement is scaled and rotated; a direction is only rotated. Analogy: a seat number only works if you also know which carriage it belongs to. Limitation: a geometric transform also rotates, scales and can mirror axes; it is more than a label change.

## Three applications and controlled settings

1. **Crane tool placement.** Parent origin (-2, -1) m, angle 35°, scale (1.5, 0.8), target (3, 3) m. Original local tool (3, 1.5) misses. Inverse-solved local coordinate is approximately (4.26004, 0.51091) m; set precise fields to (4.26, 0.51), apply Point, then keep those numbers and compare Vector and Direction. Tolerance 0.1 m. Compare exact error only after running the current build; these settings are a capture plan, not recorded measurements.
2. **Modular connector docking.** Same parent transform; local connector (1.2, 0.4) m, local bearing 25°, receiving position (3, 3) m and required tangent bearing 115°. Compare Full pose with Position only. Both may hit the target point; heading distinguishes usable docking. Change only parent X scale to -1.5 to show why inverse-linear tangent conversion matters under a mirror. Pose tolerances: 0.1 m and 1°.
3. **Camera-relative courier.** Start (-3, -2) m, camera ground bearing 60°, pitch 35°, command distance 4 m. Forward input (0, 1), then forward-right (1, 1). Compare normalized camera-relative, world-axis and unclamped camera input using the same command. The raw method is an unclamped grounded input, not a 3D pitched-flight simulation. Ground projection becomes undefined at 90° pitch and is explicitly rejected.

Reference rule stays fixed under the same active task parameters: inverse-solved point for crane, full connector pose for docking, normalized grounded camera steering for courier. The reference does not adopt the method being tested.

## Visual sequence and optional voice-over

- **0:00 Hook:** missed tool, wrong connector bearing, long diagonal courier trace. Large labels “Which frame?” and “Which operation?”
- **0:20 Predict:** freeze two plausible tool locations; ask which one includes the crane origin.
- **0:40 Explain:** reveal world and parent axes. Overlay “Point: origin + rotation + scale,” “Vector: rotation + scale,” “Direction: rotation.” Introduce API names only after the pictures.
- **1:40 Change one thing:** enter solved local tool numbers and apply each method. Keep target, parent and tool values visible throughout.
- **2:40 Transfer to docking:** first align position, then add facing. Show that non-uniform scale means subtracting world angles alone is insufficient; the target tangent must first pass through the inverse parent linear transform.
- **4:00 Transfer to movement:** rotate camera bearing, issue one manual command, compare the three traces. Show why a diagonal input is clamped.
- **5:10 Limits:** scale X zero, then camera pitch 90°. Keep the explicit invalid state visible; do not imply a guessed fallback or successful movement.
- **5:40 Viewer challenge:** move the parent without moving the receiving target, solve the local tool coordinate, then explain why the old coordinate fails. Optional second challenge: predict diagonal travel before applying.

## Evidence and capture checklist

Record from the final reviewed commit, noting source hash, application, method and parameter values in the capture log. Capture browser and Unity separately with their build identity and actual results. Inspect compact text readability and leave enough pause for captions. Planned files: none created; no actual recording paths exist. Still screenshots from validation, when available, are evidence and must not be described as video footage.

Use screen recordings, simple diagrams, cursor highlights and optional voice-over; no face camera. Keep all meaning visible with sound muted. Narration method and upload cadence remain undecided. Use original geometric diagrams; no external art/music is needed. Exclude credentials, private accounts, unrelated projects and desktop notifications.

Concept/API references are in docs/COORDINATE-SPACE.md. Do not present the browser as a Unity WebGL build, certify collision/clearance from pose alignment, or claim arbitrary 3D shear is solved by this planar lesson.
