# Collision Response Lab

This project explores three isolated contact laws through different jobs. It is an **original event-time analytical model**, displayed by native Unity Transforms and browser SVG. Neither version is a PhysX simulation or a substitute for a complete rigid-body solver.

## Practical applications

| Job | Inputs and fixed reference | Useful evidence and deliberate failure |
| --- | --- | --- |
| Receiving tray drop test | Height0.2–3m; restitution0–1. Mint always e0.40 at the same release. | First rebound = e² × release height; energy fraction e². Keep rebound below0.35m. Stress:e0.95 overshoots the guard. Heights measure centre displacement from the resting centre, not the top of the ball. |
| Inclined unloading deck | Entry speed0–5m/s; slope0–25°; kinetic friction0–1. Mint uses μ0.35 at the same speed/slope. | Stop within2.5m and4s. Acceleration g(sinθ−μcosθ); static friction is explicitly μ+0.10. Stress:μ0.05 on8° accelerates through the bay. Native travel is measured along the surface, not its horizontal projection. |
| Two-cart transfer | Launcher/receiver0.25–8kg, restitution0–1, launch speed0–5m/s. Reference receiver2kg/e0.40; same launcher mass/speed. | Receiver must reach1.5–3m/s while launcher does not reverse. Compare momentum before/at4s. Stress:receiver8kg/e0.90 sends the launcher backward. No impulse is claimed before actual event time; very slow launches may not contact inside4s. |

Nothing starts or switches automatically. Web controls include Run/Pause, Step0.1s, reset and timeline inspection. Native includes Space, RightArrow step and R reset, with equivalent buttons. Drag the copper drop sample before releasing it. Click the copper parcel/cart to run. Losing application focus pauses the native trial and cancels dragging. Tuning clears prior attempts. The trial ends at4s.

## Unity setup

Import the source, then run **Tools → Engineering Lab → Create Collision Response Lab**. The generator saves `Assets/Scenes/CollisionResponseLab.unity` and original materials/rounded meshes under `Assets/CollisionResponse/Art`. It deliberately does not edit shared build settings; reviewed integration must register the saved scene and shared selector.

Open the saved scene through **Open Collision Response Lab**. Three distinct practical 3D settings contain selectable actors, fixed mint comparisons, lighting and material hierarchy. The right instrument panel scrolls; fonts render at actual native pixel sizes without GUI.matrix text scaling. Collider raycasts select world objects; no Rigidbody simulation is hidden behind the comparison.

Menus:
- **Validate Collision Response Models** — event timing, rebound, stopping, momentum/energy sweeps and finite traces.
- **Validate Collision Response Play** — deliberate start, native actor mapping, time steps, failure/reset and focus pause for each context.
- **Validate Collision Response Scene** — saved controller, camera, actors, comparison and material references.

Native Editor import/scene generation, Play checks, actual controls, compact/desktop visual review and scene switching must be performed before claiming native readiness. Source compilation is not that proof. Exported-player checks are excluded by the user's instruction.

## Limits and implementation mapping

Drop has one contact normal, no air drag/spin; rebound speed below0.015m/s settles. Sliding uses an ideal planar deck and no rotation/rolling. Impact is one frictionless head-on contact with no walls or further body-body collisions. The visible native rail is finite; moving bodies are allowed to leave it, with an explicit notice rather than teleportation. Browser offscreen markers identify positions outside its rail window.

Unity PhysicMaterial/Rigidbody setups additionally depend on combine rules, contact offsets, thresholds, rotational inertia and the engine solver. The event-time laws here help developers predict isolated behavior and identify when those broader assumptions matter. They do not certify material values or a production physics setup.

## Public integration copy (prepared, not registered here)

- Slug:`collision-response-lab`; title:Collision Response Lab; proposed project25.
- Category:Physics / Contact Response.
- Question:How does one contact become a bounce, a brake or a transfer of motion?
- Hook:Make contact. Understand the change in motion.
- Payoff:Land a sample, stop a parcel and transfer motion between carts.
- Applications:Receiving-tray rebound / Inclined-deck braking / Two-cart impulse transfer.
- First change:Hold the input fixed and change restitution, friction or receiving mass separately.
- Compare:First rebound height and energy fraction; stopping distance/time; before/after momentum and signed cart velocities.
- Failure:High restitution clears the tray guard; low friction cannot stop on the slope; a heavy receiver can reverse the launcher.
- Status must reflect actual root review; this workstream only compiles and tests source/model behavior.
