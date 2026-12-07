# Native Editor review — 7 December 2026

Actual Unity 6000.5.2f1 Editor review after restarting the Codex client restored the exact installed Editor app connection. Game views checked at native 1× display scale; Unity remembers 2× for the compact preset, so it was explicitly returned to 1×. Enlarging a low-resolution Game render is a separate source of graininess.

## Spring

Actual cargo, selection and following-camera views inspected at 900×650 and 1920×1080. Tight station labels were corrected from a 130-pixel minimum to 105 for selectable station tags. Final compact and desktop labels have visible gaps. Compact How/why card and scrolling All labs menu checked; switched at runtime from SpringStudio to IKStudio. 25 Play checks and 480 mesh-corner framing checks pass at both sizes. Screenshots are actual Editor views, not exported-player or WebGL evidence.

## IK — visual design rejected, remains unfinished

57 interaction/transform/contact checks pass at both sizes. Actual compact handle dragging changes the arm pose and displays unreachable feedback; foot planting shows sole/edge metrics; tightened robot stops show failure. Native UI text is clear in observed states. Review found tiny decorative world text and platform cropping. A subsequent full-floor fit passes 1128 mesh-corner checks at compact size and hides the three decorative text renderers, but shrinks the interaction excessively. The user explicitly rejected the resulting visual design. `ik-character-900-rejected-composition.png` records that rejected state. A new composition/UI/art redesign is in progress; do not treat these screenshots or geometry pass as visual approval.

## FSM

26 Play checks pass at both sizes. Actual desktop reveal→advance 0.25 seconds→hide advances Warehouse objective; switching to Interlock, opening the bay and advancing time inspected. Compact Pulse Range early release produces explicit failure feedback. Side-panel scrolling exposes evidence/use/avoid guidance without observed collisions. Normal Editor view has no development-export overlay. This does not claim the old exported player was fixed or retested.

## Six native-pixel presentation paths

All six source files copied to the review project and imported. Actual 900×650 first-scenario views inspected: Utility combat decision and maintenance layout; Cost field rebuild and C6/R5 picking; Noise ridge apply and sample picking; Terrain coast rebuild and survey picking; Regions pigment evaluation and cell picking; Dungeon courier generation and legal movement. Text is readable and no panel collisions were observed in these states. Existing Play suites pass: Utility 39, Cost 59, Field 43, Terrain 42, Regions 40, Dungeon 41. These checks do not replace remaining desktop, every-scenario and stress-state visual/control review.

## Remaining

Finish the redesigned IK composition and art in actual Editor; revalidate its controls/framing at both sizes. Review all remaining scenarios and shared mission scenes, including held input, failure states, navigation and narrow layouts. Keep PR #22 unmerged. No exported player, WebGL build, website deployment, domain change or preview server was performed for this milestone.
