# Influence Map Lab — video brief

Status: video planning only. Native Editor model/Play, control and bounded desktop/compact review completed December14. Actual stills exist under validation/native-tactical-five-2026-12-14/captures; no recorded footage exists. No Unity player or WebGL footage claimed.

Viewer question: Why can the shortest route be a bad delivery route?

Visual hook: show the prepared failure and the fixed-input reference together; pause on the first different decision, then reveal the rule that caused it.

Plain explanation: An open relay deck has a radial pressure field. A courier trades path length for exposure. Prepare failure ignores pressure; repair weights each step by 1 + penalty × field. Default routes take 10 vs 18 steps and peak pressure 1 vs 0.

Applications: Pressure-aware courier, Resource attraction, Retreat through a corridor.

Controlled comparison and viewer challenge: Keep map, start and destination fixed; change only pressure penalty from 0 to 5. Challenge: move danger until the longer route no longer wins.

Failure case: Failure believes the empty nearby site still has stock. Repair uses actual stock: it chooses the northern stocked site in the prepared setup.

Screen-recording plan: capture the authored native Game view at physical resolution and Scale 1 after actual visual/control review; include a deliberate pointer input, one useful tuning change, failure, repair and repeatable reset. Use simple coordinate/decision diagrams where helpful. Optional voice-over; no face camera. No capture path recorded until footage actually exists.

Scope: Use for tactical movement and resource scoring on small bounded maps. Avoid treating a hand-authored pressure field as a learned threat model or a guarantee of safety. This is a 99-cell deterministic teaching model, not NavMesh avoidance.

Narration method and release cadence undecided. Do not publish or upload.


### December14 native presentation revision

Plan recording with the named task, Plan/Angled camera and Detail/Overview controls. Keep the task panel and camera strip outside the captured lesson area; introduce the current and reference method names before comparing. Use repeatable task-card settings and show one intentional failure and its repair. Native Game-view stills are review evidence only; no new motion footage, GIF or exported-player validation is claimed. Prefer the final captures in `validation/native-clarity-ten-2026-12-14` when planning a faceless recording. Owner visual acceptance remains open.
