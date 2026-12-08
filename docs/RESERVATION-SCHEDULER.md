# Reservation Scheduler

Source milestone 59 from the existing 100-project backlog. Browser review route: `/review/reservation-scheduler/`; saved Unity scene: `unity/Assets/Scenes/ReservationLab.unity`. It is separate from the 25 published lessons and is not a Unity WebGL build.

## The practical job

Book shared space under authored time rules. You control policy, clearance/headway, first-request delay and the rehearsal clock. The scheduler chooses feasible start slots and resource bays; success means respecting those rules while exposing waiting, deadline misses and unserved requests.

| Application | Job and constraint | Repeatable evidence |
|---|---|---|
| Shared workbench | Four jobs share one exclusive machine with a setup gap | Clearance 1, delay 0: request-only starts have 6 conflicting pairs; reference has 0 |
| One-lane crossing | Same-direction convoys need headway; opposing traffic must clear the crossing | Clearance 1, delay 0: request-only has 3 conflicting pairs; reference has 0 |
| Tidal docking bays | Respect bay eligibility, North opening windows [0,5) and [9,20), and South [4,20) | Clearance 1, delay 0: request-only has 2 conflicting pairs; reference has 0 |

## Method and reference

Deterministic input-order earliest-feasible integer-slot placement is the reference. It is not a global optimum or fair scheduler. Failure policy ignores pair conflicts while still respecting resource eligibility and opening windows. Intervals are half-open. Same-direction bridge occupancy may overlap if start-time headway is sufficient; opposite directions use occupancy clearance. Start search ends at slot 24; bay service must fit its opening window. Report conflicting job pairs, sum of request-to-start waiting slots, missed deadlines, unserved jobs and finish slot.

## Try, break, recover

Prepare failure, inspect booking conflicts, then repair using identical requests. Increase clearance 1→3 or delay 0→3→6. Check waiting and missed deadlines rather than assuming conflict-free means timely. Native F cycles delay 0→3→6→0; browser exposes every integer 0–6. Native world Step/Stress/Repair consoles and keyboard alternatives operate the same model.

Challenge: Can you keep the bridge conflict-free while reducing waiting? Explain any deadline that still misses.

## Unity operation

Open the saved scene in Unity 6000.5.2f1 and enter Play. Everything starts held; choose an application with tabs or 1/2/3. Space steps, R resets, F applies stress, I shows optional diagnostics, M opens all labs (arrows/Enter navigate). GOAP E replans; the other labs use P to run/pause at two model slots per second. World consoles offer Step/Stress/Repair. GOAP station Colliders apply actions with prerequisite checks. Allocation lets you click worker then task to toggle its route. Focus loss pauses rehearsal; selecting a scene or case does not auto-run.

Original scene props/materials, Camera framing, Transform staging, Collider raycasts and LineRenderers are used. Runtime text draws at actual pixel sizes, without a scaled GUI matrix. Compact GOAP stations use numbered tags with an explicit legend; advanced information scrolls on request. Saved assets can be recreated through Engineering Lab → Operations → Create three saved labs (this overwrites those authored sample scenes; save personal edits separately). Model/saved/Play checks are available in the same menu.

## Use and avoid

Use as a game gate/workstation/window-booking teaching model. Avoid real traffic/port safety decisions, continuous physical collision assumptions, global deadline optimization or distributed authoritative booking. Transform boats/carts rehearse a schedule; they do not simulate vehicle physics. Waiting/finished actors are parked separately so a held safe schedule does not visually stack them.

## Validation and remaining scope

See [actual December 8 evidence](../validation/operations-2026-12-08/README.md). Models, saved references, actual Editor Play, physical controls, desktop/compact text/layout slices and runtime switching were checked. These are bounded teaching implementations; broad aesthetic acceptance of every older scene remains separate carryover. Exported-player/WebGL checks are excluded by user instruction. No publication or social footage is claimed.
