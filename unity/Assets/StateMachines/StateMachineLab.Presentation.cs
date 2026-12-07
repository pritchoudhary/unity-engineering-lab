using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.StateMachines {
 public sealed partial class StateMachineLab {
  readonly List<Material> materials=new List<Material>();readonly List<Texture2D> uiTextures=new List<Texture2D>();
  GameObject stage;Camera cameraView;Transform actor,gate,beacon,chargeCore,pulse;Material statusMat;
  float styledScale;
  Vector2 scroll;bool menu;int pointerControl;GUIStyle body,title,eyebrow,button,primary,panel,chip;
  readonly Color Ink=new Color(.045f,.075f,.095f),Deck=new Color(.13f,.21f,.24f),Teal=new Color(.34f,.84f,.75f),Amber=new Color(.98f,.62f,.3f),Cream=new Color(.87f,.92f,.91f);
  float UiScale=>Mathf.Clamp(Screen.height/850f,1,1.5f);
  float PanelPixels=>Mathf.Min(Screen.width*.42f,380*UiScale);
  string Goal=>completed?"All objectives verified":failed?"Attempt ended — retry to learn the timing":Goals[lesson][Mathf.Min(goalPhase,Goals[lesson].Length-1)];
  void ClearArt(){if(stage){stage.SetActive(false);Destroy(stage);}foreach(var m in materials)if(m)Destroy(m);materials.Clear();actor=gate=beacon=chargeCore=pulse=null;}
  Material Mat(Color c){var shader=Shader.Find("EngineeringLab/Studio")??Shader.Find("Unlit/Color");var m=new Material(shader);m.color=c;materials.Add(m);return m;}
  Transform Shape(string name,Vector3 p,Vector3 size,Color color,PrimitiveType type=PrimitiveType.Cube){var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(stage.transform);go.transform.position=p;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=Mat(color);return go.transform;}
  void BuildStage(){ClearArt();stage=new GameObject("FSM / "+Titles[lesson]);
   var cam=new GameObject("Scenario camera");cam.transform.SetParent(stage.transform);cameraView=cam.AddComponent<Camera>();cameraView.clearFlags=CameraClearFlags.SolidColor;cameraView.backgroundColor=Ink;cameraView.orthographic=true;cameraView.nearClipPlane=.1f;cameraView.farClipPlane=100;
   var sun=new GameObject("Soft key light");sun.transform.SetParent(stage.transform);var light=sun.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;sun.transform.rotation=Quaternion.Euler(48,-30,0);
   Shape("Floating foundation",new Vector3(0,-.35f,0),new Vector3(15,.55f,11),Ink);Shape("Deck",new Vector3(0,-.07f,0),new Vector3(14,.16f,10),Deck);
   for(int i=-3;i<=3;i++)Shape("Deck seam",new Vector3(i*2,.025f,0),new Vector3(.025f,.015f,10),new Color(.23f,.33f,.36f));
   for(int z=-1;z<=1;z+=2){Shape("Edge inlay",new Vector3(0,.04f,z*4.7f),new Vector3(13.4f,.03f,.04f),Teal);for(int x=-6;x<=6;x+=2)Shape("Locator tick",new Vector3(x,.04f,z*4.5f),new Vector3(.12f,.03f,.22f),Cream);}
   if(lesson==0){
    Shape("Storage A",new Vector3(-4,.8f,2),new Vector3(2.2f,1.6f,2.4f),new Color(.32f,.4f,.42f));Shape("Storage B",new Vector3(4,.65f,-2.5f),new Vector3(2.8f,1.3f,1.5f),new Color(.32f,.4f,.42f));
    for(int i=0;i<7;i++)Shape("Patrol route",new Vector3(-4+i*1.3f,.06f,0),new Vector3(.6f,.035f,.12f),new Color(.35f,.53f,.55f));
    actor=Shape("Watch unit",new Vector3(-2,.65f,0),new Vector3(1,1.1f,1.2f),new Color(.24f,.39f,.44f));Part(actor,"Ceramic shell",new Vector3(0,.5f,0),new Vector3(.75f,.13f,.9f),Cream);var strip=Part(actor,"Status light",new Vector3(0,.2f,-.61f),new Vector3(.6f,.12f,.04f),Teal);statusMat=strip.GetComponent<Renderer>().sharedMaterial;
    beacon=Shape("Intruder beacon — click to reveal or hide",new Vector3(3,.65f,2.4f),new Vector3(.8f,1.3f,.8f),Amber,PrimitiveType.Capsule);Shape("Observation pad",new Vector3(3,.05f,2.4f),new Vector3(2,.08f,2),new Color(.35f,.29f,.21f));
   }else if(lesson==1){
    Shape("Left gantry",new Vector3(-2.8f,2,1),new Vector3(.45f,4,.65f),new Color(.37f,.5f,.54f));Shape("Right gantry",new Vector3(2.8f,2,1),new Vector3(.45f,4,.65f),new Color(.37f,.5f,.54f));Shape("Crossbar",new Vector3(0,4,1),new Vector3(6,.4f,.65f),Cream);
    gate=Shape("Sliding safety gate",new Vector3(0,1.95f,1),new Vector3(5.1f,3.5f,.32f),new Color(.22f,.43f,.47f));for(int i=-2;i<=2;i++)Part(gate,"Gate rib",new Vector3(i*.19f,0,-.55f),new Vector3(.025f,.85f,.08f),new Color(.4f,.59f,.6f));
    for(int x=-3;x<=3;x++)Shape("Threshold marking",new Vector3(x,.04f,-.3f),new Vector3(.35f,.03f,.45f),Amber);
    beacon=Shape("Sensor cargo — click to block or clear",new Vector3(-4,.55f,-1.2f),new Vector3(1,1.1f,1),Amber);Part(beacon,"Cargo strap",new Vector3(0,.02f,-.51f),new Vector3(.16f,.95f,.03f),Ink);
    Shape("Door console",new Vector3(-4,.75f,2),new Vector3(.7f,1.5f,.5f),new Color(.25f,.4f,.42f));
   }else{
    Shape("Firing lane",new Vector3(0,.035f,0),new Vector3(11,.035f,2.1f),new Color(.19f,.3f,.32f));
    Shape("Launcher base",new Vector3(-3,.4f,0),new Vector3(1.8f,.8f,1.8f),new Color(.24f,.34f,.39f));chargeCore=Shape("Launcher core — hold then release",new Vector3(-3,1.1f,0),Vector3.one*.85f,Teal,PrimitiveType.Sphere);Shape("Barrel",new Vector3(-2,1,0),new Vector3(1.6f,.25f,.4f),Cream);
    Shape("Target stand",new Vector3(4,1,0),new Vector3(.18f,2,.18f),Cream);beacon=Shape("Pulse target",new Vector3(4,2,0),new Vector3(.35f,2,2),Amber);pulse=Shape("Pulse evidence",new Vector3(0,1.2f,0),Vector3.one*.25f,Teal,PrimitiveType.Sphere);
   }FitCamera();Pose();
  }
  Transform Part(Transform parent,string name,Vector3 p,Vector3 size,Color c){var t=Shape(name,Vector3.zero,size,c);t.SetParent(parent,false);t.localPosition=p;return t;}
  void FitCamera(){if(!cameraView)return;cameraView.rect=new Rect(0,0,1-PanelPixels/Screen.width,1);cameraView.transform.position=lesson==1?new Vector3(8,9,-15):new Vector3(9,13,-16);cameraView.transform.LookAt(new Vector3(0,.6f,0));cameraView.orthographicSize=Mathf.Max(6.5f,8.4f/Mathf.Max(.35f,cameraView.aspect));}
  void Pose(){if(!stage||model==null)return;
   if(lesson==0&&actor){float x=model.state=="Chase"?1.5f:model.state=="Search"?0:-2;actor.position=new Vector3(x,.65f,0);beacon.GetComponent<Renderer>().sharedMaterial.color=sight?Amber:new Color(.28f,.34f,.36f);statusMat.color=model.state=="Alert"?Amber:model.state=="Chase"?new Color(.95f,.3f,.25f):Teal;}
   if(lesson==1&&gate){if(model.state!=lastDoorState){gateOrigin=gateFraction;lastDoorState=model.state;}float q=Mathf.Clamp01((float)model.age/timing);gateFraction=model.state=="Open"?1:model.state=="Closed"?0:model.state=="Opening"?Mathf.Lerp(gateOrigin,1,q):Mathf.Lerp(gateOrigin,0,q);gate.position=new Vector3(gateFraction*5.4f,1.95f,1);beacon.position=new Vector3(model.blocked?0:-4,.55f,-1.2f);}
   if(lesson==2&&chargeCore){float q=model.state=="Charging"?Mathf.Clamp01((float)model.age/timing):0;chargeCore.localScale=Vector3.one*(.85f+q*.45f);chargeCore.GetComponent<Renderer>().sharedMaterial.color=q>=1?Amber:Teal;pulse.gameObject.SetActive(model.shots>0);pulse.position=new Vector3(3.5f,1.8f,0);}
  }
  Texture2D Swatch(Color c){var t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();uiTextures.Add(t);return t;}
  void Styles(){if(body==null){var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");body=new GUIStyle(GUI.skin.label){font=font,fontSize=16,wordWrap=true,padding=new RectOffset(0,0,3,5)};body.normal.textColor=Cream;
   title=new GUIStyle(body){fontSize=27,fontStyle=FontStyle.Bold};eyebrow=new GUIStyle(body){fontSize=12};eyebrow.normal.textColor=Teal;
   button=new GUIStyle(GUI.skin.button){font=font,fontSize=16,wordWrap=true,padding=new RectOffset(12,12,12,12),margin=new RectOffset(0,0,4,4),border=new RectOffset(0,0,0,0)};
   button.normal.background=Swatch(new Color(.16f,.25f,.29f));button.normal.textColor=Cream;button.hover.background=Swatch(new Color(.23f,.36f,.4f));button.hover.textColor=Color.white;button.active.background=Swatch(new Color(.28f,.5f,.48f));button.active.textColor=Color.white;button.focused.background=button.hover.background;button.focused.textColor=Color.white;
   primary=new GUIStyle(button);primary.normal.background=Swatch(Teal);primary.normal.textColor=Ink;
   panel=new GUIStyle(GUI.skin.box){padding=new RectOffset(20,20,16,20)};panel.normal.background=Swatch(new Color(.065f,.105f,.13f));chip=new GUIStyle(body){fontSize=20,fontStyle=FontStyle.Bold};chip.normal.textColor=Amber;
   }
   if(Mathf.Abs(styledScale-UiScale)<.001f)return;styledScale=UiScale;
   body.fontSize=Mathf.RoundToInt(17*UiScale);body.padding=new RectOffset(0,0,Mathf.RoundToInt(3*UiScale),Mathf.RoundToInt(5*UiScale));
   title.fontSize=Mathf.RoundToInt(28*UiScale);eyebrow.fontSize=Mathf.RoundToInt(14*UiScale);chip.fontSize=Mathf.RoundToInt(20*UiScale);
   button.fontSize=primary.fontSize=Mathf.RoundToInt(16*UiScale);
   button.padding=primary.padding=new RectOffset(Mathf.RoundToInt(12*UiScale),Mathf.RoundToInt(12*UiScale),Mathf.RoundToInt(12*UiScale),Mathf.RoundToInt(12*UiScale));
   button.margin=primary.margin=new RectOffset(0,0,Mathf.RoundToInt(4*UiScale),Mathf.RoundToInt(4*UiScale));
   panel.padding=new RectOffset(Mathf.RoundToInt(20*UiScale),Mathf.RoundToInt(20*UiScale),Mathf.RoundToInt(16*UiScale),Mathf.RoundToInt(20*UiScale));
  }
  Rect Pixels(Rect r)=>new Rect(Mathf.Round(r.x*UiScale),Mathf.Round(r.y*UiScale),Mathf.Round(r.width*UiScale),Mathf.Round(r.height*UiScale));
  void HandlePointer(){var e=Event.current;pointerControl=GUIUtility.GetControlID(793322,FocusType.Passive);if(e.type==EventType.MouseDown&&e.button==0&&!menu&&e.mousePosition.x<Screen.width-PanelPixels){
    var ray=cameraView.ScreenPointToRay(new Vector2(e.mousePosition.x,Screen.height-e.mousePosition.y));if(Physics.Raycast(ray,out var hit,100)&&IsTarget(hit.transform)){
     if(lesson==2){if(BeginCharge())GUIUtility.hotControl=pointerControl;}else ContextAction();e.Use();}
   }
   if(e.type==EventType.MouseUp&&e.button==0&&GUIUtility.hotControl==pointerControl){GUIUtility.hotControl=0;EndCharge();e.Use();}
  }
  bool IsTarget(Transform t){return lesson==2?chargeCore&&(t==chargeCore||t.IsChildOf(chargeCore)):beacon&&(t==beacon||t.IsChildOf(beacon));}
  void WorldLabel(Vector3 position,string value){var p=cameraView.WorldToScreenPoint(position);float width=Mathf.Min(245,(Screen.width-PanelPixels)/UiScale-20);var rect=new Rect(Mathf.Clamp(p.x/UiScale-width/2,8,(Screen.width-PanelPixels)/UiScale-width-8),Mathf.Clamp((Screen.height-p.y)/UiScale-100,110,Screen.height/UiScale-150),width,62);GUI.Box(Pixels(rect),GUIContent.none,panel);GUI.Label(Pixels(new Rect(rect.x+8,rect.y+4,rect.width-16,rect.height-8)),value,body);}
  void OnGUI(){if(model==null||!cameraView)return;gameWidth=Screen.width;gameHeight=Screen.height;Styles();HandlePointer();float scale=UiScale,w=Screen.width/scale,h=Screen.height/scale,pw=PanelPixels/scale;
   GUI.Label(Pixels(new Rect(22,18,w-pw-44,25)),"ENGINEERING LAB  /  STATE MACHINES",eyebrow);GUI.Label(Pixels(new Rect(22,47,w-pw-44,46)),Titles[lesson],title);
   if(lesson==0)WorldLabel(beacon.position+Vector3.up,"CLICK BEACON / E\n"+(sight?"Hide sighting":"Reveal sighting"));
   if(lesson==1)WorldLabel(beacon.position+Vector3.up,"CLICK CARGO / E\n"+(model.blocked?"Clear sensor":"Block sensor"));
   if(lesson==2)WorldLabel(chargeCore.position+Vector3.up,"HOLD CORE / F\nRelease when charged");
   GUI.Label(Pixels(new Rect(22,h-62,w-pw-44,52)),lesson==0?"Observation events drive this staged patrol; no hidden sight query.":lesson==1?"The sensor guards closure. Time and commands remain separate.":"Charge is input policy. The pulse marker records a successful shot.",body);
   GUILayout.BeginArea(Pixels(new Rect(w-pw,0,pw,h)),panel);scroll=GUILayout.BeginScrollView(scroll);
   GUILayout.Label("12 / FINITE-STATE MACHINES",eyebrow);GUILayout.Label(model.state,title);GUILayout.Label((running?"RUNNING":"PAUSED")+"  ·  "+model.time.ToString("F2")+" s  /  age "+model.age.ToString("F2")+" s",body);
   if(menu){
    GUILayout.Label("CHOOSE A SCENARIO",eyebrow);if(GUILayout.Button("Back to paused scenario",primary))SetMenu(false);
    for(int i=0;i<3;i++)if(GUILayout.Button(Titles[i],button)){SetMenu(false);Select(i);}
    GUILayout.Space(12*UiScale);GUILayout.Label("OTHER ENGINEERING LABS",eyebrow);
    for(int i=0;i<Missions.LabScenes.Names.Length;i++)if(GUILayout.Button(Missions.LabScenes.Titles[i],button)&&Application.CanStreamedLevelBeLoaded("Assets/Scenes/"+Missions.LabScenes.Names[i]+".unity"))SceneManager.LoadScene("Assets/Scenes/"+Missions.LabScenes.Names[i]+".unity");
    GUILayout.EndScrollView();GUILayout.EndArea();return;
   }
   GUILayout.Label(completed?"VERIFIED":failed?"RETRY":"OBJECTIVE "+(goalPhase+1)+" / "+Goals[lesson].Length,eyebrow);GUILayout.Label(Goal,chip);GUILayout.Space(8*UiScale);
   GUI.enabled=!completed&&!failed;if(GUILayout.Button(running?"Pause clock  [Space]":"Start clock  [Space]",primary))ToggleClock();GUI.enabled=!completed&&!failed;
   GUILayout.BeginHorizontal();if(GUILayout.Button("+0.25 s",button))Advance(.25);if(GUILayout.Button("+1 s",button))Advance(1);GUILayout.EndHorizontal();
   if(lesson==0){if(GUILayout.Button(sight?"Hide intruder  [E]":"Reveal intruder  [E]",button))ContextAction();}
   if(lesson==1){GUILayout.BeginHorizontal();if(GUILayout.Button("Open bay",button))Send("Request open");if(GUILayout.Button("Close bay",button))Send("Request close");GUILayout.EndHorizontal();if(GUILayout.Button(model.blocked?"Clear sensor  [E]":"Block sensor  [E]",button))ContextAction();}
   if(lesson==2){GUILayout.Label("Charge "+(model.state=="Charging"?Mathf.Clamp01((float)model.age/timing)*100f:0)+"% (only while Charging)",body);if(GUILayout.Button(model.state=="Charging"?"Release pulse":"Begin charge",button)){if(model.state=="Charging")Send("Release trigger");else Send("Press trigger");}if(GUILayout.Button("Interrupt charge  [X]",button)){holding=false;Send("Interrupt");}}
   GUI.enabled=true;if(GUILayout.Button("Retry challenge",button))Retry();GUILayout.Label(status,body);
   GUILayout.Space(12*UiScale);if(GUILayout.Button("Switch scenario / lab",button))SetMenu(true);
   {
    GUILayout.Label("TIMING POLICY / SECONDS",eyebrow);GUILayout.BeginHorizontal();foreach(float t in new[]{.5f,1.5f,3})if(GUILayout.Button(t.ToString("F1")+" s",button))SetTiming(t);GUILayout.EndHorizontal();GUILayout.Label("Current "+timing.ToString("F2")+" s. Changes reset the challenge.",body);
    GUILayout.Label("FIXED REFERENCE / 1.50 s",eyebrow);GUILayout.Label(reference.state+"  ·  "+reference.transitions+" transitions / "+reference.rejected+" rejected",body);GUILayout.Label("Your policy: "+model.transitions+" transitions / "+model.rejected+" rejected / "+model.shots+" shots",body);
    if(GUILayout.Button("Run analytical stress recipe",button))Stress();GUILayout.Label("TRANSITION EVIDENCE",eyebrow);for(int i=Mathf.Max(0,model.log.Count-8);i<model.log.Count;i++)GUILayout.Label(model.log[i],body);
    GUILayout.Label(lesson==0?"Use: small explicit AI phases. Avoid: competing needs and deeply nested behavior.":lesson==1?"Use: game-object lifecycles. Avoid: real safety control; no physical clearance guarantee.":"Use: charge and cooldown rules. Avoid: concurrent ability/animation orchestration without a richer model.",body);GUILayout.Label("One input, at most one transition. Exact timer boundaries retain elapsed remainder. No NavMesh, physical safety, animation blending or energy simulation is claimed.",body);
   }
   GUILayout.EndScrollView();GUILayout.EndArea();
  }
 }
}
