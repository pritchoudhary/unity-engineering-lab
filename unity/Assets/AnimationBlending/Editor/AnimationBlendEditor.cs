using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using EngineeringLab.AnimationBlending;
using System.IO;
namespace EngineeringLab.AnimationBlending.Editor  {
    public static class AnimationBlendEditor  {
        const string Folder="Assets/AnimationBlending/Art";
        const string Scene="Assets/Scenes/AnimationBlendingLab.unity";
        static Material Mat(string name,Color color) {
            string p=Folder+"/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(p);
            if(!m) {
                m=new Material(Shader.Find("Standard"));
                AssetDatabase.CreateAsset(m,p);
            }
            m.color=color;
            m.SetFloat("_Glossiness",.35f);
            return m;
        }
        static GameObject Shape(string name,PrimitiveType shape,Transform parent,Vector3 position,Vector3 scale,Material mat) {
            var g=GameObject.CreatePrimitive(shape);
            g.name=name;
            g.transform.SetParent(parent,false);
            g.transform.localPosition=position;
            g.transform.localScale=scale;
            g.GetComponent<Renderer>().sharedMaterial=mat;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }
        static AnimationClip Clip(string name,float duration,System.Func<float,float[]> pose,int[] indices=null) {
            string p=Folder+"/"+name+".anim";
            var old=AssetDatabase.LoadAssetAtPath<AnimationClip>(p);
            var c=old?old:new AnimationClip();
            c.name=name;
            c.frameRate=60;
            if(old)foreach(var b in AnimationUtility.GetCurveBindings(c))AnimationUtility.SetEditorCurve(c,b,null);
            for(int j=0;j<7;j++) {
                if(indices!=null&&System.Array.IndexOf(indices,j)<0)continue;
                var keys=new System.Collections.Generic.List<Keyframe>();
                float[] ts=name.StartsWith("Hit")?new[] {
                    0,.15f,.75f,1
                }
                :new[] {
                    0,.25f,.5f,.75f,1
                }
                ;
                foreach(float t in ts) {
                    float sample=t==1&&(name=="Walk"||name=="Run")?0:t;
                    keys.Add(new Keyframe(t*duration,pose(sample)[j]));
                }
                var curve=new AnimationCurve(keys.ToArray());
                for(int k=0;k<keys.Count;k++) {
                    AnimationUtility.SetKeyLeftTangentMode(curve,k,AnimationUtility.TangentMode.Linear);
                    AnimationUtility.SetKeyRightTangentMode(curve,k,AnimationUtility.TangentMode.Linear);
                }
                c.SetCurve(BlendModel.Paths[j],typeof(Transform),"m_LocalPosition.x",curve);
            }
            if(!old)AssetDatabase.CreateAsset(c,p);
            EditorUtility.SetDirty(c);
            return c;
        }
        static AvatarMask Mask(string name,Transform root,bool torsoOnly) {
            string p=Folder+"/"+name+".mask";
            var m=AssetDatabase.LoadAssetAtPath<AvatarMask>(p);
            if(!m) {
                m=new AvatarMask();
                AssetDatabase.CreateAsset(m,p);
            }
            m.AddTransformPath(root,true);
            string[] paths= {
                "","UpperBody","leftX","leftY","rightX","rightY","hipY","UpperBody/torso","UpperBody/arm"
            }
            ;
            m.transformCount=paths.Length;
            for(int i=0;i<paths.Length;i++) {
                string path=paths[i];
                m.SetTransformPath(i,path);
                m.SetTransformActive(i,torsoOnly?(path=="UpperBody"||path=="UpperBody/torso"):path=="UpperBody"||path.StartsWith("UpperBody/"));
            }
            EditorUtility.SetDirty(m);
            return m;
        }
        [MenuItem("Engineering Lab/Animation Blending/Create or Rebuild Scene")]
        public static void CreateScene() {
            Directory.CreateDirectory(Folder);
            Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var lab=new GameObject("Animation Blending Workbench").AddComponent<AnimationBlendLab>();
            lab.settings.Defaults(BlendJob.Gait);
            lab.clips=new[] {
                Clip("Walk",1,t=>BlendModel.Clip(t)),Clip("Run",.6f,t=>BlendModel.Clip(t,true)),Clip("Aim",1,t=>new[] {
                    -.2f,0,.2f,0,1.2f,0,Mathf.Lerp(-60,60,t)
                }
                ),Clip("LeanPositive",1,t=>new[] {
                    0f,0,0,0,0,40,0
                }
                ,new[] {
                    5
                }
                ),Clip("LeanNegative",1,t=>new[] {
                    0f,0,0,0,0,-40,0
                }
                ,new[] {
                    5
                }
                ),Clip("HitPositive",1,t=>new[] {
                    0f,0,0,0,0,40*BlendModel.Envelope(t),0
                }
                ,new[] {
                    5
                }
                ),Clip("HitNegative",1,t=>new[] {
                    0f,0,0,0,0,-40*BlendModel.Envelope(t),0
                }
                ,new[] {
                    5
                }
                ),Clip("ZeroDelta",1,t=>new float[7],new[] {
                    5
                }
                )
            }
            ;
            var orange=Mat("Copper",new Color(.96f,.39f,.16f));
            var mint=Mat("Mint",new Color(.25f,.85f,.72f));
            var dark=Mat("Graphite",new Color(.11f,.16f,.21f));
            var trim=Mat("Porcelain",new Color(.83f,.89f,.9f));
            var floor=Mat("Stage",new Color(.055f,.085f,.11f));
            lab.channels=new Animator[2];
            lab.actors=new Transform[2];
            for(int lane=0;lane<2;lane++) {
                var channelRoot=new GameObject(lane==0?"YourChannelRig":"ReferenceChannelRig");
                channelRoot.transform.SetParent(lab.transform);
                foreach(string path in BlendModel.Paths) {
                    Transform parent=channelRoot.transform;
                    foreach(string segment in path.Split('/')) {
                        var child=parent.Find(segment);
                        if(!child) {
                            child=new GameObject(segment).transform;
                            child.SetParent(parent,false);
                        }
                        parent=child;
                    }
                }
                var animator=channelRoot.AddComponent<Animator>();
                animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                lab.channels[lane]=animator;
                var actor=new GameObject(lane==0?"Your performer":"Fixed policy performer").transform;
                actor.SetParent(lab.transform);
                actor.localPosition=new Vector3(lane==0?-1.55f:1.55f,0,0);
                lab.actors[lane]=actor;
                var color=lane==0?orange:mint;
                Shape("Torso",PrimitiveType.Capsule,actor,new Vector3(0,1.6f,0),new Vector3(.37f,.38f,.3f),color);
                Shape("Head",PrimitiveType.Sphere,actor,new Vector3(0,2.15f,0),new Vector3(.34f,.38f,.32f),trim);
                foreach(string n in new[] {
                    "LeftThigh","RightThigh","LeftShin","RightShin","Arm"
                }
                )Shape(n,PrimitiveType.Cylinder,actor,Vector3.zero,new Vector3(.1f,.3f,.1f),n=="Arm"?color:dark);
                foreach(string n in new[] {
                    "LeftFoot","RightFoot"
                }
                )Shape(n,PrimitiveType.Cube,actor,Vector3.zero,new Vector3(.32f,.11f,.18f),trim);
                Shape("Hand",PrimitiveType.Sphere,actor,Vector3.zero,Vector3.one*.15f,color);
                Shape("Platform",PrimitiveType.Cylinder,lab.transform,new Vector3(actor.localPosition.x,-.1f,0),new Vector3(2.3f,.08f,2.3f),dark);
            }
            lab.upperMask=Mask("UpperBodyOnly",lab.channels[0].transform,false);
            lab.torsoMask=Mask("TorsoOnly",lab.channels[0].transform,true);
            lab.environments=new GameObject[3];
            for(int j=0;j<3;j++) {
                var env=new GameObject(new[] {
                    "Stride timing track","Aim practice range","Recovery stations"
                }
                [j]);
                env.transform.SetParent(lab.transform);
                lab.environments[j]=env;
                for(int lane=0;lane<2;lane++) {
                    float x=lane==0?-1.55f:1.55f;
                    if(j==0) {
                        for(int k=0;k<7;k++)Shape("Cycle tick",PrimitiveType.Cube,env.transform,new Vector3(x+(k-3)*.25f,.005f,-.56f),new Vector3(.035f,.025f,.2f),trim);
                    }
                    if(j==1) {
                        Shape("Range target",PrimitiveType.Cylinder,env.transform,new Vector3(x+.85f,1.6f,.35f),new Vector3(.52f,.06f,.52f),lane==0?orange:mint).transform.localRotation=Quaternion.Euler(90,0,0);
                        Shape("Target stand",PrimitiveType.Cylinder,env.transform,new Vector3(x+.85f,.7f,.35f),new Vector3(.045f,.7f,.045f),dark);
                    }
                    if(j==2) {
                        Shape("Impact beacon",PrimitiveType.Capsule,env.transform,new Vector3(x-.8f,.45f,.3f),new Vector3(.2f,.45f,.2f),lane==0?orange:mint);
                        Shape("Recovery marker",PrimitiveType.Cube,env.transform,new Vector3(x,.015f,-.7f),new Vector3(.8f,.03f,.06f),trim);
                    }
                }
                env.SetActive(j==0);
            }
            Shape("Studio floor",PrimitiveType.Cube,lab.transform,new Vector3(0,-.3f,0),new Vector3(10,.2f,5),floor);
            var camera=new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag="MainCamera";
            camera.backgroundColor=new Color(.025f,.045f,.06f);
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.orthographic=true;
            camera.orthographicSize=2.1f;
            camera.transform.position=new Vector3(3.8f,2.75f,-8);
            camera.transform.LookAt(new Vector3(0,1.1f,0));
            camera.nearClipPlane=.1f;
            lab.stageCamera=camera;
            var key=new GameObject("Soft studio key").AddComponent<Light>();
            key.type=LightType.Directional;
            key.intensity=1.25f;
            key.transform.rotation=Quaternion.Euler(35,-35,0);
            var fill=new GameObject("Cool rim").AddComponent<Light>();
            fill.type=LightType.Directional;
            fill.color=new Color(.5f,.72f,1);
            fill.intensity=.6f;
            fill.transform.rotation=Quaternion.Euler(25,140,0);
            RenderSettings.ambientLight=new Color(.35f,.4f,.46f);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),Scene);
            Selection.activeObject=lab;
            Debug.Log("Animation Blending scene saved: "+Scene+". Open and enter Play; starts held.");
        }
        [MenuItem("Engineering Lab/Animation Blending/Validate Engine Parity (Play Mode)")]
        public static void ValidateEngineParity() {
            if(!EditorApplication.isPlaying)throw new System.InvalidOperationException("Enter Play in AnimationBlendingLab first.");
            var lab=Object.FindAnyObjectByType<AnimationBlendLab>();
            if(!lab)throw new System.Exception("Open AnimationBlendingLab.");
            int assertions=0;
            float max=0;
            try {
                foreach(BlendJob job in System.Enum.GetValues(typeof(BlendJob)))foreach(bool safe in new[] {
                    true,false
                }
                )foreach(float weight in new[] {
                    0f,.5f,1f
                }
                ) {
                    lab.settings.Defaults(job);
                    lab.settings.safe=safe;
                    lab.settings.weight=weight;
                    lab.Rebuild();
                    for(int i=0;i<=120;i++)foreach(bool reference in new[] {
                        false,true
                    }
                    ) {
                        float t=i/120f;
                        float[] engine=lab.EngineSample(t,reference),model=BlendModel.Sample(lab.settings,t,reference);
                        for(int c=0;c<7;c++) {
                            float error=Mathf.Abs(engine[c]-model[c]);
                            max=Mathf.Max(max,error);
                            assertions++;
                            if(error>.002f)throw new System.Exception(job+" safe="+safe+" w="+weight+" t="+t+" reference="+reference+" channel="+BlendModel.Paths[c]+" engine="+engine[c]+" model="+model[c]);
                        }
                    }
                }
                foreach(BlendJob job in System.Enum.GetValues(typeof(BlendJob))) {
                    lab.Choose(job);
                    if(!lab.Check().StartsWith("PASS"))throw new System.Exception("Default scenario failed: "+job);
                    assertions++;
                    lab.settings.safe=false;
                    lab.Rebuild();
                    if(!lab.Check().StartsWith("FAIL"))throw new System.Exception("Stress scenario did not fail: "+job);
                    assertions++;
                    lab.settings.safe=true;
                    lab.Rebuild();
                    if(!lab.Check().StartsWith("PASS"))throw new System.Exception("Repair did not recover: "+job);
                    assertions++;
                }
                if(lab.running)throw new System.Exception("Editing settings started playback");
                assertions++;
                string result="PASS Animation Blending: "+assertions+" engine/model assertions; max channel error "+max.ToString("G6")+". All three defaults/stress/repair tested. Native graph only; no exported player.";
                Directory.CreateDirectory("../artifacts/animation-blending");
                File.WriteAllText("../artifacts/animation-blending/engine-parity.txt",result);
                Debug.Log(result);
            }
            finally {
                lab.Choose(BlendJob.Gait);
            }
        }
    }
}
