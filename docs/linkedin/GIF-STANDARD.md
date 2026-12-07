# Unity Engineering Lab GIF standard

Standing user preference confirmed December 1, 2026: use this approved format for all future Unity Engineering Lab GIFs. Change the format only when the user asks.

## Format and timing

- Render at3840×1440 pixels,20fps, looping. Default4seconds/80frames; permitted duration3–5seconds.
- Render vector artwork at the delivery resolution or capture sufficiently detailed original footage. Do not enlarge low-resolution raster captures and call them high resolution.
- Present two clearly labeled settings side by side, synchronized to the same simulation moments. Hold the task/input fixed and vary one useful tuning parameter.
- Show the complete useful comparison within the short clip, rather than playing the two settings sequentially.
- Display simulation time and playback multiplier. If model time is compressed, label it accurately; the approved suspension clip shows8seconds at2× in a4second GIF.

## Visual structure

- Light cream background, dark green typography/panel headers, rust/orange motion accents, clear high-contrast labels, rounded comparison panels.
- Scenario title at the upper left; **#UnityEngineeringLab** at the upper right in every GIF.
- Compact shared-condition line below the title; simulation time/playback rate on the right.
- Matching left/right setting bars immediately above large, aligned animation panels. Include parameter values and units where appropriate.
- Remove bottom explanation panels, lesson paragraphs, takeaway overlays, technical error-at-time captions and extra footer branding. Explain the lesson in the LinkedIn post. Keep only diagram labels needed to identify objects/reference frames.
- No whole-page browser chrome, long prose controls or tiny text that distracts from the comparison.

## Evidence, checks and delivery

- Use actual working experiment states. Save settings, source/provenance, sample times, output hashes and capture paths. Do not invent motion or validation.
- Distinguish browser teaching-model/vector demonstrations from native Unity or WebGL footage. Encoded playback is not realtime performance evidence.
- Verify actual dimensions, frame count and duration; fully decode each GIF and visually inspect representative decoded frames for clipping, legibility, alignment and footer removal.
- Deliver individual downloadable GIF files and show inline previews. Retain corresponding high-quality MP4 files as additional exports.
- Do not publish or upload media without user authorization.

## Approved local visual references

The existing Spring introduction GIFs establish the visual format. Their high-resolution assets remain in the working draft and are not included in this content-planning PR:

- `media/spring-intro-2026-12-01/hires/suspension-4k.gif`: damper 500 vs 1800 N·s/m, identical road input.
- `media/spring-intro-2026-12-01/hires/interface-4k.gif`: damping ratio 0.30 vs 1.00, stiffness 55, identical selection changes.
- `media/spring-intro-2026-12-01/hires/camera-4k.gif`: stiffness 15 vs 25, damping ratio 0.70, identical runner motion.
- Local provenance: `media/spring-intro-2026-12-01/hires/capture-manifest.json`.

For discrete inspection lessons, use an accurately labelled presentation/replay clock rather than inventing simulated time or implying measured scan performance.


## Clarity revision — December 7, 2026

User rejected the first Steering set because the mechanism/outcome was unclear and the 0s/2s pursuit looked the same. High resolution alone is insufficient. Every future comparison must show the changed decision explicitly (braking zone, sensing horizon or steering aim), keep important event markers readable, and include a short final hold for interpretation. Use a matched close-up when a full-journey view hides the useful difference. Choose revealing settings from the actual model; if a measured difference is small, disclose it and do not invent motion or a universal winner. Sparse in-scene status/evidence badges and diagram labels are allowed for this clarity revision; explanatory footer paragraphs remain excluded. Label playback windows/rates and holds accurately. Do not call a run that intercepts later a failed pursuit. Keep 3–5second duration, 4K delivery, hashtag, same-input comparisons, provenance and full decode checks.
