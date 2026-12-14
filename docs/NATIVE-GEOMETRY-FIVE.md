# Native geometry batch — five systems / fifteen applications

Status: five saved scenes imported and reviewed in Unity 6000.5.2f1; final model, Play and desktop/compact mesh checks pass. Owner aesthetic acceptance remains open, especially for the SDF redesign after the first design was rejected. Read validation/native-geometry-five-2026-12-14 for actual scope. Website browser catalog remains 30; these are not Unity WebGL exports.

Open the saved scene under `unity/Assets/Scenes/` in Unity 6000.5.2f1. Use Engineering Lab → Geometry batch for open/generate/check/capture actions. Scenes start held; they never cycle automatically.

Controls: 1/2/3 selects application; drag an amber control or editable corner; arrows nudge (Tab cycles a point); Q/E tunes; I opens tools/how/use/avoid; F applies stress; R resets the current fixture. Space/P only act where a stepped load or rover rehearsal is meaningful. M opens the lab menu; Home resets camera; middle-drag orbits, wheel zooms; Shift+Tab toggles focus. Orange and mint receive the same edited inputs. Repair retains input and tunables; the rover is replayed from its common start.

References are explicitly named algorithms/constraints, not separate independent implementations of every solver. Pure tests add independent analytical area, containment and impact assertions. The Editor also checks actual concave MeshCollider hits.

## Geometric Query Workbench

Saved scene: `Assets/Scenes/GeometricQueryLab.unity`.

Why can an object be nearby without being selected?

1. Sensor cone: aim the probe, adjust half-angle, compare distance-only selection with angle AND range. F shortens sensor range. Challenge: keep a target within range but outside the cone.
2. Drone sweep: drag the endpoint across a disk, change drone radius, compare endpoint-only overlap with continuous circle impact. F offsets the obstacle. Challenge: stop exactly one drone radius outside the obstacle.
3. Rail attachment: drag the probe and inspect the gap to the rail. Compare nearest endpoint with clamped segment projection. F places the probe beyond the last rail span. Challenge: attach in the middle of a segment.

How: Dot product cone test; quadratic moving-circle impact; nearest point on a segment.
Use: Planar game queries, targeting and authored rail attachments.
Avoid/limits: No occlusion or acceleration solver; circle sweep is not arbitrary 3D collision. Use Unity Physics for full world geometry.

Unity mapping: original authored instrument decks, MeshFilter/MeshRenderer/MeshCollider, direct camera-to-plane input, LineRenderers and editable rest coordinates. Bounded profiling is Editor-global, not a standalone-player FPS guarantee.

## Convex Hull & Bounds

Saved scene: `Assets/Scenes/HullBoundsLab.unity`.

How much empty space does your bounding box include?

1. Placement envelope: move sample points; compare the convex hull with the world-aligned envelope. F moves an outlier. Challenge: enclose every point with less empty area.
2. Oriented crate: rotate the footprint with Q/E, compare axis-aligned bounds with minimum-area hull-edge bounds. F changes the footprint. Challenge: reduce the box area while retaining containment.
3. Broad-phase collision: drag the small pallet; compare box overlap with convex SAT. F moves the pallet nearer. Challenge: find an AABB candidate that is not an actual polygon contact.

How: Sorted monotone-chain hull; candidate boxes along hull-edge orientations; convex separating-axis test.
Use: Planar selection envelopes, tighter packing bounds and broad-phase rejection.
Avoid/limits: A hull fills concavities. SAT here requires convex polygons and does not resolve rigidbody contacts.

Unity mapping: original authored instrument decks, MeshFilter/MeshRenderer/MeshCollider, direct camera-to-plane input, LineRenderers and editable rest coordinates. Bounded profiling is Editor-global, not a standalone-player FPS guarantee.

## Polygon Triangulation

Saved scene: `Assets/Scenes/PolygonTriangulationLab.unity`.

Why does a triangle fan fill a missing courtyard?

