# How do stations divide space, connect neighbors and estimate an unsampled value?

Status: planned faceless Unity Editor episode; no footage recorded or uploaded. Optional voice-over; narration method and upload cadence remain undecided. Browser counterpart is not implemented.

- Viewer question: How do stations divide space, connect neighbors and estimate an unsampled value?
- Visual hook: Two cable clusters become one while station positions stay fixed.
- Plain explanation: The same points define nearest-site cells and empty-circle neighbor triangles; weights can blend a value inside a triangle.
- Applications: Service territory; station neighbor graph; weather interpolation.
- Controlled comparison: Keep the eight fixture stations fixed. Compare X-only ownership, nearest-two links or nearest-sample temperature with their named reference.
- Failure case: Duplicate a station, make sites collinear or move the weather probe outside the hull.
- Viewer challenge: Move one station and predict which cells and cables change.

Planned shots: wide view establishing the practical job; cursor-highlighted direct interaction; labeled before/reference comparison; one changed variable; visible failure and recovery; quiet final challenge card. Keep task names, units and reference names legible without audio. Use screen recordings and diagrams, no face camera.

Reproduce from the saved scene and task sequence in `docs/NATIVE-SPATIAL-CRAFT.md`. Retain actual commit identity, inputs and measured evidence when recording. Still validation captures under `validation/native-mesh-voronoi/captures/` are screenshots, not footage. Actual recording paths: none. Do not present this as WebGL or an exported-player validation.

Voice-over plan: state the practical problem, ask for a prediction, explain the shared idea, show the same inputs under two rules, transfer to the other applications and demonstrate the limit before the challenge. Use original lab artwork; no third-party music or account/private screens. Add captions/transcript at production time. May launch selection depends on actual acceptance and the post-April review.
