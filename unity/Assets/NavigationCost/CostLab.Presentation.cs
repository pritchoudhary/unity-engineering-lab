using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace EngineeringLab.NavigationCost {
 public sealed partial class CostLab {
  readonly List<Material> materials=new List<Material>();readonly Dictionary<Color,Material> palette=new Dictionary<Color,Material>();readonly List<Texture2D> textures=new List<Texture2D>();
  readonly List<GameObject> tiles=new List<GameObject>();GameObject stage;Camera view;Transform courier,goalMarker;LineRenderer activeLine,referenceLine;
  GUIStyle body,small,title,button,primary,panel,number,chip;Vector2 scroll;Texture2D white;
  readonly Color Ink=new Color(.035f,.065f,.09f),Teal=new Color(.36f,.88f,.77f),Amber=new Color(1,.69f,.38f),Cream=new Color(.9f,.94f,.94f);
  float styledScale;
  float Scale=>Mathf.Clamp(Screen.height/850f,1,1.5f);
  float PanelPixels=>Mathf.Min(Screen.width*.41f,370*Scale);
  Vector3 Position(int id,float y=.08f)=>new Vector3(id%12-5.5f,y,3.5f-id/12);
  Material Mat(Color color){if(palette.TryGetValue(color,out var cached))return cached;var material=new Material(Shader.Find("EngineeringLab/Studio")??Shader.Find("Unlit/Color"));material.color=color;materials.Add(material);palette[color]=material;return material;}
  Transform Shape(string name,Vector3 position,Vector3 size,Color color,PrimitiveType type=PrimitiveType.Cube){var go=GameObject.CreatePrimitive(type);go.name=name;go.transform.SetParent(stage.transform);go.transform.position=position;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=Mat(color);return go.transform;}
  void ClearArt(){if(stage){stage.SetActive(false);Destroy(stage);}foreach(var material in materials)if(material)Destroy(material);materials.Clear();palette.Clear();tiles.Clear();}
  void BuildStage(){ClearArt();stage=new GameObject("COST FIELD / "+Titles[lesson]);var camera=new GameObject("Overhead diagnostic camera");camera.transform.SetParent(stage.transform);view=camera.AddComponent<Camera>();view.clearFlags=CameraClearFlags.SolidColor;view.backgroundColor=Ink;view.orthographic=true;view.farClipPlane=100;
   var key=new GameObject("Soft overhead light");key.transform.SetParent(stage.transform);key.transform.rotation=Quaternion.Euler(60,-30,0);key.AddComponent<Light>().intensity=1.1f;
   Shape("Survey frame",new Vector3(0,-.35f,0),new Vector3(12.7f,.5f,8.7f),new Color(.08f,.13f,.17f));
   for(int z=-1;z<=1;z+=2)Shape("Frame edge",new Vector3(0,-.03f,z*4.15f),new Vector3(12.5f,.08f,.06f),lesson==0?new Color(.7f,.6f,.34f):lesson==1?new Color(.3f,.6f,.9f):new Color(.9f,.48f,.2f));
   if(lesson==0){for(int i=0;i<4;i++)Shape("Depot cargo",new Vector3(-4.5f+i*3,-.02f,4.35f),new Vector3(1.2f,.35f,.35f),new Color(.56f,.46f,.29f));}
   else if(lesson==1){for(int i=0;i<6;i++){Shape("Concourse bay marker",new Vector3(-5+i*2,-.01f,4.3f),new Vector3(.6f,.15f,.28f),new Color(.35f,.65f,.85f));}}
   else{for(int i=0;i<6;i++)Shape("Plant caution stripe",new Vector3(-5+i*2,-.01f,4.3f),new Vector3(1,.15f,.3f),i%2==0?Amber:new Color(.2f,.2f,.2f));}
   courier=Shape(lesson==0?"Supply rover":lesson==1?"Cargo carrier":"Inspection unit",Position(map.start,.4f),new Vector3(.45f,.4f,.45f),Teal);goalMarker=Shape("Destination beacon",Position(map.goal,.35f),new Vector3(.52f,.4f,.52f),Cream,PrimitiveType.Cylinder);
   activeLine=Line("Active weighted route",Teal);referenceLine=Line("Distance-only reference",Amber);BuildTiles();FitCamera();Pose();
  }
  LineRenderer Line(string name,Color color){var go=new GameObject(name);go.transform.SetParent(stage.transform);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=Mat(color);line.startColor=line.endColor=color;line.startWidth=line.endWidth=.045f;line.useWorldSpace=true;return line;}
  void BuildTiles(){foreach(var tile in tiles){tile.SetActive(false);Destroy(tile);}tiles.Clear();for(int id=0;id<map.cells.Length;id++){var c=map.cells[id];float intensity=(float)(lesson==0?c.terrain:lesson==1?c.traffic:c.hazard);Color low=lesson==0?new Color(.27f,.39f,.29f):lesson==1?new Color(.20f,.36f,.50f):new Color(.26f,.36f,.37f);Color high=lesson==0?new Color(.55f,.34f,.18f):lesson==1?new Color(.36f,.52f,.73f):new Color(.64f,.24f,.13f);var tile=Shape("Cell "+id+" / "+(c.wall?"wall":LayerNames[lesson]),Position(id,c.wall?.18f:0),new Vector3(.93f,c.wall?.4f:.12f,.93f),c.wall?new Color(.19f,.24f,.28f):Color.Lerp(low,high,intensity));tiles.Add(tile.gameObject);if(c.narrow&&!c.wall){var stripe=Shape("Narrow lane "+id,Position(id,.09f),new Vector3(.08f,.025f,.86f),new Color(.8f,.82f,.64f));tiles.Add(stripe.gameObject);}}
  }
  void FitCamera(){if(!view)return;view.rect=new Rect(0,0,1-PanelPixels/Screen.width,1);view.transform.position=new Vector3(0,20,0);view.transform.rotation=Quaternion.Euler(90,0,0);view.orthographicSize=Mathf.Max(6.2f,7.1f/Mathf.Max(.3f,view.aspect));}
  void Route(LineRenderer line,int[] route,float y,float offset){line.positionCount=route==null?0:route.Length;if(route!=null)for(int i=0;i<route.Length;i++)line.SetPosition(i,Position(route[i],y)+new Vector3(offset,0,offset));}
  void Pose(){if(!stage)return;if(courier)courier.position=Position(runner,.4f);Route(activeLine,dirty||result==null?null:result.path,.32f,-.10f);Route(referenceLine,dirty||result==null?null:result.referencePath,.26f,.10f);}
  Texture2D Solid(Color color){var texture=new Texture2D(1,1);texture.SetPixel(0,0,color);texture.Apply();textures.Add(texture);return texture;}
  void Styles(){
   if(body==null){var font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");body=new GUIStyle(GUI.skin.label){font=font,fontSize=16,wordWrap=true,padding=new RectOffset(0,0,3,5)};body.normal.textColor=Cream;small=new GUIStyle(body){fontSize=12};small.normal.textColor=Teal;title=new GUIStyle(body){fontSize=24,fontStyle=FontStyle.Bold};number=new GUIStyle(body){fontSize=15,alignment=TextAnchor.MiddleCenter,padding=new RectOffset(0,0,0,0)};number.normal.textColor=Cream;
   button=new GUIStyle(GUI.skin.button){font=font,fontSize=16,wordWrap=true,padding=new RectOffset(10,10,11,11),margin=new RectOffset(0,0,4,4),border=new RectOffset(0,0,0,0)};button.normal.background=Solid(new Color(.13f,.22f,.28f));button.normal.textColor=Cream;button.hover.background=Solid(new Color(.21f,.36f,.4f));button.hover.textColor=Color.white;button.active.background=Solid(new Color(.25f,.5f,.46f));button.active.textColor=Color.white;button.focused=button.hover;
   primary=new GUIStyle(button);primary.normal.background=Solid(Teal);primary.normal.textColor=Ink;panel=new GUIStyle(GUI.skin.box){padding=new RectOffset(18,18,16,18)};panel.normal.background=Solid(new Color(.055f,.095f,.13f));chip=new GUIStyle(body){alignment=TextAnchor.MiddleLeft,padding=new RectOffset(12,12,7,7)};chip.normal.background=Solid(new Color(.075f,.13f,.17f));white=Solid(Color.white);

   }
   if(Mathf.Abs(styledScale-Scale)<.001f)return;styledScale=Scale;
   body.fontSize=Mathf.RoundToInt(16*Scale);body.padding=ScaledPadding(0,0,3,5);
   small.fontSize=Mathf.RoundToInt(14*Scale);small.padding=ScaledPadding(0,0,1,2);
   title.fontSize=Mathf.RoundToInt(24*Scale);title.padding=ScaledPadding(0,0,0,0);
   button.fontSize=primary.fontSize=Mathf.RoundToInt(16*Scale);
   button.padding=primary.padding=ScaledPadding(10,10,11,11);button.margin=primary.margin=ScaledPadding(0,0,4,4);
   panel.padding=ScaledPadding(18,18,16,18);
   number.fontSize=Mathf.RoundToInt(15*Scale);chip.fontSize=body.fontSize;chip.padding=ScaledPadding(12,12,7,7);
  }
  RectOffset ScaledPadding(int left,int right,int top,int bottom)=>new RectOffset(Mathf.RoundToInt(left*Scale),Mathf.RoundToInt(right*Scale),Mathf.RoundToInt(top*Scale),Mathf.RoundToInt(bottom*Scale));
  Rect NativePixels(Rect rect)=>new Rect(Mathf.Round(rect.x*Scale),Mathf.Round(rect.y*Scale),Mathf.Round(rect.width*Scale),Mathf.Round(rect.height*Scale));
  void NativeLabel(Rect rect,string value,GUIStyle style)=>GUI.Label(NativePixels(rect),value,style);
  void NativeBox(Rect rect,GUIContent value,GUIStyle style)=>GUI.Box(NativePixels(rect),value,style);
  void NativeTexture(Rect rect,Texture value)=>GUI.DrawTexture(NativePixels(rect),value);

  void Pointer(){var e=Event.current;if(e.type!=EventType.MouseDown||e.button!=0||menu||e.mousePosition.x>=Screen.width-PanelPixels)return;var ray=view.ScreenPointToRay(new Vector2(e.mousePosition.x,Screen.height-e.mousePosition.y));var plane=new Plane(Vector3.up,Vector3.zero);if(plane.Raycast(ray,out float distance)){var p=ray.GetPoint(distance);int x=Mathf.FloorToInt(p.x+6),row=Mathf.FloorToInt(4-p.z);if(x>=0&&x<12&&row>=0&&row<8){Pick(row*12+x,paintMode);e.Use();}}}
  string Value(double value)=>double.IsInfinity(value)?"∞":value.ToString("F1");
  void OnGUI(){if(map==null||view==null)return;gameWidth=Screen.width;gameHeight=Screen.height;Styles();Pointer();float s=Scale,w=Screen.width/s,h=Screen.height/s,pw=PanelPixels/s,sceneWidth=w-pw;
   NativeLabel(new Rect(20,16,sceneWidth-40,24),"ENGINEERING LAB / NAVIGATION COST FIELD",small);NativeLabel(new Rect(20,44,sceneWidth-40,58),Titles[lesson],title);NativeLabel(new Rect(20,108,sceneWidth-40,53),dirty?"FIELD STALE  /  Rebuild after every edit":result.metrics.reachable?"FIELD CURRENT  /  Select a cell to inspect":"FIELD CURRENT  /  Origin has no legal route",chip);
   float tileSize=view.WorldToScreenPoint(Position(1)).x-view.WorldToScreenPoint(Position(0)).x;
   for(int id=0;id<map.cells.Length;id++){var p=view.WorldToScreenPoint(Position(id,.25f));float size=tileSize/s*.92f;var rect=new Rect(p.x/s-size/2,(Screen.height-p.y)/s-size/2,size,size);if(id==selectedCell){GUI.color=Teal;NativeTexture(new Rect(rect.x-2,rect.y-2,rect.width+4,2),white);NativeTexture(new Rect(rect.x-2,rect.y-2,2,rect.height+4),white);NativeTexture(new Rect(rect.x-2,rect.yMax,rect.width+4,2),white);NativeTexture(new Rect(rect.xMax,rect.y-2,2,rect.height+4),white);GUI.color=Color.white;}
    if(!map.cells[id].wall){string label=id==map.start?"S":id==map.goal?"G":dirty?"·":result.walkable[id]?double.IsInfinity(result.field[id])?"∞":result.field[id].ToString("F0"):"×";NativeLabel(rect,label,number);}}
   NativeLabel(new Rect(20,h-115,sceneWidth-40,58),"TEAL  Lowest active cost     AMBER  Fewest steps\nS Origin · G Goal · × Forbidden · ∞ Disconnected\nCell numbers: rounded cost remaining",small);NativeLabel(new Rect(20,h-56,sceneWidth-40,50),"Click to inspect · P toggles paint · arrows select\nEnter edits · R rebuilds · Space moves one edge",body);
   GUILayout.BeginArea(NativePixels(new Rect(w-pw,0,pw,h)),panel);scroll=GUILayout.BeginScrollView(scroll);GUILayout.Label("14 / COST FIELD DIAGNOSTICS",small);
   if(menu){GUILayout.Label("CHOOSE A FIELD",title);if(GUILayout.Button("Back to field",primary))SetMenu(false);for(int k=0;k<3;k++)if(GUILayout.Button(Titles[k],button))Select(k);GUILayout.Label("OTHER LABS",small);for(int k=0;k<Missions.LabScenes.Names.Length;k++)if(GUILayout.Button(Missions.LabScenes.Titles[k],button)&&Application.CanStreamedLevelBeLoaded("Assets/Scenes/"+Missions.LabScenes.Names[k]+".unity"))SceneManager.LoadScene("Assets/Scenes/"+Missions.LabScenes.Names[k]+".unity");GUILayout.EndScrollView();GUILayout.EndArea();return;}
   GUILayout.Label(completed?"Connection restored":failed?"Dispatch rejected":dirty?"Awaiting rebuild":result.metrics.reachable?"Route available":"Origin disconnected",title);GUILayout.Label(completed?"VERIFIED":failed?"RETRY":"OBJECTIVE "+(goalPhase+1)+" / 4",small);GUILayout.Label(Goal,body);GUI.enabled=!completed&&!failed;if(lesson==1){GUILayout.Label("Movement class: "+policy.movement,body);GUILayout.BeginHorizontal();if(GUILayout.Button("Pedestrian",button))SetMovement("pedestrian");if(GUILayout.Button("Wide carrier",button))SetMovement("carrier");GUILayout.EndHorizontal();}if(lesson==2){GUILayout.Label("Exclude exposure ≥ "+policy.threshold.ToString("F2"),body);GUILayout.BeginHorizontal();foreach(double v in new[]{.5,.9,1})if(GUILayout.Button(v.ToString("F2"),button))SetThreshold(v);GUILayout.EndHorizontal();}
   if(goalPhase==2&&GUILayout.Button("Seal gate / stress test",primary))LoadStress();if(goalPhase==3&&GUILayout.Button("Restore upper crossing",primary))RestoreCrossing();if(GUILayout.Button("Rebuild field  [R]",primary))Rebuild();GUILayout.BeginHorizontal();if(GUILayout.Button("Step  [Space]",button))StepCourier();if(GUILayout.Button("Complete dispatch",button))Dispatch();GUILayout.EndHorizontal();GUI.enabled=true;
   if(GUILayout.Button("Retry challenge",button))Retry();GUILayout.Label(status,body);
   if(goalPhase==1&&GUILayout.Button("Inspect short crossing C6 / R5",button))Pick(53,false);GUILayout.Label("CELL C"+(selectedCell%12+1)+" / R"+(selectedCell/12+1),small);var cell=map.cells[selectedCell];GUILayout.Label(cell.wall?"Wall / forbidden":cell.narrow?"Narrow lane / class restriction":"Open cell",body);GUILayout.Label(LayerNames[lesson]+" "+(lesson==0?cell.terrain:lesson==1?cell.traffic:cell.hazard).ToString("F2"),body);
   if(!dirty&&result!=null)GUILayout.Label("Entry cost "+Value(result.costs[selectedCell])+"\nCost to goal "+Value(result.field[selectedCell])+"\n"+(result.walkable[selectedCell]?"Legal for current class":"Forbidden by a hard rule"),body);else GUILayout.Label("Rebuild to inspect current costs.",body);
   if(result!=null&&!dirty){GUILayout.Label("SAME MAP / SAME HARD RULES",small);GUILayout.Label("Active: "+(result.metrics.reachable?result.metrics.steps+" edges · "+Value(result.metrics.cost)+" cost units":"No route"),body);GUILayout.Label("Distance-only: "+(result.referenceMetrics.reachable?result.referenceMetrics.steps+" edges · "+Value(result.referenceMetrics.cost)+" active cost units":"No route"),body);GUILayout.Label("Expanded "+result.expanded+" cells · dispatch "+routeStep+" / "+Mathf.Max(0,result.path.Length-1),small);}
   if(GUILayout.Button("Switch scenario / lab",button))SetMenu(true);GUI.enabled=!completed&&!failed;GUILayout.Label("EDIT POLICY / THEN REBUILD",small);GUILayout.Label(LayerNames[lesson]+" weight "+policy.weight.ToString("F1"),body);GUILayout.BeginHorizontal();foreach(double v in new[]{0d,2d,6d})if(GUILayout.Button(v==0?"Ignore · 0":v==2?"Balanced · 2":"Avoid · 6",button))SetWeight(v);GUILayout.EndHorizontal();


   GUILayout.Label("PAINT / INSPECT",small);if(GUILayout.Button(paintMode?"Paint ON [P]":"Inspect ON [P]",button))paintMode=!paintMode;GUILayout.BeginHorizontal();if(GUILayout.Button("Wall toggle",button))brush=0;if(GUILayout.Button(LayerNames[lesson]+" toggle",button))brush=1;GUILayout.EndHorizontal();GUILayout.Label("Brush: "+(brush==0?"wall":LayerNames[lesson])+". Enter edits the selected cell.",body);
   GUI.enabled=true;GUILayout.Label("THE MODEL",small);GUILayout.Label("Entering a legal cell costs 1 + weight × "+LayerNames[lesson].ToLower()+". Reverse Dijkstra builds the cost remaining from every cell to G. The amber route minimizes edge count, then is measured with your active costs.",body);GUILayout.Label(lesson==0?"Use for authored movement costs across terrain. Costs are not vehicle travel time or suspension physics.":lesson==1?"Use for congestion preference and class restrictions. This static snapshot does not simulate crowds, reservations or collision avoidance.":"Use for authored risk penalties and hard exclusions. This is not an evacuation or real-world safety predictor.",body);GUILayout.EndScrollView();GUILayout.EndArea();
  }
 }
}
