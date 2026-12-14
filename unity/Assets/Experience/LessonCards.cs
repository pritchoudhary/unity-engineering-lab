namespace EngineeringLab.Experience
{
 public sealed class LessonCard
 {
  public readonly string Goal,Do,Watch,Shortcut,Reference,Action,Difficulty;
  public LessonCard(string goal,string action,string watch,string shortcut,string reference,string run,string difficulty){Goal=goal;Do=action;Watch=watch;Shortcut=shortcut;Reference=reference;Action=run;Difficulty=difficulty;}
 }
 public static class LessonCards
 {
  public static LessonCard Get(int family,int kind,int job)=>All[family*15+kind*3+job];
  public static readonly LessonCard[] All={
   new LessonCard("Deliver supplies without crossing the danger zone","Move the red beacon, then run the courier.","A safer route can be longer: compare peak danger and steps.","Shortest route","Avoids danger","Run delivery","Move danger / close gate"),
   new LessonCard("Send a harvester to a site that still has stock","Move danger, then run the harvester.","An empty nearby marker must not beat a stocked destination.","Trusts old stock","Checks current stock","Run harvest","Move danger near stock"),
   new LessonCard("Get the courier out when the corridor closes","Close the gate, then run the courier.","Look for a reachable detour with lower peak danger.","Ignores danger","Safe retreat route","Run retreat","Close corridor gate"),
   new LessonCard("Find shelter from both enemy angles","Choose a shelter or click its pad; right-click moves the red enemy.","A sheltered front can still be exposed from the side.","One enemy angle","Both enemy angles","Move to shelter","Move enemy to flank"),
   new LessonCard("Find shelter that also permits a firing peek","Click a pad to inspect its sight lines, then move to shelter.","Blocked body rays and a clear side peek are separate tests.","Shelter only","Shelter plus peek","Move to shelter","Change enemy angle"),
   new LessonCard("Choose fallback shelter the courier can reach","Inspect a pad, then move to the chosen shelter.","The nearest fenced pad is not useful if its route is blocked.","Nearest shelter","Reachable shelter","Run fallback","Move enemy near exit"),
   new LessonCard("Keep the team in formation when its leader turns","Click the leader destination; Q/E turns the leader. Then run.","The followers should rotate around the leader, not world axes.","World-axis slots","Leader-relative slots","Move squad","Move slow member"),
   new LessonCard("Wait for the scout and engineer before crossing","Run the team. Withdraw the scout to test the gate.","The carrier must wait until the scout AND engineer are ready.","Timed command","Readiness barrier","Run crossing","Withdraw scout"),
   new LessonCard("Leave only when every squad member has regrouped","Click a rally point, then run the squad.","A group centre inside the ring does not mean everyone arrived.","Checks team centre","Checks every member","Run regroup","Move straggler away"),
   new LessonCard("Explore rooms without seeing through walls","Click a floor tile to move the explorer.","Current sight is bright; remembered ground is dim; unseen is dark.","Radius only","Walls block sight","Scan room","Close the door"),
   new LessonCard("See how smoke changes what the explorer knows","Move the explorer; change smoke opacity in Controls.","A visible-looking smoke illustration is not a clear sight ray.","Ignores smoke","Accumulates opacity","Scan through smoke","Close sight doorway"),
   new LessonCard("Remember a target without revealing its hidden movement","Scan once, then move the hidden target with Difficulty.","A remembered marker stays at its last SEEN location.","Leaks live position","Keeps last seen","Scan target","Move target behind wall"),
   new LessonCard("Check whether a hex is within movement range","Click a target hex. Try the marked diagonal example.","Count actual hex-neighbour steps, not two axial coordinates.","Axial estimate","Hex-step distance","Try diagonal target","Flood marsh cells"),
   new LessonCard("Place the habitat in the closest hex cell","Drag the gold placement flag across a cell seam.","The correct snap repairs the largest cube-coordinate error.","Rounds two axes","Repairs cube rounding","Try a cell seam","Change terrain"),
   new LessonCard("Send supplies across the marsh at lower travel cost","Click a destination, then run the convoy.","Fewer steps can cost more when they cross expensive marsh.","Fewest steps","Lowest terrain cost","Run convoy","Flood central marsh"),
   new LessonCard("Aim the watchtower at targets it can actually select","Drag the gold aiming flag, or try Aim upward.","A nearby target behind the sensor must not be selected.","Distance only","Angle plus distance","Aim upward","Shorten sensor range"),
   new LessonCard("Move the cart without tunnelling through the obstacle","Drag its gold destination across the obstacle.","The whole swept path AND cart radius matter, not just the end.","Endpoint overlap","Swept circle","Try crossing path","Offset the obstacle"),
   new LessonCard("Attach a trolley to the closest point on the cable","Drag the gold probe above the cable.","The closest attachment can be in the middle of a segment.","Nearest endpoint","Nearest rail point","Try cable midpoint","Move beyond rail end"),
   new LessonCard("Wrap all cargo with less unused packing space","Drag a gold corner of the cargo footprint.","The hull encloses every cargo point while trimming empty corners.","World-aligned box","Convex envelope","Move cargo corner","Add an outlying crate"),
   new LessonCard("Fit a crate around rotated cargo","Rotate the footprint with Q/E or Rotate cargo.","A box that follows the cargo should waste less area.","World-aligned box","Oriented tight box","Rotate cargo","Add an outlying crate"),
   new LessonCard("Reject a collision when only the outer boxes overlap","Drag the small gold pallet near the long cargo footprint.","Box overlap is a candidate; separated shapes should not collide.","Boxes are final","Tests shape axes","Try false collision","Move pallet closer"),
   new LessonCard("Build a floor while leaving its courtyard empty","Drag a gold floor corner.","The cutout must stay empty; triangles must remain inside the floor.","Triangle fan","Concave ear clipping","Reshape courtyard","Cross the boundary"),
   new LessonCard("Measure a map region without counting overlapping triangles","Drag a region corner, or grow the region.","Triangle area should match boundary area on a valid region.","Sums a fan","Boundary-safe triangles","Grow map region","Cross the boundary"),
   new LessonCard("Make a cutout panel that only responds on its solid area","Drag the gold probe into a wing and then the courtyard cutout.","A pointer in the cutout must say No hit.","Fan hit region","Concave hit region","Probe courtyard","Cross the boundary"),
   new LessonCard("Dent the panel while keeping its supported edges fixed","Drag the impact flag near an edge, then apply the load.","The middle dents; the supported edge should move 0 metres.","No edge supports","Pins supported edges","Apply impact","Widen impact radius"),
   new LessonCard("Curve a sign without simply shearing it sideways","Change curvature with Q/E, then apply the bend.","A curved cross-section differs from a straight sheared panel.","Linear shear","Curved rest-space bend","Apply bend","Increase bend load"),
   new LessonCard("Raise a local hill without lifting the whole terrain","Drag the brush flag, then apply the sculpt.","Only nearby vertices should move; distant terrain stays put.","Lifts whole plane","Local brush falloff","Raise terrain","Widen brush radius"),
   new LessonCard("Join a pipe collar to a duct and keep the bore open","Drag the gold collar flag. Right-click samples the signed field.","Negative is inside material, zero is its edge, positive is outside.","Sharp composition","Rounded composition","Probe inside material","Move the collar"),
   new LessonCard("Stop the rover before its body reaches a barrier","Advance the rover; change its safety gap in Controls.","Watch the BODY gap: the correct guard preserves the set margin.","Ignores clearance","Maintains body gap","Run rover pass","Move the barrier"),
   new LessonCard("Cut a hollow seal instead of a filled plate","Q/E changes seal thickness. Right-click to sample material.","The centre must stay empty; the material is a band near the edge.","Filled dilation","Hollow distance band","Probe hollow centre","Move the stencil")
  };
 }
}
