# Flood Fill & Regions — faceless video brief

Viewer question: Why does a paint bucket leak, and what does that have to do with rooms and noisy masks?

Visual hook: the same selected paint panel fills48 cells at tolerance0.10, then spills across a neck at tolerance0.60, reaching105. Freeze the frame before revealing why. Follow with a room exit turning reachable after one gate cell changes and two habitat patches surviving a global area filter. Planned screen recordings/diagrams only; no footage exists.

Plain-language idea: decide which cells are eligible, then follow allowed neighbor connections. Like finding everyone reachable through a set of open doors. Limitation: a grid connection is not physical clearance, and a corner-touch rule may join cells a real character could not pass between.

## Three applications

- Paint selection: source68/C5R5, fixed seed intensity0.22, cardinal adjacency. Compare tolerance0.10→0.20→0.60:48/49/105 reached,0/1/57 spill cells. Emphasize that every pixel is compared with the original seed value, not the last visited neighbor.
- Room repair: source34/C3R3, exit157/C14R10. Show70 reachable cells/2 components, then toggle gate88/C9R6 and explicitly rebuild:131 reachable/1 component/exit reached. Failure: block the source instead; no silent seed relocation.
- Habitat cleanup: threshold0.60, cardinal adjacency, source34. Minimum1 retains25 cells including specks; minimum8 retains18 cells across two9-cell patches, removing7. Inspect34 and40 in different retained labels and140 in the rejected4-cell speck. Explain why seed-only flood would reach just one9-cell patch.

## Controlled comparison, stress and failure

Keep16×12 grid, source and edits fixed during a one-control comparison. Reference wording: original unedited fixture with default controls, retaining the active source. A repair comparison changes the input; do not say both masks are identical. Labels are IDs, not rankings.

Change only cardinal→diagonal with habitat threshold0.60/minimum8: corner contacts join two large patches and three singleton cells into21 connected cells; retained area becomes21. Failure: this corner rule does not enforce physical no-corner-cut movement.

Then reset and show the multi-control habitat stress (threshold0.50, diagonaltrue, minimum1):28 eligible/retained cells,2 global components,24 in the seed component. Do not attribute this combined change to one parameter. Paint leakage and blocked-room seed provide short explicit failure/retry shots.

Viewer challenge: contain the paint without erasing its panel; reconnect the room by changing one useful cell; retain both large habitat patches while removing the small speck. Explain why the same seed flood is insufficient for that last job.

## Planned shots and explanation

1. Prediction card beside a partially revealed paint frontier. Manual Step/Complete only.
2. Close-up of seed intensity and eligibility rule; a near-neighbor chain cannot creep past the fixed tolerance.
3. Swap to room plan; show the gate before and after repair, with exit status.
4. Swap to habitat map; color each component and count all retained patches.
5. Diagram four versus eight neighbors and the corner case.
6. Failure montage and reset; end with the three-part viewer challenge.

Use screen recordings and diagrams with optional voice-over, no face camera. Large captions must carry the lesson when muted. Keep code secondary until the visual rule is clear. Distinguish JavaScript browser imagery from actual Unity Editor Play imagery; no exported-player footage is required.

Capture status: no footage recorded. Pure-model checks: nine behavior tests, one18-case actual compiled parity test and21,233 compiled C# assertions. Integration review must record source revision, viewport, controls, source index, edit IDs and actual capture paths when footage is made. Existing review stills should not be called video.

No third-party art/music/code reused by this model. Exclude admin windows, credentials, unrelated work and personal files from capture. Narration method, post-April release cadence and upload schedule remain undecided. Do not upload or publish from this brief.


Actual review stills: `../validation/regions-2026-12-01/unity-paint-final-compact.png`, `unity-rooms-final-compact.png`, `unity-habitat-final-compact.png` and `browser-paint-mobile.png` in that directory. [Acceptance record](../validation/regions-2026-12-01/results.md) gives exact controls and sizes. These are PNGs, not recordings. Native40assertions pass at900×650/1920×1080; physical tasks and scene switching reviewed. No footage or player exports.
