# Collision Response Lab — planned faceless explanation

**Viewer question:** Why does changing a material sometimes change bounce, braking and knockback in surprising ways?

**Plain-language idea:** A contact changes motion. Restitution decides separation speed, friction opposes sliding, and a two-body impulse redistributes momentum. Analogy: a parcel handed between two people keeps moving differently depending on their grip and load. Limitation: people actively move; the model has no such control.

## Hook and controlled comparisons

1. Same1.6m drop:e0.40 vs0.95. Freeze at the rebound apex. Explain why height uses e², not e.
2. Same3m/s parcel and8° deck:μ0.35 vs0.05. Show the2.5m bay boundary and measured stopping distance/no finite stop.
3. Same2kg launcher at3m/s:receiver2kg/e0.40 vs receiver8kg/e0.90 stress. Then isolate receiving mass at e0.40 so one variable explains reversal. Show momentum values.

Use browser recordings only after actual browser controls and visual checks. Record native Unity separately only after Editor validation; label it an original contact-law model using Transforms and collider picking, not PhysX footage.

## Simple narration and visual actions

- “Speed after an impact and energy after an impact are different quantities.” Show matched drop and numeric rebound.
- “Friction has to beat the downhill push before the parcel can stop.” Change only μ and hold the slope.
- “A heavy receiver can send the launcher back.” Hold restitution fixed, change only mass, inspect before/after velocities.
- “These equations explain isolated contacts. They do not explain a pile of tumbling boxes.” End with the scope card and Unity mapping.

**Viewer challenge:** Predict the receiver mass where a2kg launcher reverses at e0.40, then test it. Alternative: find the smallest μ that stops the parcel within2.5m.

**Failure case:** μ0.05 produces no finite stop on8°; do not report an invented stopping distance. Very slow cart launches may not collide within the4s trial. Surface the trial limit.

**Reproducibility:** Defaults/stress are committed in both model sources. Browser trace481samples/4s at1/120s inspection points; native evaluates the same event-time law at the requested time. Drop settling threshold0.015m/s. Gravity9.81m/s². Include actual commit and measured check record when capture exists.

**Capture status:** Planned only; no footage/capture paths exist in this brief. Optional voice-over, no face camera. Keep labels large, include captions/transcript, no credentials/private windows/music. Geometry/materials are original repository code; no third-party art or audio used. No publishing/upload authorized by this brief.
