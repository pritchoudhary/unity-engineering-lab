// Explicitly registered Portfoliobox pages. Add new experiments only after their page exists.
export const portfolioOrigin = 'https://www.pritishchoudhary.com';
export const experimentRoutes = Object.freeze({
  "spring-physics-lab": "/unityengineeringlab-springphysicslab",
  "scene-health-inspector": "/unityengineeringlab-scenehealthinspector",
  "vehicle-suspension": "/unityengineeringlab-vehiclesuspension",
  "spline-editor": "/unityengineeringlab-splineeditor",
  "scene-placement": "/unityengineeringlab-sceneplacement",
  "ballistics-lab": "/unityengineeringlab-ballisticslab",
  "steering-behaviors": "/unityengineeringlab-steeringbehaviors",
  "flocking-lab": "/unityengineeringlab-flockinglab",
  "camera-composition": "/unityengineeringlab-cameracomposition",
  "visibility-occlusion": "/unityengineeringlab-visibilityocclusion",
  "pathfinding-lab": "/unityengineeringlab-pathfindinglab",
  "state-machine-workbench": "/unityengineeringlab-statemachineworkbench",
  "utility-ai-sandbox": "/unityengineeringlab-utilityaisandbox",
  "navigation-cost-field": "/unityengineeringlab-navigationcostfield",
  "noise-field-explorer": "/unityengineeringlab-noisefieldexplorer",
  "procedural-terrain-lab": "/unityengineeringlab-proceduralterrainlab",
  "flood-fill-regions": "/unityengineeringlab-floodfillregions",
  "procedural-dungeon-builder": "/unityengineeringlab-proceduraldungeonbuilder",
  "wave-function-collapse": "/unityengineeringlab-wavefunctioncollapse",
  "coordinate-space-lab": "/unityengineeringlab-coordinatespacelab",
  "quaternion-rotation-lab": "/unityengineeringlab-quaternionrotationlab",
  "inverse-kinematics-lab": "/unityengineeringlab-inversekinematicslab",
  "animation-blending-workbench": "/unityengineeringlab-animationblendingworkbench",
  "rope-cable-dynamics": "/unityengineeringlab-ropecabledynamics",
  "collision-response-lab": "/unityengineeringlab-collisionresponselab",
  "behavior-tree-debugger": "/unityengineeringlab-behaviortreedebugger",
  "blackboard-knowledge-store": "/unityengineeringlab-blackboardknowledgestore",
  "goap-planner": "/unityengineeringlab-goapplanner",
  "reservation-scheduler": "/unityengineeringlab-reservationscheduler",
  "task-allocation-lab": "/unityengineeringlab-taskallocationlab",
  "influence-map": "/unityengineeringlab-influencemap",
  "tactical-cover": "/unityengineeringlab-tacticalcover",
  "squad-coordination": "/unityengineeringlab-squadcoordination",
  "grid-field-of-view": "/unityengineeringlab-gridfieldofview",
  "hex-grid": "/unityengineeringlab-hexgrid",
  "geometric-query-workbench": "/unityengineeringlab-geometricqueryworkbench",
  "convex-hull-bounds": "/unityengineeringlab-convexhullbounds",
  "polygon-triangulation": "/unityengineeringlab-polygontriangulation",
  "runtime-mesh-deformation": "/unityengineeringlab-runtimemeshdeformation",
  "signed-distance-fields": "/unityengineeringlab-signeddistancefields"
});

// Published wrappers are registered above. New browser lessons remain local until their wrapper is reviewed.
export const pendingNativePages = Object.freeze([]);

export function experimentUrl(slug) {
  return experimentRoutes[slug] ? portfolioOrigin + experimentRoutes[slug] : undefined;
}

// Only the published embed build leaves its frame. Local development keeps local routes.
export function portfolioHref(href, published = false) {
  if (!published || typeof href !== 'string') return href;
  if (href === '/#experiments') return portfolioOrigin + '/engineeringlab';
  const match = /^\/projects\/([^/?#]+)\/?$/.exec(href);
  return match ? experimentUrl(match[1]) ?? href : href;
}
