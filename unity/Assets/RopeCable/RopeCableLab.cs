using System;
using UnityEngine;
namespace EngineeringLab.RopeCable {
 public sealed partial class RopeCableLab:MonoBehaviour {
  [Serializable]public sealed class Set {public GameObject stage;public LineRenderer cable,reference;public Transform[] nodes,planks;public Transform cargo,trolley,support;}
  public Camera sceneCamera;public Set[] sets;public int job,passes=8,comparison;public float compliance=.00001f,slack=1.12f,load=3;public bool support=true,showReference=true,running;
  [NonSerialized]public RopeState state,fixedState;public string feedback="Ready. Operate the orange trolley, then run the cable.";public int gameWidth,gameHeight;
  double accumulator;bool dragging,focused=true,menu;Vector2 menuScroll;int selectedLab;bool focusMenu;float dragOffsetX;Rect worldTagRect;Vector2 scroll;GUIStyle body,title,small,button,primary,headerButton;Texture2D panel,fill,accent;int fontPixels;
  float ViewWidth=>gameWidth>0?gameWidth:Screen.width;float ViewHeight=>gameHeight>0?gameHeight:Screen.height;
  public Rect StageRect=>new Rect(12,102,Mathf.Max(200,ViewWidth-InspectorWidth-36),Mathf.Max(160,ViewHeight-140));
  float Scale=>Mathf.Clamp(ViewHeight/750f,1,1.5f);float InspectorWidth=>ViewWidth<1200?280:310*Scale;
  public bool PointerCaptured=>dragging;
  void Start(){Select(0);}
  public void Select(int next){job=Mathf.Clamp(next,0,2);running=false;dragging=false;scroll=Vector2.zero;for(int i=0;i<sets.Length;i++)sets[i].stage.SetActive(i==job);ResetModel();}
  public void ResetModel(){dragging=false;state=RopeModel.Create(job,passes,slack,load,support,0,comparison==1?1:0,comparison==2?1:0,compliance);fixedState=RopeModel.Create(job,comparison==0?24:passes,slack,load,support);running=false;accumulator=0;feedback="Reset and held. Same inputs; "+ReferenceLabel+".";Pose();}
  public string TrialLabel=>comparison==1?"Euler + PBD":comparison==2?"Verlet + XPBD":"Verlet + PBD";
  public string ReferenceLabel=>"Mint: Verlet + PBD / "+(comparison==0?24:passes)+" passes";
  public void Compare(int mode){comparison=Mathf.Clamp(mode,0,2);ResetModel();}
  public void ToggleRun(){running=!running;feedback=running?"Running matched inputs: orange "+TrialLabel+"; "+ReferenceLabel+".":"Paused at "+RopeModel.Measure(state).time.ToString("F2")+" s. Step or resume the same trial.";}
  void ToggleMenu(){menu=!menu;running=dragging=false;focusMenu=menu;feedback=menu?"Paused while choosing another lab.":"Held. Resume or step when ready.";}
  void SwitchLab(int index){var names=EngineeringLab.Missions.LabScenes.Names;if(index<0||index>=names.Length)return;running=dragging=false;Debug.Log("ROPE_SCENE_SWITCH "+names[index]);UnityEngine.SceneManagement.SceneManager.LoadScene(names[index]);}
  public void Tune(int newPasses,float newSlack,float newLoad,bool newSupport){passes=Mathf.Clamp(newPasses,1,24);slack=Mathf.Clamp(newSlack,1,1.5f);load=Mathf.Clamp(newLoad,.5f,8);support=newSupport;ResetModel();}
  public void Advance(int steps=2){if(state==null)return;RopeModel.Step(state,steps);RopeModel.Step(fixedState,steps);Pose();}
  public void Failure(){Tune(1,1.4f,8,false);feedback="Failure prepared: extra slack, heavy load, one pass, support removed. Run four seconds.";}
  public void Repair(){Tune(8,job==0?1:job==2?1.05f:1.12f,3,true);feedback="Repair prepared: shorter cable, 8 passes, center support available. Run four seconds.";}
  public void Stress(){ResetModel();RopeModel.Kick(state);RopeModel.Kick(fixedState);feedback="Identical 2.5 m/s side impulse prepared. Run to see recovery.";}
  public void Anchor(float x){if(job!=0||state==null)return;RopeModel.MoveAnchor(state,x);RopeModel.MoveAnchor(fixedState,x);Pose();}
  public void Check(){if(state.steps<480){feedback="Run at least 4 simulated seconds before checking clearance.";return;}var m=RopeModel.Measure(state);feedback=m.clearance>0&&(comparison==2?m.compliantResidual:m.residual)<.08?"Clearance preserved; active constraint equation residual below 8%. Compare the named reference; XPBD length change includes material compliance.":"Clearance or active constraint residual failed. Reset and inspect slack, support, compliance and solver budget.";}
  void Update(){if(state==null)return;Frame();if(!focused)return;if(running){accumulator+=Math.Min(Time.unscaledDeltaTime,.1);int n=Math.Min(12,(int)(accumulator/RopeModel.Dt));if(n>0){accumulator-=n*RopeModel.Dt;Advance(n);}if(state.steps>=1440){running=false;feedback="Paused after 12 simulated seconds. Reset for identical replay.";}}}
  void OnApplicationFocus(bool value){focused=value;if(!value){running=false;dragging=false;feedback="Paused because the Game view lost focus. Resume deliberately when ready.";}}
  void OnDisable(){running=false;dragging=false;}
  void Frame(){if(!sceneCamera)return;var r=StageRect;sceneCamera.clearFlags=CameraClearFlags.SolidColor;sceneCamera.rect=new Rect(r.x/ViewWidth,1-r.yMax/ViewHeight,r.width/ViewWidth,r.height/ViewHeight);sceneCamera.aspect=r.width/r.height;sceneCamera.orthographicSize=Mathf.Max(job==0?2.85f:2.65f,(job==0?2.55f:4.85f)/sceneCamera.aspect);sceneCamera.transform.position=new Vector3(0,4.6f,-12);sceneCamera.transform.LookAt(new Vector3(0,2,0));}
  static Vector3 Point(RopeNode p)=>new Vector3((float)p.x,(float)p.y,0);
  void Pose(){if(state==null||sets==null||sets.Length!=3)return;var s=sets[job];s.cable.positionCount=17;s.reference.positionCount=17;s.reference.enabled=showReference;for(int i=0;i<17;i++){var p=Point(state.nodes[i]);s.cable.SetPosition(i,p);s.reference.SetPosition(i,Point(fixedState.nodes[i])+Vector3.forward*.08f);if(s.nodes!=null&&i<s.nodes.Length)s.nodes[i].position=p;if(s.planks!=null&&i<s.planks.Length){s.planks[i].position=p+Vector3.down*.06f;if(i<16){var direction=Point(state.nodes[i+1])-p;s.planks[i].rotation=Quaternion.Euler(0,0,Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg);}}}if(s.cargo)s.cargo.position=Point(state.nodes[job==0?16:8])+Vector3.down*.2f;if(s.trolley)s.trolley.position=Point(state.nodes[0])+Vector3.up*.15f;if(s.support)s.support.gameObject.SetActive(support);}
  void InputEvent(Event e){if(e.type==EventType.KeyDown&&e.keyCode==KeyCode.Escape){menu=false;running=dragging=false;feedback="Held. Resume or step when ready.";e.Use();return;}if(menu)return;if(e.type==EventType.KeyDown){if(e.keyCode==KeyCode.Space){ToggleRun();e.Use();}else if(e.keyCode==KeyCode.R){ResetModel();e.Use();}else if(e.keyCode==KeyCode.N){Advance();e.Use();}else if(e.keyCode==KeyCode.I){Stress();e.Use();}else if(e.keyCode==KeyCode.C){Check();e.Use();}else if(job==0&&(e.keyCode==KeyCode.LeftArrow||e.keyCode==KeyCode.RightArrow)){Anchor((float)state.anchorX+(e.keyCode==KeyCode.RightArrow?.15f:-.15f));e.Use();}}
   if(e.rawType==EventType.MouseUp){dragging=false;return;}if(!dragging&&!StageRect.Contains(e.mousePosition))return;var ray=sceneCamera.ScreenPointToRay(new Vector3(e.mousePosition.x,ViewHeight-e.mousePosition.y));var plane=new Plane(Vector3.forward,Vector3.zero);if(!plane.Raycast(ray,out float d))return;var p=ray.GetPoint(d);
   if(e.type==EventType.MouseDown&&e.button==0){if(job==0&&(worldTagRect.Contains(e.mousePosition)||Vector2.Distance(new Vector2(p.x,p.y),new Vector2((float)state.nodes[0].x,4.45f))<.65f)){dragging=true;dragOffsetX=(float)state.anchorX-p.x;e.Use();}else if(job==1&&(worldTagRect.Contains(e.mousePosition)||(Mathf.Abs(p.x)<.6f&&p.y>3.3f))){Tune(passes,slack,load,!support);e.Use();}else if(job==2&&(worldTagRect.Contains(e.mousePosition)||Vector2.Distance(new Vector2(p.x,p.y),new Vector2((float)state.nodes[8].x,(float)state.nodes[8].y-.2f))<.7f)){dragging=true;running=false;e.Use();}}
   if(dragging&&e.type==EventType.MouseDrag){if(job==0)Anchor(p.x+dragOffsetX);else{float newLoad=Mathf.Round(Mathf.Clamp((4-p.y)*2,.5f,8)*2)/2;Tune(passes,slack,newLoad,support);dragging=true;}e.Use();}
  }
  void OnDestroy(){if(panel)Destroy(panel);if(fill)Destroy(fill);if(accent)Destroy(accent);}
 }
}
