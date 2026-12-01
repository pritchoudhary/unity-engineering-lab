# Wave Function Collapse Lab — faceless video brief

Viewer question: If every tile fits its neighbors, why can the finished level still fail?

Visual hook: a completed room or street plan with clean seams but no usable route to the destination. Then pin two incompatible neighbors and watch one domain lose every option. Planned sequence only; no footage exists.

Plain-language idea: every placement reduces what can fit next to it. Think of assembling a mosaic while keeping a tray of possible pieces for each gap. Limitation: local fit does not prove a sensible global layout, and biased choice is not a quota.

## Multiple applications

- Interior authoring: door sockets and sealed boundaries. Compare a single changed pin with unchanged seed and weights; inspect access after local completion.
- Street planning: road sockets, endpoints and junction pressure. Compare one branching weight while preserving seed and pins, then measure connectivity rather than judging road density alone.
- Mosaic/material composition: categorical edge matching and accent distribution. Compare accent preference against the original rules and measure actual coverage; show why a preference cannot promise an exact percentage.

## Planned teaching sequence

1. Predict whether locally matching tiles guarantee a complete route.
2. Inspect an unresolved cell’s allowed pieces; take one explicit observation and highlight which neighbor domains shrink.
3. Show the smallest-domain heuristic. Explain that this lab uses option count, rather than Shannon entropy.
4. Finish the same seed, inspect local completion, then run the separate domain-specific audit.
5. Pin a repeatable incompatible pair. Freeze on a zero-option cell and explain contradiction; reset deliberately.
6. Transfer the principle across interiors, roads and material seams with distinct constraints.
7. Viewer challenge: recover a usable route without assuming fewer seams or more branches automatically improves the design.

Reproducible seed, pins, tile IDs, weights, observation count, measured metrics and source revision must be added from actual acceptance. Keep reference pin semantics explicit. Do not imply automatic backtracking or guarantee a solution for arbitrary rules.

Capture status: planned only. No video files or capture paths exist. Use screen recordings and labeled diagrams with optional voice-over, no face camera. Distinguish browser JavaScript from Unity Editor imagery; review PNGs are stills. No exported-player tests or footage required.

Reference: [Maxim Gumin’s WaveFunctionCollapse](https://github.com/mxgmn/WaveFunctionCollapse). Original bounded educational code/art; do not reuse third-party tiles/music without attribution and permission. Exclude admin credentials and unrelated projects from captures. Narration method and post-April cadence remain undecided; no uploads.


## Reproducible planned comparisons

Interior seed17/original12pins: Propagate0choices, Observe1choice, then Finish65choices. Finished audit:80assigned,0seammismatch,16floor networks,12/70reachable. Highlight four required room ends23/43/26/46 and exit38; explain the58uncertified floor cells.

Street seed2: compare branch1→0.1→4 with endpoint pins31/38unchanged. Junctions16→2→42; route reachable→blocked→reachable. Only the original setting meets the18junction budget. Show the optional dashed route overlay on request; matching-port route is not physical clearance.

Mosaic seed0: accent1→4 changes all-light tile count1→2 and light-edge-side coverage40%→41.25%. Label coverage precisely; it is not pixel area. Then load the incompatible adjacent pin pair and stop at the first empty domain.

Browser review stills and recorded local performance sample exist in `docs/validation/wfc-2026-12-01/`; they are not video footage. Actual Unity acceptance now passes model/scene checks,39Play assertions at900×650/1920×1080, physical tasks, pin rejection and scene roundtrip. Still no video footage.
