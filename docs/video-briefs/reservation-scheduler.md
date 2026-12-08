# Reservation Scheduler — faceless video brief

Status: planned shots only. No video/GIF footage has been recorded for this project. Native stills are in `validation/operations-2026-12-08/`; browser screenshots are separate JavaScript demonstrations. No export, upload or publication.

Viewer question: **Who can use this space, and when?** Assumes basic game development, not the solver’s terminology.

Visual hook: Opposing bookings overlap while a same-direction convoy is allowed: occupancy alone is not the whole rule.

Plain-language explanation: Book shared space under authored time rules. You control policy, clearance/headway, first-request delay and the rehearsal clock. The scheduler chooses feasible start slots and resource bays; success means respecting those rules while exposing waiting, deadline misses and unserved requests.

Analogy: allocating preparations, rooms or jobs before acting. Its limit: these are small authored deterministic worlds, not production logistics or emergency planning.

## Applications and controlled comparison

| Application | Practical job | Controlled evidence |
|---|---|---|
| Shared workbench | Four jobs share one exclusive machine with a setup gap | Clearance 1, delay 0: request-only starts have 6 conflicting pairs; reference has 0 |
| One-lane crossing | Same-direction convoys need headway; opposing traffic must clear the crossing | Clearance 1, delay 0: request-only has 3 conflicting pairs; reference has 0 |
| Tidal docking bays | Respect bay eligibility, North opening windows [0,5) and [9,20), and South [4,20) | Clearance 1, delay 0: request-only has 2 conflicting pairs; reference has 0 |

Reproducible shot sequence: Use clearance 1, delay 0. Compare request-only and checked bookings in all three jobs; show the bridge directions, then dock opening windows. Repair; increase delay to 3 and inspect changed waiting/deadlines. One slot is authored model time, not measured runtime.

Failure/recovery: Prepare failure, inspect booking conflicts, then repair using identical requests. Increase clearance 1→3 or delay 0→3→6. Check waiting and missed deadlines rather than assuming conflict-free means timely. Native F cycles delay 0→3→6→0; browser exposes every integer 0–6. Native world Step/Stress/Repair consoles and keyboard alternatives operate the same model.

Viewer challenge: Can you keep the bridge conflict-free while reducing waiting? Explain any deadline that still misses.

## Screen and narration plan

1. Show the practical job and ask the viewer to predict the result. Keep the screen paused.
2. Show the same inputs under each named policy and call out the measurable trade-off in one short sentence.
3. Change one rule; step, pause and inspect the consequence. Use a simple diagram for the constraint that changed.
4. Transfer to the other two applications, explaining their different inputs and constraints.
5. Show the failure and recovery, state the limits, then pose the viewer challenge.

Use large labels/cursor highlights, screen recordings and diagrams; optional voice-over, no face camera. A muted version must remain understandable. Narration method and upload cadence remain undecided; plan for the post-April review. Record exact capture paths and commit only after footage exists.

Scope/attribution: original lab models, props and materials. No external art/music required. Do not capture credentials, private editor panels or unrelated work. Limits: Use as a game gate/workstation/window-booking teaching model. Avoid real traffic/port safety decisions, continuous physical collision assumptions, global deadline optimization or distributed authoritative booking. Transform boats/carts rehearse a schedule; they do not simulate vehicle physics. Waiting/finished actors are parked separately so a held safe schedule does not visually stack them.

Validation identity: Unity 6000.5.2f1 Editor and separate local production browser build, evidence under `validation/operations-2026-12-08/`. Source hashes there identify checked assets; no native recording is claimed from browser evidence.