1. Concave floor: drag a floor corner and compare a triangle fan with ear clipping. F crosses the boundary. Challenge: keep the courtyard empty.
2. Map region: compare triangle area with the shoelace boundary area as corners move. F supplies invalid self-crossing input. Challenge: maintain zero area discrepancy on a valid concave region.
3. Irregular panel: drag the probe into the notch; compare mesh hit regions. F supplies an invalid boundary. Challenge: hit a wing but not its bounding rectangle cutout.

How: Validated simple polygon; winding normalization; ear clipping; triangle and polygon containment.
Use: Small procedural floor meshes, map regions and planar interactive panels.
Avoid/limits: No holes, overlapping rings, robust GIS predicates or arbitrary 3D polygons. Invalid boundaries are rejected; do not silently make a fan.

Unity mapping: original authored instrument decks, MeshFilter/MeshRenderer/MeshCollider, direct camera-to-plane input, LineRenderers and editable rest coordinates. Bounded profiling is Editor-global, not a standalone-player FPS guarantee.

## Runtime Mesh Deformation

Saved scene: `Assets/Scenes/MeshDeformationLab.unity`.

Can a local edit leave the rest of a mesh untouched?

1. Supported panel: drag impact, step load, compare pinned support edges with an unpinned dent. F expands impact radius. Challenge: preserve support movement at zero.
2. Curved sign: change curvature with Q/E; compare an arc with a linear shear. F increases bend load by 50%, bounded to 0.85/m. Challenge: explain why shear cannot preserve the intended curved cross section.
3. Terrain sculpt: drag the brush, tune strength, compare a local smooth falloff with lifting the whole plane. F expands radius. Challenge: keep distant vertices unchanged.

How: Rest-space radial dent; analytic arc bend; compact-support sculpt falloff; rebuilt normals/bounds.
Use: Stylized bounded mesh edits, procedural signs and terrain tools.
Avoid/limits: Not finite elements, material conservation or physics response. The editable MeshCollider is rebuilt only on a demonstration edit; production tools need their own budgets.

Unity mapping: original authored instrument decks, MeshFilter/MeshRenderer/MeshCollider, direct camera-to-plane input, LineRenderers and editable rest coordinates. Bounded profiling is Editor-global, not a standalone-player FPS guarantee.

## Signed Distance Fields — revised fabrication bay

Saved scene: `Assets/Scenes/SignedDistanceLab.unity`.

A signed field answers: inside material (negative), at its edge (zero), or outside (positive). The visible part is an approximate 2D contour extruded with top, bottom and side faces.

1. Duct adapter: drag the pipe collar, change fillet width with Q/E, compare a hard join with smooth composition. The bore stays open. Right-click to sample the field, or use Inside / Edge / Outside in the tool drawer. Challenge: predict the sign at a point before sampling.
2. Rover stopping gap: Space advances the rover; Q/E changes the safety margin beyond its 0.30 m circular body footprint. Compare unsafe drive ghosts the barrier to expose overlap. The reference stops with the requested body gap. F moves the barrier and resets the rover. Repair replays the same inputs from the common start. Challenge: explain why this is local stopping, not a route around the obstacle.
3. Hollow gasket: tune half-thickness; compare an absolute-distance band with a filled dilation. Sample the hollow center, material and edge. F shifts the collar. Challenge: keep the opening clear while increasing seal thickness.

How: circle/box fields, smooth minimum, bore subtraction, absolute-distance band, outward gradient and an interpolated contour mesh. Shape surfaces do not rebuild MeshColliders because picking is by the displayed editing plane; polygon hit testing in its own lab uses actual MeshCollider queries.

Use: procedural game housings, shape blending, seals/masks and small clearance demos. Avoid: exact manufacturing/CAD, 3D volumetric distance claims, global obstacle navigation or real vehicle safety. Composed smooth fields are distance-like and sampled geometry is approximate.

Actual signed-probe controls, ghosted impact and gasket comparison were reviewed at desktop and compact size. The first flat SDF version was rejected; only `SignedDistanceLab-fabrication-*` stills describe the revised presentation. Owner visual acceptance is pending.
