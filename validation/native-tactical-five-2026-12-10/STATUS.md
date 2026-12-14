# Native tactical five — validation in progress

Model implementation: Influence Map, Tactical Cover, Squad Coordination, Grid Sight, Hex Grid. Three cases per project. Feature branch feat/native-tactical-five; not merged. Website remains 30 projects.

Actual checks: 4,505 model assertions passed with installed Unity Mono. Runtime and editor source also compiled against installed Unity 6000.5.2f1 assemblies using Mono csc; obsolete API warnings remain. This is a compile check, not an Editor import or Play validation.

Blocked Editor validation: GUI getApp repeatedly timed out; official macOS launcher returned -10827 despite Unity executable existing. Direct GUI launch stalled on macOS service connection. Batch Editor launched, licensed and registered packages, but compilation failed in ILPostProcessingProgram.KillLingeringILPPRunner with a process-access error. Normal Unity per-user folder writes and network were approved and retried. No successful native visual or control validation, no saved generated scenes, no captures or exported-player checks claimed.

Next: restore Editor/control connection, generate first pair via Engineering Lab/Tactical batch/Create Influence + Cover, run Saved/Models/Play checks, review controls and text at actual Game-view resolution, then generate remaining three. Copy generated scenes/art/meta and actual build settings back from review project. Finish five project guides/video briefs and open a draft PR after checks. Task-local automatic Play bridge and probe removed so the Editor does not unexpectedly run on the user's next open.


## Resolved December14

Unity Hub opened the exact review project. Native import, saved scenes, Play contracts, physical controls and bounded desktop/compact visual review now completed. See ../native-tactical-five-2026-12-14/README.md for actual counts, scope, captures and remaining owner aesthetic acceptance. The blocker above is historical, not a current failure.
