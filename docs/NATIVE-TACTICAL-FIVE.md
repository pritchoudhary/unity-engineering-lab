# Native tactical five — implementation guide

Status: five saved native scenes imported and reviewed in Unity 6000.5.2f1 on December 14. Model, Play, saved-reference and desktop/compact framing checks pass. Bounded physical controls and visual review completed; owner aesthetic acceptance remains open. These five were authorized and merged through PR #32 on December 14 (78cdf7c1); they are not live browser lessons. The public website remains at 30 projects.

Shared controls: 1/2/3 selects a practical case, Space steps (or rescans visibility), R resets, F stresses, I opens explanation/tuning, M opens the scrollable lab menu. Rehearsal is explicitly started and bounded; focus loss pauses it. Orange is the experimental policy; mint is the reference using the same input. No automatic scenario cycling.

## Influence Map Lab

Why can the shortest route be a bad delivery route?

Unity scene target: `Assets/Scenes/InfluenceMapLab.unity`. Generate via `Engineering Lab/Tactical batch`; open the authored scene through its matching menu entry after generation. Saved scene and associated assets are included; see the actual validation scope in `validation/native-tactical-five-2026-12-14/README.md`.

### Pressure-aware courier

An open relay deck has a radial pressure field. A courier trades path length for exposure.

Move the emitter on the deck; vary pressure penalty.

Prepare failure ignores pressure; repair weights each step by 1 + penalty × field. Default routes take 10 vs 18 steps and peak pressure 1 vs 0.

### Resource attraction

Harvesters must choose among sites with different stock and travel costs.

Move danger near a stocked site; compare the chosen destination.

Failure believes the empty nearby site still has stock. Repair uses actual stock: it chooses the northern stocked site in the prepared setup.

### Retreat through a corridor

A retreat route must navigate a wall and a gate.

F closes the gate and moves danger; step both couriers.

Compare legal detours and peak pressure on the same geometry, not merely route colour.

Use for tactical movement and resource scoring on small bounded maps. Avoid treating a hand-authored pressure field as a learned threat model or a guarantee of safety. This is a 99-cell deterministic teaching model, not NavMesh avoidance.

Keep map, start and destination fixed; change only pressure penalty from 0 to 5. Challenge: move danger until the longer route no longer wins.

## Tactical Cover Selector

When does a cover marker actually protect an actor?

Unity scene target: `Assets/Scenes/TacticalCoverLab.unity`. Generate via `Engineering Lab/Tactical batch`; open the authored scene through its matching menu entry after generation. Saved scene and associated assets are included; see the actual validation scope in `validation/native-tactical-five-2026-12-14/README.md`.

### Hold against two angles

A wall that blocks one observer may expose the actor to another.

Right-click or use arrows to move the red observer; click a pad or press C to inspect it.

Three body samples per observer; prepared nearest pad exposes 3 samples, selected reference pad 0.

### Find a useful firing peek

A protected firing position also needs a usable side peek.

Inspect each pad’s ray segments; move the observer.

Prepared nearest pad has no useful peek. The reference chooses a reachable protected pad that permits one.

### Reach fallback cover

A tempting nearby cover pad is enclosed by walls.

Inspect the fenced pad and compare reachable paths.

Failure chooses an unreachable pad; repair filters by route validity before scoring.

Use for explaining candidate cover scoring and sampled visibility. Avoid claiming three samples prove full-body safety, or that a grid route is a continuous collision-free character trajectory. The native Play audit compares those geometry results with actual Physics.Linecast wall hits.

Keep observers fixed, compare nearest-only selection with validity-aware selection. Challenge: move the observer until the chosen cover loses its protection.

## Squad Coordination

Why do individually correct agents still fail a team task?

Unity scene target: `Assets/Scenes/SquadCoordinationLab.unity`. Generate via `Engineering Lab/Tactical batch`; open the authored scene through its matching menu entry after generation. Saved scene and associated assets are included; see the actual validation scope in `validation/native-tactical-five-2026-12-14/README.md`.

### Rotate a formation

Three followers must preserve slots relative to a rotating leader.

Click a leader position; Q/E turns 15 degrees; tune spacing; Space advances.

World-space offsets fail to rotate; leader-local offsets preserve the intended shape.

### Scout–engineer handoff

