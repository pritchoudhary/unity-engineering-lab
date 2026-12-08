# Blackboard & Knowledge Store

Existing100-project proposal ID55. Independent review candidate alongside Behavior Tree Debugger, not another published lesson. Open `/review/blackboard-knowledge-store/` after `npm run dev`, or open `unity/Assets/Scenes/KnowledgeLab.unity` in Unity. The saved scene starts held.

## Three jobs, one provenance principle

| Application | What you change | Fixed reference | Repeatable comparison |
|---|---|---|---|
| Last-seen search | Report lifetime1–10ticks | Lifetime3ticks | Prepare comparison, Step5: long memory spends5ticks investigating a stale location; reference spends2then requests a new observation |
| Squad reports | Reject older observations; West delay0–6ticks | Observation timestamp/revision ordering | Prepare comparison, Step3: West observed at0arrives3; East observed at1arrives2. Arrival-only replacement returns to station3; reference retains7 |
| Resource claims | Lease lifetime1–10ticks | Lease3ticks | Prepare comparison, Step6: eight-tick abandoned claim blocks B; reference releases at3and collects at5. Empty externally before arrival: both reject collection |

Prepare comparison deliberately supplies the initial observation/claim and schedules the East report at tick1for the radio case. Repair policy replays the same inputs with the reference rule. Adjust a single tunable, then use the manual inputs for other timings. Native and browser expose equivalent policy settings; native West delay allows0–10ticks. Report lifetime is fixed10ticks for radio, and prepared resource trials use10ticks so lease recovery can be observed independently.

Each record includes value, observation tick, source, revision and delivery tick. Expiry is exclusive: age equal to lifetime is expired. Late delivery does not renew the observation's lifetime. An expired value can remain stored, but consumers must check validity. Equal observation ticks use a monotonically increasing local revision; future timestamps are rejected. This is a single-process clock, not a synchronized-clock protocol.

These are bounded records for one observed key per agent (target location or rack stock), plus separate ownership metadata; this is not a generic production key schema, shared-memory concurrency framework or BehaviorTree library. Queue delivery is deterministic. Radio source strings explain provenance, not trust/authentication. There is no confidence probability or sensor fusion.

## Native controls

- Space: one decision tick. P: run/pause. R: reset. 1/2/3: choose job.
- Click the labelled world consoles. E/F send the first/second action; G empties the rack in the resource job. Inspect [I] provides named equivalent buttons, policy tuning and scrollable provenance.
- All labs [M]: arrows select, Enter opens, Escape/M closes. Opening the menu pauses playback.
- Main scene stays dominant; diagnostics are an optional overlay, which covers part of the scene until closed. Native text uses actual pixel sizes, with no GUI matrix scaling.

Actors and station art are original primitive geometry. Unity uses Transform staging, materials, Camera projection and Collider ray picking. Red actors are world-truth diagnostics for the viewer; the movement policy reads only valid stored information. Observations are explicit scripted inputs, not actual sight/hearing queries. Expired targets request a local search/new observation, but the movement fixture holds the last position: a search motor is outside scope. Movement advances by two model units per decision, mapped to0.8world units each; there is no NavMesh. Rack collection checks the authoritative stock even when the report remains positive.

## Limits and evidence

Leases here have no renewal, fencing tokens, atomic server operation or distributed exclusion. Stock collection and record updates happen on one deterministic thread. Resource claims are a teaching policy, not an implementation to copy into multiplayer unchanged. A short lifetime can discard useful information; an unnecessarily long lifetime can preserve mistakes. Expiry does not prove absence or reveal a hidden target.

Run presents two decisions per wall-clock second and is bounded at20ticks. No elapsed-time model, frame-rate guarantee, performance benchmark, exported player or WebGL validation is claimed. See [actual December8 evidence](../validation/blackboard-2026-12-08/README.md) for tested scope and remaining profiling/acceptance work. A passing model or published browser lesson does not establish aesthetic acceptance of older native scenes.

Conceptual reference: [Epic's Blackboard user guide](https://dev.epicgames.com/documentation/en-us/unreal-engine/behavior-tree-in-unreal-engine---user-guide). It explains the role of stored keys in decision making; the TTL, ordering, lease behavior and artwork here are original teaching policies, not Unreal or Unity package API compatibility.
