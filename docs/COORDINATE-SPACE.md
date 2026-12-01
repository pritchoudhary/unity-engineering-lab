# Coordinate Space Lab

Project 20 passes the individually recorded browser and Unity Editor acceptance scope in [the actual review](validation/coordinate-space-2026-12-01/results.md). Model tests, physical controls and visual checks are reported separately; this does not certify exported players or WebGL.

Three practical jobs share a planar affine transform, `world = parentPosition + rotation × scale × local`. Angles increase counterclockwise from the first horizontal axis. The browser draws an abstract x/y work plane; native Unity maps it to world X/Z with the matching negative Y-axis yaw. These are deliberately planar lessons, not a general 3D transform decomposition.

## Place a crane tool

The suspended tool has an authored local offset under a translated, rotated, scaled gantry. Place the tip on the world target within0.1m. Point conversion includes origin and scale; vector conversion omits the origin; direction conversion omits origin and scale. The wrong operation can look plausible while landing at the wrong pad. Change one transform field, predict the new tip, then apply. An explicit inverse solve turns the desired world destination into the required local offset.

The reference uses the same current transform/target and the inverse-solved local point; it does not adopt the tested conversion method. Round-trip error only checks the invertibility/calculation, not correct task placement. A tiny round-trip error can coexist with a large destination error when the wrong conversion is selected.

Use for attachment points, authored tool offsets and scene handles. Use displacement/vector operations for differences between positions, and rotational direction operations for a heading whose length should be preserved. Do not silently invert zero scale: a collapsed dimension loses information. This lesson rejects absolute scale below1e-6 rather than inventing coordinates.

## Dock a modular socket

Align the module's socket point AND its geometric socket tangent with a target mark. Position-only alignment closes the gap but can leave the connector facing the wrong direction. The full solve first sends the desired world tangent through the inverse parent linear transform, solves the root's local rotation, then solves local translation using the rotated socket offset. Unequal and negative parent scales are supported. The acceptance limits are0.1m gap and1degree heading error.

The displayed socket axis is the tangent transformed through the full scaled linear matrix and normalized. It deliberately represents transformed geometry, including reflection. Under unequal/negative scale this is different from Unity `TransformDirection`, which uses rotation without scale. Aligning one point and one tangent does not align an entire rigid surface under shear; these lessons do not promise mesh, handedness, normal, collision or 3D roll compatibility. Choose an unscaled socket hierarchy or solve full geometry for those jobs.

The reference retains the full pose solve under the same task parameters. Repeat mirrored-parent position-only stress, inspect its zero gap and nonzero heading error, then restore the pose rule. Use for planar modular assembly and socket debugging; avoid treating angle addition as a substitute for affine geometry.

## Drive relative to a camera

A ground courier moves along the projected camera forward and right basis. The camera's projected forward is normalized; a normalized input vector prevents diagonal overspeed while retaining subunit analog magnitude. Compare the same command and travel budget under camera-relative movement, world-axis movement and raw unnormalized camera input. The reference always uses normalized camera-relative input, under the same camera and command.

The target is the intended endpoint of the current camera-relative command, not a navigation search. Camera pitch changes do not reduce ground speed. Near vertical forward projection (absolute cosine below1e-4) is rejected explicitly; no arbitrary fallback heading is inferred. Production controllers often preserve their previous usable ground basis or derive one from another camera axis, but that policy must be deliberate and tested.

Use for ground movement and editor fly/drive controls. This is a flat-plane displacement lesson with explicit commands: it does not supply gravity, slopes, collision, acceleration, navigation or camera roll. Speed ratio is actual movement length divided by intended analog magnitude; zero input reports0and cannot complete a movement task. Raw diagonal input at(1,1)travels√2as far as normalized input.

## Unity mapping and verification

- [TransformPoint](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/transform/transformpoint): point includes position, rotation and scale.
- [TransformVector](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/transform/transformvector): geometric displacement includes rotation and scale, omitting position.
- [TransformDirection](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/transform/transformdirection): rotational direction omits position and scale.
- World-to-local placement maps to `InverseTransformPoint`; full geometric socket tangents map through a linear matrix or `TransformVector`, not rotational `transform.forward` alone.

These linked Unity docs establish API semantics; the lab's original equations, tasks, art and tests are independently authored. JavaScript browser lessons are not Unity WebGL builds. Native Editor, saved-scene, physical-control and visual results must be recorded separately. Exported-player checks are excluded by the user's standing instruction. No footage exists until an actual capture is recorded.
