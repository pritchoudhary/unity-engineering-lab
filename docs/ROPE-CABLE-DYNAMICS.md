# Rope & Cable Dynamics

Project 24 proposal: `rope-cable-dynamics`. A chain can serve very different jobs when its anchors and load locations change. This is an original educational planar position-based model, not Unity joint physics, a structural solver or an exported player.

## Three actual jobs

| Application | Person controls | Solver does | Useful result / repeatable challenge |
|---|---|---|---|
| Cargo winch | Orange trolley (drag or arrows), available length, payload mass | One pinned end transfers the payload constraint corrections through 16 links | At slack 1.00 and 3 kg, run four seconds; pallet base clears 0.30 m shelf. Repeat at 1.40 and inspect the crossing. |
| Service cable | Central hanger (click or button), available length | Two end pins, optionally one fixed center pin; no sliding over support | Use slack 1.25, run without the hanger; enable hanger and replay same length. Protect the 1.75 m vehicle envelope. |
| Inspection bridge | Center test load (drag vertically changes kg, or buttons), available length | Two end pins with inverse-mass-weighted center load | Compare slack 1.05 vs 1.40 at 3 kg; inspect centerline clearance over 0.75 m water envelope. |

The cable is a sequence of 17 particles / 16 equal-rest-length distance constraints. Each 1/120 s step predicts Verlet positions with gravity 9.81 m/s² and retains 0.995 of previous velocity. Alternating forward/backward constraint sweeps reduce each link's distance error. Free nodes are 0.2 kg; the cargo/bridge center is 0.5–8 kg. The scalar available-length multiplier is 1.00–1.50; the user selects 1–24 passes per step. The supported cable pins its existing center node; it does not resolve collisions or wrap around obstacles.

## Evidence and comparison

Orange uses selected passes; mint uses 24 passes with the **same** initial geometry, pins, mass, anchor edits, impulse and elapsed simulated time. Mint is a numerical reference, not physical ground truth. With 24 passes selected, both paths coincide. Constraint residual is the maximum `abs(actualLength - restLength) / restLength`; it is numerical error, **not cable strain, tension or safe load**.

Winch clearance is modeled cable endpoint y minus 0.50 m (pallet bottom offset) minus the 0.30 m shelf. Routing/bridge clearance is the lowest cable/deck centerline minus the marked 1.75 / 0.75 m envelope. Physical thickness, vehicle collisions, deck rigidity and water collision are not resolved. Geometric crossings remain visible as the failure, rather than silently adding unsupported contact behavior.

Each application has explicit Run, Pause, Reset, Step, Repeatable impulse, Try failure and Repair controls. Tuning resets both models and pauses. A repeatable stress subtracts a sinusoidal horizontal 2.5 m/s velocity impulse from prior positions, identically in both models. Playback pauses at twelve simulated seconds. Focus loss pauses native playback and releases drag. No scenario auto-cycles.

The failure preset uses 1 pass, 1.40 available-length multiplier, 8 kg and no middle support; all three cross their marked envelope after four seconds. Repair uses 8 passes, 3 kg, support available and slack 1.00 / 1.12 / 1.05 respectively; all three restore positive clearance. Change one variable yourself after observing the combined failure preset to identify each contribution.

## Measured model examples

Original JS solver, four simulated seconds, 8 passes, 3 kg, no impulse:

| Case | Setting | Clearance | Largest residual |
|---|---|---:|---:|
| Winch | length ×1.00 | +0.1696 m | 2.3212% |
| Winch | length ×1.40 | −1.1314 m | 1.5173% |
| Service cable | ×1.12, unsupported | +0.0114 m | 0.2845% |
| Service cable | ×1.12, supported | +0.9470 m | 0.1236% |
| Bridge | length ×1.05 | +0.7222 m | 1.1189% |
| Bridge | length ×1.40 | −1.8234 m | 0.4124% |

These are deterministic model outcomes, not native performance measurements or structural predictions. The default unsupported service cable barely clears the centerline envelope; use ×1.25 to demonstrate a clear obstruction and recovery.

## Learning tasks / use and avoid

1. Predict whether shortening a winch cable raises or lowers its pallet, then inspect the actual base clearance. Move the trolley; note that changing its anchor does not teleport the load.
2. Predict whether the same total cable length hangs lower with or without a pinned center support. Keep all other values identical. Explain why the two spans are different boundary conditions.
3. Add bridge mass without changing its available length. Compare coarse versus 24-pass link error; extra numerical stretch should not be mistaken for a more elastic material.
4. Use the same impulse in both paths and step through recovery. Find a cable length that keeps clearance, then vary passes to expose the cost/accuracy choice.

Use for visual hanging props, stylized cable spans and bridge prototypes with authored supports. Choose an appropriate engine joint/rope implementation for collisions, bending, self-contact or pulley motion; choose engineering analysis for real lifting, load ratings or structural design. None of those capabilities are claimed by this model.

## Unity implementation and review

- Original C# double-precision solver: `unity/Assets/RopeCable/RopeModel.cs`, independent of Unity APIs.
- Native scene controller uses Transform attachments, LineRenderer cables, native-pixel IMGUI, Camera.ScreenPointToRay projected to a known XY plane, direct trolley/support/load controls, and generated three-dimensional crane, delivery van and canal deck props.
- No Rigidbody, joint force, Physics collision or material elasticity is used. Planks are visual attachments to particles.
- Tools → Engineering Lab → **Generate Rope Cable Scene** saves `Assets/Scenes/RopeCableLab.unity` and original materials in `Assets/RopeCable/Art`.
- **Open Rope Cable Lab**, **Validate Rope Cable Models**, **Validate Rope Cable Scene**, **Validate Rope Cable Play** are separate menus.
- Scene checks require all three saved stages, one controller, camera/cable/node references and no missing components. Play checks compare exact same-input paths, deliberate playback, stress, reset, trolley control, support release and all three failure/repair sequences.
- Physical drag/key/button, scroll, compact/desktop composition, actual sharpness, focus loss and scene switching still require the real Editor review. Standalone compilation and model checks do not certify these.

## Browser and integration

`components/RopeCableStudy.tsx` and its CSS module implement the browser experience. The isolated review route is `/review/rope-cable-dynamics/`. The root integration owner adds the catalog/guide/experiment routing and custom-domain aliases after review; this branch does not mutate shared registries. Native and web versions use their respective original solver, not an embedded WebGL player. No deployment or exported-player checks have been run by this project worker.
