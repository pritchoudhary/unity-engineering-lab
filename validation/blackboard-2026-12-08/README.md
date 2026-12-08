# Knowledge Store — actual December8 validation

Independent feature branch feat/blackboard-knowledge-store based on merged product main c9f2b809. Public catalog/site remain25projects. Behavior Tree Debugger is a separate unmerged PR28; do not count either as a release.

## Model and web checks

- Full `npm test`:262pass,0fail,0skip on this independent branch. Includes10knowledge behavior/stress tests and a native parity test that executes14C#assertions and compares1,008exact state snapshots across3jobs×2memorylifetimes×3delays×2leases×2orderingpolicies×14ticks. Other tests are the existing251-test base. This is not a combined retest of PR28.
- TypeScript and production static export pass, including the noindex review route.
- Actual browser controls: sighting at5ticks gives stale5versus2and reference expired; radio at3ticks gives station3versus7with1reference rejection; resource at6ticks gives0versus1collected, waited6versus2. Repair and external-empty stress produces0collected/1blocked for both; final UI reports Rack empty rather than a sentinel station number.
- Final390px review: document width390, no horizontal overflow, captions14px; captured warnings/errors none. [Mobile still](browser-mobile.png). No browser build is presented as Unity footage.

## Actual Unity Editor checks

Unity6000.5.2f1 imported the original source and saved KnowledgeLab with three settings. Final verdicts:14model assertions,99reference/material checks across85renderers,15Play contracts. [Sanitized verdicts](editor-verdicts.txt); [checked source hashes](source-sha256.txt). A first Play assertion used exact float equality and failed on a Transform readback; it was corrected to1e-5tolerance and rerun. No physics equivalence is implied.

Physical review:
- Native three-job comparison recipes with Prepare/Space, tab switches and visible side-by-side consequences.
- Actual world console clicks for Observe/Hide; stored report remains unchanged after hidden target motion.
- Compact button input, Run, policy repair, optional diagnostics scrolling and keyboard E/F/I/Space/1–3. Final E/F/G rack-empty stress blocks collection for both.
- Runtime navigation visually confirmed Knowledge→Rope→Spring→Knowledge, returning held at tick0. Shared old menu clamps upward selection at its first row; use scrolling to reach new rows. No old menu behavior was silently changed.
- Reviewed1920×1080and900×650atScale1. Text was legible with no observed overlap; diagnostic overlay intentionally covers part of the world until closed. [Desktop resource comparison](unity-resource-desktop.png) predates final keyboard labels; [final compact still](unity-compact.png).

Some pointer attempts after changing Game presets lost effective Editor focus and produced negative Game coordinates. Re-raising/refocusing the actual Editor restored input; keyboard alternatives were added and physically checked. Temporary pointer logging was confined to the review project and removed before the final source check. Task-local auto-review bridge removed afterward. Review project includes both independent candidates in its registry; source branch includes only this new entry, so preserve both when integrating PR28 and this PR.

Limits: native all-policy-corner visual acceptance and quantitative CPU/GC profiling remain open; no aesthetic approval, zero-allocation, FPS or production-readiness claim. Existing Rope navigation emits the known disabled-Audio-module warning. Historical unrelated module errors in the long-lived Editor log predate this test window. No exported-player/WebGL build, video recording, publication or merge. Preview stopped after QA.

## Authorized merge acceptance follow-up

User explicitly requested reaching30merged projects on December8. Additional actual Editor sweep passed360parameter/state checks (3jobs×10parameter settings×12ticks). A task-local ProfilerRecorder probe sampled180rendered Editor frames while cycling jobs and stepping. Both counters valid: Editor-global main-thread mean2.5852ms, GC mean21,075bytes/frame, peak76,761bytes/frame. These include the Editor and probe; they are not isolated lab CPU cost, an FPS guarantee or zero-allocation claim. Raw values: acceptance-profile.txt. Temporary probe removed.

Previously reviewed default/failure/repair and layout slices remain the visual evidence; no exhaustive visual sweep or aesthetic approval is claimed. This closes the named bounded acceptance/profiling milestone, while older native polish remains ongoing. Merge is now explicitly authorized by the user; publication is still separate.
