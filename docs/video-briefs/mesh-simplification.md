# What should survive when you remove triangles?

Status: planned faceless Unity Editor episode; no footage recorded or uploaded. Optional voice-over; narration method and upload cadence remain undecided. Browser counterpart is not implemented.

- Viewer question: What should survive when you remove triangles?
- Visual hook: A beacon loses its antenna, a terrain seam opens and a courier stops at an apparently open arch.
- Plain explanation: Vertex clustering groups nearby samples; protecting important samples keeps features at a triangle cost.
- Applications: Beacon LOD; terrain borders; collision proxies.
- Controlled comparison: Keep grid size 1.60 m fixed. Load failure, inspect candidate, apply reference, then inspect the original from the same camera.
- Failure case: Increase grid size and explain why protecting an antenna does not preserve the whole shape.
- Viewer challenge: Try to lower triangles without moving the terrain edge.

Planned shots: wide view establishing the practical job; cursor-highlighted direct interaction; labeled before/reference comparison; one changed variable; visible failure and recovery; quiet final challenge card. Keep task names, units and reference names legible without audio. Use screen recordings and diagrams, no face camera.

Reproduce from the saved scene and task sequence in `docs/NATIVE-SPATIAL-CRAFT.md`. Retain actual commit identity, inputs and measured evidence when recording. Still validation captures under `validation/native-mesh-voronoi/captures/` are screenshots, not footage. Actual recording paths: none. Do not present this as WebGL or an exported-player validation.

Voice-over plan: state the practical problem, ask for a prediction, explain the shared idea, show the same inputs under two rules, transfer to the other applications and demonstrate the limit before the challenge. Use original lab artwork; no third-party music or account/private screens. Add captions/transcript at production time. May launch selection depends on actual acceptance and the post-April review.
