# State Machine Workbench — faceless video brief

Viewer question: Why does the same button work now but fail a moment later?

Hook: attempt a close request while the bay sensor is blocked, then clear it and request again. Freeze the two event reasons beside the same door. Planned video, not recorded footage.

Plain explanation: an input asks for an action; the current phase and a guard decide whether it can happen. A timer can change the phase even without another button press. Analogy: a traffic signal permits movement only in the right phase; limitation: the lab does not model real traffic or safety redundancy.

Three applications: cancel a brief guard sighting before confirmation; reverse an obstructed loading-bay closure; reject an early pulse release and a repeated press during cooldown. Show each scene and decision separately, with no face camera.

Controlled comparison: same input sequence against a fixed 1.5-second reference, then 0.5/3-second timing. Keep the event order and explicit advance steps unchanged. Browser timing edits replay inputs, while the current native draft resets them; use the native stress recipe for fair comparison. Explain this UI difference in recording preparation.

Failure case: a faster alert confirms a brief sighting; a long charge rejects a previously valid release. Obstruction must override a close request regardless of travel duration.

Viewer challenge: load each stress test, predict the first event where tuned/reference policies disagree, then identify its guard or timer. Do not infer safety or animation correctness from a state label.

Shot sequence: recognizable input failure → event/state diagram → one timing change → three applications → rejected-input evidence → viewer challenge. Use optional voice-over, large captions and clear cursor focus; make the explanation understandable muted. Include a simple event/guard/state diagram and a timer boundary marker.

Capture status: actual browser review still `docs/validation/state-machine-2026-11-30/browser-pulse.png`; no video footage exists. Actual Editor stills now exist in `docs/validation/fsm-native-2026-11-30/`: `guard-complete.png`, `door-obstruction.png`, `pulse-direct-hold.png`, and the three `final-desktop-*.png` views. No exported-player capture exists yet. Browser is JavaScript; Editor rendering/input was reviewed separately; model tests do not establish exported-player rendering. Record exact commit, viewport and input sequence only when actual footage is made.

Original code, SVG and primitive geometry. No external music/art/narration provider chosen. Narration method and May launch cadence remain undecided; no upload or publication authorized.
