using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.AnimationBlending  {
    public sealed class AnimationBlendLab:MonoBehaviour  {
        public AnimationClip[] clips;
        public AvatarMask upperMask,torsoMask;
        public Animator[] channels;
        public Transform[] actors;
        public Camera stageCamera;
        public GameObject[] environments;
        public BlendSettings settings=new BlendSettings();
        public float time=.25f;
        public bool running;
        public string evidence="Not checked. Choose a setup, then run a measured comparison.";
        BlendGraph[] graphs;
        int gameWidth=1280,gameHeight=800;
        Vector2 scroll,navigationScroll;
        bool navigationOpen,focused=true;
        GUIStyle title,body,small;
        float[] actual,reference;
        void OnEnable() {
            navigationOpen=false;
            Rebuild();
        }
        void OnDisable() {
            running=false;
            navigationOpen=false;
            Dispose();
        }
        void Dispose() {
            if(graphs!=null)foreach(var g in graphs)g?.Dispose();
            graphs=null;
        }
        public void Rebuild() {
            Dispose();
            running=false;
            if(clips==null||clips.Length<8||channels==null||channels.Length!=2)return;
            graphs=new[] {
                new BlendGraph(channels[0],clips,upperMask,torsoMask,settings,false),new BlendGraph(channels[1],clips,upperMask,torsoMask,settings,true)
            }
            ;
            Evaluate();
            evidence="Setup changed. Check the full one-second comparison.";
        }
        public void Choose(BlendJob j) {
            settings.Defaults(j);
            time=.25f;
            Rebuild();
        }
        public void Evaluate() {
            if(graphs==null)return;
            actual=graphs[0].Sample(time);
            reference=graphs[1].Sample(time);
            Pose(actors[0],actual);
            Pose(actors[1],reference);
            if(environments!=null)for(int i=0;i<environments.Length;i++)environments[i].SetActive(i==(int)settings.job);
        }
        void OnApplicationFocus(bool value) {
            focused=value;
            if(!value)running=false;
        }
        void SetNavigation(bool open) {
            navigationOpen=open;
            running=false;
            if(open) {
                time=0;
                navigationScroll=Vector2.zero;
                Evaluate();
            }
        }
        void Update() {
            if(focused&&Input.GetKeyDown(KeyCode.Escape))SetNavigation(false);
            if(running&&!navigationOpen&&focused) {
                time=Mathf.Min(1,time+Time.deltaTime);
                Evaluate();
                if(time>=1)running=false;
            }
            LayoutCamera();
        }
        void LayoutCamera() {
            if(!stageCamera)return;
            float right=Mathf.Min(390,gameWidth*.36f);
            stageCamera.rect=new Rect(0,90f/gameHeight,(gameWidth-right)/gameWidth,Mathf.Max(.1f,(gameHeight-200f)/gameHeight));
            stageCamera.orthographicSize=Mathf.Max(1.95f,3.9f/stageCamera.aspect);
        }
        static void Bone(Transform b,Vector3 from,Vector3 to,float width) {
            b.position=(from+to)*.5f;
            b.up=(to-from).normalized;
            b.localScale=new Vector3(width,(to-from).magnitude*.5f,width);
        }
        static void Pose(Transform a,float[] p) {
            if(!a)return;
            Vector3 o=a.position;
            Vector3 hip=o+new Vector3(0,p[4],0);
            var torso=a.Find("Torso");
            torso.position=hip+Vector3.up*.37f;
            torso.rotation=Quaternion.Euler(0,0,-p[5]);
            a.Find("Head").position=hip+Vector3.up*.93f+Vector3.right*p[5]*.006f;
            for(int j=0;j<2;j++) {
                Vector3 ankle=o+new Vector3(p[j*2],.12f+p[j*2+1],j==0?-.12f:.12f);
                Vector3 knee=Vector3.Lerp(hip,ankle,.52f)+Vector3.right*.13f;
                Bone(a.Find(j==0?"LeftThigh":"RightThigh"),hip,knee,.09f);
                Bone(a.Find(j==0?"LeftShin":"RightShin"),knee,ankle,.075f);
                var foot=a.Find(j==0?"LeftFoot":"RightFoot");
                foot.position=ankle+Vector3.right*.1f;
            }
            Vector3 shoulder=hip+new Vector3(0,.58f,-.18f);
            Vector3 hand=shoulder+Quaternion.Euler(0,0,p[5]+p[6])*Vector3.right*.65f;
            Bone(a.Find("Arm"),shoulder,hand,.075f);
            a.Find("Hand").position=hand;
        }
        public string Check() {
            if(graphs==null)return "No graph";
            float foot=0,torso=0,aim=0;
            float saved=time;
            for(int i=0;i<=120;i++) {
                float t=i/120f;
                var a=graphs[0].Sample(t);
                var b=graphs[1].Sample(t);
                foot=Mathf.Max(foot,new Vector2(a[0]-b[0],a[1]-b[1]).magnitude,new Vector2(a[2]-b[2],a[3]-b[3]).magnitude,Mathf.Abs(a[4]-b[4]));
                torso=Mathf.Max(torso,Mathf.Abs(a[5]-b[5]));
                aim=Mathf.Max(aim,Mathf.Abs(a[5]+a[6]-settings.angle));
            }
            time=saved;
            Evaluate();
            bool pass=settings.job==BlendJob.Gait?foot<=.02f&&settings.weight>=.25f&&settings.weight<=.75f:settings.job==BlendJob.Aim?foot<=.02f&&aim<=1:torso<=1&&settings.weight>=.25f&&Mathf.Abs(settings.kick)>=10;
            return evidence=(pass?"PASS":"FAIL")+" · measured 121 engine poses\nFoot gap "+foot.ToString("F3")+" m · torso gap "+torso.ToString("F2")+"°"+(settings.job==BlendJob.Aim?" · aim error "+aim.ToString("F2")+"°":"");
        }
        public float[] EngineSample(float t,bool fixedReference) {
            return graphs[fixedReference?1:0].Sample(t);
        }
        void Styles() {
            if(title!=null)return;
            title=new GUIStyle(GUI.skin.label) {
                fontSize=24,fontStyle=FontStyle.Bold,wordWrap=true
            }
            ;
            body=new GUIStyle(GUI.skin.label) {
                fontSize=17,wordWrap=true
            }
            ;
            small=new GUIStyle(body) {
                fontSize=15
            }
            ;
            GUI.skin.button.fontSize=16;
            GUI.skin.button.wordWrap=true;
        }
        void OnGUI() {
            gameWidth=Mathf.Max(1,Screen.width);
            gameHeight=Mathf.Max(1,Screen.height);
            LayoutCamera();
            Styles();
            float panelWidth=Mathf.Min(390,Screen.width*.36f);
            var previous=GUI.color;
            GUI.color=new Color(.025f,.045f,.06f,1);
            GUI.DrawTexture(new Rect(0,0,Screen.width,110),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(Screen.width-panelWidth,110,panelWidth,Screen.height-110),Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0,Screen.height-90,Screen.width-panelWidth,90),Texture2D.whiteTexture);
            GUI.color=previous;
            GUI.backgroundColor=new Color(.12f,.22f,.27f);
            GUI.Box(new Rect(0,0,Screen.width,110),GUIContent.none);
            GUI.Label(new Rect(24,12,Screen.width-190,36),"ANIMATION / MOTION DIRECTOR",title);
            if(GUI.Button(new Rect(Screen.width-138,12,114,36),navigationOpen?"Close labs":"All labs"))SetNavigation(!navigationOpen);
            bool previousEnabled=GUI.enabled;
            GUI.enabled=previousEnabled&&!navigationOpen;
            string[] names= {
                "01 / WALK → RUN","02 / AIM WHILE MOVING","03 / ABSORB A HIT"
            }
            ;
            for(int j=0;j<3;j++)if(GUI.Button(new Rect(24+j*(Screen.width-48)/3,58,(Screen.width-60)/3,38),names[j]))Choose((BlendJob)j);
            float w=Mathf.Min(390,Screen.width*.36f),x=Screen.width-w;
            GUI.Box(new Rect(x,110,w,Screen.height-110),GUIContent.none);
            GUILayout.BeginArea(new Rect(x+18,125,w-36,Screen.height-145));
            scroll=GUILayout.BeginScrollView(scroll);
            GUILayout.Label(settings.job==BlendJob.Gait?"Match the stride":settings.job==BlendJob.Aim?"Keep the legs walking":"Recover to the moving pose",title);
            GUILayout.Space(8);
            GUILayout.Label(settings.job==BlendJob.Gait?"Orange and mint use the same clips and blend weight. Align cycle phase so a fast run does not fight a slower walk.":settings.job==BlendJob.Aim?"Aim at the range while your feet keep moving. The upper-body mask protects the walking channels.":"A hit is an offset from the existing lean. Add its delta, then let it fade; replacing the pose can erase the lean.",body);
            GUILayout.Space(14);
            bool changed=false;
            GUILayout.Label("Blend weight  "+settings.weight.ToString("F2"),body);
            float v=GUILayout.HorizontalSlider(settings.weight,0,1,GUILayout.Height(24));
            if(v!=settings.weight) {
                settings.weight=v;
                changed=true;
            }
            if(settings.job==BlendJob.Aim) {
                GUILayout.Label("Aim target  "+settings.angle.ToString("F0")+"°",body);
                v=GUILayout.HorizontalSlider(settings.angle,-60,60,GUILayout.Height(24));
                if(v!=settings.angle) {
                    settings.angle=v;
                    changed=true;
                }
            }
            if(settings.job==BlendJob.Reaction) {
                GUILayout.Label("Base lean  "+settings.lean.ToString("F0")+"°",body);
                v=GUILayout.HorizontalSlider(settings.lean,-40,40,GUILayout.Height(24));
                if(v!=settings.lean) {
                    settings.lean=v;
                    changed=true;
                }
                GUILayout.Label("Hit delta  "+settings.kick.ToString("F0")+"°",body);
                v=GUILayout.HorizontalSlider(settings.kick,-40,40,GUILayout.Height(24));
                if(v!=settings.kick) {
                    settings.kick=v;
                    changed=true;
                }
            }
            GUILayout.Space(12);
            string mode=settings.job==BlendJob.Gait?"Shared cycle phase":settings.job==BlendJob.Aim?"Upper-body mask":"Additive hit delta";
            if(GUILayout.Button((settings.safe?"✓ ":"✕ ")+mode,GUILayout.Height(42))) {
                settings.safe=!settings.safe;
                changed=true;
            }
            if(changed)Rebuild();
            if(GUILayout.Button("Stress: reveal the failure",GUILayout.Height(38))) {
                settings.Defaults(settings.job);
                settings.safe=false;
                Rebuild();
            }
            if(GUILayout.Button("Repair: restore reference policy",GUILayout.Height(38))) {
                settings.Defaults(settings.job);
                Rebuild();
            }
            if(GUILayout.Button("Check all 121 poses",GUILayout.Height(42)))Check();
            GUILayout.Space(10);
            GUILayout.Label(evidence,small);
            GUILayout.Space(16);
            GUILayout.Label("TRY THIS",body);
            GUILayout.Label(settings.job==BlendJob.Gait?"Pause at 0.25 s. Switch shared phase off. Which foot changes? Repair, then vary weight.":settings.job==BlendJob.Aim?"Disable the mask at full weight. Which walking channels stop? Repair, then lower the weight: does the arm reach its target?":"Use a 20° lean and −30° hit. At 1 s the hit is gone. Does the original lean survive?",small);
            GUILayout.Space(12);
            GUILayout.Label("USE / AVOID",body);
            GUILayout.Label("Useful for authored motion channels, layer composition and reproducible comparisons. This is not humanoid retargeting, IK, contact locking or root motion; those need separate constraints and validation.",small);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
            GUI.Box(new Rect(0,Screen.height-90,x,90),GUIContent.none);
            GUI.Label(new Rect(24,115,x*.5f-36,30),"ORANGE · YOUR MIX",body);
            GUI.Label(new Rect(x*.5f+12,115,x*.5f-36,30),"MINT · FIXED POLICY",body);
            float bx=20;
            string[] buttons= {
                running?"Pause":"Replay","Step +1/30","Reset"
            }
            ;
            for(int i=0;i<3;i++)if(GUI.Button(new Rect(bx+i*130,Screen.height-73,120,38),buttons[i])) {
                if(i==0) {
                    if(!running)time=0;
                    running=!running;
                }
                else {
                    running=false;
                    time=i==1?Mathf.Min(1,time+1/30f):0;
                    Evaluate();
                }
            }
            GUI.Label(new Rect(24,Screen.height-32,x-40,28),time.ToString("F2")+" s / "+(running?"RUNNING":"HELD · controls never auto-cycle"),small);
            GUI.enabled=previousEnabled;
            if(navigationOpen)DrawNavigation();
        }
        void DrawNavigation() {
            float width=Mathf.Min(760,Screen.width-48),height=Mathf.Max(120,Screen.height-150);
            var card=new Rect((Screen.width-width)*.5f,125,width,height);
            var previous=GUI.color;
            GUI.color=new Color(.035f,.065f,.085f,1);
            GUI.DrawTexture(card,Texture2D.whiteTexture);
            GUI.color=previous;
            GUILayout.BeginArea(new Rect(card.x+18,card.y+14,card.width-36,card.height-28));
            GUILayout.BeginHorizontal();
            GUILayout.Label("CHOOSE A LAB",title);
            if(GUILayout.Button("Back / Esc",GUILayout.Width(114),GUILayout.Height(36)))SetNavigation(false);
            GUILayout.EndHorizontal();
            GUILayout.Label("Rehearsal reset and held. Choose a lab or return to this paused setup.",small);
            navigationScroll=GUILayout.BeginScrollView(navigationScroll);
            var names=EngineeringLab.Missions.LabScenes.Names;
            var labels=EngineeringLab.Missions.LabScenes.Titles;
            bool enabled=GUI.enabled;
            for(int i=0;i<Mathf.Min(names.Length,labels.Length);i++) {
                bool current=names[i]==gameObject.scene.name;
                GUI.enabled=enabled&&!current;
                if(GUILayout.Button((current?"Current · ":"")+labels[i],GUILayout.Height(38))) {
                    running=false;
                    SceneManager.LoadScene(names[i]);
                }
            }
            GUI.enabled=enabled;
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
