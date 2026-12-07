# Spring clarity correction — December7,2026

User supplied a900×650 Spring screenshot showing tiny instruments, oblique raster world lettering, thin polygonal spring coils and a small scene between text panels. This is an implementation response to that feedback; visual acceptance is **pending**, not established by compilation.

## Changes

- Removed fractional GUI.matrix magnification. Controls use integer-pixel rectangles and fonts requested at their actual rendered size (base24px heading,16px body,15px buttons,14px measurements). At larger Game sizes, actual font sizes and layout dimensions scale together instead of magnifying the existing text texture.
- Kept saved world text objects but disable their renderers in Play/OnEnable. Replaced cargo labels with upright screen-space tags. Selection stations have screen-space Model/Lighting/Audio buttons anchored above the actual props, supplementing collider picking.
- Cargo and selection use orthographic instrument views fitted to cached real MeshRenderer bounds, excluding old lettering. A stable framing cache avoids zoom changes during motion. Follow comparison retains two perspective cameras. Footer measurements are shorter and grouped; removed the ambiguous Paused instruction while running. Physics values remain available.
- Spring coils use241cached points instead of65 across10turns, with wider strokes and rounded joins/caps. This reduces visibly polygonal coils without changing the numerical integrator. No global quality/AA settings were altered; project Ultra already uses2×MSAA.

## Actual validation and limits

All75runtime/40Editor scripts compile in separate assemblies against the installed Unity6000.5.2f1 APIs:zero errors, two existing IK obsolete-API warnings. `compile.txt` and `prepared-source.json` identify this exact revision. Three changed Spring scripts were byte-matched/copied into the existing review project so Unity can import them normally. No scene YAML was edited or scene recreated.

Computer Use still times out when binding the Editor, so this revision has **no new native screenshot, physical control review, executed Play verdict or visual acceptance**. Earlier25Play checks and compact captures describe the preceding revision and do not prove the new viewport/input layout. Added a real Editor menu `Validate Spring Clarity Framing` to check all actual illustration mesh corners and preserve perspective follow cameras; it is prepared, **not run**.

Required next checks:restart Play after import; run25Play checks and clarity framing at900×650/1920×1080; inspect actual text and label placement, cropped/overlapping text, all world/label picking, drag/release, tuning, guidance, camera task failure/retry and scene-switch returns. The first screenshot must be at1× Game-view display scale; downscaling the entire Game image is a separate source of softness. No resolution-setting claim or user setting change was made. Whole-frame performance remains unprofiled. The rest of the native scene retrofit backlog remains open; this pass changes Spring only.

No export, server, public publication or merge. Fixes stay in PR22.
