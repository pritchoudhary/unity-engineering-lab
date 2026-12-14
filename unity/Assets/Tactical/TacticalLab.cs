using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using EngineeringLab.Missions;
using EngineeringLab.Experience;

namespace EngineeringLab.Tactical
{
    public sealed class TacticalLab : MonoBehaviour
    {
        public int kind, job, tick;
        public Camera view;
        public GameObject[] stages, tiles, walls;
        public Transform[] actors, markers, controls;
        public LineRenderer[] lines, rays;
        public Material[] palette;
        public double setting=5;
        public bool failure, stress, running;
        [NonSerialized] public Point control=new Point(5,4), probe=new Point(1.273,.735);
        public int selected=54, inspected=-1, cursor;
        [NonSerialized] public InfluenceResult[] influence;
        [NonSerialized] public CoverResult[] cover;
        [NonSerialized] public SquadState[] squad;
        [NonSerialized] public FovState[] fov;
        [NonSerialized] public Route[] hexRoutes;
        [NonSerialized] public Hex[] snapped=new Hex[2];
        public int actions;
        public float UiScale{get;private set;}=1;public int PixelWidth{get;private set;}=1920;public int PixelHeight{get;private set;}=1080;
        float sidebarContent=1200;bool detailView;Vector3 detailTarget;public bool comparison;bool inspect, menu, focus;
        readonly List<Rect> tagRects=new List<Rect>();
        public float FooterHeight {get{return 104;}}
        public float Sidebar=>renderedWidth>=1150?310:260;
        public int[] trialLog=new int[3];
        float orbit=0, elevation=60, zoom=1;
        [NonSerialized] public int renderedWidth=1280,renderedHeight=720;
        public Rect SceneRect {get{return new Rect(Sidebar,190,Mathf.Max(1,renderedWidth-Sidebar),Mathf.Max(1,renderedHeight-190-FooterHeight));}}
        int menuIndex;
        float clock;
        Vector2 scroll, menuScroll;
        GUIStyle label, heading, button, selectedButton, panelStyle;
        Texture2D paper, hover, active;
        static readonly string[] Names={"INFLUENCE / RELAY VALLEY","COVER / LINE-OF-FIRE RANGE","SQUAD / COOPERATIVE CROSSING","SIGHT / EXPLORATION STATION","HEX / FIELD OPERATIONS"};
        public static readonly string[][] Jobs={
            new[]{"Deliver supplies","Choose harvest site","Escape closed gate"},
            new[]{"Two enemy angles","Peek from shelter","Reach fallback shelter"},
            new[]{"Turn formation","Scout opens crossing","Wait for straggler"},
            new[]{"Explore rooms","Look through smoke","Remember hidden target"},
            new[]{"Check movement reach","Place habitat","Cross costly marsh"}
        };
        static readonly string[][] Tasks={
            new[]{"Deliver to the relay. Click the deck to move pressure; Space advances both couriers.","Choose a stocked harvest site. A bright old marker can be empty. Click to move danger.","Leave the threatened corridor. F closes its gate; compare the detour and peak pressure."},
            new[]{"Inspect a cover pad, then move the red observer with right-click. Side angles still matter.","Find shelter that also permits a side peek. Click a pad to inspect its actual sight rays.","Choose cover you can reach. The nearest fenced pad is sealed; a cover label is not a route."},
            new[]{"Click to move the leader. Q/E turns the formation; Space moves its three members.","Scout confirms, engineer opens, carrier follows. Click the scout or press F to withdraw readiness.","Click a regroup point. Space advances everyone; gold is slower. Inspect who is still outside."},
            new[]{"Click a floor tile to explore; arrows move one cell. Grey memory is not current sight.","Look across a smoke curtain. Change opacity, then rescan; transparent-looking is not visible.","Observe the red actor, then press F to move it behind cover. Its ghost must not reveal new truth."},
            new[]{"Click a target hex. Compare six-neighbor distance with a misleading axial estimate.","Drag on the board to position a habitat ghost. Compare independent rounding with cube repair.","Click a destination across the marsh. Compare fewest steps with the same-map travel cost."}
        };
        void Awake(){ Select(0); }
        void OnEnable(){if(Application.isPlaying)Select(job);}
        public void Select(int index)
        {
            scroll=Vector2.zero;job=index;comparison=false;ResetView(); setting=kind==0?5:kind==1?4:kind==2?(job==0?1.2:job==2?1.1:1):kind==3?(job==1?.4:6):job==0?3:job==1?.49:1;
            control=new Point(5,kind==1?8:4);selected=kind==4?HexModel.Index(HexModel.Cells(),new Hex(4,0)):54;
            failure=false;stress=false;inspected=-1;
            for(int i=0;i<3;i++)stages[i].SetActive(i==job);
            ResetTrial();
        }
        public void ResetTrial()
        {
            tick=0;cursor=0;clock=0;running=false;
            squad=new[]{new SquadState(),new SquadState()};fov=new[]{new FovState(),new FovState()};
            if(kind==2){foreach(var s in squad){s.heading=90;if(job==2){s.members=new[]{new Point(7,6),new Point(8,5),new Point(2,3)};s.destination=new Point(8,6);}}}
            if(kind==3 && job==2)foreach(var s in fov)s.enemy=48;
            if(kind==4&&job==1)probe=new Point(Math.Sqrt(3)*setting*1.5,1.5*setting);
            Recompute();
        }
        public void Prepare(bool repair=false)
        {
            if(repair){
                trialLog[job]|=4;failure=false;
                var currentProbe=probe;var leader=squad[0].leader;var destination=squad[0].destination;double heading=squad[0].heading;
                ResetTrial();
                if(kind==4&&job==1){probe=currentProbe;Recompute();}
                if(kind==2){foreach(var team in squad){team.leader=leader;team.destination=destination;team.heading=heading;team.scoutReady=!stress;if(stress&&job==2)team.members[2]=new Point(0,1);}Pose();}
                if(kind==3&&job==2&&stress){foreach(var state in fov)state.enemy=84;Recompute();}
                return;
            }
            trialLog[job]|=1;failure=true;stress=false;inspected=-1;control=new Point(5,kind==1?8:4);if(kind==1)control=new Point(6,8);
            if(kind==2)setting=job==0?1.2:job==2?1.1:1;
            if(kind==4&&job==0)selected=HexModel.Index(HexModel.Cells(),new Hex(-3,3));
            ResetTrial();
        }
        public void Recompute()
        {
            if(kind==0)influence=new[]{InfluenceModel.Evaluate(job,control,setting,failure,stress),InfluenceModel.Evaluate(job,control,setting,false,stress)};
            if(kind==1)cover=new[]{CoverModel.Evaluate(job,control,setting,failure),CoverModel.Evaluate(job,control,setting)};
            if(kind==3)for(int side=0;side<2;side++)FovModel.Scan(fov[side],job,job==1?7:(int)setting,job==1?setting:0,side==0&&failure,stress);
            if(kind==4){snapped[0]=HexModel.Round(probe,failure);snapped[1]=HexModel.Round(probe);var goal=HexModel.Cells()[Mathf.Clamp(selected,0,60)];hexRoutes=new[]{HexModel.Path(new Hex(-4,0),goal,failure,stress),HexModel.Path(new Hex(-4,0),goal,false,stress)};}
            Pose();
        }
        public void Step()
        {
            actions++;tick++;cursor++;
            if(kind==2)for(int side=0;side<2;side++)SquadModel.Step(squad[side],job,setting,side==0&&failure);
            if(kind==3)Recompute(); else Pose();
        }
        public void Stress()
        {
            actions++;trialLog[job]|=2;stress=!stress;
            if(kind==0||kind==1){control=new Point(stress?8:5,kind==1?5:4);cursor=0;Recompute();}
            else if(kind==2){foreach(var s in squad){s.scoutReady=!stress;if(job==2)s.members[2]=new Point(stress?0:1,1);}Pose();}
            else if(kind==3){foreach(var s in fov)if(job==2)s.enemy=stress?84:48;Recompute();}
            else{cursor=0;Recompute();}
        }
        public void SetControl(Point p)
        {
            actions++;p.x=Math.Max(0,Math.Min(10,p.x));p.z=Math.Max(0,Math.Min(8,p.z));
            if(kind==1&&!CoverModel.Clear(p,p,CoverModel.Walls(job),.05))return;
            if(kind==0||kind==1){control=p;cursor=0;Recompute();}
            if(kind==2){foreach(var s in squad)if(job==0)s.leader=p;else if(job==2)s.destination=p;Pose();}
        }
        public void MoveObserver(int cell)
        {
            if(cell<0||cell>=99||FovModel.Wall(cell,stress))return;
            foreach(var s in fov)s.observer=cell;actions++;Recompute();
        }
        public Vector3 World(Point p,float y=.35f){return new Vector3((float)p.x,y,(float)p.z);}
        Route CurrentRoute(int side)
        {
            if(kind==0)return influence[side].route;
            if(kind==1){int c=cover[side].chosen;return c<0?new Route():cover[side].paths[c];}
            return hexRoutes[side];
        }
        public void Pose()
        {
            if(palette==null||palette.Length<8)return;
            int offset=job*99;
            for(int i=0;i<99;i++)if(tiles[offset+i])
            {
                Material mat=palette[0];
                if(kind==0)mat=palette[influence[0].field[i]>.65?3:influence[0].field[i]>.25?4:0];
                if(kind==3)mat=palette[fov[0].current[i]?0:fov[0].known[i]?7:6];
                if(kind==4){var h=HexModel.Cells()[i];int distance=failure?Math.Abs(h.q)+Math.Abs(h.r):Hex.Distance(new Hex(0,0),h);mat=palette[job==0?(distance<=setting?2:0):job==2?(HexModel.Terrain(h,stress)>=99?6:HexModel.Terrain(h,stress)==5?5:HexModel.Terrain(h,stress)==1?2:0):0];}
                tiles[offset+i].GetComponent<Renderer>().sharedMaterial=mat;
            }
            for(int i=0;i<2;i++)lines[job*2+i].gameObject.SetActive(kind==0||kind==1||kind==4&&job==2);
            for(int i=0;i<rays.Length;i++)rays[i].gameObject.SetActive(false);
            if(kind==0||kind==3)foreach(var wall in walls)if(wall&&wall.transform.IsChildOf(stages[job].transform)){if(wall.name=="Door")wall.SetActive(stress);else if(kind==3&&wall.name.StartsWith("Wall_")){int cell=int.Parse(wall.name.Substring(5));wall.GetComponent<Renderer>().enabled=fov[0].known[cell];}}
            if(kind==0||kind==1||kind==4&&job==2)
            {
                for(int side=0;side<2;side++)
                {
                    var path=CurrentRoute(side);var points=new List<Vector3>();
                    foreach(int cell in path.cells){Point p=kind==4?HexModel.Cells()[cell].World():new Point(cell%11,cell/11);points.Add(World(p,.18f+side*.055f));}
                    var line=lines[job*2+side];line.positionCount=points.Count;line.SetPositions(points.ToArray());
                    var actor=actors[job*8+side];actor.gameObject.SetActive(path.found);
                    if(points.Count>0)actor.position=points[Math.Min(cursor,points.Count-1)]+Vector3.up*.55f+(side==1?Vector3.right*.17f:Vector3.zero);
                }
            }
            if(kind==0||kind==1)controls[job].position=World(control,.55f);
            if(kind==1)
            {
                int pad=inspected>=0?inspected:Math.Max(0,cover[0].chosen);var threats=CoverModel.Threats(job,control);int rayIndex=0;
                foreach(var enemy in threats)for(int sample=-1;sample<=1;sample++)
                {
                    var p=CoverModel.Pads[pad];var from=World(enemy,1.0f);var to=World(new Point(p.x+sample*.32,p.z),1.0f);RaycastHit hit;
                    bool blocked=Physics.Linecast(from,to,out hit,1<<8);var line=rays[rayIndex++];line.gameObject.SetActive(true);line.sharedMaterial=palette[blocked?2:3];line.positionCount=2;line.SetPositions(new[]{from,blocked?hit.point:to});
                }
                for(int i=0;i<4;i++){var m=markers[job*4+i];m.localScale=new Vector3(i==pad?.9f:.7f,.04f,i==pad?.9f:.7f);m.GetComponent<Renderer>().sharedMaterial=palette[i==cover[1].chosen?2:4];}
            }
            if(kind==2)
            {
                controls[job].position=World(squad[0].leader,.55f);controls[job].rotation=Quaternion.Euler(0,(float)squad[0].heading,0);
                for(int side=0;side<2;side++)for(int i=0;i<3;i++)actors[job*8+side*3+i].position=World(squad[side].members[i],.6f+side*.08f);
                if(job==0)for(int side=0;side<2;side++)for(int i=0;i<3;i++){var desired=SquadModel.Slot(squad[side].leader,i,squad[side].heading,setting,side==0&&failure);var l=rays[side*3+i];l.gameObject.SetActive(true);l.sharedMaterial=palette[side==0?1:2];l.positionCount=2;l.SetPositions(new[]{World(squad[side].members[i],.2f+side*.04f),World(desired,.2f+side*.04f)});}
                if(job==1){controls[job].position=World(new Point(3,6),.76f);for(int side=0;side<2;side++){actors[job*8+side*3].gameObject.SetActive(false);actors[job*8+side*3+1].position=World(new Point(6,4.8),.6f);actors[job*8+side*3+2].position=World(new Point(squad[side].carrierPassed?8:2,2+side*.5),.6f);}markers[job*4].localScale=new Vector3(.18f,squad[1].engineerReady?.15f:1.5f,2);}
                markers[job*4+1].position=World(squad[0].destination,.1f);
                if(job==2)markers[job*4+1].localScale=new Vector3((float)setting*2,.025f,(float)setting*2);
                if(job==1)markers[job*4+2].GetComponent<Renderer>().sharedMaterial=palette[squad[0].unsafeAttempt?3:2];
            }
            if(kind==3)
            {
                if(job==1){var block=new MaterialPropertyBlock();block.SetColor("_Color",new Color(.65f,.68f,.7f,(float)setting*.55f));foreach(var r in stages[job].GetComponentsInChildren<Renderer>())if(r.name=="Smoke illustration")r.SetPropertyBlock(block);}
                controls[job].position=World(new Point(fov[0].observer%11,fov[0].observer/11),.55f);
                for(int side=0;side<2;side++)
                {
                    int cell=fov[side].lastEnemy;var ghost=actors[job*8+side];ghost.gameObject.SetActive(cell>=0);
                    if(cell>=0)ghost.position=World(new Point(cell%11,cell/11),.6f+side*.12f)+(side==1?Vector3.right*.2f:Vector3.zero);
                }
                markers[job*4].position=World(new Point(fov[0].enemy%11,fov[0].enemy/11),.6f);markers[job*4].gameObject.SetActive(inspect);
                for(int i=0;i<walls.Length;i++)if(walls[i]&&walls[i].transform.IsChildOf(stages[job].transform)&&walls[i].name=="Door")walls[i].SetActive(stress);
            }
            if(kind==4 && job!=2)
            {
                if(job==0)for(int side=0;side<2;side++){var boundary=HexModel.Cells().FindAll(h=>(side==0&&failure?Math.Abs(h.q)+Math.Abs(h.r):Hex.Distance(new Hex(0,0),h))==(int)setting);boundary.Sort((a,b)=>Math.Atan2(a.World().z,a.World().x).CompareTo(Math.Atan2(b.World().z,b.World().x)));var line=lines[job*2+side];line.gameObject.SetActive(true);line.loop=true;line.positionCount=boundary.Count;var points=new Vector3[boundary.Count];for(int i=0;i<boundary.Count;i++)points[i]=World(boundary[i].World(),.17f+side*.07f);line.SetPositions(points);}
                for(int side=0;side<2;side++){Hex h=job==1?snapped[side]:HexModel.Cells()[selected];markers[job*4+side].position=World(h.World(),.35f+side*.35f);}
                controls[job].position=World(job==1?probe:new Hex(0,0).World(),.5f);
            }
            ApplyView();
        }
        public LessonCard Card {get{return LessonCards.Get(0,kind,job);}}
        public void SetComparison(bool value){if(value)detailView=false;comparison=value;ApplyView();}
        public void ApplyView(){if(actors==null)return;for(int j=0;j<3;j++){for(int i=0;i<8;i++){bool reference=kind==2?i>=3:i==1;foreach(var r in actors[j*8+i].GetComponentsInChildren<Renderer>(true))r.enabled=!reference||comparison;}lines[j*2+1].enabled=comparison;if(kind==4&&job<2)foreach(var r in markers[j*4+1].GetComponentsInChildren<Renderer>(true))r.enabled=comparison;}if(kind==2&&job==0)for(int i=3;i<6;i++)rays[i].enabled=comparison;}
        public void CompareMethods(){Prepare();SetComparison(true);}
        public void Demonstrate(){if(CanRehearse()){running=!running;return;}if(kind==3){Step();return;}if(kind==4&&job==0)selected=HexModel.Index(HexModel.Cells(),new Hex(-3,3));if(kind==4&&job==1)probe=new Point(Math.Sqrt(3)*.49*1.5,1.5*.49);Recompute();}
        bool CanRehearse(){return kind<3||kind==4&&job==2;}
        void OnApplicationFocus(bool focused){if(!focused){running=false;}}
        void Update()
        {
            if(menu)
            {
                if(Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Escape))menu=false;
                if(Input.GetKeyDown(KeyCode.DownArrow))menuIndex=(menuIndex+1)%LabScenes.Names.Length;
                if(Input.GetKeyDown(KeyCode.UpArrow))menuIndex=(menuIndex+LabScenes.Names.Length-1)%LabScenes.Names.Length;
                if(Input.GetKeyDown(KeyCode.Return))SceneManager.LoadScene(LabScenes.Names[menuIndex]);return;
            }
            if(Input.GetKeyDown(KeyCode.Tab))focus=!focus;
            if(Input.GetKeyDown(KeyCode.Home)){ResetView();}
            if(Input.GetKeyDown(KeyCode.Space)&&(CanRehearse()||kind==3))Step();if(Input.GetKeyDown(KeyCode.R))ResetTrial();if(Input.GetKeyDown(KeyCode.F))Stress();
            if(Input.GetKeyDown(KeyCode.I)){inspect=!inspect;Pose();}
            if(Input.GetKeyDown(KeyCode.M))OpenMenu();if(Input.GetKeyDown(KeyCode.C)){if(comparison)SetComparison(false);else CompareMethods();}
            if(Input.GetKeyDown(KeyCode.Alpha1))Select(0);if(Input.GetKeyDown(KeyCode.Alpha2))Select(1);if(Input.GetKeyDown(KeyCode.Alpha3))Select(2);
            if(kind==2&&job==0&&(Input.GetKeyDown(KeyCode.Q)||Input.GetKeyDown(KeyCode.E))){foreach(var s in squad)s.heading+=(Input.GetKeyDown(KeyCode.Q)?-15:15);Pose();}
            int dx=Input.GetKeyDown(KeyCode.LeftArrow)?-1:Input.GetKeyDown(KeyCode.RightArrow)?1:0,dz=Input.GetKeyDown(KeyCode.UpArrow)?1:Input.GetKeyDown(KeyCode.DownArrow)?-1:0;
            if(dx!=0||dz!=0){if(kind==4){if(job==1){probe=new Point(probe.x+dx*.15,probe.z+dz*.15);Recompute();}else{var old=HexModel.Cells()[selected];int next=HexModel.Index(HexModel.Cells(),new Hex(old.q+dx,old.r+dz));if(next>=0){selected=next;cursor=0;Recompute();}}}else if(kind==3){int x=fov[0].observer%11,z=fov[0].observer/11;MoveObserver(Mathf.Clamp(z+dz,0,8)*11+Mathf.Clamp(x+dx,0,10));}else SetControl(new Point((kind==2?(job==2?squad[0].destination.x:squad[0].leader.x):control.x)+dx*.5,(kind==2?(job==2?squad[0].destination.z:squad[0].leader.z):control.z)+dz*.5));}
            if(Input.GetKeyDown(KeyCode.V)&&kind==1){inspected=(inspected+1)%4;Pose();}
            if(Input.GetKeyDown(KeyCode.P)&&CanRehearse())running=!running;
            if(running){clock+=Time.unscaledDeltaTime;while(clock>=.5f){clock-=.5f;Step();if(tick>=60)running=false;}}
        }
        void Pointer(Event e,Rect world)
        {
            if(menu||!world.Contains(e.mousePosition))return;
            if(e.type==EventType.ScrollWheel){zoom=Mathf.Clamp(zoom+e.delta.y*.025f,.65f,1.65f);e.Use();return;}
            if(e.type==EventType.MouseDrag&&e.button==2){orbit+=e.delta.x*.35f;elevation=Mathf.Clamp(elevation+e.delta.y*.3f,30,80);e.Use();return;}
            if(!(e.type==EventType.MouseDown||e.type==EventType.MouseDrag)||e.button==2)return;
            Physics.SyncTransforms();Ray ray=view.ViewportPointToRay(new Vector3((e.mousePosition.x-world.x)/world.width,1-(e.mousePosition.y-world.y)/world.height,0));RaycastHit hit;
            if(!Physics.Raycast(ray,out hit,150,(1<<9)|1))return;
            var t=hit.collider.transform;while(t.parent&&!t.name.StartsWith("Cell_")&&!t.name.StartsWith("Pad_")&&t.name!="Scout")t=t.parent;
            Point p=new Point(hit.point.x,hit.point.z);
            if(kind==0)SetControl(p);
            if(kind==1){if(t.name.StartsWith("Pad_")&&e.button==0){inspected=int.Parse(t.name.Substring(4));actions++;Pose();}else if(e.button==1)SetControl(p);}
            if(kind==2){if(job==1){if(t.name=="Scout")Stress();}else SetControl(p);}
            if(kind==3&&t.name.StartsWith("Cell_"))MoveObserver(int.Parse(t.name.Substring(5)));
            if(kind==4){if(job==1){probe=p;snapped[0]=HexModel.Round(probe,failure);snapped[1]=HexModel.Round(probe);actions++;Pose();}else if(t.name.StartsWith("Cell_")){selected=int.Parse(t.name.Substring(5));cursor=0;actions++;Recompute();}}
            e.Use();
        }
        Texture2D Texture(Color c){var t=new Texture2D(32,32,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Bilinear;
            for(int y=0;y<32;y++)for(int x=0;x<32;x++){float dx=Mathf.Max(7-x,0,x-24),dy=Mathf.Max(7-y,0,y-24);var pixel=c;pixel.a*=Mathf.Clamp01(7.5f-Mathf.Sqrt(dx*dx+dy*dy));t.SetPixel(x,y,pixel);}t.Apply();return t;}
        void Styles()
        {
            if(label!=null)return;
            paper=Texture(new Color(.055f,.09f,.12f));hover=Texture(new Color(.15f,.23f,.26f));active=Texture(new Color(.2f,.48f,.44f));
            label=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};label.normal.textColor=new Color(.91f,.95f,.92f);
            heading=new GUIStyle(label){fontSize=23,fontStyle=FontStyle.Bold};
            button=new GUIStyle(GUI.skin.button){fontSize=16,wordWrap=true,padding=new RectOffset(10,10,3,3),border=new RectOffset(9,9,9,9)};
            button.normal.background=hover;button.normal.textColor=Color.white;button.hover.background=active;button.active.background=active;button.focused.background=active;
            panelStyle=new GUIStyle{normal={background=paper},border=new RectOffset(9,9,9,9)};
            selectedButton=new GUIStyle(button);selectedButton.normal.background=active;
        }
        void Panel(Rect r){GUI.Box(r,GUIContent.none,panelStyle);}
        void Text(Rect r,string value,bool big=false){GUI.Label(r,value,big?heading:label);}
        bool Button(Rect r,string text,bool chosen=false){return GUI.Button(r,text,chosen?selectedButton:button);}
        public string Evidence(int side)
        {
            if(kind==0){var s=influence[side];return (s.route.found?"Route "+(s.route.cells.Count-1)+" steps / peak pressure "+s.peak.ToString("F2"):"No route")+(job==1?"\nChosen stock site "+(s.destination==47?"EMPTY":s.destination==19?"NORTH":"SOUTH"):"\nCursor "+cursor+" / weighted cost "+s.route.cost.ToString("F1"));}
            if(kind==1){var c=cover[side];int i=c.chosen;return i<0?"No valid cover":("Choose pad "+(i+1)+" / exposed rays "+c.exposed[i]+"\nReachable "+c.reachable[i]+" / firing peek "+c.peek[i]);}
            if(kind==2){var s=squad[side];return job==0?"Formation error "+SquadModel.FormationError(s,setting).ToString("F2")+" m / tick "+s.tick:job==1?"Scout "+s.scoutReady+" / gate "+s.engineerReady+"\nCarrier passed "+s.carrierPassed+" / premature command "+s.unsafeAttempt:"Inside regroup radius "+SquadModel.Ready(s,setting)+"/3\nDeparture released "+(s.phase==2)+" / tick "+s.tick;}
            if(kind==3){var s=fov[side];int visible=Array.FindAll(s.current,a=>a).Length,known=Array.FindAll(s.known,a=>a).Length;return "Current "+visible+" / remembered "+known+" cells\nActor report "+(s.lastEnemy<0?"unknown":s.lastEnemy.ToString())+" / live sight "+s.current[s.enemy];}
            if(job==0){var h=HexModel.Cells()[selected];return "Target ("+h.q+", "+h.r+") / range "+(int)setting+"\nDistance "+(side==0&&failure?Math.Abs(h.q)+Math.Abs(h.r):Hex.Distance(new Hex(0,0),h));}
            if(job==1)return "Snap ("+snapped[side].q+", "+snapped[side].r+")\nCursor distance "+Point.Distance(probe,snapped[side].World()).ToString("F2")+" m";
            return hexRoutes[side].found?"Route "+(hexRoutes[side].cells.Count-1)+" steps\nActual terrain cost "+HexModel.ActualCost(hexRoutes[side],stress):"No route";
        }
        string Why()
        {
            if(kind==0)return "HOW: nonnegative weighted paths and stock-aware attraction use the same sampled radial pressure field. Resource site0 has zero authoritative stock.\n\nTRY: prepare failure, then repair. Move pressure and compare detour/peak risk; close the corridor gate with F.\n\nUSE: authored game influence fields. A scalar field is not a safety guarantee, dynamic crowd simulation or perception engine.\n\nUNITY: tile materials, Collider picking, Transform couriers and LineRenderers. No NavMesh is claimed.";
            if(kind==1)return "HOW: three body samples per opponent audit exposure; a side peek and body-clear route are separate conditions. Click pads; right-click moves the primary opponent.\n\nINSPECTED PAD: "+(inspected>=0?(inspected+1).ToString():"chosen")+". Coral rays are clear; blue rays hit an actual wall Collider.\n\nUSE: small game cover sets. No ballistic penetration, stance animation, moving cover or combat guarantee.\n\nUNITY: actual Physics.Linecast is drawn; the pure axis-aligned segment model is checked separately against those Colliders.";
            if(kind==2)return "HOW: formation offsets belong to the leader frame; cooperative actions wait on named readiness conditions; regroup requires every member, not the centroid.\n\nTRY: Q/E rotates the leader. Withdraw the scout with F. At regroup, the slow gold member must arrive before departure.\n\nUSE: small authored team coordination. This does not solve collision-free motion, formation pathfinding, production networking or distributed ownership.\n\nUNITY: Transform frames and discrete action/arrival events; both colored teams share the same inputs.";
            if(kind==3)return "HOW: current visibility scans an authored grid. Opaque touched corners block conservatively; smoke accumulates opacity. Remembered tiles and last-seen reports are separate from current sight.\n\nTRY: click tiles, adjust range or smoke, and move the target behind cover with F. Red truth is visible only in this inspector; coral/blue markers are the named methods’ reports.\n\nUSE: turn-based room exploration and game fog. No soft shadows, eye-height geometry or physical smoke rendering.\n\nUNITY: material fog tiles, Collider cell picking and explicit cached knowledge; not a 3D renderer visibility query.";
            return "HOW: axial hex neighbors have a cube distance. World snapping repairs the largest rounding error. Weighted search optimizes terrain cost, not just step count.\n\nTRY: target (-3, 3) for a range disagreement; drag across a cell seam; route a convoy across the marsh. F floods the central marsh strip.\n\nUSE: small tactical grids and modular layouts. Uniform hex sizing, point units and fixed terrain are authored; this is not production mesh/navigation generation.\n\nUNITY: original hex-prism Mesh, Collider picking, module ghost Transforms and route LineRenderers.";
        }
        void Tag(Vector3 position,string caption,float width=88)
        {
            var p=view.WorldToScreenPoint(position)/UiScale;var scene=SceneRect;
            var r=new Rect(Mathf.Clamp(p.x-width/2,4,scene.width-width-4),Mathf.Clamp(renderedHeight-p.y-28,240,scene.yMax-30),width,25);
            for(int attempt=0;attempt<8;attempt++){
                if(!tagRects.Exists(old=>old.Overlaps(r))){tagRects.Add(r);Panel(r);Text(new Rect(r.x+4,r.y+1,r.width-8,24),caption);return;}
                r.y-=28;if(r.y<240)return;
            }
        }
        void Tune(int direction)
        {
            double step=kind==2||kind==3&&job==1||kind==4&&job==1?.1:1;
            double min=kind==2?.4:kind==3&&job==1?.1:kind==4&&job==1?.1:1,max=kind==4&&job==0?4:kind==2?2.5:kind==3&&job==1?1:kind==4&&job==1?.9:8;
            setting=Math.Max(min,Math.Min(max,Math.Round(setting+direction*step,2)));ResetTrial();
        }
        public void DetailView(){detailView=!detailView;detailTarget=kind==1&&inspected>=0?World(CoverModel.Pads[inspected],.5f):kind==4&&job!=1?World(HexModel.Cells()[selected].World(),.5f):controls[job].position;SetComparison(false);}
        public void ResetView(){detailView=false;orbit=0;elevation=kind==2?50:60;zoom=1;}
        public void PlanView(){orbit=0;elevation=90;zoom=1;FrameScene();}
        public void AngledView(){orbit=-15;elevation=45;zoom=1;FrameScene();}
        void CameraControls(){var r=SceneRect;float x=r.x+12,y=146;Panel(new Rect(x-4,y-4,502,44));if(Button(new Rect(x,y,78,36),"Plan"))PlanView();if(Button(new Rect(x+82,y,88,36),"Angled"))AngledView();if(Button(new Rect(x+174,y,52,36),"+"))zoom=Mathf.Max(.55f,zoom-.12f);if(Button(new Rect(x+230,y,52,36),"−"))zoom=Mathf.Min(1.65f,zoom+.12f);if(Button(new Rect(x+286,y,88,36),detailView?"Overview":"Detail"))DetailView();if(Button(new Rect(x+378,y,112,36),"Reset view"))ResetView();}
        public void FrameScene()
        {
            var r=SceneRect;float h=renderedHeight;view.rect=new Rect(r.x/renderedWidth,FooterHeight/h,r.width/renderedWidth,r.height/h);view.aspect=r.width/r.height;
            Vector3 target=kind==4?new Vector3(0,.65f,0):new Vector3(5,.65f,4);
            if(detailView)target=detailTarget;var rotation=Quaternion.Euler(elevation,orbit,0);view.transform.position=target-rotation*Vector3.forward*26;view.transform.rotation=rotation;
            float size=0;Vector3 half=kind==4?new Vector3(8.7f,1.5f,7.4f):new Vector3(6.35f,1.5f,5.35f);
            for(int n=0;n<8;n++){var corner=target+Vector3.Scale(half,new Vector3((n&1)==0?-1:1,(n&2)==0?-1:1,(n&4)==0?-1:1));var local=view.transform.InverseTransformPoint(corner);size=Mathf.Max(size,Mathf.Abs(local.y),Mathf.Abs(local.x)/view.aspect);}
            view.orthographicSize=(detailView?2.2f:size*1.04f)*zoom;
        }
        string InputHint(){return kind==0?"Click / drag pressure · arrows move emitter":kind==1?"Click a pad · right-click observer · V next pad":kind==2?job==0?"Click leader · Q/E rotate · arrows move":job==1?"Click scout to withdraw readiness":"Click regroup point · arrows move it":kind==3?"Click floor / arrows to explore":job==1?"Drag placement ghost · arrows nudge":"Click a target hex · arrows move target";}
        void OpenMenu(){menu=true;running=false;menuIndex=Array.IndexOf(LabScenes.Names,SceneManager.GetActiveScene().name);menuScroll.y=Mathf.Max(0,menuIndex/2*42-100);}
        void OnGUI()
        {
            PixelWidth=Screen.width;PixelHeight=Screen.height;UiScale=Mathf.Max(1,Mathf.Min(PixelWidth/1280f,PixelHeight/720f));
            var oldMatrix=GUI.matrix;GUI.matrix=Matrix4x4.Scale(new Vector3(UiScale,UiScale,1));Styles();
            renderedWidth=Mathf.RoundToInt(PixelWidth/UiScale);renderedHeight=Mathf.RoundToInt(PixelHeight/UiScale);
            float w=renderedWidth,h=renderedHeight;FrameScene();Pointer(Event.current,SceneRect);
            Panel(new Rect(0,0,w,90));Text(new Rect(18,10,w-310,32),Names[kind],true);
            if(Button(new Rect(w-294,8,170,36),inspect?"Task / guide [I]":"How / why [I]"))inspect=!inspect;
            if(Button(new Rect(w-114,8,100,36),"All labs [M]"))OpenMenu();
            for(int i=0;i<3;i++)if(Button(new Rect(12+i*(w-24)/3f,50,(w-36)/3f,36),Jobs[kind][i],i==job))Select(i);
            Panel(new Rect(Sidebar,90,w-Sidebar,100));
            if(comparison){Text(new Rect(Sidebar+12,94,(w-Sidebar)/2-20,48),"TEST: "+(failure?Card.Shortcut:Card.Reference));Text(new Rect(Sidebar+(w-Sidebar)/2+6,94,(w-Sidebar)/2-18,48),"REFERENCE: "+Card.Reference);}
            else Text(new Rect(Sidebar+12,94,w-Sidebar-24,48),"METHOD: "+(failure?Card.Shortcut:Card.Reference));
            CameraControls();
            Panel(new Rect(0,90,Sidebar,h-90-FooterHeight));
            float content=Sidebar-36,sy=4;
            scroll=GUI.BeginScrollView(new Rect(6,96,Sidebar-12,h-102-FooterHeight),scroll,new Rect(0,0,Sidebar-32,sidebarContent));
            void Paragraph(string value,bool large=false){float height=Mathf.Max(26,(large?heading:label).CalcHeight(new GUIContent(value),content-10));Text(new Rect(6,sy,content-10,height),value,large);sy+=height+12;}
            Paragraph("YOUR TASK",true);Paragraph(Card.Goal);Paragraph("DO  "+Card.Do);Paragraph("LOOK FOR  "+Card.Watch);
            if(kind==1){for(int pad=0;pad<4;pad++){if(Button(new Rect(6+(pad%2)*(content-6)/2,sy+(pad/2)*44,(content-14)/2,38),"Shelter "+(pad+1),inspected==pad)){inspected=pad;Pose();}}sy+=96;}
            Paragraph("CURRENT RESULT",true);Paragraph(Evidence(0));if(comparison){Paragraph("REFERENCE RESULT",true);Paragraph(Evidence(1));}
            Paragraph((kind==0?"Danger cost":kind==1?"Exposure penalty":kind==2?"Formation setting":kind==3?"Sight / smoke setting":"Grid setting")+": "+setting.ToString("0.##"));
            GUI.enabled=!(kind==2&&job==1||kind==4&&job==2);if(Button(new Rect(6,sy,(content-16)/2,38),"− smaller"))Tune(-1);if(Button(new Rect(10+(content-16)/2,sy,(content-16)/2,38),"+ larger"))Tune(1);GUI.enabled=true;sy+=50;
            if(Button(new Rect(6,sy,content-10,58),(stress?"Undo: ":"Try: ")+Card.Difficulty))Stress();sy+=70;
            if(inspect){Paragraph("CONTROLS",true);Paragraph(InputHint()+". Space steps; P runs/pause; Home resets the view.");Paragraph("HOW / WHY",true);Paragraph(Why());}else Paragraph("Open How / why for the model, limits and Unity mapping.");
            sidebarContent=sy+8;GUI.EndScrollView();
            Panel(new Rect(0,h-FooterHeight,w,FooterHeight));float bw=(w-42)/4f,y=h-98;
            if(Button(new Rect(12,y,bw,42),running?"Pause":Card.Action))Demonstrate();
            if(Button(new Rect(18+bw,y,bw,42),comparison?"Focus current":"Compare methods [C]")){if(comparison)SetComparison(false);else CompareMethods();}
            if(Button(new Rect(24+2*bw,y,bw,42),failure?"Use reference rule":"How / why")){if(failure)Prepare(true);else inspect=!inspect;}
            if(Button(new Rect(30+3*bw,y,bw,42),"Reset scenario [R]"))Select(job);
            Text(new Rect(16,h-50,w-32,46),comparison&&!failure?"Both use "+Card.Reference+"; matching results are expected.":comparison?"Same inputs, named methods. Inspect their results in the task panel.":"Drag the highlighted control. Detail brings it closer; Overview returns to the whole task.");
            if(menu){Panel(new Rect(0,90,w,h-90));menuScroll=GUI.BeginScrollView(new Rect(12,96,w-24,h-108),menuScroll,new Rect(0,0,w-48,((LabScenes.Names.Length+1)/2)*42+16));for(int i=0;i<LabScenes.Names.Length;i++)if(Button(new Rect(i%2*(w-52)/2f,4+i/2*42,(w-64)/2f,38),(i==menuIndex?"> ":"")+LabScenes.Titles[i],i==menuIndex))SceneManager.LoadScene(LabScenes.Names[i]);GUI.EndScrollView();}
            GUI.matrix=oldMatrix;
        }
        void OnDestroy(){if(paper)Destroy(paper);if(hover)Destroy(hover);if(active)Destroy(active);}
    }
}
