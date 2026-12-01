# Procedural Dungeon Builder — actual review, December 1, 2026

Scope: project18 JavaScript lesson and Unity6000.5.2f1 Editor. PR13 explicitly merged at32341bb. Website still16projects; source17merged. This new project is reviewable on a feature branch and not published. Exported-player checks excluded by user instruction.

## Automated evidence

158repository Node tests pass, including nine new dungeon behavior/property tests and a27-case actual compiled C#/JavaScript parity test. Independent union-find and inventory-aware DFS oracles exercise hundreds of seeds; route adjacency, gate legality, determinism, invalid inputs, cave emptiness and bypass detection are checked. Pure C#model compilation/execution passes247,420assertions. Actual Unity menu logs DUNGEON_MODEL_PASS247420 and saved scene DUNGEON_SCENE_PASSonecontroller/no missing scripts. Full native source compilation passes with existing CS1701 reference warnings. Existing UtilityAI serialization analyzer warnings remain; no assertion or compilation error is attributed to this milestone.

Final actual Editor Play checks pass41assertions at1920×1080 and900×650. Includes explicit generation, stale rejection, all3task completions, unvisited/disconnected room rejection, repeated/insufficient anchors, key pickup order, blocked gate routing, deadlock and bypass rejection, retry, seed invalidation, same-seed reference and one active camera per scenario. Added seed5/density0.65/smoothing5 empty-cave regression: actor=-1, no anchor, movement/route/waypoint controls return safely, acceptance rejects. Found and fixed missing-actor anchor indexing during final review. Markers retained separately; no full credential-bearing Editor log copied.

Production static build and TypeScript pass using Node22.17.1. Static output contains18projects, including this route. No timing benchmark or exported-player validation is claimed.

## Actual browser controls and visuals

Rooms default seed17:109reachable/floor cells,1component,39step route. Check accepts. Keyboard Corridor links5→4 hides stale map/evidence; generate gives85/105reachable and rejects. Restoring5repairs. Pointer map inspection and ArrowRight change selected cell (C5R5→C6R5 in the keyboard check).

Caves default239connected floor accepts. Stress density0.60/smoothing0/filteroff gives44pockets and1reachable floor cell and rejects. Cave map/probe reviewed at768×1024.

Vault default2keys/legal exit/no bypass accepts. Stress firstkeyshift8 gives0obtainable keys and blocked exit despite1geometric component. Enabling the bypass makes exit reachable but still rejects lock necessity. Reset restores controls and removes the old generated evidence. Browser comparisons use active seed with original scenario rules; they do not hold edited rules fixed.

1280×900 desktop,768×1024 tablet and390×844 mobile reviewed. Corresponding document scrollWidth equals viewport width. Native screenshot-style/browser components remain distinct. Readable map, reference and controls observed; no captured browser warnings/errors. Review stills and focused DOM outputs are present in this directory. No universal accessibility, frame-rate or device guarantee.

## Actual native physical and visual review

Rooms: R generates; D moves one cell. Pointer click on the second room follows a legal route. N advances through the remaining room deliveries and exit; Space reports Route verified. Native stations6/6 and39walked cells recorded. Default completion also checked at1920×1080.

Cave: R, then N/F repeated3 plants three separated anchors; Space accepts. Anchors are separated by Manhattan grid distance, not shortest-path length. The cave uses round wall columns and survey markers, distinct from the copper architectural room tray and violet keyed vault.

Vault: R,N obtains firstkey; nextN obtains second; nextNreaches exit, Spaceaccepts after17walked cells. Inventory and matching lowered gates reviewed. Retry clears progression. Setting firstkeyoffset8 thenR,N,Spacerejects with0keys. Adjacent K1/K2badges originally overlapped at compact size; fixed cell-bounded annotation and rechecked final compact/desktop stills. Elabels the teal exit.

Dungeon→Spring through the18-scene selector, then Spring→Dungeon returns to awaiting manual generation. Final41Play checks rerun after the label and empty-cave guard fixes at both recorded sizes. Unity stopped in Edit mode. During active development a script import reset transient Play presentation; stopping/restarting restored it before final acceptance. Hot-reload persistence is not certified.

## Boundaries

Rooms occupy fixed anchors with seeded dimensions and ordered chain links; not arbitrary spatial packing. Caves use a synchronous local wall rule then optional global deletion; they do not tunnel between components. Vault search includes two persistent key bits; the native pointer route searches with currently held keys and requires deliberate intermediate pickup destinations. Movement is immediate logical traversal, not smooth character locomotion, physics, NavMesh or body-clearance simulation. Native cave objective uses six Manhattan cells of separation. No external artwork/code reused beyond this repository’s earlier region helpers.

No video recordings exist. PNGs are actual review stills. No publication, domain/admin mutation or exported-player check for project18. Temporary preview server stopped after checks.
