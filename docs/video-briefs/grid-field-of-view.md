# Grid Field-of-View — video brief

Status: video planning only. Native Editor model/Play, control and bounded desktop/compact review completed December14. Actual stills exist under validation/native-tactical-five-2026-12-14/captures; no recorded footage exists. No Unity player or WebGL footage claimed.

Viewer question: Does an explored room mean you can still see what is inside?

Visual hook: show the prepared failure and the fixed-input reference together; pause on the first different decision, then reveal the rule that caused it.

Plain explanation: Opaque walls and a gate constrain current sight. Explored tiles retain memory. Compare exact segment-cell blocking with a permissive centre-line approximation. Touched corners are conservatively blocked.

Applications: Explore connected rooms, See through thinning smoke, Remember without revealing.

Controlled comparison and viewer challenge: Keep geometry and observer fixed; change smoke opacity. Challenge: move the observer until one fewer smoke cell changes the visibility result.

Failure case: Reference accumulates opacity; failure ignores smoke. This is a discrete opacity budget, not volumetric rendering.

Screen-recording plan: capture the authored native Game view at physical resolution and Scale 1 after actual visual/control review; include a deliberate pointer input, one useful tuning change, failure, repair and repeatable reset. Use simple coordinate/decision diagrams where helpful. Optional voice-over; no face camera. No capture path recorded until footage actually exists.

Scope: Use for grid fog-of-war, stale observation memory and discrete visibility reasoning. Avoid claiming renderer occlusion, volumetric light scattering or real-world sensor accuracy. Revealing actual truth is an explicit inspection aid.

Narration method and release cadence undecided. Do not publish or upload.


### December14 native presentation revision

Plan recording with the named task, Plan/Angled camera and Detail/Overview controls. Keep the task panel and camera strip outside the captured lesson area; introduce the current and reference method names before comparing. Use repeatable task-card settings and show one intentional failure and its repair. Native Game-view stills are review evidence only; no new motion footage, GIF or exported-player validation is claimed. Prefer the final captures in `validation/native-clarity-ten-2026-12-14` when planning a faceless recording. Owner visual acceptance remains open.


### December 14 — browser counterpart

A browser teaching version now contains the same three practical applications and controlled shortcut/reference comparisons. See `lib/tactical-lessons.ts` for exact viewer questions, challenges, useful settings and failure explanations. Record the prepared failure before applying the reference rule; retain the same world inputs. Browser playback is JavaScript/SVG and must be labelled separately from native Unity footage. Browser review stills belong in `validation/web-tactical-35-2026-12-14`; no new GIF or motion footage is claimed. Planned optional voice-over and faceless screen diagrams remain unchanged.
