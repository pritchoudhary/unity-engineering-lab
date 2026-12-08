using UnityEngine;
using UnityEngine.SceneManagement;
using EngineeringLab.Missions;
namespace EngineeringLab.BehaviorTree {
 public sealed class BehaviorLab:MonoBehaviour {
  public Camera view;public GameObject[] stages;public Transform[] actors,indicators,bags;public BTSettings setup=new BTSettings();[System.NonSerialized] public BTState user,reference;public int job;public bool running;float accumulator;int gw=900,gh=650;Vector2 scroll;bool inspectReference,showLabs;GUIStyle text,heading;Texture2D pixel;MaterialPropertyBlock indicatorColor;
  readonly string[] kinds={"patrol","rescue","repair"},titles={"Warehouse alarm","Medical-kit handoff","Calibration bench"};
  void Awake(){Select(0);}public void Select(int i){job=i;for(int j=0;j<stages.Length;j++)stages[j].SetActive(j==i);ResetTrial();}
  public void ResetTrial(){running=false;accumulator=0;user=BehaviorModel.Create(kinds[job],setup);var p=setup.Copy();p.reactive=true;p.maxAttempts=3;reference=BehaviorModel.Create(kinds[job],p);Pose();}
  public void Step(){BehaviorModel.Step(user);BehaviorModel.Step(reference);Pose();}
  public void Send(string e){BehaviorModel.Input(user,e);BehaviorModel.Input(reference,e);Pose();}
  public void Failure(bool repair=false){setup.reactive=repair;setup.maxAttempts=repair?3:1;ResetTrial();}
  public void Pose(){if(user==null)return;for(int side=0;side<2;side++){var s=side==0?user:reference;int i=job*2+side;actors[i].localPosition=new Vector3(job==2?1.6f:(float)s.x*.8f,.65f,side==0?-1.25f:1.25f);bags[i].gameObject.SetActive(s.hasKit);if(indicatorColor==null)indicatorColor=new MaterialPropertyBlock();indicatorColor.SetColor("_Color",job==0?(s.alarm?new Color(.3f,.9f,.55f):s.threat?new Color(.9f,.2f,.08f):new Color(.25f,.4f,.42f)):job==1?(s.treated?new Color(.3f,.9f,.55f):new Color(.8f,.7f,.5f)):s.repaired?new Color(.3f,.9f,.55f):s.powerLive?new Color(.9f,.2f,.08f):new Color(.9f,.7f,.25f));indicators[i].GetComponent<Renderer>().SetPropertyBlock(indicatorColor);indicators[i].localScale=Vector3.one*.4f;}}
  void OnApplicationFocus(bool focus){if(!focus)running=false;}
  void Update(){if(user==null)return;if(showLabs){if(Input.GetKeyDown(KeyCode.Escape))showLabs=false;return;}if(Input.GetKeyDown(KeyCode.Space))Step();if(Input.GetKeyDown(KeyCode.P))running=!running;if(Input.GetKeyDown(KeyCode.R))ResetTrial();if(Input.GetKeyDown(KeyCode.Alpha1))Select(0);if(Input.GetKeyDown(KeyCode.Alpha2))Select(1);if(Input.GetKeyDown(KeyCode.Alpha3))Select(2);if(Input.GetKeyDown(KeyCode.Escape))showLabs=false;
   if(running&&!showLabs){accumulator+=Time.unscaledDeltaTime;while(accumulator>=.5f){accumulator-=.5f;Step();if(user.tick>=40||user.done&&reference.done){running=false;break;}}}

  }
  void Init(){if(text!=null)return;pixel=new Texture2D(1,1);pixel.SetPixel(0,0,Color.white);pixel.Apply();text=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};heading=new GUIStyle(text){fontSize=22,fontStyle=FontStyle.Bold};}
  void Panel(Rect r){GUI.color=new Color(.045f,.10f,.12f);GUI.DrawTexture(r,pixel);GUI.color=Color.white;}
  bool Button(Rect r,string label){return GUI.Button(r,label,new GUIStyle(GUI.skin.button){fontSize=15,wordWrap=true});}
  void Tree(BTNode n,BTState state,int depth,ref float y){string status;state.trace.TryGetValue(n.id,out status);GUI.color=status=="SUCCESS"?new Color(.5f,.9f,.65f):status=="FAILURE"?new Color(1,.55f,.4f):status=="RUNNING"?new Color(1,.8f,.35f):status=="ABORTED"?new Color(.8f,.65f,1):new Color(.68f,.76f,.78f);GUI.Label(new Rect(8+depth*12,y,290-depth*12,45),n.id+" / "+(status??"not visited"),text);GUI.color=Color.white;y+=46;foreach(var child in n.children)Tree(child,state,depth+1,ref y);}
  void OnGUI(){Init();GUI.enabled=true;gw=Screen.width;gh=Screen.height;float sw=Mathf.Max(300,gw-330);view.rect=new Rect(0,100f/gh,sw/gw,Mathf.Max(1,gh-230f)/gh);view.orthographicSize=Mathf.Max(3.4f,5.6f/(sw/Mathf.Max(1,gh-230f)));var e=Event.current;var stage=new Rect(0,130,sw,gh-230);if(!showLabs&&e.type==EventType.MouseDown&&e.button==0&&stage.Contains(e.mousePosition)){var uv=new Vector3(e.mousePosition.x/sw,1-(e.mousePosition.y-130)/stage.height,0);Physics.SyncTransforms();RaycastHit hit;if(Physics.Raycast(view.ViewportPointToRay(uv),out hit,100)&&hit.collider.name.StartsWith("INPUT_")){Send(hit.collider.name.Substring(6));e.Use();}}Panel(new Rect(0,0,gw,130));Panel(new Rect(sw,130,gw-sw,gh-130));Panel(new Rect(0,gh-100,sw,100));
   GUI.Label(new Rect(18,9,gw-155,32),"BEHAVIOR / DECISION WORKSHOP",heading);if(Button(new Rect(gw-125,8,110,32),showLabs?"Close labs":"All labs")){showLabs=!showLabs;running=false;}
   GUI.enabled=!showLabs;for(int i=0;i<3;i++)if(Button(new Rect(14+i*(gw-28)/3f,48,(gw-34)/3f,38),(job==i?"✓ ":"")+titles[i]))Select(i);
   GUI.Label(new Rect(18,94,gw-36,30),job==0?"Click the red sensor, then Step. Does the running patrol yield?":job==1?"Step twice, click the kit locker to remove the carried kit, then follow the medic.":"Run calibration. Compare your retry limit with the three-attempt reference.",text);
   GUI.Label(new Rect(20,gh-94,sw-40,28),"ORANGE / YOUR AGENT     MINT / FIXED REFERENCE",text);if(Button(new Rect(15,gh-61,110,42),running?"Pause [P]":"Run [P]"))running=!running;if(Button(new Rect(130,gh-61,130,42),"Step [Space]"))Step();if(Button(new Rect(265,gh-61,110,42),"Reset [R]"))ResetTrial();
   scroll=GUI.BeginScrollView(new Rect(sw+8,142,314,gh-150),scroll,new Rect(0,0,292,1030));GUI.Label(new Rect(5,0,285,55),titles[job]+"\nTick "+user.tick+" / "+user.root,heading);
   if(Button(new Rect(5,62,282,44),job==0?"Activate red sensor":job==1?"Remove carried kit":"Toggle machine power"))Send(job==0?"threat":job==1?"lose-kit":"power");
   if(job==0&&Button(new Rect(5,112,282,38),"Clear sensor"))Send("clear-threat");if(job==1&&Button(new Rect(5,112,282,38),"Toggle kit supply"))Send("restock");
   bool reactive=GUI.Toggle(new Rect(5,160,282,48),setup.reactive,"Recheck from start each tick",new GUIStyle(GUI.skin.toggle){fontSize=16,wordWrap=true});if(reactive!=setup.reactive){setup.reactive=reactive;ResetTrial();}
   string tune=job==0?"Confirm ticks":job==1?"Treatment ticks":"Attempt budget";int v=job==0?setup.confirmTicks:job==1?setup.treatTicks:setup.maxAttempts;GUI.Label(new Rect(5,211,282,27),tune+": "+v,text);int next=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(5,247,282,24),v,1,job==2?5:4));if(next!=v){if(job==0)setup.confirmTicks=next;else if(job==1)setup.treatTicks=next;else setup.maxAttempts=next;ResetTrial();}
   if(Button(new Rect(5,285,138,42),"Try failure"))Failure();if(Button(new Rect(149,285,138,42),"Repair policy"))Failure(true);
   GUI.Label(new Rect(5,341,282,120),"Your action: "+user.active+"\nAlarm / treated / repaired: "+user.alarm+" / "+user.treated+" / "+user.repaired+"\nAttempts: "+user.attempts+" / blocked: "+user.blocked+"\nAborted running actions: "+user.aborts,text);
   if(Button(new Rect(5,469,282,36),inspectReference?"Inspect YOUR tree":"Inspect REFERENCE tree"))inspectReference=!inspectReference;float y=520;Tree((inspectReference?reference:user).tree,inspectReference?reference:user,0,ref y);
   GUI.Label(new Rect(5,y+15,282,180),"One tick = one decision step, not seconds.\nMovement is a fixed Transform fixture, not NavMesh.\nLeaf guards remain active under both policies.\nReference: reactive + 3 attempts. Other tunables match. Root failure waits for Reset.",text);GUI.EndScrollView();
   GUI.enabled=true;if(showLabs){Panel(new Rect(0,130,gw,gh-130));for(int i=0;i<LabScenes.Names.Length;i++)if(Button(new Rect(gw*.15f+(i%2)*gw*.36f,145+(i/2)*33,gw*.34f,30),LabScenes.Titles[i])){running=false;SceneManager.LoadScene(LabScenes.Names[i]);}}
  }
  void OnDestroy(){if(pixel)Destroy(pixel);}
 }
}
