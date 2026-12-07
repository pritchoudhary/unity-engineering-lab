# Spring native review — December 3, 2026

Actual Unity 6000.5.2f1, existing isolated review project `outputs/inverse-kinematics-source/unity`. Canonical branch: `fix/ik-practical-guidance`, existing PR22. This is a bounded implementation with **physical review incomplete**, not another project or an accepted replacement.

## Implemented

- Cargo dock: drag a release, run two parallel carriages, compare damping against a critical reference with identical mass, stiffness and impulses.
- Interrupted selection: Model / Lighting / Audio stations change selection immediately while the moving highlight retains position and velocity. The reference receives the same destination history.
- Camera follow: drive one actor with two actual Unity Cameras observing it. Compare tunable follow against a fixed 1kg / stiffness25 / critical reference. Inspect lag and full actor bounds against a 5% viewport margin.

Original native geometry/materials, actual Transforms, collider picking and Camera viewports use the existing original spring integrator at 240Hz. No Unity Joint, Cinemachine, Rigidbody controller, production UI Toolkit or obstacle avoidance is claimed. The dock pauses outside illustrated travel; decorative rails are not physical stops. Replay stops after four seconds; manual responses pause once both responses settle. No scenario starts automatically.

## Executed checks

- **25 Editor Play checks at 900×650** after final import: deliberate start, equal inputs, independent critical closed form, impulse equality, settling/failure tasks, tuning invalidation, fixed-step/frame cap, menu gating, immediate selection, retained interruption velocity, reproducible command history, manual settle pause, actual Camera transforms/aspects/bounds, normalized actor drive, focus cancellation and case reset.
- Saved-scene reopen: **307 components /96 renderers**; required references, scripts and supported materials present.
- **200 Node tests pass**, zero failures (3521.649083ms). This is regression coverage, not physical native input validation.
- `reviewed-source.json` records byte-matched SHA-256 of 22 copied scripts/meta/scene/material/settings files. `native-verdicts.txt` contains only relevant native verdict/input lines. Earlier 24-check run is superseded by the final 25-check run.

## Physical observations and remaining checks

At compact size, physically dragged cargo to approximately0.9805m: both responses shared the release with zero velocity and remained paused. Started Replay and observed different bouncy/critical responses. Physically clicked Audio→Model→Lighting; actual selection updated immediately and the retained interruption velocity was −11.2164m/s. `compact-cargo-running.png` is an actual Editor still.

Pointer input subsequently returned Computer Use `noWindowsAvailable`. Native accessibility menus remained usable for final import, Play validation, scene reopening and Save Project. The cause is not established; asked the user to unlock/foreground Unity. Physical camera drive/floor picking, station collider picking, impulse/tuning/help controls, desktop layout and runtime scene-switch returns remain unverified. Controlled focus/drive checks do not replace those checks. No claim of full physical or aesthetic acceptance.

SpringStudio is registered as an additional review scene and reachable through Tools → Engineering Lab → Open Spring Response Studio (Review). Existing SpringLab remains the shared selector destination until physical review completes. No exported player, WebGL, footage, website publication or preview server. Unity left in Edit mode on SpringStudio.
