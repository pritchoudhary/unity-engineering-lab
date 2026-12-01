# Procedural Dungeon Builder — faceless video brief

Viewer question: Why can a generated level look connected and still be impossible to finish?

Visual hook: a continuous vault floor, an exit and a key on the wrong side of its own locked gate. Ask whether a character can finish before showing the legal reachability overlay. Planned shot only; no footage exists.

Plain-language explanation: generation produces possible space; validation checks whether the rules allow someone to use it. Compare it to a building plan with a key left inside the locked room. The analogy omits consumable keys, one-way doors and changing world state.

## Applications and controlled comparisons

- Seed17 rooms: hold six room anchors and corridor width1 fixed. Compare links2→5: four floor components become one, and the exit acquires a39-step route. Seed changes room dimensions, not anchor positions.
- Seed17 cave: initial wall density0.43, three synchronous smoothing rounds. Compare largest-region filtering on/off while retaining other settings; inspect area discarded rather than assuming fewer components is automatically better. Stress density0.60/smoothing0/filteroff is a separate multi-control failure.
- Vault: compare first-key shift0→8, bypassfalse. A connected136-cell floor becomes legally unfinishable. Show the distinction between a cell flood and `(cell,keys)` search. Then enable bypass to reveal a route that reaches the exit without respecting both gate requirements.

Viewer challenge: reconnect all six rooms, retain a useful cave rather than a tiny connected speck, and restore legal key ordering without adding a bypass.

## Planned sequence

1. Show a route drawing stop at the locked gate; freeze on the unreachable key.
2. Show room anchors and carve just one missing connection; count all floor components, not just exit success.
3. Show a cave before/after one smoothing round. Explain that every cell reads the previous round, not partly updated neighbors.
4. Remove all but the largest cave component and compare lost floor area.
5. Diagram a key bit added to the explorer state. Return to the locked gate and finish the legal route.
6. Show the bypass failure, restore constraints and end with the viewer challenge.

Use screen recordings and simple diagrams with optional voice-over, no face camera. Large captions should make the lesson understandable muted. Label browser JavaScript separately from actual Unity Editor captures. Exported-player tests are excluded; no WebGL footage claim.

Capture status: planned only. No recordings or actual capture paths exist. Add exact source revision, seed, controls and outcomes when footage is captured; keep review stills separate. Narration method and post-April upload cadence remain undecided. Do not upload or publish.

Attribution: original bounded educational generators, reusing this repository’s Flood Fill & Regions connectivity helpers. No third-party artwork/music. Exclude credentials, private admin screens and unrelated projects from recordings.


Implementation review now recorded in [acceptance evidence](../validation/dungeon-2026-12-01/results.md):158Node tests,247420C#assertions,27compiled parity cases,41EditorPlaychecks at900×650/1920×1080 and physical tasks/scene roundtrip. Actual PNG review stills are in that directory; they are not footage. Planned shot list remains unrecorded.
