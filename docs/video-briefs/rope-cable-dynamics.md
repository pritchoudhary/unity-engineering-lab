# Rope & Cable Dynamics — planned faceless explanation

**Viewer question:** Why does the same rope behave differently when I move an anchor, add a hanger or attach a load?

**One idea:** A visual cable is many little links that repeatedly try to recover their intended lengths. Pinning different points changes which links can move. Analogy: a chain of people maintaining arm's-length spacing; it does not describe real material stress, friction or collisions.

**Visual hook:** One orange cable drops into a vehicle envelope; adding a central hanger restores clearance without shortening it. Cut to a winch lifting a pallet and a loaded footbridge sagging. Show recognizable objects before the solver diagram.

## Controlled comparisons

| Planned shot | Reproducible sequence | Explanation |
|---|---|---|
| Winch dock | 3 kg, 8 passes, slack ×1.00, Reset, run four seconds; repeat ×1.40 | Available length determines the hanging payload height; its base must clear the shelf. |
| Service gantry | 3 kg, 8 passes, slack ×1.25, support off, Reset, four seconds; support on, identical replay | An added pin makes two shorter hanging spans. This is a fixed hanger, not a sliding pulley. |
| Canal bridge | 3 kg, 8 passes, slack ×1.05 then ×1.40, four seconds each | The same constraint rule controls a distributed span and center load; available length permits sag. |
| Solver limit | Same bridge inputs at 1 pass vs fixed 24-pass reference | Numerical stretch is residual error, not a physical elasticity measurement. |
| Failure and recovery | Each Try failure → run four seconds → Repair → same run | Negative clearance remains visible because collisions are outside this model. |

**Viewer challenge:** Can you protect the vehicle envelope at ×1.25 cable length using only one extra anchor? Then remove it and explain the result without saying “the physics is different.”

**Narration / action:** “A cable is a row of distance constraints.” Highlight one pair. “Gravity predicts motion; each pass fixes part of the link error.” Step once. “Anchors decide which points cannot move.” Toggle hanger. “More passes can improve the approximation, but they cannot add missing collision physics.” Show crossing and the reference.

Plan clean screen captures, a link/pin diagram and optional voice-over, no face camera. Use readable labels and muted-readable captions. Narration method, upload cadence and final shot timing remain undecided. Native footage must be labeled only after actual Editor verification; browser captures must be labeled as the browser model. No exported-player checks.

**Capture status:** Planned only. No footage or GIF paths exist from this worker. Actual validation logs live under `validation/rope-cable/`; they are not video captures. Record the actual commit and settings alongside any future capture. Existing LinkedIn GIF format: high resolution, 3–5 seconds, no explanatory bottom panel, `#UnityEngineeringLab` branding; do not claim files exist until generated.

All model code, diagrams and primitive-based scene props in this project are original. No third-party image, audio or model assets. Exclude account information and unrelated application windows from eventual recordings. No posting/uploading is authorized by this brief.
