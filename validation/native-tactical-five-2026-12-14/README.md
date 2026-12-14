# Native tactical five — actual Editor review, December 14

Unity6000.5.2f1 imported/compiled the exact source in the reused personal lab review project. New scenes/art/meta copied back with original GUIDs. No employer project edited. The earlier December10/11 launch/ILPP failures are historical; opening through Unity Hub recovered access.

| Native project | Three applications | Final Play assertions | Corner checks per resolution |
|---|---|---:|---:|
| Influence Map | pressure courier; stock-aware destination; corridor retreat |27|3624|
| Tactical Cover | two-angle exposure; usable peek; reachable fallback |75|4216|
| Squad Coordination | local formation; readiness handoff; regroup |24|3680|
| Grid Field-of-View | room exploration; smoke opacity; last-seen memory |24|3232|
| Hex Grid | tactical range; repaired cube snap; terrain-cost route |23|2352|

All final Play and framing checks ran at actual Game-view1920×1080 and900×650, Scale1. Totals173 Play assertions and17,104 corner checks per size. Camera bounds test active MeshRenderers across all three authored cases. This is geometric framing evidence, not a font or aesthetic certification.4,505 pure-model assertions ran in the actual Editor and via installed Unity Mono;286 Node tests pass without skips. All five saved scenes have valid references/materials and no missing scripts. Scene GUID references resolve to shipped or builtin assets.

Physical review: Influence clicked/dragged pressure, stock failure, corridor stress/retry; Cover case tabs, pad inspection/C, moved primary observer, failure/peek/fallback and repair; Squad clicked leader, Q/E rotation, stepped roles, withdrew actual labelled Scout with a direct click, changed regroup destination/radius and stressed the slow member; Sight floor/arrows, door stress, opacity tuning, hidden actor relocation and stale-report inspection; Hex target selection, dragged placement probe, stepping convoy routes and flooding terrain. Shared explanation drawer, manual step/reset, Tab focus, camera Home reset and keyboard/menu scene switching were exercised. Review is bounded, not every parameter combination or final owner acceptance.

Native runtime navigation observed: Influence→Cover, Sight↔Squad, and the final continuous chain Hex→Sight→Squad→Cover→Influence→Cover→Squad→Sight→Hex. No exported player or WebGL builds/checks, HTTP preview, public deployment or social upload. Play stopped at the end.

Fixes from review: clipped header button; compact callout overlap; viewport-aware picking; Scout click target and prop clearance; regroup marker tracking its actual radius; transparent smoke tint; same-input repair/replay; hidden unused convoy markers. Initial bounds audit mistakenly used Editor-menu Screen dimensions; final audit caches actual rendered dimensions and tests normalized viewport coordinates. Final results in engine-results.txt supersede initial failed attempts.

Captures are actual Game-view stills, not footage; filenames carry scene,case,resolution,UTC capture time. Source/capture hashes are in reviewed-files.json. Source tests add no website functionality. Shared Ultra quality preset MSAA moves2×→4×, matching this review. Existing native aesthetic retrofit backlog stays open.
