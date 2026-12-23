# Mesh Simplification and Voronoi & Delaunay — native review

Two native-only candidates follow the 40 merged native systems. They reuse roadmap proposals 67 and 70; implementation positions 41 and 42 do not create extra roadmap projects. The website still has 35 live browser lessons. Merge, publication and owner visual acceptance remain separate.

Open `unity/Assets/Scenes/MeshSimplificationLab.unity` or `VoronoiDelaunayLab.unity`. Engineering Lab → Spatial Craft opens, regenerates and validates these saved scenes. Unity 6000.5.2f1 is the validation version. Exported players are excluded by the user's instruction.

## Mesh Simplification Workshop

**Question:** What must survive when we remove triangles?

| Practical job | Controlled failure | Reference at the same grid size | Evidence and useful input |
|---|---|---|---|
| Beacon prop LOD | Grid averaging erases its thin antenna | Protect the antenna rings | Triangle count, source-vertex surface error, protected-sample movement; change grid size or inspect a source point |
| Terrain patch | Moving edge samples opens a crack against a fixed neighbor | Keep border samples fixed | Border movement and sampled surface error; raise the ridge, inspect the seam and change grid size |
| Collision proxy | A cheap arch mesh closes the courier opening | Preserve the inner rim | Sampled lane clearance and blocked/completed delivery; change grid size and replay the same courier path |

Method: quantized **vertex clustering**, average clusters, remap triangles, remove collapsed and duplicate triangles. This is not quadric-error decimation. Protected samples cost triangles. Error is maximum source-vertex-to-reduced-triangle distance, not a bidirectional Hausdorff, silhouette or screen-space guarantee. The inspection handle shows a closest point on the displayed mesh; it is not the global error sample.

Use for understanding prop LOD, terrain seams and authored collision proxies. Production simplification also needs attribute seams, topology, material boundaries, skin weights and visual/collision checks; those are outside these original untextured fixtures. A protected feature alone does not make every coarse mesh acceptable.

Unity mapping: authored mesh assets, MeshFilter/MeshRenderer, rebuilt normals/bounds, MeshCollider, LineRenderer closest-point measurement and camera-plane picking. The courier uses custom sampled triangle-distance clearance with a 0.28 m sphere center at y=0.8; the cart is an illustration, not a Rigidbody/contact simulation. Editor checks separately run an actual Physics.SphereCast against the displayed arch collider.

## Voronoi & Delaunay Field Station

**Question:** How can the same station positions define an area, a neighbor or a value between samples?

| Practical job | Controlled failure | Reference using the same stations | Evidence and useful input |
|---|---|---|---|
| Service territories | Allocate by X distance alone | Euclidean nearest-station cells | Wrong ownership across 315 fixed map samples; drag a flag or nudge a selected station |
| Station links | Each station links only to its nearest two | Delaunay candidate neighbors | Two disconnected groups versus one on the prepared fixture; move a station and inspect changed edges |
| Weather estimate | Snap to the nearest station reading | Barycentric interpolation inside the hull | Error against an explicitly authored affine field, triangle weights and outside-hull unavailability; drag the gold probe |

Method: clip the bounded rectangular island against perpendicular bisectors. Delaunay triangles use empty circumcircles with exhaustive candidate triples on this tiny board. Duplicate sites, collinear stations and ambiguous cocircular configurations receive explicit diagnostics. This is an educational small-data method with numerical tolerances, not a production robust-predicate library.

Use for nearest-site territories, candidate neighbor graphs and piecewise-linear fields. Euclidean nearest does not mean quickest travel. Delaunay edges do not imply obstacle-free routes, minimum spanning trees or cheapest cable layouts. The temperature field T=18+0.6X+0.4Z °C is known and affine; exact reconstruction inside the hull is not a claim of real weather accuracy. Outside-hull extrapolation is withheld.

Unity mapping: draggable station Transforms, generated colored region meshes, a vertex-color shader for the interpolated field and cable LineRenderers. Station selection has button/Tab/arrow alternatives; no NavMesh or networking is claimed.

## Controls and review boundaries

1/2/3 selects a task. F loads its repeatable failure. C applies the named reference rule while retaining current tunables/inputs. R resets the fixture. Space changes preview, or advances one courier step in the arch task. M opens the lab menu. Home resets the camera; Plan, Angled, Zoom and middle-drag are available. Playback is deliberate and pauses on focus loss. The scene and the scrollable instruments occupy separate screen rectangles. Reference/source previews share the same camera and input rather than shrinking the scene into competing overlays.

Validation evidence is in `validation/native-mesh-voronoi`. Pure-model tests, actual Editor checks, physical-control review and owner aesthetic acceptance are distinct. Read `results.md` for the performed checks and remaining limits. Still captures are not video footage. Existing native quality-reset carryover is not resolved by these additions.

All fixture meshes, props, materials and code were authored for this lab. No historic personal or employer repository assets were copied. The two projects reuse the repository's existing basic planar vector type.
