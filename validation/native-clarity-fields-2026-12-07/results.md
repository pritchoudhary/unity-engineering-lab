# Six native presentation paths — December7,2026

Prepared for integration into existing PR22. This agent edited only the six `.Presentation.cs` files in `files.txt`:UtilityLab, CostLab, FieldLab, TerrainLab, RegionsLab and DungeonLab. No model/controller data, saved scene/art, master documentation, Spring/IK/FSM/shared HUD source, Editor UI or review-project copy was changed by this agent. No commit/push/export/publication.

## Changes

- Replaced fractional `GUI.matrix` magnification with rounded physical-pixel submission for manual labels, overlays/backgrounds, context boxes and GUILayout host areas. Fonts are requested at their actual rendered size, updated only when scale changes. Existing26/24/23px title sizes and16px body/control sizes are retained; small explanatory labels become14px.
- Scaled font padding, control padding/margins, inspector panel padding and chips together with layout. Buttons retain word wrapping and automatic GUILayout height; scrolling remains available. Title padding is zero so two-line titles fit their existing reserved heights; small-label padding is reduced to fit fixed caption boxes without clipping.
- Utility score bars use the physical rectangles returned by GUILayout directly. Their height scales explicitly, avoiding an accidental second conversion. Manual world-overlay coordinates remain logically scaled and convert only when drawn.
- Cost-field cell numbers retain their15px base size and centered padding-free cell placement. Selection brackets and Field survey/coating crosshairs use the same native-pixel conversion as the surrounding labels.
- Dungeon map glyphs are14px at actual render scale with a bounded26–44logical-unit tag width and22unit height so two-character room/key labels have room. They remain non-interactive diagnostics; room/key/inventory/traversal semantics are unchanged.

## Checks actually run

- Fresh full-source standalone compilation against installed Unity6000.5.2f1 API DLLs:75runtime files and40Editor files compile in separate assemblies, both exit0. `compile.txt` records the result and two existing IK obsolete-API warnings. This is not an actual Unity import or Play validation.
- Source audit verifies24Pointer/FitCamera/BuildStage/Pose method bodies are unchanged, ignoring whitespace. Camera viewport constants, physics-ray coordinates and practical-task/model semantics were intentionally preserved. `source-audit.txt` lists the methods.
- `git diff --check` passed. No fractional GUI.matrix drawing remains in these six files.
- `prepared-source.json` records exact SHA-256; `files.txt` is the integration list. The agent did not copy files into root's open review project.

## Actual native checks still required

At900×650 and1920×1080, root must inspect three applications per scene at1× Game-view display scale: text/contrast, long wrapped titles/buttons, clips and scroll boundaries, manual overlays and grid glyphs, selected/stale/failed/verified states, pointer picking, keyboard alternatives, deliberate task control, failure/retry and scene-switch returns. Specifically inspect Utility score bars after resize, Cost field numbers and selected-cell brackets, Field crosshairs, Terrain/Regions header-footer reserved regions and Dungeon map-label placement. Repeat each scene's relevant actual Editor model/Play checks. No native screenshot, visual acceptance, click result, new Play verdict or performance result is claimed by this compilation batch.

This is a rendering/layout correction only. Distinct scene art, broader practical interaction improvements and owner visual acceptance remain governed by the native quality-reset backlog.
