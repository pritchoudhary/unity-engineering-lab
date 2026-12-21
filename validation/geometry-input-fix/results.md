# Geometry application selection and drag input fix

## Change

The top three application labels were spans, so they could not select a lesson. They are now accessible fragment links for the five geometry projects. Each matching workbench task has a stable fragment target and handles initial entry/hash changes. Workbench buttons keep the URL in sync without scrolling.

Diagram input now prevents default pointer selection, focuses with preventScroll, excludes the changing workbench from scroll anchoring, disables SVG text selection and clears drag state after capture loss. Existing touch-action:none and pointer capture remain. The SVG dimensions and mathematical models are unchanged.

## Actual validation

- All 313 Node tests pass, no failures or skips. Final Portfoliobox embed production build passes, including TypeScript checking.
- Actual in-app browser, cross-origin iframe wrapper: all 15 application shortcuts across the five geometry routes select the matching task. SDF workbench buttons also select all three tasks; changing from a workbench button back to the same top shortcut works.
- Desktop 1280×900: collar input changes from (-1.7,0) to (-0.7,1.25), while child scrollY=1097, parent scrollY=19 and SVG top=277.8828125 remain unchanged.
- Narrow 390×844: collar input changes from (-1.7,0) to (-0.55,1.5), while child scrollY=1849, parent scrollY=19 and SVG top=423.0625 remain unchanged. No horizontal overflow in parent or child. All three top choices work. Final browser warning/error log is empty. This is narrow-layout mouse input, not touchscreen validation.
- Native Chrome: the Duct shortcut opens task 1. A coordinate click and Right arrow update collar inputs to approximately (-0.11,0.95). Grid and wrapper positions remain steady. Native drag calls only applied the initial pointer location; continuous native Chrome drag validation is inconclusive, not claimed as passing. Raw full-window screenshots remain outside this public repository because they include browser profile/bookmarks.
- The old build did not reproduce the reported scroll jump in the isolated in-app test. These changes address default focus/selection/anchoring behavior; an exact root-cause reproduction in the live Portfoliobox wrapper is not established.

JSON observations and one narrow-layout screenshot are adjacent. No new Unity Editor, exported-player or WebGL checks. Temporary servers stopped and QA tabs closed.

## Recheck after authorized publication

1. Open the custom-domain SDF lesson, refresh, and click each top application link. Confirm the selected workbench task changes.
2. Select Duct adapter blending; bring the collar into view and drag diagonally in both directions. Confirm collar coordinates change while the grid and both scroll positions remain steady.
3. Release outside the diagram, select another application, and return. Confirm no stuck drag. Verify keyboard arrows still nudge the focused diagram and normal page scrolling works outside it.
4. Repeat in narrow layout. Confirm the same behavior on an actual touch device separately.

Publication remains pending explicit approval for this concrete change under AGENTS.md.
