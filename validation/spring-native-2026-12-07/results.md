# Spring physical review continuation — December 7, 2026

Existing Unity6000.5.2f1 review project, SpringStudio, actual900×650 Game view. The22 files in `reviewed-source.json` remain byte-identical to the December3 prepared source and the open review project. No Spring source change was needed in this continuation.

## Observed physical controls

- Opened saved SpringStudio by double-clicking its actual scene asset; Play starts paused with cargo setup selected.
- Selected Follow/Camera, sent D and A keyboard inputs, and picked the floor in the actual left camera viewport. Actor and both camera views responded. The floor pick produced distinct actual/reference lag (.05m/.16m in the observed running state). These short input actions are not a sustained framerate benchmark. A manually driven keyboard reversal was not accepted as task evidence; the repeatable replay supplied the verified reversal.
- Camera No damping → Replay reversal → Check task rejected the setup at4seconds:100% safe frame,1 reversal, .03m lag but .48m/s camera speed, above the .1m/s limit. Saved actual still `compact-camera-undamped.png`.
- Critical → Replay reversal → Check task accepted:4seconds,100% safe frame,1 reversal, .02m lag, .08m/s speed. Saved actual still `compact-camera-critical.png`. This is an observed failure/recovery using native controls, not a simulated pointer test.
- Selected Interrupt/Selection; clicked the actual Audio prop. Audio immediately became selected and its active signal lit; moving highlight observed atx1.92m /v−6.52m/s while referencex1.22m, commands1. Then clicked Model and Lighting props and used Critical /Replay. How/why paused motion and showed its explanatory card; Escape dismissed it. Task acceptance for the manual selection sequence was not claimed.
- Cargo drag/release, paused Right key, load1→2kg, damping+/−, Critical, Run, Space impulse were exercised. Feedback confirmed the same+2m/s impulse applied to both carriages. Observed2kg critical state with matching actual/reference positions. Replay and Reset remained accessible. Cargo failure/acceptance had prior controlled evidence; no new physical dock acceptance claim.
- Re-ran actual Editor menu **Validate Spring Response Play:25 checks pass at900×650**. Relevant sanitized log markers are in `native-verdicts.txt`. The input-state log is an intermediate1.6875s dock snapshot, not task completion.

## Remaining scope and interruption

Attempting the Game-view resolution popup caused Computer Use to time out. The user dismissed it, foregrounded Unity and stopped Play as requested, but repeated native bindings and an explicit tool-kernel reset continued to time out. The cause is unconfirmed. No desktop size, scene-switch return, right-camera floor picking, physical OS-focus cancellation, or final post-popup Editor state was independently observed. User-reported recovery is separate from a tool-observed state. Do not mark those checks complete. Existing SpringLab remains the shared selector entry.

No export, WebGL validation, site publication, server or new footage. These are still review changes in PR22; owner visual approval remains open.
