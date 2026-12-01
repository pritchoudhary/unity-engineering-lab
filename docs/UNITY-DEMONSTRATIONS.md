# Unity demonstration scenes

Open the repository's unity/ folder in Unity 6000.5.2f1. Choose Tools → Engineering Lab → Open Demonstration Scenes, then open a scene and select START HERE. Its Inspector explains the task and opens the corresponding tool. Each tool also has an Open demonstration scene button, which loads its saved scene additively and selects the lesson.

| Tool | Saved scene | Included examples |
|---|---|---|
| Spring Lab and its build/validation helpers | Assets/Scenes/SpringLab.unity | Existing interactive spring simulation in Play mode |
| Scene Health Inspector | Assets/Scenes/SceneHealth.unity | Missing-script migration fixture, dependency handoff, inactive pool |
| Vehicle Suspension | Assets/Scenes/VehicleSuspension.unity | Rough-road comfort, braking pitch, tire unloading rigs |
| Cubic Rail custom editor | Assets/Scenes/ModernSpline.unity | Camera rail and camera marker, road-width guides, patrol follower |
| Scene Placement | Assets/Scenes/ScenePlacement.unity | Grid reference, 30-degree collider surface and aligned props, seeded scatter |
| Ballistics Lab | Assets/Scenes/BallisticsLab.unity | Fixed-speed aiming, timed throw over cover, moving-target interception |
| Steering Behaviors | Assets/Scenes/SteeringLab.unity | Arrival/docking, local drum avoidance, courier pursuit |

Enable Scene-view Gizmos for rails and placement previews. In the vehicle scene, select one of the three rigs and scrub Inspect Time. Its chassis and wheels update in Edit Mode. In Play mode, enable Play on the rig to loop the input. The Measurements field reports the same solver metrics as the Editor workbench. Geometry exaggerates suspension displacement and pitch threefold. The schematic ground is a reference plane; input comes from the numerical model.

In the spline scene, select a rail to edit handles. Play mode moves the camera marker and patrol follower. The rail camera is initially disabled. Road edges are Scene-view guides.

The Scene Health scene deliberately contains a standalone missing-script exercise and two missing required references, including the inactive pool child. Its lesson object has no prefab dependency. The original broken-script prefab is retained as a scanner test fixture. The pool remains inactive. Review findings and save repairs to your own scene copy if you want to retain the original exercises.

Scene Placement saves examples for all three cases. Its START HERE instructions provide origins and tunables. The surface props have their colliders removed so the slope remains the ray target. New placement groups retain colliders. Undo the new group before repeating a surface trial.

Create Missing Demonstration Scenes generates absent scenes and preserves existing saved scenes. It restores the previously active scene after generation. Validate Demonstration Scenes reopens all four new scenes as previews, checks lesson/camera/case structure, and closes the previews. The existing SpringLab scene is retained.

Native Unity 6000.5.2f1 generated and reopened all four new scenes on November 16, 2026. Its log recorded DEMONSTRATION_SCENES_PASSED: 12 checks across four saved scenes. Scene import and structural checks passed. Interactive visual QA, Play mode behavior and exported players still need verification.

## Play-mode presentation

All five saved scenes now have a LabStage component. Open a scene and press Play. The left panel selects a study and exposes controls, measurements and a challenge. The right viewport frames its model. Use the panel scrollbar in a smaller Game view.

- Vehicle uses the existing HalfCar solver. Orange is tuned, grey is the fixed standard chassis. Play/Pause, Reset and the time slider inspect the same four-second input. Stiffness and damping preserve the workbench ranges. Motion and pitch are exaggerated 3×.
- Spline uses CubicRail to draw paths, interval markers and road guides as runtime geometry. Tune the bend, constant-speed mode, road width and patrol wait.
- Placement uses the shared PlacementLayout core. Grid creates exhibits, surface mode raycasts a 30-degree collider and places signs, and scatter creates trees with a repeatable seed. Accepted count measures pivot candidates; mesh clearance remains outside this model.
- Scene Health displays the three exercise categories with labels. Findings come from the loaded fixture components. Resolve removes the missing script through Unity's Editor API or assigns the required target during Play mode. Stopping restores the saved scene. Excluding the pool reports reduced coverage.
- Spring preserves mass, stiffness, damping and initial-offset controls with the existing fixed-step model. Its three presets are parameter comparisons within the existing scalar oscillator.

The presentation generates its own geometry on entering Play mode and hides the saved schematic renderers in that scene. Stopping Play restores the Edit-mode examples. Open one demonstration scene at a time. Player exports and multiple simultaneous demonstration scenes have not been validated.

### Verified Play-mode review

On November 16, Unity 6000.5.2f1 completed 63 scripted checks across all five scenes and all three views per scene. Checks covered playback, evidence text, stable presentation object count, Scene Health repair and fresh screenshot output. Native captures and individual results are in [the review folder](validation/unity-play-mode-2026-11-16/results.txt).

