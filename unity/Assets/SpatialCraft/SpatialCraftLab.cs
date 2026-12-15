using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using EngineeringLab.Geometry;
using EngineeringLab.Missions;

namespace EngineeringLab.SpatialCraft
{
    public sealed class SpatialCraftLab : MonoBehaviour
    {
        public int kind,job,selected,tick,preview;
        public bool failure,stress,playing;
        public double cellSize=1.6,probeHeight=3.1;
        [NonSerialized] public V probe=new V(0,0);
        public Camera view;
        public MeshFilter mainSurface,neighbour;
        public Mesh[] meshes;
        public MeshFilter[] regions;
        public LineRenderer[] lines;
        public Transform[] stations;
        public Transform sensor,courier;
        public GameObject[] environments;
        public Material[] materials;
        [NonSerialized] public List<V> sites;
        [NonSerialized] public SurfaceData source,candidate,reference;
        [NonSerialized] public PartitionResult partition,currentPartition;
        public int PixelWidth=1280,PixelHeight=720;
        public float UiScale=1;
        public string currentEvidence="",referenceEvidence="";
        public bool deliveryBlocked,deliveryComplete;
        bool cloned,showGuide,menu,dragging;
        float yaw=28,pitch=55,zoom=1,clock;
        V grab;
        Vector2 scroll,menuScroll;
        GUIStyle body,heading,button,active,card,small,track,knob;
        Texture2D paper,green,cream;
        float contentHeight=1100;
        public float W=>PixelWidth/UiScale;
        public float H=>PixelHeight/UiScale;
        public float Sidebar=>W>=1150?320:280;
        public Rect WorldRect=>new Rect(0,160,Mathf.Max(1,W-Sidebar),Mathf.Max(1,H-252));
        public static readonly string[][] Jobs={new[]{"Beacon LOD","Terrain seam","Delivery arch"},new[]{"Service territories","Station links","Weather estimate"}};
        static readonly string[][] Questions={new[]{"Keep the beacon’s antenna while reducing triangles.","Reduce this terrain patch without opening a crack at its neighbour.","Build a cheaper collision proxy that still admits the courier."},new[]{"Which station should serve this point on the island?","Connect candidate station neighbours without silently stranding a cluster.","Estimate the temperature between stations, rather than snapping to one."}};
        static readonly string[][] Instructions={new[]{"Load failure to lose the thin antenna. Protect the feature, then inspect the source and reduced meshes from the same camera.","Load failure and look along the front seam. Protected border vertices stay on the neighbouring tile.","Load failure, then Test delivery. The proxy closes the opening; preserving its inner rim keeps a route."},new[]{"Drag a station flag or choose A–H and use arrows. Compare x-only allocation with Euclidean nearest-station cells.","The stations form two groups. Nearest-two cables miss their link; inspect the Delaunay candidate graph.","Drag the gold probe. The same authored station readings can give a nearest sample or an interpolated estimate."}};
        public void Initialize()
        {
            if(sites==null)sites=PartitionModel.Fixture();
            if(Application.isPlaying&&!cloned)
            {
                for(int i=0;i<meshes.Length;i++)meshes[i]=Instantiate(meshes[i]);
                foreach(var f in regions)f.sharedMesh=Instantiate(f.sharedMesh);
                if(neighbour)neighbour.sharedMesh=Instantiate(neighbour.sharedMesh);
                cloned=true;
            }
        }
        void Awake(){Initialize();Select(0);}
        void OnEnable(){if(Application.isPlaying&&view){Initialize();if(sites==null)sites=PartitionModel.Fixture();Refresh();}}
        public void Select(int index)
        {
            Initialize();job=Mathf.Clamp(index,0,2);selected=0;failure=false;stress=false;playing=false;preview=0;tick=0;clock=0;scroll=Vector2.zero;
            cellSize=kind==0&&job==0?.75:1.6;probeHeight=3.1;probe=new V();sites=PartitionModel.Fixture();deliveryBlocked=deliveryComplete=false;
            for(int i=0;i<environments.Length;i++)environments[i].SetActive(i==job);
            ResetView();Refresh();
        }
        public void Fault(){failure=true;preview=0;RestartDelivery();Refresh();}
        public void Repair(){failure=false;preview=0;RestartDelivery();Refresh();}
        public void PreparedFailure(){int j=job;Select(j);cellSize=1.6;Fault();}
        void RestartDelivery(){playing=false;tick=0;deliveryBlocked=deliveryComplete=false;}
        public void Difficulty()
        {
            stress=!stress;RestartDelivery();
            if(kind==1){sites=PartitionModel.Fixture();if(stress){if(job==0){sites[1]=sites[0];selected=1;}if(job==1)for(int i=0;i<sites.Count;i++)sites[i]=new V(-4+i*1.1,0);if(job==2)probe=new V(4.9,3.4);}else probe=new V();}
            Refresh();
        }
        public void Show(int mode){preview=Mathf.Clamp(mode,0,kind==0?2:1);playing=false;Draw();}
        public void Step()
        {
            if(kind!=0||job!=2||tick>=50||deliveryBlocked)return;
            preview=0;var next=new P3(0,.8,-2.8+(tick+1)*.112);
            if(SurfaceModel.Gap(candidate,next)<.28){deliveryBlocked=true;playing=false;}else tick++;
            deliveryComplete=tick>=50;if(deliveryComplete)playing=false;Draw();
        }
        public void Refresh()
        {
            Initialize();
            if(kind==0)
            {
                source=SurfaceModel.Fixture(job,stress);candidate=SurfaceModel.Cluster(source,cellSize,!failure);reference=SurfaceModel.Cluster(source,cellSize,true);
                Write(meshes[0],candidate);Write(meshes[1],reference);Write(meshes[2],source);
                currentEvidence=MeshEvidence(candidate);referenceEvidence=MeshEvidence(reference);
                if(job==1)WriteNeighbour();
            }
            else
            {
                partition=PartitionModel.Build(sites);currentPartition=PartitionModel.Build(sites,failure&&job==0);
                currentEvidence=PartitionEvidence(failure);referenceEvidence=PartitionEvidence(false);
            }
            Draw();Frame();
        }
        string MeshEvidence(SurfaceData data)
        {
            double error=SurfaceModel.SampledError(source,data);
            string core=data.Faces+" / "+source.Faces+" triangles\nSource-vertex error: "+(double.IsInfinity(error)?"no surface":error.ToString("F3")+" m");
            if(job==0)core+="\nFeature movement: "+data.protectedMovement.ToString("F3")+" m";
            if(job==1)core+="\nBorder movement: "+data.protectedMovement.ToString("F3")+" m";
            if(job==2)core+="\nCourier lane: "+(SurfaceModel.LaneClear(data,.28)?"clear":"BLOCKED");
            return core;
        }
        string PartitionEvidence(bool wrong)
        {
            if(!partition.valid)return partition.reason;
            if(job==0){int owner=PartitionModel.Owner(sites,probe,wrong);return "Probe served by station "+(char)('A'+owner)+"\nDistance to station: "+(probe-sites[owner]).Length.ToString("F2")+" m\nWrong map samples: "+(wrong?PartitionModel.WrongSamples(sites):0)+" / 315";}
            if(job==1){if(partition.triangles.Count==0)return partition.reason;var edges=wrong?PartitionModel.NearestTwo(sites):partition.edges;return edges.Count+" candidate links\nConnected groups: "+PartitionModel.Components(sites.Count,edges)+"\nThis graph does not prove a clear cable route.";}
            double value;V weights;int triangle;bool inside=PartitionModel.Estimate(sites,partition,probe,out value,out weights,out triangle);
            if(wrong){value=PartitionModel.Temperature(sites[PartitionModel.Owner(sites,probe)]);return "Nearest station: "+value.ToString("F2")+" °C\nAuthored-field error: "+Math.Abs(value-PartitionModel.Temperature(probe)).ToString("F3")+" °C";}
            return inside?"Interpolated: "+value.ToString("F2")+" °C\nAuthored-field error: "+Math.Abs(value-PartitionModel.Temperature(probe)).ToString("F3")+" °C\nTriangle "+(triangle+1)+" weights: "+weights.x.ToString("F2")+", "+weights.y.ToString("F2")+", "+(1-weights.x-weights.y).ToString("F2"):"No containing triangle.\nOutside the station hull: estimate unavailable.\n"+partition.reason;
        }
        static Vector3 Vec(P3 p)=>new Vector3((float)p.x,(float)p.y,(float)p.z);
        static Vector3 Vec(V p,float y=.12f)=>new Vector3((float)p.x,y,(float)p.y);
        static void Write(Mesh mesh,SurfaceData data)
        {mesh.Clear();var v=new List<Vector3>();foreach(var p in data.vertices)v.Add(Vec(p));mesh.SetVertices(v);mesh.SetTriangles(data.triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();}
        void WriteNeighbour()
        {
            var data=new SurfaceData();for(int z=0;z<3;z++)for(int x=0;x<=16;x++){double px=-4+x*.5,pz=-4+z*.5;data.Add(new P3(px,SurfaceModel.Height(px,pz,stress?1.1:.65),pz));}
            for(int z=0;z<2;z++)for(int x=0;x<16;x++){int i=z*17+x;data.triangles.AddRange(new[]{i,i+17,i+1,i+1,i+17,i+18});}Write(neighbour.sharedMesh,data);
        }
        void Path(int index,IList<V> points,Material mat,float y=.18f,bool loop=false)
        {var l=lines[index];l.gameObject.SetActive(true);l.loop=loop;l.sharedMaterial=mat;l.positionCount=points.Count;for(int i=0;i<points.Count;i++)l.SetPosition(i,Vec(points[i],y));}
        public void Draw()
        {
            if(!mainSurface||source==null&&kind==0||partition==null&&kind==1)return;
            foreach(var l in lines)l.gameObject.SetActive(false);foreach(var r in regions)r.gameObject.SetActive(false);foreach(var t in stations)t.gameObject.SetActive(kind==1);
            neighbour.gameObject.SetActive(kind==0&&job==1);courier.gameObject.SetActive(kind==0&&job==2);sensor.gameObject.SetActive(!(kind==0&&job==2));
            var collider=mainSurface.GetComponent<MeshCollider>();collider.sharedMesh=null;collider.enabled=false;
            if(kind==0)
            {
                mainSurface.gameObject.SetActive(true);mainSurface.sharedMesh=meshes[preview];mainSurface.GetComponent<Renderer>().sharedMaterial=materials[preview==0?0:preview==1?1:2];
                if(job==2&&mainSurface.sharedMesh.triangles.Length>=3){collider.enabled=true;collider.sharedMesh=mainSurface.sharedMesh;}
                sensor.position=Vec(new P3(probe.x,job==0?probeHeight:2.5,probe.y));courier.position=new Vector3(0,.42f,-2.8f+tick*.112f);
                if(job!=2)
                {
                    var mesh=preview==0?candidate:preview==1?reference:source;var p=new P3(probe.x,job==0?probeHeight:2.5,probe.y);double best=double.PositiveInfinity;P3 close=p;
                    for(int i=0;i<mesh.triangles.Count;i+=3){P3 q=SurfaceModel.Closest(p,mesh.vertices[mesh.triangles[i]],mesh.vertices[mesh.triangles[i+1]],mesh.vertices[mesh.triangles[i+2]]);if((q-p).Length<best){best=(q-p).Length;close=q;}}
                    lines[0].gameObject.SetActive(true);lines[0].sharedMaterial=materials[3];lines[0].positionCount=2;lines[0].SetPosition(0,Vec(p));lines[0].SetPosition(1,Vec(close));
                }
            }
            else
            {
                mainSurface.gameObject.SetActive(false);bool wrong=failure&&preview==0;var data=wrong?currentPartition:partition;
                for(int i=0;i<sites.Count;i++){stations[i].position=Vec(sites[i],.16f);stations[i].localScale=Vector3.one*(i==selected?1.15f:.85f);}
                sensor.position=Vec(probe,.65f);
                if(data.valid)
                {
                    if(job==2&&!wrong&&partition.triangles.Count>0)
                    {
                        var surface=new SurfaceData();foreach(var p in sites)surface.Add(new P3(p.x,.09,p.y));foreach(int index in partition.triangles)surface.triangles.Add(index);
                        for(int i=0;i<surface.triangles.Count;i+=3){int swap=surface.triangles[i+1];surface.triangles[i+1]=surface.triangles[i+2];surface.triangles[i+2]=swap;}
                        Write(meshes[0],surface);var colors=new Color[sites.Count];for(int i=0;i<colors.Length;i++)colors[i]=TemperatureColor(PartitionModel.Temperature(sites[i]));meshes[0].colors=colors;
                        mainSurface.gameObject.SetActive(true);mainSurface.sharedMesh=meshes[0];mainSurface.GetComponent<Renderer>().sharedMaterial=materials[5];
                    }
                    else for(int i=0;i<data.cells.Count;i++)
                    {
                        var cell=data.cells[i];if(cell.Count<3)continue;var surface=new SurfaceData();foreach(var p in cell)surface.Add(new P3(p.x,.08,p.y));for(int k=1;k<cell.Count-1;k++)surface.triangles.AddRange(new[]{0,k+1,k});
                        Write(regions[i].sharedMesh,surface);regions[i].gameObject.SetActive(true);regions[i].GetComponent<Renderer>().sharedMaterial=job==2?materials[5]:materials[6+i];
                        if(job==2){var c=new Color[cell.Count];for(int k=0;k<c.Length;k++)c[k]=TemperatureColor(PartitionModel.Temperature(sites[i]));regions[i].sharedMesh.colors=c;}
                        Path(i,cell,materials[4],.11f,true);
                    }
                    int line=8;
                    if(job>=1){var edges=job==1&&wrong?PartitionModel.NearestTwo(sites):partition.edges;foreach(int edge in edges)Path(line++,new[]{sites[edge/100],sites[edge%100]},materials[preview==0?0:1],.3f);}
                    if(job==0){int owner=PartitionModel.Owner(sites,probe,wrong);Path(line,new[]{probe,sites[owner]},materials[3],.28f);}
                }
            }
        }
        static Color TemperatureColor(double value)=>Color.Lerp(new Color(.22f,.52f,.7f),new Color(.93f,.54f,.24f),Mathf.Clamp01((float)((value-14)/8)));
        public void Plan(){pitch=85;yaw=0;Frame();}
        public void Angled(){pitch=kind==0?55:65;yaw=kind==0?28:10;Frame();}
        public void ResetView(){zoom=1;yaw=kind==0?28:0;pitch=kind==0?55:85;Frame();}
        public void Zoom(float delta){zoom=Mathf.Clamp(zoom+delta,.6f,1.6f);Frame();}
        public void Frame()
        {
            if(!view)return;var area=WorldRect;view.rect=new Rect(area.x/W,92/H,area.width/W,area.height/H);view.aspect=area.width/area.height;
            var target=new Vector3(0,kind==0&&job==0?2:kind==0&&job==2?1:.3f,0);var rotation=Quaternion.Euler(pitch,yaw,0);view.transform.position=target-rotation*Vector3.forward*25;view.transform.rotation=rotation;
            float halfX=kind==1?5.4f:job==0?2.3f:job==1?4.6f:2.3f,halfZ=kind==1?3.9f:job==1?4.5f:job==2?3.4f:2.3f,halfY=kind==0&&job==0?3:kind==0&&job==2?1.7f:.6f,size=0;
            for(int i=0;i<8;i++){Vector3 p=target+new Vector3((i&1)==0?-halfX:halfX,(i&2)==0?-halfY:halfY,(i&4)==0?-halfZ:halfZ),q=view.transform.InverseTransformPoint(p);size=Mathf.Max(size,Mathf.Abs(q.y),Mathf.Abs(q.x)/view.aspect);}view.orthographicSize=size*1.04f*zoom;
        }
        void Pointer(Event e)
        {
            if(e.type==EventType.MouseUp)dragging=false;if(menu||!WorldRect.Contains(e.mousePosition))return;
            if(e.type==EventType.ScrollWheel){Zoom(e.delta.y*.025f);e.Use();return;}
            if(e.type==EventType.MouseDrag&&e.button==2){yaw+=e.delta.x*.3f;pitch=Mathf.Clamp(pitch+e.delta.y*.2f,35,85);Frame();e.Use();return;}
            if((e.type!=EventType.MouseDown&&e.type!=EventType.MouseDrag)||e.button!=0||kind==0&&job==2)return;
            var r=WorldRect;Ray ray=view.ViewportPointToRay(new Vector3((e.mousePosition.x-r.x)/r.width,1-(e.mousePosition.y-r.y)/r.height,0));float t;
            float height=kind==0&&job==0?(float)probeHeight:kind==0?2.5f:.16f;if(!new Plane(Vector3.up,new Vector3(0,height,0)).Raycast(ray,out t))return;Vector3 world=ray.GetPoint(t);V p=new V(Math.Max(-4.9,Math.Min(4.9,world.x)),Math.Max(-3.4,Math.Min(3.4,world.z)));
            if(kind==1&&job<2)
            {
                if(e.type==EventType.MouseDown){double best=(sites[selected]-p).Length;for(int i=0;i<sites.Count;i++)if((sites[i]-p).Length<best-.001){best=(sites[i]-p).Length;selected=i;}grab=sites[selected]-p;dragging=true;}
                if(dragging)sites[selected]=new V(Math.Max(-4.8,Math.Min(4.8,p.x+grab.x)),Math.Max(-3.2,Math.Min(3.2,p.y+grab.y)));
            }
            else probe=p;
            playing=false;Refresh();e.Use();
        }
        void Update()
        {
            if(menu){if(Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Escape))menu=false;return;}
            if(Input.GetKeyDown(KeyCode.Alpha1))Select(0);if(Input.GetKeyDown(KeyCode.Alpha2))Select(1);if(Input.GetKeyDown(KeyCode.Alpha3))Select(2);
            if(Input.GetKeyDown(KeyCode.F))PreparedFailure();if(Input.GetKeyDown(KeyCode.R))Select(job);if(Input.GetKeyDown(KeyCode.C))Repair();if(Input.GetKeyDown(KeyCode.Home))ResetView();if(Input.GetKeyDown(KeyCode.I))showGuide=!showGuide;
            if(Input.GetKeyDown(KeyCode.M)){menu=true;playing=false;}if(Input.GetKeyDown(KeyCode.Tab)){selected=(selected+1)%8;Refresh();}
            if(Input.GetKeyDown(KeyCode.Space)){if(kind==0&&job==2)Step();else Show((preview+1)%(kind==0?3:2));}
            int dx=Input.GetKeyDown(KeyCode.LeftArrow)?-1:Input.GetKeyDown(KeyCode.RightArrow)?1:0,dz=Input.GetKeyDown(KeyCode.UpArrow)?1:Input.GetKeyDown(KeyCode.DownArrow)?-1:0;
            if(dx!=0||dz!=0){if(kind==1&&job<2)sites[selected]=new V(Math.Max(-4.8,Math.Min(4.8,sites[selected].x+dx*.2)),Math.Max(-3.2,Math.Min(3.2,sites[selected].y+dz*.2)));else probe=new V(Math.Max(-4.9,Math.Min(4.9,probe.x+dx*.2)),Math.Max(-3.4,Math.Min(3.4,probe.y+dz*.2)));Refresh();}
            if(playing){clock+=Time.unscaledDeltaTime;if(clock>=.1f){clock=0;Step();}}
        }
        void OnApplicationFocus(bool hasFocus){if(!hasFocus){playing=false;dragging=false;}}
        Texture2D Solid(Color c){var t=new Texture2D(1,1);t.hideFlags=HideFlags.HideAndDontSave;t.SetPixel(0,0,c);t.Apply();return t;}
        void Styles()
        {
            if(body!=null)return;paper=Solid(new Color(.97f,.96f,.91f));green=Solid(new Color(.16f,.33f,.27f));cream=Solid(new Color(.86f,.9f,.79f));
            body=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};body.normal.textColor=new Color(.14f,.23f,.19f);foreach(var state in new[]{body.hover,body.active,body.focused,body.onNormal,body.onHover,body.onActive,body.onFocused})state.textColor=body.normal.textColor;heading=new GUIStyle(body){fontSize=23,fontStyle=FontStyle.Bold};small=new GUIStyle(body){fontSize=16};
            button=new GUIStyle(GUI.skin.button){fontSize=17,wordWrap=true,padding=new RectOffset(7,7,5,5)};button.normal.background=cream;button.normal.textColor=body.normal.textColor;button.hover.background=paper;button.hover.textColor=body.normal.textColor;active=new GUIStyle(button);active.normal.background=green;active.normal.textColor=Color.white;card=new GUIStyle{normal={background=paper}};
            track=new GUIStyle(GUI.skin.horizontalSlider){fixedHeight=7,margin=new RectOffset(0,0,10,0)};track.normal.background=cream;
            knob=new GUIStyle(GUI.skin.horizontalSliderThumb){fixedWidth=22,fixedHeight=27};knob.normal.background=green;knob.hover.background=green;knob.active.background=green;
        }
        bool Button(Rect rect,string text,bool selected=false)=>GUI.Button(rect,text,selected?active:button);
        void Paragraph(ref float y,string text,float width,bool title=false){var style=title?heading:body;float h=Mathf.Max(26,style.CalcHeight(new GUIContent(text),width));GUI.Label(new Rect(8,y,width,h),text,style);y+=h+12;}
        public string Guide=>kind==0?"HOW: vertices in a fixed 3D grid cell are averaged, triangle indices are remapped, and degenerate/duplicate triangles are removed. Protected feature or border vertices get their own groups. The reference uses the SAME cell size, so preserving detail can cost more triangles. This is vertex clustering, not quadric-error decimation.\n\nERROR: maximum distance from source VERTICES to reduced triangles; it is a sample-based diagnostic, not a bidirectional Hausdorff or screen-space guarantee. Border movement measures protected source samples before unused vertices are removed.\n\nUSE: educational prop LOD, matching terrain borders and authored collision proxies. Avoid applying this without UV/normal seams, materials, topology, skin weights and production LOD checks. Our meshes have no texture/rig attributes to preserve.\n\nUNITY: actual MeshFilters, normals/bounds rebuilding, MeshCollider previews and direct Transform courier movement. Delivery uses sampled triangle-distance clearance, not Rigidbody response; Editor checks separately exercise Physics.SphereCast.\n\nCHALLENGE: lower triangle count while protecting the task’s important feature. Then increase cell size until preserving that feature is no longer enough.":"HOW: each Voronoi cell clips the same rectangular island against every other station’s perpendicular bisector. Delaunay triangles have empty circumcircles; the small fixture tests candidate triples directly. Duplicate, collinear and cocircular cases are reported instead of pretending a unique 2D surface exists.\n\nUSE: nearest-service territories, candidate neighbour graphs and piecewise-linear interpolation. Delaunay edges are not obstacle-free routes or a minimum-cost cable network. Euclidean ownership is not travel-time ownership.\n\nThe station values come from the known authored field T=18+0.6x+0.4z °C. Barycentric interpolation reproduces this affine fixture inside the hull; that does not prove real-world temperature accuracy. Outside-hull estimates are unavailable.\n\nUNITY: original station objects, editable partition meshes, vertex-colour interpolation and visible cable LineRenderers. No NavMesh, network authority or production robust-predicate library is claimed.\n\nCHALLENGE: move one station, predict which boundaries and links change, then try the invalid-data or outside-hull case.";
        void OnGUI()
        {
            PixelWidth=Screen.width;PixelHeight=Screen.height;UiScale=Mathf.Max(1,Mathf.Min(PixelWidth/1280f,PixelHeight/720f));var old=GUI.matrix;GUI.matrix=Matrix4x4.Scale(Vector3.one*UiScale);Styles();Frame();Pointer(Event.current);
            GUI.Box(new Rect(0,0,W,112),GUIContent.none,card);GUI.Label(new Rect(16,8,W-200,36),kind==0?"MESH SIMPLIFICATION / WORKSHOP":"VORONOI & DELAUNAY / FIELD STATION",heading);
            if(Button(new Rect(W-174,8,160,42),"All labs [M]")){menu=true;playing=false;}
            for(int j=0;j<3;j++)if(Button(new Rect(12+j*(W-24)/3,58,(W-36)/3,44),(j+1)+" / "+Jobs[kind][j],j==job))Select(j);
            if(menu){GUI.Box(new Rect(0,112,W,H-112),GUIContent.none,card);menuScroll=GUI.BeginScrollView(new Rect(12,120,W-24,H-132),menuScroll,new Rect(0,0,W-48,((LabScenes.Names.Length+1)/2)*48+12));for(int i=0;i<LabScenes.Names.Length;i++)if(Button(new Rect(i%2*(W-52)/2,4+i/2*48,(W-64)/2,44),LabScenes.Titles[i]))SceneManager.LoadScene(LabScenes.Names[i]);GUI.EndScrollView();GUI.matrix=old;return;}
            GUI.Box(new Rect(0,112,WorldRect.width,48),GUIContent.none,card);
            float cw=(WorldRect.width-28)/5;
            if(Button(new Rect(8,116,cw,38),"Plan"))Plan();if(Button(new Rect(12+cw,116,cw,38),"Angled"))Angled();if(Button(new Rect(16+2*cw,116,cw,38),"Zoom +"))Zoom(-.1f);if(Button(new Rect(20+3*cw,116,cw,38),"Zoom −"))Zoom(.1f);if(Button(new Rect(24+4*cw,116,cw,38),"Reset view"))ResetView();
            float side=W-Sidebar;GUI.Box(new Rect(side,112,Sidebar,H-204),GUIContent.none,card);scroll=GUI.BeginScrollView(new Rect(side+4,118,Sidebar-8,H-216),scroll,new Rect(0,0,Sidebar-28,contentHeight));float y=4,width=Sidebar-44;
            Paragraph(ref y,"YOUR TASK",width,true);Paragraph(ref y,Questions[kind][job],width);
            if(kind==0)
            {
                Paragraph(ref y,"Grid cell: "+cellSize.ToString("F2")+" m",width);float size=GUI.HorizontalSlider(new Rect(8,y,width,28),(float)cellSize,.25f,2.4f,track,knob);y+=42;if(Math.Abs(size-cellSize)>.002){cellSize=size;RestartDelivery();Refresh();}
                if(job==0){Paragraph(ref y,"Inspection height: "+probeHeight.ToString("F2")+" m",width);float v=GUI.HorizontalSlider(new Rect(8,y,width,28),(float)probeHeight,.2f,5.1f,track,knob);y+=42;if(Math.Abs(v-probeHeight)>.002){probeHeight=v;Draw();}}
                if(Button(new Rect(8,y,width,44),"View: "+new[]{"your mesh","reference mesh","original source"}[preview]))Show((preview+1)%3);y+=56;
            }
            else
            {
                if(job<2){Paragraph(ref y,"Select a station; arrows move it",width);for(int i=0;i<8;i++)if(Button(new Rect(8+i%4*(width+4)/4,y+i/4*48,(width-12)/4,44),((char)('A'+i)).ToString(),i==selected)){selected=i;Draw();}y+=108;}
                V p=job<2?sites[selected]:probe;Paragraph(ref y,(job<2?"Station "+(char)('A'+selected):"Probe")+" ("+p.x.ToString("F1")+", "+p.y.ToString("F1")+") m",width);
                GUI.Label(new Rect(8,y,28,28),"X",body);float px=GUI.HorizontalSlider(new Rect(38,y,width-30,28),(float)p.x,-4.8f,4.8f,track,knob);y+=40;GUI.Label(new Rect(8,y,28,28),"Z",body);float pz=GUI.HorizontalSlider(new Rect(38,y,width-30,28),(float)p.y,-3.2f,3.2f,track,knob);y+=40;if(Math.Abs(px-p.x)>.002||Math.Abs(pz-p.y)>.002){if(job<2)sites[selected]=new V(px,pz);else probe=new V(px,pz);Refresh();}
                if(Button(new Rect(8,y,width,44),"View: "+(preview==0?"your rule":"reference rule")))Show(1-preview);y+=56;
            }
            Paragraph(ref y,"YOUR RESULT",width,true);Paragraph(ref y,currentEvidence,width);Paragraph(ref y,"FIXED-RULE REFERENCE",width,true);Paragraph(ref y,referenceEvidence,width);Paragraph(ref y,Instructions[kind][job],width);
            string difficulty=kind==0?job==0?"Taller, thinner mast":job==1?"Raise the terrain ridge":"Repeat opening test":job==0?"Duplicate a station":job==1?"Make stations collinear":"Move outside the hull";
            if(kind==0&&job==2){if(Button(new Rect(8,y,width,50),"Replay delivery")){RestartDelivery();playing=true;preview=0;Draw();}}else if(Button(new Rect(8,y,width,50),(stress?"Undo: ":"Stress: ")+difficulty))Difficulty();y+=62;
            if(Button(new Rect(8,y,width,44),showGuide?"Close how / why [I]":"How / why and limits [I]"))showGuide=!showGuide;y+=56;if(showGuide)Paragraph(ref y,Guide,width);contentHeight=y+8;GUI.EndScrollView();
            GUI.Box(new Rect(0,H-92,W,92),GUIContent.none,card);float bw=(W-42)/4;
            if(Button(new Rect(12,H-84,bw,44),kind==0&&job==2?(playing?"Pause delivery":"Test delivery"):"Change preview [Space]")){if(kind==0&&job==2){if(deliveryBlocked||deliveryComplete)RestartDelivery();playing=!playing;preview=0;Draw();}else Show((preview+1)%(kind==0?3:2));}
            if(Button(new Rect(18+bw,H-84,bw,44),"Load failure [F]"))PreparedFailure();GUI.enabled=failure;if(Button(new Rect(24+2*bw,H-84,bw,44),"Apply reference [C]"))Repair();GUI.enabled=true;if(Button(new Rect(30+3*bw,H-84,bw,44),"Reset task [R]"))Select(job);
            string status=kind==0&&job==2?(deliveryBlocked?"DELIVERY BLOCKED: coarse proxy occupies the lane.":deliveryComplete?"DELIVERY COMPLETE: the courier cleared this sampled lane.":"Delivery starts held. Courier radius 0.28 m; Space advances one step."):"Preview: "+(preview==0?"YOUR RESULT":preview==1?"REFERENCE RESULT":"ORIGINAL SOURCE")+". Same camera, same inputs; one large scene at a time.";
            GUI.Label(new Rect(16,H-35,W-32,31),status,small);
            if(kind==1&&!menu)
            {
                var labels=new List<Rect>();
                for(int n=0;n<stations.Length;n++)
                {
                    int i=n==0?selected:n<=selected?n-1:n;
                    var p=view.WorldToScreenPoint(stations[i].position);var rect=new Rect(p.x/UiScale-14,(PixelHeight-p.y)/UiScale-36,28,27);
                    if(!WorldRect.Contains(rect.min)||!WorldRect.Contains(rect.max)||labels.Exists(other=>other.Overlaps(rect)))continue;
                    labels.Add(rect);GUI.Box(rect,((char)('A'+i)).ToString(),i==selected?active:button);
                }
            }

            GUI.matrix=old;
        }
        void OnDestroy(){if(cloned){foreach(var m in meshes)if(m)Destroy(m);foreach(var r in regions)if(r&&r.sharedMesh)Destroy(r.sharedMesh);if(neighbour&&neighbour.sharedMesh)Destroy(neighbour.sharedMesh);}foreach(var t in new[]{paper,green,cream})if(t)Destroy(t);}
    }
}
