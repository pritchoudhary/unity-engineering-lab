# LinkedIn draft — Scene Health Inspector

Prepared for Pritish’s intended manual post on **December 4, 2026** (Asia/Kolkata). Draft only; not posted or scheduled. Review the three GIFs after capture before attaching them. The visual plan is in [the media folder](media/scene-health-2026-12-04/README.md); no new footage or GIFs exist yet.

## Post

**Before trusting a clean scene scan, ask what it actually checked.**

Change the scope. Hide warnings. Exclude inactive objects.

The report can become shorter while the scene stays exactly the same.

That’s the question behind **Scene Health Inspector**, another experiment in **Unity Engineering Lab**: how do we separate a real repair from a result that simply looks cleaner?

Three practical cases make that difference visible:

🚪 **A prefab loses its behaviour after a migration.**

The door is still in the hierarchy, but one component has no resolved script. An optional sound field is also empty—and that can be intentional.

Narrow the scan to the player and the door’s error disappears from the report. Restore the full scan and it returns. The useful question is which objects were checked, before deciding what needs repairing.

🔗 **A scene is ready for handoff, but a required connection is missing.**

The player’s camera connection resolves correctly. Its required spawn target is absent. An optional sound points to a missing asset, while another field is expected to be assigned at runtime.

Those cases need different treatment. Filtering to errors hides the sound warning; it does nothing to reconnect the spawn target. The exercise lets you repair the required link, then inspect what remains and why.

👻 **An enemy is locally active, under an inactive pool.**

Its own active flag looks fine, but its parent keeps it inactive in the hierarchy. It also has an unassigned required patrol route.

Exclude inactive objects and the scan shows zero findings—while the full scene still has that error. Reconnect the route and keep the pool intentionally inactive. Enabling everything would change the scene’s behaviour without addressing the missing reference.

**The lesson: inspect the evidence, make a deliberate change, then scan again.**

The lab keeps scope, coverage and full-scene errors visible so you can test those decisions yourself.

This is useful reasoning for prefab migrations, scene handoffs and pooled-object reviews. It also needs context: required fields need a clear contract, runtime assignments can be valid, and an incomplete export can make a good connection appear missing.

The browser exercises use synthetic scenes. They help explain the inspection rules; they don’t scan or modify your Unity project. The repository also includes a separate native Unity Editor inspector.

Try Scene Health Inspector:
https://www.pritishchoudhary.com/unityengineeringlab-scenehealthinspector

**What’s one check you always make before handing a Unity scene to another developer?**

#UnityEngineeringLab #Unity #GameDevelopment #EditorTools

## Attachments — planned order

1. **Scope — what did the scan actually check?** Same migration fixture, Whole scene versus Player subtree. The report can reach zero while the full-scene error remains.
2. **Severity — which evidence did the filter hide?** Same handoff fixture, Warnings + errors versus Errors only. A required-reference error remains on both sides; the optional-link warning remains in the underlying scan.
3. **Hierarchy — which objects did the scan exclude?** Same pool fixture, Include inactive on versus off. Zero visible findings on the filtered side accompanies reduced coverage, not a repaired route.

These captions describe the planned comparisons, not recorded media. Keep explanations in the post rather than adding a bottom explanation panel to each GIF.

## Fact check — December 3

Claims were checked against `lib/scene-health-fixtures.mjs`, `lib/scene-health.mjs`, `components/SceneHealthLab.tsx` and the focused tests. The three model fixtures and their documented repair operations were executed directly in Node during preparation; results and source hashes are saved in the media folder. This was a model fact check, not a new live-browser or Unity validation run.

- Migration: full scan has one missing-script error. Optional null sound produces no finding. Player-only scan checks 1/3 objects and has zero findings; unchanged full-scene errors remain one. The documented modeled script repair makes the full-scene error count zero.
- Handoff: one error and one warning. Errors only hides one warning while both underlying counts remain. Adding/assigning the documented spawn target removes the error and leaves the optional sound warning. The camera resolves against the complete manifest even during a player-only scan.
- Inactive hierarchy: full scan checks 4/4 objects with one required-reference error and two informational inactive findings. Excluding inactive checks 2/4 objects and displays zero findings; the unchanged full scene retains one error. The documented patrol-route repair leaves the pool inactive and preserves two informational findings.
- A browser repair changes only the exercise’s synthetic data. A missing real script’s identity cannot be inferred by this fixture; the browser’s known `DoorController` repair is a teaching input.
- No production-scale performance claim, automatic repair claim, exported-player claim or new Unity validation claim appears in the post.

The older draft queue mentions Ballistics and Steering as suggested later posts. There is no scheduled publication recorded there. This Scene Health post follows the current requested preparation, without changing those drafts.
