# Unity Engineering Lab LinkedIn continuity

## Latest confirmed post

**Ballistics Lab** — confirmed by Pritish on December 7, 2026 as the last post he published. Publication date, public post URL and exact final copy have not been supplied. Existing `03-ballistics.txt` is a draft reference, not proof of the published wording.

The next post must continue from Ballistics, rather than introduce itself as following the Spring introduction. A possible transition is from predicting a projectile's fixed flight to steering an agent that can adjust its motion. Choose the final topic after the authorized 25-project release is complete.

## Standing workflow

After each post we prepare or Pritish confirms publishing, update this file with topic, status, continuity with the previous confirmed post, confirmed final copy/path, direct lab URL, GIF paths/settings and actual publication URL/date when known. Keep drafted, approved and published states distinct. Never infer that a prepared draft was posted. Read this file before drafting the next post.

Every post uses #UnityEngineeringLab. Future GIFs follow `GIF-STANDARD.md`: 3840×1440, synchronized comparisons, 3–5 seconds (default 4), branded hashtag, no bottom explanation/error captions, individually downloadable GIFs with MP4 counterparts. Record model versus Unity footage honestly.

## Active request

December 7: finish 25 distinct projects merged and live, then prepare the next story-linked LinkedIn post and its GIFs. Draft and media preparation only; Pritish posts manually. Do not publish to LinkedIn automatically.


## Prepared follow-up — Steering Behaviors (December 7, 2026)

Status: drafted with rendered media; not approved or confirmed published. Continues Ballistics prediction into continuously corrected agent movement. Copy: `04-steering.txt`. Direct URL: https://www.pritishchoudhary.com/unityengineeringlab-steeringbehaviors . Three actual-model vector comparisons: arrival(slowRadius0.5/2m), avoidance(lookAhead0.2/1.5s), pursuit(prediction0/2s). Speed3m/s, acceleration4m/s²; source defaults/model hashes and sample times in capture-manifest.json. These are browser-model animations, not Unity recordings.

Local media directory: `/Users/pritishchoudhary/Documents/Codex/2026-10-29/le/steering-linkedin-2026-12-07/`. Files: arrival-4k.gif, avoidance-4k.gif, pursuit-4k.gif and matching.mp4 files. All GIFs3840×1440,20fps,80frames,4seconds, #UnityEngineeringLab, no explanatory footer. Fully decoded/verified; representative decoded stills inspected. Reproduce with `node scripts/render-steering-linkedin.mjs <output-directory>`. Publication date/URL remain unknown; Ballistics remains the latest confirmed published post until Pritish confirms otherwise.


### Steering media revision 2 — user rejected revision 1

Pritish rejected the first GIF set as unclear, especially the visually similar0s/2s pursuit. Revision2 adds explicit decision cues, matched arrival close-up and actual status evidence, with3seconds of playback plus1second held at the comparison endpoint. Arrival shows3.40–5.40model seconds; avoidance1.30–8.20; pursuit0–6.90. Pursuit now holds pursuer speed2m/s and acceleration2m/s² fixed, comparing only prediction0/2s. Actual full-run interception times7.34522/6.70852s; left is still chasing at6.90s, not permanently unable to catch.

Use the revised files only: `/Users/pritishchoudhary/Documents/Codex/2026-10-29/le/steering-linkedin-2026-12-07-v2/` with arrival-4k.gif, avoidance-4k.gif, pursuit-4k.gif and matchingMP4s. Original revision1 files retained but superseded. Revised copy remains04-steering.txt, also copied to the revision2media folder. Draft awaiting review; not confirmed published. Ballistics remains the latest confirmed published topic.
