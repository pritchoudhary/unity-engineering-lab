# Experiment URLs

Use the custom-domain page in posts and shared links. Portfoliobox removes nested slashes from its URL field, so Pritish selected `/unityengineeringlab-<compactslug>` on December 1, 2026.

Each native page embeds its existing browser experiment; no Unity installation or local server is required. Pages are hidden from the main navigation. The GitHub Pages full-window fallback remains available on each wrapper.

| Experiment | Direct link |
| --- | --- |
| Spring Physics Lab | [/unityengineeringlab-springphysicslab](https://www.pritishchoudhary.com/unityengineeringlab-springphysicslab) |
| Scene Health Inspector | [/unityengineeringlab-scenehealthinspector](https://www.pritishchoudhary.com/unityengineeringlab-scenehealthinspector) |
| Vehicle Suspension | [/unityengineeringlab-vehiclesuspension](https://www.pritishchoudhary.com/unityengineeringlab-vehiclesuspension) |
| Modern Spline Editor | [/unityengineeringlab-splineeditor](https://www.pritishchoudhary.com/unityengineeringlab-splineeditor) |
| Scene Placement Toolkit | [/unityengineeringlab-sceneplacement](https://www.pritishchoudhary.com/unityengineeringlab-sceneplacement) |
| Ballistics Lab | [/unityengineeringlab-ballisticslab](https://www.pritishchoudhary.com/unityengineeringlab-ballisticslab) |
| Steering Behaviors | [/unityengineeringlab-steeringbehaviors](https://www.pritishchoudhary.com/unityengineeringlab-steeringbehaviors) |
| Flocking Lab | [/unityengineeringlab-flockinglab](https://www.pritishchoudhary.com/unityengineeringlab-flockinglab) |
| Camera Composition Rig | [/unityengineeringlab-cameracomposition](https://www.pritishchoudhary.com/unityengineeringlab-cameracomposition) |
| Visibility & Occlusion Toolkit | [/unityengineeringlab-visibilityocclusion](https://www.pritishchoudhary.com/unityengineeringlab-visibilityocclusion) |
| Pathfinding Lab | [/unityengineeringlab-pathfindinglab](https://www.pritishchoudhary.com/unityengineeringlab-pathfindinglab) |
| Finite-State Machine Workbench | [/unityengineeringlab-statemachineworkbench](https://www.pritishchoudhary.com/unityengineeringlab-statemachineworkbench) |
| Utility AI Sandbox | [/unityengineeringlab-utilityaisandbox](https://www.pritishchoudhary.com/unityengineeringlab-utilityaisandbox) |
| Navigation Cost Field Debugger | [/unityengineeringlab-navigationcostfield](https://www.pritishchoudhary.com/unityengineeringlab-navigationcostfield) |
| Noise & Field Explorer | [/unityengineeringlab-noisefieldexplorer](https://www.pritishchoudhary.com/unityengineeringlab-noisefieldexplorer) |
| Procedural Terrain Lab | [/unityengineeringlab-proceduralterrainlab](https://www.pritishchoudhary.com/unityengineeringlab-proceduralterrainlab) |
| Flood Fill & Regions | [/unityengineeringlab-floodfillregions](https://www.pritishchoudhary.com/unityengineeringlab-floodfillregions) |
| Procedural Dungeon Builder | [/unityengineeringlab-proceduraldungeonbuilder](https://www.pritishchoudhary.com/unityengineeringlab-proceduraldungeonbuilder) |
| Wave Function Collapse Lab | [/unityengineeringlab-wavefunctioncollapse](https://www.pritishchoudhary.com/unityengineeringlab-wavefunctioncollapse) |
| Coordinate Space Lab | [/unityengineeringlab-coordinatespacelab](https://www.pritishchoudhary.com/unityengineeringlab-coordinatespacelab) |
| Quaternion Rotation Lab | [/unityengineeringlab-quaternionrotationlab](https://www.pritishchoudhary.com/unityengineeringlab-quaternionrotationlab) |

## Adding an experiment

1. Create a native Portfoliobox text page, turn **Add to menu** off, and set its URL using the agreed lab prefix. Set a readable page title separately.
2. Embed the published `/projects/<slug>/` browser lesson and provide an All experiments link to `/engineeringlab` plus a full-window fallback. Verify the actual public URL, title and matching iframe source in a browser; a generic HTTP 200 alone does not establish success.
3. Register the verified slug/path in `lib/portfolio-links.mjs`. These are explicit entries, not automatically provisioned pages. A missing entry keeps its original app link.
4. Run tests and a mirror build (`LAB_EMBED_MIRROR=1 npm run build`). The public build uses custom-domain links with `target="_top"`, so selecting a lesson updates the browser’s outer address. Local builds preserve `/projects/<slug>/` navigation. The public flag is set by Next config for both server and client rendering.
5. Prepare a reviewed PR and follow `AGENTS.md` before merging or publishing the generated browser app. Creating wrapper pages does not itself update the deployed app’s project-card links.

## Verification — December 1, 2026

All 21 native pages were saved and their public titles and exact iframe sources checked through the browser. Spring’s live interactive content was inspected separately. The command-line HTTP checker received 403 responses from Portfoliobox, so it is not recorded as a successful live check. This change does not validate Unity or WebGL builds.

## Review work — December 3

Inverse Kinematics Lab is explicitly listed in `pendingNativePages`. Its native Portfoliobox page is not provisioned yet, so links preserve the app path. During an approved release, create and browser-verify `/unityengineeringlab-inversekinematicslab`, move its slug from the pending list into `experimentRoutes`, and rerun the registry/navigation checks. Do not infer that a source project automatically creates a native page.


## December 7 — four additional wrappers provisioned

The IK, Animation Blending, Rope & Cable and Collision Response Portfoliobox pages were created, saved and browser-verified with their matching titles, iframe destinations and full-window links. All four remain hidden from the main menu, which retains its existing four links.

| Experiment | Custom-domain route |
|---|---|
| Inverse Kinematics Lab | /unityengineeringlab-inversekinematicslab |
| Animation Blending Workbench | /unityengineeringlab-animationblendingworkbench |
| Rope & Cable Dynamics | /unityengineeringlab-ropecabledynamics |
| Collision Response Lab | /unityengineeringlab-collisionresponselab |

This supersedes the December 3 unprovisioned-wrapper status. At creation, their embedded project content returned 404 because the deployed mirror still contained 21 projects. Wrapper verification alone is not publication of the four lessons. Release evidence: `validation/release-25-2026-12-07/portfoliobox-wrappers.json`. Registering these actual pages is permitted; the updated mirror still needs its final validation and release.


## December 10 — five new direct pages provisioned

Created matching plain-text embed pages in the actual Portfoliobox admin, set metadata and direct URLs, and disabled Add to menu. All retain the existing four-link main navigation. The browser destinations will become available with the approved 30-project artifact release.

| Experiment | Custom-domain route |
|---|---|
| Behavior Tree Debugger | /unityengineeringlab-behaviortreedebugger |
| Blackboard & Knowledge Store | /unityengineeringlab-blackboardknowledgestore |
| GOAP Planner | /unityengineeringlab-goapplanner |
| Reservation Scheduler | /unityengineeringlab-reservationscheduler |
| Task Allocation Lab | /unityengineeringlab-taskallocationlab |


December 14 — five additional Portfoliobox pages were created through the logged-in editor, with metadata, corresponding mirror embed and no main-menu entry:

| Experiment | Public route |
|---|---|
| Influence Map | `/unityengineeringlab-influencemap` |
| Tactical Cover | `/unityengineeringlab-tacticalcover` |
| Squad Coordination | `/unityengineeringlab-squadcoordination` |
| Grid Field-of-View | `/unityengineeringlab-gridfieldofview` |
| Hex Grid | `/unityengineeringlab-hexgrid` |

Their source links are registered for the authorized 35-lesson release. Wrapper creation alone does not prove the embedded artifact has deployed.
