using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
namespace EngineeringLab.AnimationBlending  {
    public sealed class BlendGraph:System.IDisposable  {
        PlayableGraph graph;
        AnimationClipPlayable walk,run,aim,lean,reaction;
        Transform root;
        BlendSettings settings;
        bool reference;
        public BlendGraph(Animator animator,AnimationClip[] clips,AvatarMask upper,AvatarMask torso,BlendSettings s,bool fixedReference) {
            root=animator.transform;
            settings=s;
            reference=fixedReference;
            graph=PlayableGraph.Create("Authored channel blend");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            walk=AnimationClipPlayable.Create(graph,clips[0]);
            run=AnimationClipPlayable.Create(graph,clips[1]);
            aim=AnimationClipPlayable.Create(graph,clips[2]);
            lean=AnimationClipPlayable.Create(graph,clips[s.lean>=0?3:4]);
            reaction=AnimationClipPlayable.Create(graph,clips[s.kick>=0?5:6]);
            var layers=AnimationLayerMixerPlayable.Create(graph,3);
            layers.SetInputWeight(0,1);
            if(s.job==BlendJob.Gait) {
                var mix=AnimationMixerPlayable.Create(graph,2);
                graph.Connect(walk,0,mix,0);
                graph.Connect(run,0,mix,1);
                mix.SetInputWeight(0,1-s.weight);
                mix.SetInputWeight(1,s.weight);
                graph.Connect(mix,0,layers,0);
            }
            else if(s.job==BlendJob.Reaction) {
                // Lean is an authored animated base pose, not a second additive delta.
                // Mix matching-phase absolute walk clips before applying the hit layer.
                var basePose=AnimationMixerPlayable.Create(graph,2);
                graph.Connect(walk,0,basePose,0);
                graph.Connect(lean,0,basePose,1);
                basePose.SetInputWeight(0,1-Mathf.Abs(s.lean)/40);
                basePose.SetInputWeight(1,Mathf.Abs(s.lean)/40);
                graph.Connect(basePose,0,layers,0);
            }
            else {
                graph.Connect(walk,0,layers,0);
            }
            if(s.job==BlendJob.Aim) {
                graph.Connect(aim,0,layers,1);
                layers.SetInputWeight(1,fixedReference?1:s.weight);
                if(s.safe||fixedReference)layers.SetLayerMaskFromAvatarMask(1,upper);
            }
            if(s.job==BlendJob.Reaction) {
                var delta=AnimationMixerPlayable.Create(graph,2);
                var zero=AnimationClipPlayable.Create(graph,clips[7]);
                graph.Connect(zero,0,delta,0);
                graph.Connect(reaction,0,delta,1);
                delta.SetInputWeight(0,1-Mathf.Abs(s.kick)/40);
                delta.SetInputWeight(1,Mathf.Abs(s.kick)/40);
                graph.Connect(delta,0,layers,2);
                layers.SetInputWeight(2,s.weight);
                layers.SetLayerAdditive(2,s.safe||fixedReference);
                layers.SetLayerMaskFromAvatarMask(2,torso);
                // Scale the authored delta first, then apply the same layer weight in both rules.
            }
            AnimationPlayableOutput.Create(graph,"Measured transform channels",animator).SetSourcePlayable(layers);
            graph.Play();
        }
        public float[] Sample(float t) {
            walk.SetTime(Mathf.Repeat(t,1));
            run.SetTime(Mathf.Repeat(settings.safe||reference?t:t/.6f,1)*.6f);
            aim.SetTime((settings.angle+60)/120);
            lean.SetTime(Mathf.Repeat(t,1));
            reaction.SetTime(t);
            graph.Evaluate(0);
            var a=new float[7];
            for(int j=0;j<7;j++)a[j]=root.Find(BlendModel.Paths[j]).localPosition.x;
            return a;
        }
        public void Dispose() {
            if(graph.IsValid())graph.Destroy();
        }
    }
}
