# Scene Health repair workflow — prepared December 7, 2026

Code-only continuation of the native retrofit in PR22. The full3D workshop redesign remains queued; this slice improves the real Editor Inspector workflow rather than claiming a new scene.

Scanning remains read-only. A finding now frames/selects its actual object, and the explicitly annotated `SceneHealthExample.RequiredTarget` finding offers a chosen same-scene target and a separate undoable assignment. Each finding has its own target choice. Repair does not enable inactive pools, overwrite an already-assigned dependency, infer optional fields, delete missing scripts, accept persistent asset targets or cross scene boundaries. Missing-script recovery remains manual. Play-mode repair is disabled.

The window marks snapshots stale after Undo-tracked property edits, hierarchy/settings/selection changes and Undo/redo. Changing the active scene discards the old report and target choices. Stale snapshots disable the repair button. Direct script mutations may not generate Undo notifications; the UI explicitly tells users to scan after external changes. The repair also rechecks the actual field before mutation. Prefab overrides and scene dirty state are recorded; nothing is saved automatically.

## Checks actually run

- Compiled **all75 runtime scripts and40 Editor scripts** in separate assemblies against installed Unity6000.5.2f1 API DLLs with the installed Mono C# compiler:both exit0. The final compiler log has two pre-existing obsolete FindObjectsByType warnings in IKStudioEditor, no errors. `compile.txt` is this final full-source compilation, superseding an initial incomplete standalone compile missing an unchanged Editor dependency and an intermediate duplicate-type reference compile.
- `prepared-source.json` records exact edited/source hashes.
- `git diff --check` passed.

This is **standalone C# API compilation**, not an Editor import, native model-menu run or physical UI/Undo validation. The review project's scene-health scripts were not overwritten during the failed computer session. Nine additional real-Editor validation cases are prepared in SceneHealthValidation but **not executed**:explicit target, inactive target, actual assignment/pool preservation, rescan evidence, stale overwrite prevention, optional-field rejection, missing-script rejection, owner mismatch and foreign-scene rejection. Required next checks:import, run menu validation, physical target picking/assignment, Undo/redo/rescan, prefab override, active-scene/subtree changes, and desktop/compact native presentation. No native acceptance or scene-polish completion claimed.