Scout confirms safety, engineer prepares the barrier, carrier follows.

F or clicking the scout withdraws readiness. Step the team to inspect the dependency.

Premature policy records an unsafe command. A hard execution guard still blocks the carrier; the failure does not magically bypass the barrier.

### Wait for the straggler

A gold member moves slower than the other two.

Move the regroup point; tune its radius; F moves the slow member farther away.

A centroid test can report ready too early; the reference requires every member inside.

Use for local formation transforms, cooperative preconditions and all-member readiness. Avoid treating these three-agent rules as flocking, networking, continuous collision avoidance or general squad planning.

Keep destinations and speeds fixed; compare the readiness policy. Challenge: find a regroup radius at which the centroid is inside while one member remains outside.

## Grid Field-of-View

Does an explored room mean you can still see what is inside?

Unity scene target: `Assets/Scenes/GridSightLab.unity`. Generate via `Engineering Lab/Tactical batch`; open the authored scene through its matching menu entry after generation. Saved scene and associated assets are included; see the actual validation scope in `validation/native-tactical-five-2026-12-14/README.md`.

### Explore connected rooms

Opaque walls and a gate constrain current sight. Explored tiles retain memory.

Click floor tiles or use arrows; adjust sight radius; F changes the door.

Compare exact segment-cell blocking with a permissive centre-line approximation. Touched corners are conservatively blocked.

### See through thinning smoke

A smoke curtain attenuates visibility across several cells.

Change opacity, then rescan; observer movement changes the number of smoke cells crossed.

Reference accumulates opacity; failure ignores smoke. This is a discrete opacity budget, not volumetric rendering.

### Remember without revealing

The enemy moves after it leaves current sight.

Observe the enemy, then F moves it behind cover; use How/why to inspect truth.

Reference preserves the last observed location. Failure leaks the hidden enemy’s new position into the reported ghost.

Use for grid fog-of-war, stale observation memory and discrete visibility reasoning. Avoid claiming renderer occlusion, volumetric light scattering or real-world sensor accuracy. Revealing actual truth is an explicit inspection aid.

Keep geometry and observer fixed; change smoke opacity. Challenge: move the observer until one fewer smoke cell changes the visibility result.

## Hex-Grid Toolkit

Why do square-grid shortcuts fail on a hex map?

Unity scene target: `Assets/Scenes/HexGridLab.unity`. Generate via `Engineering Lab/Tactical batch`; open the authored scene through its matching menu entry after generation. Saved scene and associated assets are included; see the actual validation scope in `validation/native-tactical-five-2026-12-14/README.md`.

### Check tactical reach

A unit moves through six-neighbour hex adjacency.

Click a target; tune the range.

Cube distance handles diagonal axial moves; abs(q)+abs(r) wrongly counts some reachable tiles as too far.

### Snap a habitat module

A placement ghost must snap to the closest hex centre.

Drag the probe; arrows nudge it; tune the diagonal probe offset.

Independent q/r rounding can choose the wrong centre. Cube rounding repairs the coordinate with largest rounding error.

### Route a supply convoy

A short route crosses expensive marsh.

Click a destination; F floods the central strip; Space advances both routes.

Same-map prepared route costs: fewest-step policy 19, weighted route 16. Fewer steps is not always lower effort.

Use for axial/cube coordinates, discrete placement and weighted small-board routing. Avoid interpreting abstract terrain effort as physical travel time, or using a 61-cell exhaustive example as a large-map performance result.

Keep terrain and endpoints fixed; compare fewest steps with weighted cost. Challenge: flood the centre and verify the reference still takes a legal detour.

## Native presentation progression

These scenes establish a more deliberate native baseline: original rover models and task-specific authored props, controlled lighting and 4× MSAA on the Ultra preset, readable comparison cards, direct Collider picking, an explanation/tuning drawer that reserves scene space, collision-free callout placement, camera orbit/zoom/Home reset and a Tab focus mode. Three numbered applications expose progression through tasks; the trial log records only actions actually performed, not mastery or a score. No autoplay or hidden difficulty changes.

Repair preserves the current emitter, selection and stress inputs. Stateful cases reset/replay their knowledge or coordination state under repaired rules. The two policies always receive matching inputs. Broader original-scene polish and final owner aesthetic acceptance remain open; this batch does not certify earlier scenes.
