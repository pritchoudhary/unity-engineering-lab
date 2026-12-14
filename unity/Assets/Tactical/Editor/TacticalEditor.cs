using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EngineeringLab.Tactical
{
    public static class TacticalEditor
    {
        public static readonly string[] Scenes={"InfluenceMapLab","TacticalCoverLab","SquadCoordinationLab","GridSightLab","HexGridLab"};
        static Material[] mats;
        static Material wood, steel, white, smoke, water;
        static Material Mat(string name,Color color,bool unlit=false)
        {
            string path="Assets/Tactical/Art/"+name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find(unlit?"Unlit/Color":"Standard"));AssetDatabase.CreateAsset(m,path);}
            m.color=color;if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.12f);return m;
        }
        static GameObject Shape(Transform parent,string name,Vector3 position,Vector3 scale,Material mat,PrimitiveType type=PrimitiveType.Cube,int layer=0,bool collider=true)
        {
            var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=position;o.transform.localScale=scale;o.layer=layer;o.GetComponent<Renderer>().sharedMaterial=mat;
            if(!collider)UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());return o;
        }
        static Transform Robot(Transform parent,string name,Material color,bool reference=false)
        {
            var t=new GameObject(name).transform;t.SetParent(parent,false);
            if(reference){Shape(t,"Reference ring",Vector3.zero,new Vector3(.55f,.04f,.55f),color,PrimitiveType.Cylinder,0,false);Shape(t,"Reference pin",new Vector3(.22f,.2f,0),new Vector3(.06f,.4f,.06f),color,PrimitiveType.Cylinder,0,false);return t;}
            Shape(t,"Rover chassis",new Vector3(0,-.17f,0),new Vector3(.5f,.3f,.65f),color);
            Shape(t,"Sensor housing",new Vector3(0,.08f,-.1f),new Vector3(.34f,.22f,.33f),white);
            Shape(t,"Optical strip",new Vector3(0,.1f,-.28f),new Vector3(.26f,.07f,.04f),steel,PrimitiveType.Cube,0,false);
            for(int i=0;i<4;i++){var wheel=Shape(t,"Rubber wheel",new Vector3(i%2==0?-.29f:.29f,-.31f,i<2?-.21f:.21f),new Vector3(.3f,.12f,.3f),steel,PrimitiveType.Cylinder,0,false);wheel.transform.localRotation=Quaternion.Euler(0,0,90);}
            Shape(t,"Telemetry mast",new Vector3(.16f,.26f,.18f),new Vector3(.035f,.2f,.035f),steel,PrimitiveType.Cylinder,0,false);
            return t;
        }
        static void Crate(Transform parent,Vector3 p,Material m)
        {
            var t=Shape(parent,"Supply crate",p,new Vector3(.6f,.55f,.6f),m).transform;
            Shape(t,"Strap",new Vector3(0,.55f,0),new Vector3(.15f,.03f,1.02f),steel,PrimitiveType.Cube,0,false);
            Shape(t,"Handle",new Vector3(0,.15f,-.51f),new Vector3(.35f,.15f,.04f),steel,PrimitiveType.Cube,0,false);
        }
        static void Tree(Transform parent,Vector3 p)
        {
            var t=new GameObject("Orchard tree").transform;t.SetParent(parent,false);t.localPosition=p;
            Shape(t,"Trunk",new Vector3(0,.5f,0),new Vector3(.14f,.5f,.14f),wood,PrimitiveType.Cylinder,0,false);
            Shape(t,"Canopy",new Vector3(0,1.2f,0),new Vector3(.8f,1,.8f),mats[2],PrimitiveType.Sphere,0,false);
        }
        static LineRenderer Line(Transform parent,string name,Material m,float width=.07f)
        {var o=new GameObject(name);o.transform.SetParent(parent,false);var l=o.AddComponent<LineRenderer>();l.useWorldSpace=true;l.startWidth=l.endWidth=width;l.sharedMaterial=m;l.positionCount=0;return l;}
        static Mesh HexMesh()
        {
            const string path="Assets/Tactical/Art/HexPrism.asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing)return existing;
            var vertices=new List<Vector3>();var triangles=new List<int>();
            for(int i=0;i<6;i++){float a=(30+i*60)*Mathf.Deg2Rad;vertices.Add(new Vector3(Mathf.Cos(a)*.95f,.04f,Mathf.Sin(a)*.95f));vertices.Add(new Vector3(Mathf.Cos(a)*.95f,-.15f,Mathf.Sin(a)*.95f));}
            vertices.Add(new Vector3(0,.04f,0));vertices.Add(new Vector3(0,-.15f,0));
            for(int i=0;i<6;i++){int j=(i+1)%6;triangles.AddRange(new[]{12,j*2,i*2,13,i*2+1,j*2+1,i*2,j*2,j*2+1,i*2,j*2+1,i*2+1});}
            var mesh=new Mesh{name="Original pointy hex prism"};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,path);return mesh;
        }
        [MenuItem("Engineering Lab/Tactical batch/Create Influence + Cover")]
        public static void CreateFirstPair(){Create(0);Saved();Create(1);Saved();}
        [MenuItem("Engineering Lab/Tactical batch/Create Squad + Sight")]
        public static void CreateSecondPair(){for(int k=2;k<4;k++){Create(k);Saved();}}
        [MenuItem("Engineering Lab/Tactical batch/Create Hex Grid")]
        public static void CreateHex(){Create(4);Saved();}
        [MenuItem("Engineering Lab/Tactical batch/Open Influence Map")]
        public static void OpenInfluence(){Open(0);}
        [MenuItem("Engineering Lab/Tactical batch/Open Tactical Cover")]
        public static void OpenCover(){Open(1);}
        [MenuItem("Engineering Lab/Tactical batch/Open Squad Coordination")]
        public static void OpenSquad(){Open(2);}
        [MenuItem("Engineering Lab/Tactical batch/Open Grid Sight")]
        public static void OpenSight(){Open(3);}
        [MenuItem("Engineering Lab/Tactical batch/Open Hex Grid")]
        public static void OpenHex(){Open(4);}
        static void Open(int kind){if(EditorApplication.isPlaying)throw new Exception("Stop Play before opening an authored scene");EditorSceneManager.OpenScene("Assets/Scenes/"+Scenes[kind]+".unity");}
        public static void Create(int kind)
        {
            if(EditorApplication.isPlaying)throw new Exception("Stop Play before recreating sample scenes");
            Directory.CreateDirectory("Assets/Tactical/Art");AssetDatabase.Refresh();
            mats=new[]{Mat("Sand",new Color(.49f,.55f,.51f)),Mat("Copper",new Color(.96f,.39f,.15f),true),Mat("Mint",new Color(.22f,.71f,.6f),true),Mat("Pressure",new Color(.8f,.16f,.17f),true),Mat("Amber",new Color(.95f,.66f,.25f)),Mat("Marsh",new Color(.14f,.34f,.43f)),Mat("Unknown",new Color(.035f,.07f,.1f)),Mat("Remembered",new Color(.28f,.34f,.36f))};
            wood=Mat("Bark",new Color(.37f,.23f,.14f));steel=Mat("Steel",new Color(.13f,.19f,.22f));white=Mat("Ceramic",new Color(.76f,.75f,.65f));water=Mat("Water",new Color(.09f,.25f,.35f));smoke=Mat("Smoke",new Color(.65f,.71f,.73f,.26f));
            smoke.shader=Shader.Find("EngineeringLab/SmokeVolume");smoke.color=new Color(.65f,.68f,.7f,.25f);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject(Scenes[kind]);var lab=root.AddComponent<TacticalLab>();lab.kind=kind;lab.palette=mats;
            lab.stages=new GameObject[3];lab.tiles=new GameObject[297];lab.actors=new Transform[24];lab.markers=new Transform[12];lab.controls=new Transform[3];lab.lines=new LineRenderer[6];lab.rays=new LineRenderer[6];var walls=new List<GameObject>();
            for(int r=0;r<6;r++)lab.rays[r]=Line(root.transform,"Actual cover sight ray "+r,mats[3],.035f);
            for(int job=0;job<3;job++)
            {
                var stage=new GameObject(TacticalLab.Jobs[kind][job]);stage.transform.SetParent(root.transform,false);lab.stages[job]=stage;var p=stage.transform;
                Vector3 center=kind==4?Vector3.zero:new Vector3(5,0,4);
                Shape(p,"Chamfered work island",center+Vector3.down*.3f,kind==4?new Vector3(17,.45f,14):new Vector3(12,.45f,10),steel,PrimitiveType.Cube,0,false);
                for(int edge=0;edge<2;edge++)Shape(p,"Copper edge light",center+new Vector3(0,-.06f,(edge==0?-1:1)*(kind==4?6.9f:4.9f)),new Vector3(kind==4?16.8f:11.8f,.035f,.035f),mats[1],PrimitiveType.Cube,0,false);
                int tileCount=kind==4?61:99;
                for(int i=0;i<tileCount;i++)
                {
                    if(kind!=4)lab.tiles[job*99+i]=Shape(p,"Cell_"+i,new Vector3(i%11,0,i/11),new Vector3(.965f,.12f,.965f),mats[0],PrimitiveType.Cube,9);
                    else
                    {
                        var tile=new GameObject("Cell_"+i);tile.transform.SetParent(p,false);var pos=HexModel.Cells()[i].World();tile.transform.localPosition=new Vector3((float)pos.x,0,(float)pos.z);tile.layer=9;tile.AddComponent<MeshFilter>().sharedMesh=HexMesh();tile.AddComponent<MeshRenderer>().sharedMaterial=mats[0];tile.AddComponent<MeshCollider>().sharedMesh=HexMesh();lab.tiles[job*99+i]=tile;
                    }
                }
                for(int i=0;i<8;i++){lab.actors[job*8+i]=Robot(p,"Agent_"+i,i==2&&kind==2?mats[4]:i<3&&kind==2||i==0?mats[1]:mats[2],kind==2?i>=3:i>0);lab.actors[job*8+i].gameObject.SetActive(kind==2?i<6:i<2);}
                for(int i=0;i<4;i++)lab.markers[job*4+i]=Shape(p,kind==1?"Pad_"+i:"Marker_"+i,new Vector3(i*2,.15f,7),new Vector3(.7f,.08f,.7f),mats[4],PrimitiveType.Cylinder,0,kind==1).transform;
                lab.controls[job]=Robot(p,kind==2&&job==1?"Scout":"Control",kind==3||kind==2&&job==1?mats[4]:mats[3]);
                for(int side=0;side<2;side++)lab.lines[job*2+side]=Line(p,side==0?"Your route":"Fixed reference route",mats[side==0?1:2],side==0?.09f:.055f);
                if(kind==0)
                {
                    if(job!=1)
                    {
                        var relay=Shape(p,"Relay landing",new Vector3(10,.15f,4),new Vector3(.85f,.2f,.85f),white).transform;
                        Shape(relay,"Antenna",new Vector3(0,3,0),new Vector3(.08f,5,.08f),steel,PrimitiveType.Cylinder,0,false);
                        Shape(relay,"Relay dish",new Vector3(0,6,0),new Vector3(.7f,.25f,.7f),mats[2],PrimitiveType.Sphere,0,false);
                    }
                    else
                    {
                        Point[] sites={new Point(3,4),new Point(8,1),new Point(8,7)};
                        for(int i=0;i<3;i++){lab.markers[job*4+i].position=lab.World(sites[i],.2f);if(i>0){Tree(p,lab.World(new Point(sites[i].x+.4,sites[i].z+.4),0));Crate(p,lab.World(sites[i],.4f),wood);}else Shape(p,"Empty stock ring",lab.World(sites[i],.24f),new Vector3(.55f,.03f,.55f),mats[3],PrimitiveType.Cylinder,0,false);}
                    }
                    if(job==2)for(int z=1;z<7;z++)
                    {var wall=Shape(p,z==4?"Door":"Corridor bulkhead",new Vector3(5,.8f,z),new Vector3(.8f,1.6f,.9f),z==4?mats[4]:white,PrimitiveType.Cube,8);wall.SetActive(z!=4);walls.Add(wall);}
                    Crate(p,new Vector3(.2f,.35f,.3f),wood);Crate(p,new Vector3(9.6f,.35f,7.7f),wood);
                }
                if(kind==1)
                {
                    foreach(var w in CoverModel.Walls(job))
                    {var wall=Shape(p,"Opaque cover proxy",new Vector3((float)w.x,1,(float)w.z),new Vector3((float)w.w,2,(float)w.d),steel,PrimitiveType.Cube,8);walls.Add(wall);Shape(wall.transform,"Visible safety stripe",new Vector3(0,.15f,-.51f),new Vector3(1.015f,.14f,.035f),mats[4],PrimitiveType.Cube,0,false);}
                    for(int i=0;i<4;i++)lab.markers[job*4+i].position=lab.World(CoverModel.Pads[i],.17f);
                    if(job==0)Robot(p,"Secondary observer",mats[3]).position=new Vector3(9,.6f,5);
                    Crate(p,new Vector3(1,.35f,7.8f),wood);
                    if(job==1){Tree(p,new Vector3(.2f,0,5));Tree(p,new Vector3(9.8f,0,1));}
                    if(job==2)Shape(p,"Evacuation pickup",new Vector3(9.5f,.4f,7.5f),new Vector3(.7f,.8f,.7f),mats[2]);
                }
                if(kind==2)
                {
                    lab.markers[job*4].gameObject.SetActive(job==1);lab.markers[job*4+1].gameObject.SetActive(job==2);lab.markers[job*4+2].gameObject.SetActive(job==1);lab.markers[job*4+3].gameObject.SetActive(false);
                    if(job==0){for(int i=0;i<3;i++)Shape(p,"Heading reference pylon",new Vector3(2+i*3,1,8),new Vector3(.12f,2,.12f),white,PrimitiveType.Cube,0,false);}
                    if(job==1){Shape(p,"Canal",new Vector3(5,.08f,2.5f),new Vector3(2.4f,.06f,5),water,PrimitiveType.Cube,0,false);Shape(p,"Service bridge",new Vector3(5,.15f,2),new Vector3(3,.15f,1.3f),wood,PrimitiveType.Cube,0,false);UnityEngine.Object.DestroyImmediate(lab.markers[job*4].gameObject);lab.markers[job*4]=Shape(p,"Readiness gate",new Vector3(5,.85f,2),new Vector3(.18f,1.5f,2),mats[4]).transform;lab.markers[job*4+2].position=new Vector3(5,1.6f,2);Crate(p,new Vector3(6,.4f,4),wood);Shape(p,"Scout lookout",new Vector3(3,.15f,6),new Vector3(.9f,.3f,.9f),white,PrimitiveType.Cube,0,false);}
                    if(job==2){Tree(p,new Vector3(1,0,6));Tree(p,new Vector3(3,0,7.5f));Crate(p,new Vector3(4,.35f,1),wood);lab.markers[job*4+1].localScale=new Vector3(2.2f,.025f,2.2f);}
                }
                if(kind==3)
                {
                    for(int i=0;i<99;i++)if(FovModel.Wall(i)||i==49)
                    {var wall=Shape(p,i==49?"Door":"Wall_"+i,new Vector3(i%11,.8f,i/11),new Vector3(.95f,1.6f,.95f),white,PrimitiveType.Cube,8);wall.SetActive(i!=49);walls.Add(wall);}
                    if(job==1)for(int x=3;x<=7;x++)for(int s=0;s<3;s++)Shape(p,"Smoke illustration",new Vector3(x+.1f*(s-1),.4f+s*.25f,4),new Vector3(.7f,.7f,.7f),smoke,PrimitiveType.Sphere,0,false);
                    lab.markers[job*4].GetComponent<Renderer>().sharedMaterial=mats[3];for(int i=1;i<4;i++)lab.markers[job*4+i].gameObject.SetActive(false);
                }
                if(kind==4)
                {
                    lab.markers[job*4].GetComponent<Renderer>().sharedMaterial=mats[1];lab.markers[job*4+1].GetComponent<Renderer>().sharedMaterial=mats[2];for(int i=2;i<4;i++)lab.markers[job*4+i].gameObject.SetActive(false);
                    if(job==2)for(int i=0;i<4;i++)lab.markers[job*4+i].gameObject.SetActive(false);
                    if(job==1){for(int side=0;side<2;side++){var module=lab.markers[job*4+side];module.localScale=new Vector3(1,.45f,1);Shape(module,"Habitat dome",new Vector3(0,.7f,0),new Vector3(.8f,.7f,.8f),side==0?mats[1]:mats[2],PrimitiveType.Sphere,0,false);}}
                    if(job==2){Crate(p,new Vector3(-6.8f,.35f,-.8f),wood);Crate(p,new Vector3(6.7f,.35f,.8f),wood);Shape(p,"Causeway water bed",new Vector3(0,-.12f,0),new Vector3(3,.05f,8),water,PrimitiveType.Cube,0,false);}
                }
                TacticalSetDressing.Dress(p,kind,job,steel,wood,white,water,mats);
                // Inapplicable generic markers are hidden; all visible props have a task.
                if(kind==0)for(int i=job==1?3:0;i<4;i++)lab.markers[job*4+i].gameObject.SetActive(false);
            }
            lab.walls=walls.ToArray();
            var camera=new GameObject("Task camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=5.2f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.025f,.045f,.06f);camera.allowMSAA=true;
            Vector3 look=kind==4?Vector3.zero:new Vector3(5,0,4);camera.transform.position=look+new Vector3(7,15,-12);camera.transform.LookAt(look);lab.view=camera;
            var key=new GameObject("Soft directional key").AddComponent<Light>();key.type=LightType.Directional;key.intensity=.85f;key.shadows=LightShadows.Soft;key.transform.rotation=Quaternion.Euler(52,-35,0);RenderSettings.ambientLight=new Color(.55f,.57f,.58f);QualitySettings.antiAliasing=4;
            lab.Select(0);string scenePath="Assets/Scenes/"+Scenes[kind]+".unity";EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),scenePath);AssetDatabase.SaveAssets();var build=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);if(!build.Exists(s=>s.path==scenePath))build.Add(new EditorBuildSettingsScene(scenePath,true));EditorBuildSettings.scenes=build.ToArray();Debug.Log("TACTICAL_CREATED "+Scenes[kind]);
        }
        [MenuItem("Engineering Lab/Tactical batch/Validate models")]
        public static void Models(){Debug.Log("TACTICAL_MODELS_PASS "+TacticalChecks.Run());}
        [MenuItem("Engineering Lab/Tactical batch/Capture current Game view")]
        public static void Capture()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Capture requires the actual Play view");
            var lab=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();
            var folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../../validation/native-tactical-five-2026-12-14/captures"));Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,Scenes[lab.kind]+"-case"+(lab.job+1)+"-"+lab.renderedWidth+"x"+lab.renderedHeight+"-"+DateTime.UtcNow.ToString("HHmmss")+".png");
            ScreenCapture.CaptureScreenshot(path);Debug.Log("TACTICAL_CAPTURE_REQUESTED "+path);
        }
        [MenuItem("Engineering Lab/Tactical batch/Validate framing in Play")]
        public static void Framing()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Enter Play first");
            var lab=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();int checks=0;
            for(int j=0;j<3;j++){
                lab.Select(j);lab.FrameScene();
                foreach(var r in lab.stages[j].GetComponentsInChildren<Renderer>()){
                    if(!r.enabled||r is LineRenderer)continue;
                    var b=r.bounds;for(int n=0;n<8;n++){
                        var p=lab.view.WorldToViewportPoint(b.center+Vector3.Scale(b.extents,new Vector3((n&1)==0?-1:1,(n&2)==0?-1:1,(n&4)==0?-1:1)));
                        var rect=lab.SceneRect;checks++;
                        if(p.z<0||p.x<-.003||p.x>1.003||p.y<-.003||p.y>1.003)throw new Exception("TACTICAL_FRAME kind="+lab.kind+" case="+j+" object="+r.name+" screen="+p+" rect="+rect);
                    }
                }
            }
            lab.Select(0);Debug.Log("TACTICAL_FRAMING_PASS kind="+lab.kind+" checks="+checks+" resolution="+lab.renderedWidth+"x"+lab.renderedHeight);
        }
        [MenuItem("Engineering Lab/Tactical batch/Validate saved scene")]
        public static void Saved()
        {
            var lab=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();int n=0;
            Action<bool> check=b=>{n++;if(!b)throw new Exception("TACTICAL_SAVED assertion "+n);};
            check(lab&&lab.view&&lab.palette.Length==8);check(lab.stages.Length==3&&lab.tiles.Length==297);
            foreach(var a in lab.actors)check(a);foreach(var a in lab.markers)check(a);foreach(var a in lab.controls)check(a);
            foreach(var r in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))check(r.sharedMaterial);
            int missing=0;foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include))missing+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);check(missing==0);
            Debug.Log("TACTICAL_SAVED_PASS kind="+lab.kind+" checks="+n);
        }
        [MenuItem("Engineering Lab/Tactical batch/Validate Play")]
        public static void Play()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Enter Play first");var lab=UnityEngine.Object.FindAnyObjectByType<TacticalLab>();int n=0;
            Action<bool> check=b=>{n++;if(!b)throw new Exception("TACTICAL_PLAY kind="+lab.kind+" assertion="+n);};
            for(int job=0;job<3;job++)
            {
                lab.Select(job);check(!lab.running&&lab.tick==0);lab.Prepare();check(lab.failure);lab.Step();check(lab.tick==1);
                if(lab.kind==0){check(lab.influence[1].route.found);if(job==1)check(lab.influence[0].destination==47&&lab.influence[1].destination!=47);else check(lab.influence[0].peak>lab.influence[1].peak);}
                if(lab.kind==1){check(lab.cover[1].chosen>=0);if(job==0)check(lab.cover[0].exposed[lab.cover[0].chosen]>lab.cover[1].exposed[lab.cover[1].chosen]);if(job==1)check(!lab.cover[0].peek[lab.cover[0].chosen]&&lab.cover[1].peek[lab.cover[1].chosen]);if(job==2)check(!lab.cover[0].reachable[lab.cover[0].chosen]&&lab.cover[1].reachable[lab.cover[1].chosen]);}
                if(lab.kind==2){for(int i=0;i<35;i++)lab.Step();if(job==0)check(SquadModel.FormationError(lab.squad[0],lab.setting)>1&&SquadModel.FormationError(lab.squad[1],lab.setting)<.01);if(job==1)check(lab.squad[0].unsafeAttempt&&!lab.squad[1].unsafeAttempt);if(job==2)check(lab.squad[0].phase==2&&lab.squad[1].phase==2);}
                if(lab.kind==3){if(job==2){lab.Stress();check(lab.fov[0].lastEnemy!=lab.fov[1].lastEnemy);}else check(Array.FindAll(lab.fov[0].current,a=>a).Length>=Array.FindAll(lab.fov[1].current,a=>a).Length);}
                if(lab.kind==4){if(job==1)check(lab.snapped[0].q!=lab.snapped[1].q||lab.snapped[0].r!=lab.snapped[1].r);if(job==2)check(HexModel.ActualCost(lab.hexRoutes[0])>HexModel.ActualCost(lab.hexRoutes[1]));}
                lab.Prepare(true);check(!lab.failure&&!lab.running&&lab.tick==0);lab.Stress();var input=lab.control;bool stressed=lab.stress;lab.Prepare(true);check(lab.control.x==input.x&&lab.control.z==input.z&&lab.stress==stressed);check(lab.Evidence(0)==lab.Evidence(1));lab.ResetTrial();check(lab.tick==0&&!lab.running);
            }
            if(lab.kind==1)
            {
                for(int j=0;j<3;j++){lab.Select(j);Physics.SyncTransforms();foreach(var t in CoverModel.Threats(j,lab.control))foreach(var pad in CoverModel.Pads)for(int sample=-1;sample<=1;sample++){Point p=new Point(pad.x+sample*.32,pad.z);bool actual=!Physics.Linecast(lab.World(t,1),lab.World(p,1),1<<8);check(actual==CoverModel.Clear(t,p,CoverModel.Walls(j)));}}
            }
            lab.Select(0);Debug.Log("TACTICAL_PLAY_PASS kind="+lab.kind+" checks="+n);
        }
    }
}
