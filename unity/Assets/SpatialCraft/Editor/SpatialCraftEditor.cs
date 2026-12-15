using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using EngineeringLab.Geometry;

namespace EngineeringLab.SpatialCraft
{
    public static class SpatialCraftEditor
    {
        public static readonly string[] Scenes={"MeshSimplificationLab","VoronoiDelaunayLab"};
        public static string Folder=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../validation/native-mesh-voronoi"));
        public static void Record(string text){Directory.CreateDirectory(Folder);File.AppendAllText(Path.Combine(Folder,"engine-results.txt"),text+"\n");Debug.Log(text);}
        static Material Mat(string name,Color color,bool unlit=false)
        {
            string path="Assets/SpatialCraft/Art/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find(unlit?"Unlit/Color":"Standard"));AssetDatabase.CreateAsset(m,path);}m.color=color;if(!unlit)m.SetFloat("_Glossiness",.12f);return m;
        }
        static Transform Shape(Transform parent,string name,Vector3 position,Vector3 size,Material material,PrimitiveType type=PrimitiveType.Cube)
        {
            var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=position;o.transform.localScale=size;o.GetComponent<Renderer>().sharedMaterial=material;UnityEngine.Object.DestroyImmediate(o.GetComponent<Collider>());return o.transform;
        }
        static Mesh Asset(string name)
        {string path="Assets/SpatialCraft/Art/"+name+".asset";var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(!m){m=new Mesh{name=name};AssetDatabase.CreateAsset(m,path);}return m;}
        static MeshFilter Surface(Transform parent,string name,Material material)
        {var o=new GameObject(name);o.transform.SetParent(parent,false);var f=o.AddComponent<MeshFilter>();f.sharedMesh=Asset(name);o.AddComponent<MeshRenderer>().sharedMaterial=material;return f;}
        [MenuItem("Engineering Lab/Spatial Craft/Create both saved scenes")]
        public static void CreateBoth(){if(EditorApplication.isPlaying)throw new Exception("Stop Play before authoring scenes");for(int k=0;k<2;k++){Create(k);Saved();}Models();}
        [MenuItem("Engineering Lab/Spatial Craft/Open Mesh Simplification")]
        public static void OpenMesh()=>Open(0);
        [MenuItem("Engineering Lab/Spatial Craft/Open Voronoi and Delaunay")]
        public static void OpenPartition()=>Open(1);
        public static void Open(int kind){if(EditorApplication.isPlaying)throw new Exception("Stop Play before opening another saved scene");EditorSceneManager.OpenScene("Assets/Scenes/"+Scenes[kind]+".unity");}
        public static void Create(int kind)
        {
            if(EditorApplication.isPlaying)throw new Exception("Stop Play before scene generation");Directory.CreateDirectory("Assets/SpatialCraft/Art");AssetDatabase.Refresh();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var root=new GameObject(Scenes[kind]+" / select a practical task in Play");var lab=root.AddComponent<SpatialCraftLab>();lab.kind=kind;
            var copper=Mat("Burnished copper",new Color(.83f,.36f,.19f));var mint=Mat("Reference pine",new Color(.22f,.52f,.38f));var source=Mat("Source porcelain",new Color(.89f,.83f,.65f));var gold=Mat("Inspection amber",new Color(1,.66f,.1f),true);var outline=Mat("Partition ink",new Color(.23f,.34f,.27f),true);
            var field=AssetDatabase.LoadAssetAtPath<Material>("Assets/SpatialCraft/Art/Station field.mat");if(!field){field=new Material(Shader.Find("EngineeringLab/SpatialFieldVertex"));AssetDatabase.CreateAsset(field,"Assets/SpatialCraft/Art/Station field.mat");}
            lab.materials=new Material[14];lab.materials[0]=copper;lab.materials[1]=mint;lab.materials[2]=source;lab.materials[3]=gold;lab.materials[4]=outline;lab.materials[5]=field;
            var palette=new[]{new Color(.76f,.8f,.46f),new Color(.58f,.76f,.59f),new Color(.8f,.68f,.46f),new Color(.52f,.72f,.7f),new Color(.89f,.79f,.55f),new Color(.72f,.64f,.77f),new Color(.72f,.81f,.68f),new Color(.78f,.71f,.57f)};
            for(int i=0;i<8;i++)lab.materials[6+i]=Mat("Station patch "+i,palette[i]);
            var soil=Mat("Warm island earth",new Color(.4f,.27f,.18f));var grass=Mat("Meadow deck",new Color(.51f,.63f,.4f));var wood=Mat("Workshop timber",new Color(.46f,.29f,.16f));var cream=Mat("Limestone",new Color(.87f,.8f,.63f));var roof=Mat("Roof tile",new Color(.61f,.25f,.17f));var water=Mat("Harbour blue",new Color(.3f,.57f,.65f));
            lab.meshes=new[]{Asset(Scenes[kind]+" optimized"),Asset(Scenes[kind]+" reference"),Asset(Scenes[kind]+" original")};lab.mainSurface=Surface(root.transform,Scenes[kind]+" visible working mesh",copper);lab.mainSurface.gameObject.AddComponent<MeshCollider>();lab.mainSurface.sharedMesh=lab.meshes[0];
            lab.neighbour=Surface(root.transform,Scenes[kind]+" fixed terrain neighbour",cream);lab.regions=new MeshFilter[8];lab.stations=new Transform[8];lab.lines=new LineRenderer[48];
            for(int i=0;i<8;i++)
            {
                lab.regions[i]=Surface(root.transform,Scenes[kind]+" station cell "+i,lab.materials[6+i]);
                var flag=new GameObject("Station "+(char)('A'+i)+" / select its button or drag").transform;flag.SetParent(root.transform,false);lab.stations[i]=flag;
                Shape(flag,"Stone station plinth",Vector3.zero,new Vector3(.42f,.18f,.42f),cream,PrimitiveType.Cylinder);Shape(flag,"Short timber mast",new Vector3(0,.4f,0),new Vector3(.055f,.8f,.055f),wood);Shape(flag,"Service pennant",new Vector3(.17f,.64f,0),new Vector3(.36f,.22f,.045f),lab.materials[6+i]);
            }
            for(int i=0;i<48;i++){var o=new GameObject("Measured link "+i);o.transform.SetParent(root.transform,false);var line=o.AddComponent<LineRenderer>();line.useWorldSpace=false;line.generateLightingData=true;line.startWidth=line.endWidth=.04f;line.numCapVertices=4;line.numCornerVertices=4;line.sharedMaterial=outline;lab.lines[i]=line;}
            lab.sensor=Shape(root.transform,"Gold inspection handle / drag or arrows",new Vector3(0,.8f,0),Vector3.one*.27f,gold,PrimitiveType.Sphere);
            var cart=new GameObject("Courier / transform-driven sampled clearance").transform;cart.SetParent(root.transform,false);lab.courier=cart;
            Shape(cart,"Cargo cart",Vector3.zero,new Vector3(.44f,.38f,.55f),copper);Shape(cart,"Parcel",new Vector3(0,.27f,0),new Vector3(.32f,.22f,.33f),cream);for(int i=0;i<4;i++)Shape(cart,"Wheel",new Vector3(i%2==0?-.22f:.22f,-.2f,i<2?-.18f:.18f),Vector3.one*.16f,wood,PrimitiveType.Sphere);
            lab.environments=new GameObject[3];
            for(int j=0;j<3;j++)
            {
                var environment=new GameObject(SpatialCraftLab.Jobs[kind][j]+" / original scene setting");environment.transform.SetParent(root.transform,false);lab.environments[j]=environment;Transform stage=environment.transform;
                float width=kind==1?11:kind==0&&j==1?9:6.4f,depth=kind==1?8:kind==0&&j==1?10:7;
                Shape(stage,"Earth foundation",new Vector3(0,-.45f,0),new Vector3(width,.65f,depth),soil);Shape(stage,"Task deck",new Vector3(0,-.09f,0),new Vector3(width-.12f,.12f,depth-.12f),kind==0&&j==0?cream:grass);
                Shape(stage,"Backdrop water",new Vector3(0,-.83f,0),new Vector3(60,.03f,60),water);
                if(kind==0&&j==0)
                {
                    Shape(stage,"Beacon turntable",new Vector3(0,-.01f,0),new Vector3(3.7f,.12f,3.7f),wood,PrimitiveType.Cylinder);
                    for(int i=0;i<4;i++)Shape(stage,"Turntable stud",new Vector3((i<2?-1.6f:1.6f),.1f,i%2==0?-1.2f:1.2f),Vector3.one*.1f,gold,PrimitiveType.Sphere);
                }
                if(kind==0&&j==1)for(int i=0;i<9;i++)Shape(stage,"Seam survey pin",new Vector3(-4+i,.05f,-3),new Vector3(.06f,.2f,.06f),gold,PrimitiveType.Cylinder);
                if(kind==0&&j==2)
                {
                    for(int side=0;side<2;side++){Shape(stage,"Delivery lane edge",new Vector3(side==0?-.55f:.55f,-.01f,0),new Vector3(.035f,.025f,6),cream);Shape(stage,"Boundary fence",new Vector3(side==0?-2.4f:2.4f,.3f,0),new Vector3(.1f,.6f,6),wood);}
                    Shape(stage,"Destination loading pad",new Vector3(0,0,3),new Vector3(1.3f,.06f,.6f),mint);
                }
                if(kind==1)
                {
                    // Small perimeter props never control nearest-site or graph rules.
                    for(int i=0;i<4;i++){float x=i<2?-5.25f:5.25f,z=i%2==0?-3.65f:3.65f;Shape(stage,"Perimeter survey post",new Vector3(x,.2f,z),new Vector3(.1f,.6f,.1f),wood);Shape(stage,"Survey marker cap",new Vector3(x,.52f,z),Vector3.one*.18f,gold,PrimitiveType.Sphere);}
                    if(j==0)for(int i=0;i<2;i++){var hut=new GameObject("Postal cottage "+i).transform;hut.SetParent(stage,false);hut.localPosition=new Vector3(i==0?-4.7f:4.7f,0,3.4f);Shape(hut,"Plaster walls",new Vector3(0,.25f,0),new Vector3(.5f,.5f,.45f),cream);Shape(hut,"Terracotta roof",new Vector3(0,.55f,0),new Vector3(.65f,.12f,.6f),roof);}
                    if(j==1)for(int i=0;i<2;i++)Shape(stage,"Cable reel",new Vector3(i==0?-4.7f:4.7f,.25f,-3.3f),new Vector3(.55f,.5f,.55f),wood,PrimitiveType.Cylinder);
                    if(j==2)Shape(stage,"Weather instrument cabinet",new Vector3(-4.7f,.3f,3.3f),new Vector3(.5f,.6f,.5f),cream);
                }
            }
            var camera=new GameObject("Large task camera").AddComponent<Camera>();camera.tag="MainCamera";camera.orthographic=true;camera.backgroundColor=new Color(.48f,.67f,.73f);camera.clearFlags=CameraClearFlags.SolidColor;camera.nearClipPlane=.1f;camera.farClipPlane=100;camera.allowMSAA=true;lab.view=camera;
            var light=new GameObject("Soft afternoon key").AddComponent<Light>();light.type=LightType.Directional;light.intensity=.9f;light.shadows=LightShadows.Soft;light.transform.rotation=Quaternion.Euler(48,-28,0);RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.5f,.52f,.49f);QualitySettings.antiAliasing=4;
            lab.Select(0);foreach(var m in lab.meshes)EditorUtility.SetDirty(m);foreach(var f in lab.regions)EditorUtility.SetDirty(f.sharedMesh);EditorUtility.SetDirty(lab.neighbour.sharedMesh);
            string path="Assets/Scenes/"+Scenes[kind]+".unity";EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),path);AssetDatabase.SaveAssets();var build=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);if(!build.Exists(s=>s.path==path))build.Add(new EditorBuildSettingsScene(path,true));EditorBuildSettings.scenes=build.ToArray();Record("SPATIAL_CREATED "+Scenes[kind]+" applications=3");
        }
        [MenuItem("Engineering Lab/Spatial Craft/Measure edit CPU cost")]
        public static void Measure()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Enter Play first");
            var lab=UnityEngine.Object.FindAnyObjectByType<SpatialCraftLab>();
            for(int j=0;j<3;j++)
            {
                lab.Select(j);for(int i=0;i<5;i++)lab.Refresh();var costs=new List<double>();
                for(int i=0;i<40;i++){var watch=System.Diagnostics.Stopwatch.StartNew();lab.Refresh();watch.Stop();costs.Add(watch.Elapsed.TotalMilliseconds);}
                costs.Sort();Record("SPATIAL_EDIT_CPU scene="+Scenes[lab.kind]+" task="+(j+1)+" samples=40 median_ms="+costs[20].ToString("F3")+" p95_ms="+costs[37].ToString("F3")+" max_ms="+costs[39].ToString("F3")+" scope=synchronous_Refresh_not_FPS_or_input_latency");
            }
            lab.Select(0);
        }
        [MenuItem("Engineering Lab/Spatial Craft/Validate models")]
        public static void Models()=>Record("SPATIAL_MODELS_PASS "+SpatialCraftChecks.Run());
        static int count;
        static void Check(bool value,string why){count++;if(!value)throw new Exception("SPATIAL_EDITOR #"+count+" "+why);}
        [MenuItem("Engineering Lab/Spatial Craft/Validate saved scene")]
        public static void Saved()
        {
            count=0;var lab=UnityEngine.Object.FindAnyObjectByType<SpatialCraftLab>();Check(lab&&lab.view&&lab.mainSurface&&lab.neighbour,"root/camera/surfaces");Check(lab.meshes.Length==3&&lab.environments.Length==3&&lab.regions.Length==8&&lab.stations.Length==8&&lab.lines.Length==48,"saved references");
            foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include)){Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"no missing script");var r=t.GetComponent<Renderer>();if(r)Check(r.sharedMaterial,"material");var f=t.GetComponent<MeshFilter>();if(f)Check(f.sharedMesh,"mesh asset");}Record("SPATIAL_SAVED_PASS scene="+Scenes[lab.kind]+" checks="+count);
        }
        [MenuItem("Engineering Lab/Spatial Craft/Validate Play and framing")]
        public static void Play()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Enter Play first");count=0;var lab=UnityEngine.Object.FindAnyObjectByType<SpatialCraftLab>();
            for(int j=0;j<3;j++)
            {
                lab.Select(j);Check(!lab.failure&&!lab.playing&&lab.tick==0,"held reset");var before=lab.probe;double size=lab.cellSize;lab.Fault();Check(lab.failure,"failure active");Check(lab.currentEvidence!=lab.referenceEvidence,"failure explains different outcome");lab.Repair();Check(!lab.failure&&lab.probe.x==before.x&&lab.probe.y==before.y&&lab.cellSize==size,"repair keeps world inputs");Check(lab.currentEvidence==lab.referenceEvidence,"same reference rule agrees");
                for(int mode=0;mode<(lab.kind==0?3:2);mode++){lab.Show(mode);Check(lab.preview==mode&&!lab.playing,"explicit preview switching");}
                lab.Show(0);lab.Difficulty();Check(lab.stress,"repeatable stress");if(lab.kind==1)Check(j==0?!lab.partition.valid:j==1?lab.partition.triangles.Count==0:lab.referenceEvidence.Contains("unavailable"),"invalid/outside case explicit");lab.Difficulty();Check(!lab.stress,"stress undo");
                lab.Plan();lab.Angled();lab.ResetView();lab.Frame();var rect=lab.WorldRect;Check(!rect.Overlaps(new Rect(0,0,lab.W,160)),"camera outside header");Check(!rect.Overlaps(new Rect(lab.W-lab.Sidebar,0,lab.Sidebar,lab.H)),"camera outside task panel");Check(!rect.Overlaps(new Rect(0,lab.H-92,lab.W,92)),"camera outside actions");
                foreach(var f in lab.kind==0?new[]{lab.mainSurface}:lab.regions)if(f.gameObject.activeSelf)foreach(var vertex in f.sharedMesh.vertices){var p=lab.view.WorldToViewportPoint(f.transform.TransformPoint(vertex));Check(p.z>0&&p.x>=-.01f&&p.x<=1.01f&&p.y>=-.01f&&p.y<=1.01f,"visible geometry inside camera");}
                if(lab.kind==0&&j==2)
                {
                    lab.Fault();Physics.SyncTransforms();RaycastHit hit;bool blocked=Physics.SphereCast(new Vector3(0,.8f,-2),.28f,Vector3.forward,out hit,4);Check(blocked&&hit.collider==lab.mainSurface.GetComponent<MeshCollider>(),"actual coarse MeshCollider blocks sphere sweep");for(int step=0;step<50;step++)lab.Step();Check(lab.deliveryBlocked&&!lab.deliveryComplete,"bad proxy blocks delivery");
                    lab.Repair();Physics.SyncTransforms();Check(!Physics.SphereCast(new Vector3(0,.8f,-2),.28f,Vector3.forward,out hit,4),"protected MeshCollider leaves opening clear");for(int step=0;step<50;step++)lab.Step();Check(lab.deliveryComplete&&!lab.deliveryBlocked,"repaired delivery completes");
                }
            }
            lab.Select(0);Record("SPATIAL_PLAY_PASS scene="+Scenes[lab.kind]+" checks="+count+" pixels="+lab.PixelWidth+"x"+lab.PixelHeight);
        }
        [MenuItem("Engineering Lab/Spatial Craft/Capture actual Game view")]
        public static void Capture()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Enter Play first");var lab=UnityEngine.Object.FindAnyObjectByType<SpatialCraftLab>();string folder=Path.Combine(Folder,"captures");Directory.CreateDirectory(folder);string path=Path.Combine(folder,Scenes[lab.kind]+"-case"+(lab.job+1)+"-"+(lab.failure?"failure":"repaired")+"-view"+lab.preview+"-"+lab.PixelWidth+"x"+lab.PixelHeight+"-"+DateTime.UtcNow.ToString("HHmmss")+".png");ScreenCapture.CaptureScreenshot(path);Record("SPATIAL_CAPTURE_REQUESTED "+path);
        }
    }
}