To inspect the same setup, open one saved scene, enter Play mode, select each case and inspect at 1.2–1.4 seconds. Spring starts at rest time zero when choosing its preset, then advances for about 0.2 seconds. Defaults are Standard vehicle 22,000/1,800, bend 4 m, road width 1.5 m, patrol wait 0.5 s, placement spacing 2 m, scatter width 16 m and seed 42, slope limit 45 degrees. The final captures use a 787 × 590 Game view and demonstrate the scrollable narrow layout. The initial larger-view pass was also inspected.

This was scripted case selection and state setup, with visual inspection of captures. Mouse-driven input and exported player validation remain pending. Unity SearchDatabase indexing exceptions occurred during review-project startup.

## Direct interaction update — November 17

Playback controls now stay above the viewport and results stay below it. Right-drag within the model area to orbit, scroll there to zoom, and use Reset view to restore framing.

In ModernSpline, drag either small orange control point to reshape the path. The thin control polygon shows their relationship to the endpoints. Restore curve returns the original handles. The Bend slider sets both handles' depth while preserving their horizontal positions.

In SpringLab, drag the orange mass to change its initial displacement. Dragging leaves playback paused. Press Play to release the simulation. Reset time restores the selected initial displacement and clears velocity.

VehicleSuspension adds Soft, Standard and Firm settings. Each preset pauses the timeline while keeping the current inspection time. Grey remains the fixed Standard reference.

Native event-handler checks and captures are recorded in [the November 17 results](validation/unity-interaction-2026-11-17/results.txt). All 110 checks passed. These were scripted native pointer events and entry-point checks. Physical mouse routing and exported players remain pending. Captures precede a final button-contrast adjustment that compiled successfully.

Ballistics uses **Tools → Engineering Lab → Open Ballistics Lab** or its saved scene directly. Press Play to create the presentation, which starts paused. Its model checks are under Validate Ballistics. See [Ballistics native milestone](BALLISTICS.md) for three applications, settings and current validation limits. The older four-scene validation command does not include this new standalone lesson.

Steering uses **Tools → Engineering Lab → Open Steering Behaviors** or its saved scene directly. START HERE includes Inspector instructions; press Play for the paused lesson. Model checks use Validate Steering. Its standalone scene is separate from the older four-scene validation command. See [Steering studies](STEERING.md) for practical settings, native verification and limitations.


## Procedural Dungeon Builder — December 1

Open `Assets/Scenes/ProceduralDungeonLab.unity` or Tools → Engineering Lab → Open Procedural Dungeon Builder. R generates; click floor or use WASD/arrows to walk. Rooms require every station, caves require three separated anchors (F), and the vault requires keys before locks. N is an explicit next-waypoint traversal; Space checks the exercised task. Nothing auto-cycles. Actual scene, model/Play, physical controls, compact/desktop presentation and selector roundtrip reviewed. See [acceptance evidence](validation/dungeon-2026-12-01/results.md). Exported players remain excluded.


## Wave Function Collapse Lab — December 1

Open `Assets/Scenes/WaveCollapseLab.unity` or Tools → Engineering Lab → Open Wave Function Collapse. R/N/G initialize, observe and finish. Probe modules, edit visible hard pins and run the interior access, manual street delivery or material sampling task. Actual scene/model/Play checks, physical controls, compact/desktop review and19-scene roundtrip are recorded in [acceptance evidence](validation/wfc-2026-12-01/results.md). The earlier37Playchecks were extended to39after final delivery controls; final39pass at both sizes. Exports excluded.

## Coordinate Space Lab — December 1

Open `Assets/Scenes/CoordinateSpaceLab.unity` or Tools → Engineering Lab → Open Coordinate Space. The crane uses I to express the world pad locally, R to apply, F to lower and Space to accept. Docking uses R → F → Space, with a pointer-movable world port and separate position/facing checks. The camera courier requires Apply, then three deliberate directional commands; WASD/arrows or the labelled command buttons work, and F issues the next brief command. Nothing moves automatically.

Actual model validation passed 1,208 pure assertions and 378 Unity Transform comparisons. Saved scene has one controller and no missing saved scripts. Final 42 Play checks pass at both 900 × 650 and 1920 × 1080 after the compact courier label fix. Physical controls completed all three tasks; pointer docking, world-basis failure/retry and 20-scene selector roundtrip were reviewed. See [actual acceptance and capture history](validation/coordinate-space-2026-12-01/results.md). Scope is planar Unity Editor behavior; exported players are excluded.


## Quaternion Rotation Lab — December 1

Open `Assets/Scenes/QuaternionLab.unity` or Tools → Engineering Lab → Open Quaternion Rotation. Enter Play; R applies without starting motion. Turret F advances one of ten turn increments; banking F exercises one of three orientation gates; handoff F samples0.25/0.50/0.75. Space accepts only an exercised, valid task. Arrows change turret bearing; S changes only the handoff endpoint's quaternion sign. Retry clears progress.

Actual model validation passed1,259 pure assertions plus1,200 Unity Quaternion comparisons after narrowly qualifying an exact180° interpolation tie. Saved scene has one controller/no missing scripts;36 Play checks pass at900×650 and1920×1080. All three physical tasks, compact raw-handoff rejection/repair, bearing edits and Quaternion → Spring → Quaternion switching were reviewed. See [actual evidence](validation/quaternion-2026-12-01/results.md). Exported players remain excluded.
