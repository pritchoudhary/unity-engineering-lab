# Animation Blending Workbench — project 23 implementation contract

Status: model milestone in progress; not a reviewed or completed project. No new route or publication yet.

Three distinct jobs:

1. Mix walk/run cycles: compare shared normalized phase against independent 1.0/0.6 second source clocks. Hold the weight fixed. Measure maximum foot-pose difference over a complete one-second rehearsal. The task requires a mix in the 25–75% range so selecting one source does not silently bypass the comparison.
2. Aim while walking: apply an upper-body-only pose override. Compare against the same walk and aim target with the reference full upper-body mask. Measure maximum lower-body change and aim-direction error. Disabling the mask can keep the aim correct while replacing the leg motion.
3. Add a hit reaction: compare a zero-centred additive torso delta with overriding the torso using the same delta as if it were an absolute pose. The attack peaks at .15 s and returns to zero by .75 s. Show recovery bias against the moving base pose at 1 s.

The source poses are explicitly authored, piecewise linear planar teaching channels: left/right foot x/y, hip height, torso angle and arm angle. They are not imported humanoid clips or a root-motion/foot-contact simulation. No sliding, balance or collision claim is inferred from a pose comparison. Angles stay in a small bounded range; this is not a replacement for general quaternion interpolation.

Native implementation next: create real AnimationClips from the same authored keyframes, drive generic scalar Transform channels through AnimationMixerPlayable and AnimationLayerMixerPlayable, test upper-body AvatarMask behavior and additive versus override evaluation in the actual Editor, and render recognisable task-specific characters/props from those outputs. Verify engine channels against this model before claiming Unity parity. No imported AnimatorController, humanoid retargeting or package equivalence is implied.

The browser and Unity first views must answer: what practical job is being done, what the person changes, what the mixer calculates, and what a useful result looks like. Use named figures and visible starting poses, contextual actions and result messages; keep blend equations and fine tuning secondary. The IK feedback from December 3 applies here before UI implementation.

Remaining acceptance: browser controls and responsive review; C# model/parity; saved scene and real PlayableGraph comparison; Editor Play tests and physical tasks, failure/retry, compact/desktop visual review and scene switching; video brief; review PR. Exported-player checks remain excluded.
