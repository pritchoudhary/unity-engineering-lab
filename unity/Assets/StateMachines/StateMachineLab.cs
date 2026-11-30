using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.StateMachines {
 public sealed class StateMachineLab:MonoBehaviour {
  public int lesson;public float timing=1.5f;
  public StateMachineModel model,reference;
  readonly List<string> events=new List<string>();readonly List<double> advances=new List<double>();readonly List<Material> materials=new List<Material>();
  GameObject stage;Camera cameraView;Transform subject,gate,signal;Vector2 scroll;bool menu;GUIStyle text,heading,button;
  static readonly string[] Titles={"WAREHOUSE WATCH","LOADING BAY INTERLOCK","PULSE TRAINING RANGE"};
  static readonly string[] Tasks={"Confirm a sustained sighting. Cancel a brief one. Then lose sight and search.","Open the bay, begin closure, block the sensor. Clear it before retrying.","Charge a pulse, release, recover. An early release or interruption cannot fire."};
  void Start(){Select(0);}
  public void Select(int k){lesson=Mathf.Clamp(k,0,2);events.Clear();advances.Clear();Rebuild();BuildStage();}
  public void Send(string e,double dt=0){events.Add(e);advances.Add(dt);model.Send(e,dt,timing);reference.Send(e,dt,1.5);Pose();}
  void Rebuild(){model=new StateMachineModel(lesson);reference=new StateMachineModel(lesson);for(int i=0;i<events.Count;i++){model.Send(events[i],advances[i],timing);reference.Send(events[i],advances[i],1.5);}Pose();}
  public void Stress(){events.Clear();advances.Clear();model=new StateMachineModel(lesson);reference=new StateMachineModel(lesson);StateMachineModel.Stress(model,timing);StateMachineModel.Stress(reference,1.5);Pose();}
  Material Mat(Color c){var m=new Material(Shader.Find("Unlit/Color"));m.color=c;materials.Add(m);return m;}
  Transform Box(string name,Vector3 p,Vector3 size,Color color){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(stage.transform);go.transform.position=p;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=Mat(color);return go.transform;}
  void BuildStage(){if(stage){stage.SetActive(false);Destroy(stage);}foreach(var m in materials)Destroy(m);materials.Clear();stage=new GameObject("Scenario - "+Titles[lesson]);
   var cam=new GameObject("Scenario camera");cam.transform.SetParent(stage.transform);cameraView=cam.AddComponent<Camera>();cameraView.clearFlags=CameraClearFlags.SolidColor;cameraView.backgroundColor=new Color(.035f,.07f,.08f);cameraView.orthographic=true;cameraView.orthographicSize=8;cam.transform.position=new Vector3(8,12,-13);cam.transform.LookAt(new Vector3(0,0,1));
   Box("Slate floor",Vector3.zero,new Vector3(16,.15f,12),new Color(.12f,.22f,.23f));
   for(int i=-3;i<=3;i++)Box("Floor seam",new Vector3(i*2,.1f,0),new Vector3(.025f,.015f,12),new Color(.24f,.34f,.33f));
   if(lesson==0){Box("Storage west",new Vector3(-5,.9f,2),new Vector3(2,1.8f,4),new Color(.3f,.4f,.33f));Box("Storage east",new Vector3(4,.7f,-2),new Vector3(3,1.4f,2),new Color(.3f,.4f,.33f));subject=Box("Patrol unit",new Vector3(-1,.6f,0),new Vector3(.9f,1.2f,.9f),new Color(.5f,.8f,.7f));signal=Box("Sighting beacon",new Vector3(4,.8f,3),new Vector3(.5f,1.6f,.5f),new Color(.95f,.56f,.25f));}
   if(lesson==1){Box("Left frame",new Vector3(-3,2,1),new Vector3(.5f,4,.6f),new Color(.5f,.65f,.6f));Box("Right frame",new Vector3(3,2,1),new Vector3(.5f,4,.6f),new Color(.5f,.65f,.6f));Box("Header",new Vector3(0,4,1),new Vector3(6.5f,.5f,.6f),new Color(.5f,.65f,.6f));gate=Box("Sliding gate",new Vector3(0,2,1),new Vector3(5.5f,3.6f,.35f),new Color(.32f,.55f,.5f));signal=Box("Sensor obstruction",new Vector3(0,.5f,-.5f),Vector3.one,new Color(.95f,.56f,.25f));subject=null;}
   if(lesson==2){Box("Range pedestal",new Vector3(-3,.5f,0),new Vector3(2,1,2),new Color(.28f,.42f,.4f));subject=Box("Charge core",new Vector3(-3,1.5f,0),Vector3.one,new Color(.5f,.85f,.7f));Box("Target stand",new Vector3(4,1,2),new Vector3(.2f,2,.2f),Color.gray);signal=Box("Target plate",new Vector3(4,2.2f,2),new Vector3(2,2,.3f),new Color(.95f,.56f,.25f));}
   Pose();
  }
  void Pose(){if(model==null||!stage)return;if(lesson==0&&subject){subject.localScale=new Vector3(.9f,model.state=="Alert"||model.state=="Chase"?1.8f:1.2f,.9f);subject.position=new Vector3(model.state=="Chase"?2:-1,.6f,model.state=="Search"?2:0);}if(lesson==1&&gate){float x=model.state=="Open"?5.5f:model.state=="Opening"?2.8f:model.state=="Closing"?1.4f:0;gate.position=new Vector3(x,2,1);signal.gameObject.SetActive(model.blocked);}if(lesson==2&&subject)subject.localScale=Vector3.one*(model.state=="Charging"?1+Mathf.Min(1,(float)model.age/timing):1);}
  void Update(){if(cameraView){float panel=Mathf.Min(Screen.width*.43f,540);cameraView.rect=new Rect(0,0,1-panel/Screen.width,1);cameraView.orthographicSize=Mathf.Max(7,9/cameraView.aspect);}}
  void OnGUI(){if(model==null)return;float scale=Mathf.Clamp(Screen.height/800f,1,1.5f),width=Mathf.Min(Screen.width*.43f,540)/scale;var prev=GUI.matrix;GUI.matrix=Matrix4x4.Scale(Vector3.one*scale);
   text=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};heading=new GUIStyle(text){fontSize=24,fontStyle=FontStyle.Bold};button=new GUIStyle(GUI.skin.button){fontSize=16,wordWrap=true};
   GUILayout.BeginArea(new Rect(Screen.width/scale-width,0,width,Screen.height/scale),GUI.skin.box);scroll=GUILayout.BeginScrollView(scroll);
   GUILayout.Label(Titles[lesson],heading);GUILayout.Label("CONTROLLED EVENTS / NO AUTOPLAY",text);
   if(GUILayout.Button(menu?"Back to scenario":"Choose a lab",button,GUILayout.MinHeight(40)))menu=!menu;
   if(menu){for(int i=0;i<Missions.LabScenes.Names.Length;i++)if(GUILayout.Button(Missions.LabScenes.Titles[i],button,GUILayout.MinHeight(40)))SceneManager.LoadScene("Assets/Scenes/"+Missions.LabScenes.Names[i]+".unity");}
   else{for(int i=0;i<3;i++)if(GUILayout.Button((i==lesson?"● ":"")+Titles[i],button,GUILayout.MinHeight(40)))Select(i);
    GUILayout.Label(Tasks[lesson],text);GUILayout.Label(model.state+" / "+model.time.ToString("F2")+" s",heading);GUILayout.Label("State age "+model.age.ToString("F2")+" s",text);
    foreach(var e in StateMachineModel.Events[lesson])if(GUILayout.Button(e,button,GUILayout.MinHeight(40)))Send(e);
    GUILayout.BeginHorizontal();foreach(double dt in new[]{.25,1,2})if(GUILayout.Button("+ "+dt+" s",button,GUILayout.MinHeight(40)))Send("Advance",dt);GUILayout.EndHorizontal();
    GUILayout.Label("Timing policy: "+timing.ToString("F2")+" s",text);float next=Mathf.Round(GUILayout.HorizontalSlider(timing,.25f,4)*4)/4;if(next!=timing){timing=next;events.Clear();advances.Clear();Rebuild();}
    GUILayout.Label("Timing edits reset inputs. Fixed reference: 1.50 s.",text);if(GUILayout.Button("Repeat stress comparison",button,GUILayout.MinHeight(44)))Stress();if(GUILayout.Button("Reset inputs",button,GUILayout.MinHeight(40)))Select(lesson);
    GUILayout.Label("Tuned: "+model.state+" / "+model.transitions+" transitions / "+model.rejected+" rejected / "+model.shots+" shots",text);GUILayout.Label("Reference: "+reference.state+" / "+reference.transitions+" transitions / "+reference.rejected+" rejected / "+reference.shots+" shots",text);
    GUILayout.Label("EVENT EVIDENCE",heading);for(int i=Mathf.Max(0,model.log.Count-12);i<model.log.Count;i++)GUILayout.Label(model.log[i],text);
    GUILayout.Label("Discrete state lesson: not real safety control, navigation, animation blending or a physical charge simulation. One input changes at most one state; timer remainders are retained.",text);
   }GUILayout.EndScrollView();GUILayout.EndArea();GUI.matrix=prev;
  }
  void OnDestroy(){if(stage)Destroy(stage);foreach(var m in materials)if(m)Destroy(m);}
 }
}
