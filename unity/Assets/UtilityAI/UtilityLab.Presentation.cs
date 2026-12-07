using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.UtilityAI {
 public sealed partial class UtilityLab {
  readonly List<Material> materials=new List<Material>();readonly List<Texture2D> textures=new List<Texture2D>();
  GameObject stage;Camera view;Transform agent,context,resourceObject,urgencyObject;readonly List<Transform> destinations=new List<Transform>();
  Vector2 scroll;GUIStyle body,heading,small,button,primary,box;Texture2D white;
  readonly Color Ink=new Color(.045f,.075f,.095f),Deck=new Color(.13f,.21f,.24f),Teal=new Color(.34f,.84f,.75f),Amber=new Color(.98f,.62f,.3f),Cream=new Color(.87f,.92f,.91f);
  float styledScale;
  float Scale=>Mathf.Clamp(Screen.height/850f,1,1.5f);
  float PanelPixels=>Mathf.Min(Screen.width*.43f,400*Scale);
  void ClearArt(){if(stage){stage.SetActive(false);Destroy(stage);}foreach(var m in materials)if(m)Destroy(m);materials.Clear();destinations.Clear();}
  Material Mat(Color c){var m=new Material(Shader.Find("EngineeringLab/Studio")??Shader.Find("Unlit/Color"));m.color=c;materials.Add(m);return m;}
  Transform Shape(string name,Vector3 p,Vector3 size,Color color,PrimitiveType type=PrimitiveType.Cube){var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(stage.transform);go.transform.position=p;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=Mat(color);return go.transform;}
  Transform Part(Transform parent,string name,Vector3 p,Vector3 size,Color c){var t=Shape(name,Vector3.zero,size,c);t.SetParent(parent,false);t.localPosition=p;return t;}
  void BuildStage(){ClearArt();stage=new GameObject("UTILITY / "+Titles[lesson]);var camera=new GameObject("Decision camera");camera.transform.SetParent(stage.transform);view=camera.AddComponent<Camera>();view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=Ink;view.orthographic=true;view.farClipPlane=100;
   var sun=new GameObject("Soft key light");sun.transform.SetParent(stage.transform);sun.transform.rotation=Quaternion.Euler(45,-30,0);var light=sun.AddComponent<Light>();light.type=LightType.Directional;light.intensity=1.1f;
   Shape("Foundation",new Vector3(0,-.35f,0),new Vector3(15,.55f,11),Ink);Shape("Decision deck",new Vector3(0,-.07f,0),new Vector3(14,.16f,10),Deck);
   for(int x=-3;x<=3;x++)Shape("Deck seam",new Vector3(x*2,.035f,0),new Vector3(.025f,.015f,10),new Color(.23f,.33f,.36f));
   for(int z=-1;z<=1;z+=2)Shape("Edge inlay",new Vector3(0,.04f,z*4.7f),new Vector3(13.4f,.035f,.05f),Teal);
   agent=Shape("Decision agent",new Vector3(0,.6f,-2),new Vector3(.8f,1.1f,.8f),new Color(.27f,.43f,.47f));Part(agent,"Ceramic top",new Vector3(0,.5f,0),new Vector3(.7f,.12f,.7f),Cream);Part(agent,"Status strip",new Vector3(0,.2f,-.42f),new Vector3(.5f,.1f,.03f),Teal);
   var names=lesson==0?new[]{"Attack","Heal","Retreat"}:lesson==1?new[]{"Repair","Haul","Rest"}:new[]{"Drink","Forage","Shelter"};
   for(int i=0;i<3;i++){var pad=Shape(names[i]+" station",new Vector3(-4+i*4,.06f,1.5f),new Vector3(2.6f,.1f,2.6f),new Color(.2f,.31f,.34f));destinations.Add(pad);}
   if(lesson==0){
    context=Shape("Threat beacon — click to raise or clear threat",new Vector3(4,.9f,3),new Vector3(.45f,1.8f,.45f),Amber);Shape("Cover barricade",new Vector3(4,.65f,.9f),new Vector3(2,1.3f,.35f),new Color(.3f,.4f,.44f));
    resourceObject=Shape("Medical kit — click to remove or restore",new Vector3(0,.45f,2),new Vector3(1.1f,.8f,.65f),Teal);Part(resourceObject,"Kit cross upright",new Vector3(0,0,-.51f),new Vector3(.17f,.65f,.04f),Cream);Part(resourceObject,"Kit cross bar",new Vector3(0,0,-.53f),new Vector3(.65f,.17f,.04f),Cream);
    urgencyObject=Shape("Recovery monitor — click to change urgency",new Vector3(-4,.85f,2.5f),new Vector3(1,1.5f,.35f),new Color(.36f,.46f,.48f));
   }else if(lesson==1){
    context=Shape("Rest berth — click to change worker fatigue",new Vector3(4,.3f,2),new Vector3(1.7f,.55f,1.1f),Teal);Part(context,"Berth pillow",new Vector3(.6f,.6f,0),new Vector3(.3f,.2f,.8f),Cream);
    resourceObject=Shape("Spare part — click to remove or restore",new Vector3(0,.5f,2),new Vector3(.75f,1,.75f),Amber,PrimitiveType.Cylinder);Shape("Dispatch cargo",new Vector3(0,.4f,.4f),new Vector3(1.3f,.8f,1.1f),new Color(.35f,.43f,.47f));
    urgencyObject=Shape("Damaged pump — click to change damage",new Vector3(-4,.75f,2),new Vector3(1.3f,1.5f,1.1f),new Color(.4f,.5f,.51f));Part(urgencyObject,"Fault strip",new Vector3(0,.3f,-.55f),new Vector3(.7f,.12f,.05f),Amber);
   }else{
    context=Shape("Weather mast — click to change exposure",new Vector3(4,1.5f,3),new Vector3(.2f,3,.2f),Cream);Part(context,"Wind vane",new Vector3(.5f,.4f,0),new Vector3(1.4f,.1f,.15f),Amber);Shape("Shelter canopy",new Vector3(4,1.7f,1),new Vector3(2.3f,.18f,2.1f),new Color(.31f,.5f,.45f));
    resourceObject=Shape("Water vessel — click to change availability",new Vector3(-4,.7f,2),new Vector3(.9f,1.4f,.9f),Teal,PrimitiveType.Cylinder);
    urgencyObject=Shape("Needs monitor — click to change thirst",new Vector3(0,.85f,2.2f),new Vector3(.85f,1.5f,.3f),Amber);Shape("Forage patch",new Vector3(0,.16f,.2f),new Vector3(1.7f,.3f,1.2f),new Color(.3f,.45f,.32f));
   }
   FitCamera();Pose();
  }
  void FitCamera(){if(!view)return;view.rect=new Rect(0,0,1-PanelPixels/Screen.width,1);view.transform.position=new Vector3(9,13,-16);view.transform.LookAt(new Vector3(0,.6f,.2f));view.orthographicSize=Mathf.Max(6.8f,8.8f/Mathf.Max(.35f,view.aspect));}
  void Pose(){if(!stage||input==null)return;if(resourceObject)resourceObject.GetComponent<Renderer>().sharedMaterial.color=input.resource>=.5?Teal:new Color(.27f,.31f,.34f);if(context)context.GetComponent<Renderer>().sharedMaterial.color=hazard?Amber:new Color(.44f,.62f,.61f);if(urgencyObject)urgencyObject.GetComponent<Renderer>().sharedMaterial.color=urgent?Amber:new Color(.35f,.47f,.49f);
   if(decision!=null){for(int i=0;i<decision.rows.Count;i++)if(decision.rows[i].name==decision.selected)agent.position=destinations[i].position+new Vector3(0,.65f,-.55f);}
  }
  Texture2D Solid(Color color){var t=new Texture2D(1,1);t.SetPixel(0,0,color);t.Apply();textures.Add(t);return t;}
  void Styles(){
   if(body==null){var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");body=new GUIStyle(GUI.skin.label){font=font,fontSize=16,wordWrap=true,padding=new RectOffset(0,0,3,5)};body.normal.textColor=Cream;heading=new GUIStyle(body){fontSize=26,fontStyle=FontStyle.Bold};small=new GUIStyle(body){fontSize=12};small.normal.textColor=Teal;
   button=new GUIStyle(GUI.skin.button){font=font,fontSize=16,wordWrap=true,padding=new RectOffset(12,12,12,12),margin=new RectOffset(0,0,4,4),border=new RectOffset(0,0,0,0)};button.normal.background=Solid(new Color(.16f,.25f,.29f));button.normal.textColor=Cream;button.hover.background=Solid(new Color(.23f,.36f,.4f));button.hover.textColor=Color.white;button.active.background=Solid(new Color(.28f,.5f,.48f));button.active.textColor=Color.white;button.focused.background=button.hover.background;button.focused.textColor=Color.white;
   primary=new GUIStyle(button);primary.normal.background=Solid(Teal);primary.normal.textColor=Ink;box=new GUIStyle(GUI.skin.box){padding=new RectOffset(20,20,16,20)};box.normal.background=Solid(new Color(.065f,.105f,.13f));white=Solid(Color.white);

   }
   if(Mathf.Abs(styledScale-Scale)<.001f)return;styledScale=Scale;
   body.fontSize=Mathf.RoundToInt(16*Scale);body.padding=ScaledPadding(0,0,3,5);
   small.fontSize=Mathf.RoundToInt(14*Scale);small.padding=ScaledPadding(0,0,1,2);
   heading.fontSize=Mathf.RoundToInt(26*Scale);heading.padding=ScaledPadding(0,0,0,0);
   button.fontSize=primary.fontSize=Mathf.RoundToInt(16*Scale);
   button.padding=primary.padding=ScaledPadding(12,12,12,12);button.margin=primary.margin=ScaledPadding(0,0,4,4);
   box.padding=ScaledPadding(20,20,16,20);
  }
  RectOffset ScaledPadding(int left,int right,int top,int bottom)=>new RectOffset(Mathf.RoundToInt(left*Scale),Mathf.RoundToInt(right*Scale),Mathf.RoundToInt(top*Scale),Mathf.RoundToInt(bottom*Scale));
  Rect NativePixels(Rect rect)=>new Rect(Mathf.Round(rect.x*Scale),Mathf.Round(rect.y*Scale),Mathf.Round(rect.width*Scale),Mathf.Round(rect.height*Scale));
  void NativeLabel(Rect rect,string value,GUIStyle style)=>GUI.Label(NativePixels(rect),value,style);
  void NativeBox(Rect rect,GUIContent value,GUIStyle style)=>GUI.Box(NativePixels(rect),value,style);
  void NativeTexture(Rect rect,Texture value)=>GUI.DrawTexture(NativePixels(rect),value);

  bool Hit(Transform candidate,Transform target)=>target&&(candidate==target||candidate.IsChildOf(target));
  void Pointer(){var e=Event.current;if(e.type!=EventType.MouseDown||e.button!=0||menu||!Editable||e.mousePosition.x>=Screen.width-PanelPixels)return;var ray=view.ScreenPointToRay(new Vector2(e.mousePosition.x,Screen.height-e.mousePosition.y));if(Physics.Raycast(ray,out var hit,100)){if(Hit(hit.transform,context)){ToggleHazard();e.Use();}else if(Hit(hit.transform,resourceObject)){ToggleResource();e.Use();}else if(Hit(hit.transform,urgencyObject)){ToggleUrgency();e.Use();}}}
  void ContextLabel(int column,string value){float sceneWidth=(Screen.width-PanelPixels)/Scale;float width=(sceneWidth-32)/2;var r=new Rect(12+column*(width+8),110,width,70);NativeBox(r,GUIContent.none,box);NativeLabel(new Rect(r.x+8,r.y+4,r.width-16,r.height-8),value,body);}
  void OnGUI(){if(input==null||!view)return;gameWidth=Screen.width;gameHeight=Screen.height;Styles();Pointer();float s=Scale,w=Screen.width/s,h=Screen.height/s,pw=PanelPixels/s;NativeLabel(new Rect(22,18,w-pw-44,25),"ENGINEERING LAB / UTILITY AI",small);NativeLabel(new Rect(22,47,w-pw-44,44),Titles[lesson],heading);
   ContextLabel(1,"CLICK CONTEXT\n"+(lesson==0?"Threat":lesson==1?"Fatigue":"Exposure")+" "+(hazard?"HIGH":"BASELINE"));ContextLabel(0,"CLICK RESOURCE\n"+(input.resource>=.5?"Available":"Unavailable"));
   for(int i=0;i<destinations.Count;i++){var p=view.WorldToScreenPoint(destinations[i].position);NativeLabel(new Rect(p.x/s-55,(Screen.height-p.y)/s+25,115,30),lesson==0?new[]{"ATTACK","HEAL","RETREAT"}[i]:lesson==1?new[]{"REPAIR","HAUL","REST"}[i]:new[]{"DRINK","FORAGE","SHELTER"}[i],small);}
   NativeLabel(new Rect(22,h-60,w-pw-44,55),"Decision snapshots only. The agent marker shows its selected job; no action executes or time advances automatically.",body);
   GUILayout.BeginArea(NativePixels(new Rect(w-pw,0,pw,h)),box);scroll=GUILayout.BeginScrollView(scroll);GUILayout.Label("13 / UTILITY DECISIONS",small);
   if(menu){GUILayout.Label("CHOOSE A SCENARIO",heading);if(GUILayout.Button("Back to decision",primary))SetMenu(false);for(int k=0;k<3;k++)if(GUILayout.Button(Titles[k],button))Select(k);GUILayout.Label("OTHER LABS",small);for(int k=0;k<Missions.LabScenes.Names.Length;k++)if(GUILayout.Button(Missions.LabScenes.Titles[k],button)&&Application.CanStreamedLevelBeLoaded("Assets/Scenes/"+Missions.LabScenes.Names[k]+".unity"))SceneManager.LoadScene("Assets/Scenes/"+Missions.LabScenes.Names[k]+".unity");GUILayout.EndScrollView();GUILayout.EndArea();return;}
   GUILayout.Label(decision?.selected??"Awaiting decision",heading);GUILayout.Label(completed?"VERIFIED":failed?"RETRY":"OBJECTIVE "+(goalPhase+1)+" / 5",small);GUILayout.Label(Goal,body);GUI.enabled=Editable;if(GUILayout.Button("Decide next action  [Space]",primary))Decide();
   if(GUILayout.Button("Small context noise  [N]",button))ToggleNoise();GUILayout.BeginHorizontal();if(GUILayout.Button(lesson==0?"Toggle threat":lesson==1?"Toggle fatigue":"Toggle exposure",button))ToggleHazard();if(GUILayout.Button("Toggle urgency",button))ToggleUrgency();GUILayout.EndHorizontal();if(GUILayout.Button(input.resource>=.5?"Remove resource":"Restore resource",button))ToggleResource();GUI.enabled=true;
   if(GUILayout.Button("Retry challenge",button))Retry();GUILayout.Label(status,body);GUILayout.Label("INPUT CONTEXT",small);
   GUILayout.Label(lesson==0?"Health "+input.health.ToString("F2")+" / threat "+input.threat.ToString("F2")+" / distance "+input.distance.ToString("F2"):lesson==1?"Damage "+input.damage.ToString("F2")+" / backlog "+input.backlog.ToString("F2")+" / fatigue "+input.fatigue.ToString("F2"):"Thirst "+input.thirst.ToString("F2")+" / hunger "+input.hunger.ToString("F2")+" / exposure "+input.exposure.ToString("F2"),body);
   if(decision!=null){GUILayout.Label("ELIGIBLE SCORES / 0–1",small);foreach(var row in decision.rows){GUILayout.Label(row.name+"  "+row.score.ToString("F3")+(row.eligible?"":" / BLOCKED"),body);var bar=GUILayoutUtility.GetRect(10*Scale,7*Scale,GUILayout.ExpandWidth(true));GUI.color=new Color(.2f,.29f,.32f);GUI.DrawTexture(bar,white);GUI.color=row.eligible?Teal:Amber;GUI.DrawTexture(new Rect(bar.x,bar.y,bar.width*(float)row.score,bar.height),white);GUI.color=Color.white;GUILayout.Label(row.reason,small);}GUILayout.Label("Reference / weight 1 / margin 0.15: "+reference.selected+" / "+referenceSwitches+" switches",body);GUILayout.Label("Your policy: "+switches+" switches / "+decisions+" decisions",body);}
   if(GUILayout.Button("Switch scenario / lab",button))SetMenu(true);GUILayout.Label("PREFERENCE WEIGHT",small);GUILayout.BeginHorizontal();foreach(float v in new[]{.5f,1,2})if(GUILayout.Button(v.ToString("F1")+"×",button))SetPolicy(v,margin);GUILayout.EndHorizontal();GUILayout.Label("SWITCH MARGIN",small);GUILayout.BeginHorizontal();foreach(float v in new[]{0,.15f,.5f})if(GUILayout.Button(v.ToString("F2"),button))SetPolicy(bias,v);GUILayout.EndHorizontal();GUILayout.Label("Current weight "+bias.ToString("F1")+" / margin "+margin.ToString("F2")+". Policy edits reset the challenge.",body);if(GUILayout.Button("Fixed 8-frame stress comparison",button))Stress();GUILayout.Label("DECISION EVIDENCE",small);for(int i=Mathf.Max(0,evidence.Count-8);i<evidence.Count;i++)GUILayout.Label(evidence[i],body);
   GUILayout.Label(lesson==0?"Use for explainable combat priorities. Avoid interpreting scores as hit probabilities or guaranteed survival.":lesson==1?"Use for choosing one job. Multi-worker allocation, resource reservation and execution need separate systems.":"Use for authored need priorities. These normalized inputs are not physiology or weather predictions.",body);GUILayout.Label("Scores are authored preferences, not probabilities. Ineligible actions cannot win. Hysteresis keeps a valid current action only while the challenger advantage stays within the margin.",body);GUILayout.EndScrollView();GUILayout.EndArea();
  }
 }
}
