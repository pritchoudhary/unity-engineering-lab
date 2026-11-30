# Pathfinding native controls and visual review — November 30, 2026

Executed in Unity Editor 6000.5.2f1 on macOS/Metal, using the saved PathfindingLab scene and physical CUA pointer/keyboard input. Play mode was stopped afterward. No preview server, player export, WebGL run or video capture was started.

## Results

| Check | Actual observed result |
| --- | --- |
| Floor placement | Clicking storage floor moves the teal destination and replans. |
| Panel isolation | Wide cargo changes the body to 2.60 m without moving the destination; point reference stays 16.00 m. |
| Doorway failure | Wide body fails through the 2.40 m opening while point route succeeds; closing the door blocks both routes and disables Run. |
| Fixed-goal search comparison | Floor-selected storage goal: body 17.70 m, point 16.99 m for both searches; Dijkstra expands 14 nodes, A* 6. |
| Run and keyboard pause | Run then Space stops at 0.98 s; subsequent observation remains at 0.98 s. |
| Scrub and rewind | Pointer drag inspects 3.64 s while paused; Rewind restores start. |
| Silent sound movement | After hearing (18,6), moving source to approximately (17.7,2.1) retains the gold marker and remembered destination at (18,6). |
| Budget edits | Editing 20 → 1 pauses and rewinds without changing memory; emitting at 1 reports not heard and retains memory. |
| New audible event | Budget 40 and Emit updates memory to (17.7,2.1); body 16.59 m versus point 16.25 m. |
| Forget | Clears route/memory, disables Run and displays explicit observation-cleared feedback. |
| Compact layout | Fixed 900×650 Game preset, magnified 2×: readable lesson controls and scroll access to lower sound, playback and limitation controls. |
| Native scene switching | Choose a lab → Cargo loading dock opens SpringLab, paused; Labs → Warehouse pathfinding returns to PathfindingLab, reset and paused. No previous scene props remain. |

## Fixes found during review

Panel clicks previously leaked into world placement because Update mouse input and IMGUI event coordinates used different display scaling. Floor placement now uses the same GUI event coordinate frame as the panel, consumes accepted floor clicks and rejects panel/outside-view coordinates. Typography and hit areas now scale with Game-view height; the active lesson is tinted. This is a usability correction, not a claim of final premium visual polish.

Forget previously left a stale heard-status sentence despite clearing memory. It now supplies explicit feedback. The Play-check command also incorrectly treated a valid no-observation route=null state as an unstarted scene; its guard now accepts that state and resets the lesson before testing.

## Executed checks and scope

- Actual native model menu: `PATHFINDING_MODEL_PASS 64 checks`.
- Actual final-source Play menu: `PATHFINDING_PLAY_PASS 21 controlled-input checks; viewport=1510x684; not physical pointer or visual certification`.
- The viewport recorded by the menu is 1510×684. The separate compact visual review selected the fixed 900×650 preset at 2×; do not substitute that preset label for the menu-reported dimensions.
- An intermediate rerun from the forgotten-observation state threw the old guard exception. The guard was corrected, imported and the final suite passed again. Earlier asset-index timestamp mismatch warnings are not represented as clean-log evidence.
- `native-markers.txt` contains only relevant sanitized markers; complete licensing logs are deliberately excluded.
- Final source identities are in `source-hashes.json`. Earlier physical stills precede the feedback-only change; `final-forget-feedback.png` shows final runtime feedback and `final-play-checks.png` shows the final Editor test result. Final Editor-only guard correction does not alter runtime presentation.

## Evidence and remaining gates

All PNGs in this directory are actual native Editor screenshots (3024×1706), not mockups or exported-player footage. `full-start.png`, `wide-cargo-blocked.png`, `closed-door.png`, `dijkstra-floor-destination.png`, `keyboard-paused.png` and `manual-inspection.png` cover the larger Game view. Sound and compact captures show their named states. `switched-to-spring-paused.png`, `spring-selector-pathfinding-entry.png` and `returned-pathfinding-paused.png` retain the native roundtrip. `editor-stopped.png` records the final Edit-mode state.

Exported macOS/WebGL execution for this eleventh scene remains pending. Focus-loss pausing, exhaustive keyboard traversal, touch input and performance profiling were not independently certified here. Reviewability and readability passed at the observed views; aesthetic approval remains with Pritish. No website publication or merge is included.
