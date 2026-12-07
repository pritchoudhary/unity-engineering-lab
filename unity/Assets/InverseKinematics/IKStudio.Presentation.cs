using UnityEngine;
using UnityEngine.SceneManagement;

namespace EngineeringLab.IK
{
    public sealed partial class IKStudio
    {
        bool help, menu;
        Vector2 menuScroll, inspectorScroll;
        bool moreControls;
        GUIStyle primaryAction, kicker, measure, toggle, navigationAction;
        Texture2D primaryFill;
        float styledScale;
        readonly Rect[] labelRects = new Rect[3];
        readonly Transform[] labelTargets = new Transform[3];
        int labelCount;
        static readonly string[] Tabs = { "01  Character reach", "02  Ground contact", "03  Assembly arm" };
        static readonly string[] PanelTitles = { "Reach the handle", "Plant the foot", "Position the tool" };
        static readonly string[] SectionKickers = { "01 / REACH", "02 / CONTACT", "03 / ASSEMBLY" };
        static readonly string[] Context = {
            "CHARACTER REACH   /   You place the hand. IK bends the shoulder and elbow.",
            "STEP ONTO A RAMP   /   You pick the contact. IK reaches and orients the sole.",
            "ASSEMBLY CELL   /   You place the part. IK rotates three constrained hinges." };
        static readonly string[] Task = {
            "Reach the handle within 2 cm. Compare the second elbow bend at the same hand position.",
            "Plant the foot: reach within 2 cm, sole within 2 degrees, neither sole edge below the surface.",
            "Reach within 2 cm. Try the 20-degree stops and compare the fixed 125-degree reference." };
        static readonly string[] Why = {
            "HOW / WHY\nThe hand destination leaves the elbow free to bend in different directions. The mint guide picks a bend plane. The pink x-ray line uses a fixed +Z guide, with the same target and link lengths.\n\nUSE\nReaching handles, aiming hands at props and adapting authored poses to different object positions.\n\nAVOID / LIMITS\nIK alone does not prevent the arm passing through a body or cupboard. This original Transform solver has no anatomical limits, finger contact, Animator or humanoid retargeting. Use a constrained animation rig for those requirements.",
            "HOW / WHY\nA Unity raycast supplies the actual ramp point and normal. Position places the ankle; orientation lets the sole follow the surface. Pink is a level sole at the same ankle. The mint line is the queried normal. Negative edge clearance means penetration.\n\nUSE\nFoot placement on steps/slopes, contact previews and adapting a pose to uneven ground.\n\nAVOID / LIMITS\nThe body is fixed. This is not walking, balance, root-motion correction or dynamic physics. One planar ramp is sampled at the contact; uneven or narrow supports need multiple samples and support tests.",
            "HOW / WHY\nCCD turns the last hinge first, then works toward the base. Every update clamps a joint stop. Pink repeats the same target and starting pose with fixed 125-degree stops and 32 sweeps. Tightening the stops can make the task impossible for this chain.\n\nUSE\nTool reach previews, articulated mechanisms and joint-budget experiments.\n\nAVOID / LIMITS\nAll three hinges share an XY plane. This is not a six-axis robot, collision planning or a guarantee of the best global solution. Use a suitable constrained optimizer for production motion planning." };
        public void SetMenu(bool value) { menu = value; help = false; CancelPointer(); }
        void Styles()
        {
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = true };
                text = new GUIStyle(GUI.skin.label) { wordWrap = true };
                muted = new GUIStyle(text);
                kicker = new GUIStyle(text) { fontStyle = FontStyle.Bold };
                measure = new GUIStyle(heading);
                action = new GUIStyle(GUI.skin.button) { wordWrap = true, border = new RectOffset() };
                flat = Swatch(new Color(.13f, .21f, .25f)); hover = Swatch(new Color(.22f, .34f, .37f));
                primaryFill = Swatch(new Color(.38f, .86f, .74f));
                action.normal.background = flat; action.hover.background = action.active.background = action.focused.background = hover;
                action.normal.textColor = action.hover.textColor = action.active.textColor = action.focused.textColor = new Color(.9f, .94f, .93f);
                navigationAction = new GUIStyle(action);
                primaryAction = new GUIStyle(action);
                primaryAction.normal.background = primaryAction.hover.background = primaryAction.active.background = primaryAction.focused.background = primaryFill;
                primaryAction.normal.textColor = primaryAction.hover.textColor = primaryAction.active.textColor = primaryAction.focused.textColor = new Color(.035f, .09f, .08f);
                toggle = new GUIStyle(GUI.skin.toggle) { wordWrap = true };
                toggle.normal.textColor = toggle.onNormal.textColor = toggle.hover.textColor = toggle.onHover.textColor = Color.white;
                heading.normal.textColor = text.normal.textColor = measure.normal.textColor = new Color(.93f, .96f, .94f);
                muted.normal.textColor = new Color(.72f, .81f, .81f); kicker.normal.textColor = new Color(.45f, .87f, .77f);
            }
            if (Mathf.Abs(styledScale - UIScale) < .001f) return;
            styledScale = UIScale;
            heading.fontSize = Mathf.RoundToInt(22 * UIScale); measure.fontSize = Mathf.RoundToInt(24 * UIScale);
            text.fontSize = toggle.fontSize = Mathf.RoundToInt(16 * UIScale); muted.fontSize = kicker.fontSize = Mathf.RoundToInt(14 * UIScale);
            action.fontSize = primaryAction.fontSize = navigationAction.fontSize = Mathf.RoundToInt(15 * UIScale);
            navigationAction.fixedHeight = 0; navigationAction.padding = Padding(8, 8, 4, 4); navigationAction.margin = Padding(0, 0, 0, 0);
            action.fixedHeight = 0; action.padding = Padding(10, 10, 8, 8); action.margin = Padding(0, 0, 3, 3);
            primaryAction.fixedHeight = Mathf.Round(44 * UIScale); primaryAction.padding = Padding(10, 10, 8, 8); primaryAction.margin = Padding(0, 0, 4, 5);
            toggle.padding = Padding(23, 0, 3, 3); toggle.margin = Padding(0, 0, 4, 4);
        }
        Texture2D Swatch(Color color)
        {
            var texture = new Texture2D(1, 1); texture.SetPixel(0, 0, color); texture.Apply(); return texture;
        }
        RectOffset Padding(int left, int right, int top, int bottom) => new RectOffset(Mathf.RoundToInt(left * UIScale), Mathf.RoundToInt(right * UIScale), Mathf.RoundToInt(top * UIScale), Mathf.RoundToInt(bottom * UIScale));
        bool Button(string label) => GUILayout.Button(label, action, GUILayout.MinHeight(34 * UIScale));
        bool ToggleRow(bool value, string label)
        {
            var row = GUILayoutUtility.GetRect(1, 32 * UIScale, GUILayout.ExpandWidth(true));
            if (GUI.Button(row, GUIContent.none, GUIStyle.none)) value = !value;
            var square = new Rect(row.x, row.y + 5 * UIScale, 36 * UIScale, 20 * UIScale);
            var old = GUI.color; GUI.color = value ? new Color(.38f, .86f, .74f) : new Color(.22f, .32f, .36f);
            GUI.DrawTexture(square, Texture2D.whiteTexture); GUI.color = old;
            GUI.color = value ? new Color(.035f, .09f, .08f) : Color.white; GUI.Label(new Rect(square.x + 3 * UIScale, square.y, square.width, square.height), value ? "ON" : "OFF", muted); GUI.color = old;
            GUI.Label(new Rect(row.x + 45 * UIScale, row.y + 2 * UIScale, row.width - 45 * UIScale, row.height), label, text);
            return value;
        }
        void Section(string title)
        {
            GUILayout.Space(13 * UIScale); var line = GUILayoutUtility.GetRect(1, UIScale, GUILayout.ExpandWidth(true));
            var old = GUI.color; GUI.color = new Color(.22f, .32f, .35f); GUI.DrawTexture(line, Texture2D.whiteTexture); GUI.color = old;
            GUILayout.Space(10 * UIScale); GUILayout.Label(title, kicker);
        }
        void OnGUI()
        {
            if (rigs == null || rigs.Length != 3 || !sceneCamera) return;
            gameWidth = Screen.width; gameHeight = Screen.height; Styles();
            float width = ViewWidth / UIScale, height = ViewHeight / UIScale;
            var stageRect = InteractionPixelRect;
            var backdrop = GUI.color; GUI.color = new Color(.025f, .04f, .055f);
            GUI.DrawTexture(new Rect(0, 0, ViewWidth, stageRect.y), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, stageRect.y, stageRect.x, ViewHeight - stageRect.y), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(stageRect.xMax, stageRect.y, ViewWidth - stageRect.xMax, ViewHeight - stageRect.y), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, stageRect.yMax, ViewWidth, ViewHeight - stageRect.yMax), Texture2D.whiteTexture);
            GUI.color = backdrop;
            Panel(new Rect(12, 10, width - 24, Header - 10));
            GUI.Label(Pixels(new Rect(24, 17, width - 330, 29)), "IK / INTERACTION STUDIO", heading);
            if (GUI.Button(Pixels(new Rect(width - 294, 14, 104, 30)), help ? "Controls" : "Why & limits", navigationAction)) { help = !help; menu = false; inspectorScroll = Vector2.zero; CancelPointer(); }
            if (GUI.Button(Pixels(new Rect(width - 182, 14, 78, 30)), "All labs", navigationAction)) SetMenu(!menu);
            if (GUI.Button(Pixels(new Rect(width - 96, 14, 72, 30)), "Analysis", navigationAction)) SceneManager.LoadScene("IKLab");
            string[] tabs = { "01  Character reach", "02  Ground contact", "03  Assembly arm" };
            float tabWidth = (width - 64) / 3;
            for (int i = 0; i < 3; i++)
            {
                var old = GUI.backgroundColor; if (i == job) GUI.backgroundColor = new Color(.43f, .88f, .77f);
                if (GUI.Button(Pixels(new Rect(24 + i * (tabWidth + 8), 52, tabWidth, 32)), Tabs[i], navigationAction)) Select(i);
                GUI.backgroundColor = old;
                if (i == job) { var tint = GUI.color; GUI.color = new Color(.4f, .88f, .76f); GUI.DrawTexture(Pixels(new Rect(24 + i * (tabWidth + 8), 86, tabWidth, 2)), Texture2D.whiteTexture); GUI.color = tint; }
            }
            float side = InspectorLogicalWidth, panelX = width - side - 12;
            Panel(new Rect(panelX, Header + 8, side, height - Header - 20));
            GUILayout.BeginArea(Pixels(new Rect(panelX + 16, Header + 22, side - 32, height - Header - 48)));
            if (menu) DrawLabMenu();
            else
            {
                inspectorScroll = GUILayout.BeginScrollView(inspectorScroll);
                if (help)
                {
                    GUILayout.Label("UNDERSTAND THE INTERACTION", kicker); GUILayout.Label(PanelTitles[job], heading);
                    GUILayout.Space(10 * UIScale); GUILayout.Label(Task[job], text); GUILayout.Space(12 * UIScale); GUILayout.Label(Why[job], text);
                    GUILayout.Space(12 * UIScale); if (Button("Return to the controls")) help = false;
                }
                else DrawInspector();
                GUILayout.EndScrollView();
            }
            GUILayout.EndArea();
            var canvas = InteractionPixelRect;
            if (!menu) WorldLabels();
            if (!menu && GUI.Button(new Rect(canvas.x + 10 * UIScale, canvas.y + 10 * UIScale, 112 * UIScale, 30 * UIScale), "Fit view  [H]", navigationAction)) HomeView();
            var hintColor = GUI.color; GUI.color = new Color(.025f, .04f, .055f);
            GUI.DrawTexture(new Rect(canvas.x, canvas.yMax, canvas.width, ViewHeight - canvas.yMax), Texture2D.whiteTexture); GUI.color = hintColor;
            GUI.Label(new Rect(canvas.x + 8 * UIScale, ViewHeight - 26 * UIScale, canvas.width - 16 * UIScale, 24 * UIScale),
                job == 2 ? "Drag orange · Empty drag: orbit · Wheel: zoom" : "Drag orange / mint · Empty drag: orbit · Wheel: zoom", muted);
            if (!menu && !help && focused) Pointer(Event.current);
        }
        void DrawInspector()
        {
            GUILayout.Label(SectionKickers[job], kicker);
            GUILayout.Label(PanelTitles[job], heading);
            GUILayout.Space(8 * UIScale); GUILayout.Label(Task[job], text); GUILayout.Space(10 * UIScale);
            if (GUILayout.Button(job == 0 ? "Reach handle  [R]" : job == 1 ? "Plant foot  [R]" : "Reach workpiece  [R]", primaryAction)) Solve();
            GUILayout.BeginHorizontal(); if (Button("Reset pose")) Select(job); if (Button("Check task")) CheckTask(); GUILayout.EndHorizontal();
            bool nextLive = ToggleRow(liveDrag, "Solve while dragging");
            if (nextLive != liveDrag) { liveDrag = nextLive; CancelPointer(); }
            bool nextReference = ToggleRow(showReference, "Show fixed comparison");
            if (nextReference != showReference) { showReference = nextReference; if (solved) UpdateComparison(); }
            Section("OUTCOME");
            GUILayout.Label(!solved ? "READY TO POSE" : taskChecked ? "TASK CHECKED" : Accepted ? "CONTACT REACHED" : "ADJUST THE POSE", kicker);
            if (solved) GUILayout.Label((gap * 100).ToString("F1") + " cm gap", measure);
            GUILayout.Label(feedback, text);
            if (solved && showReference)
                GUILayout.Label(job == 1 ? "Level-sole reference. Edge clearance " + (edgeA * 100).ToString("F1") + " / " + (edgeB * 100).ToString("F1") + " cm. Negative means penetration."
                    : job == 0 ? "Pink: another elbow bend, same target and lengths." : "Pink: fixed ±125° stops, 32 sweeps. Gap " + (referenceGap * 100).ToString("F1") + " cm.", muted);
            Section("EXPLORE THE RESPONSE");
            if (job == 0 && Button("Flip the elbow guide")) { Active.hint.position = new Vector3(-.65f, .9f, -Active.hint.position.z); Edit(); }
            if (job == 1)
            {
                GUILayout.Label("Ramp slope", muted); GUILayout.BeginHorizontal();
                for (int i = 0; i < 3; i++) { float value = i * 15; if (Button(value + "°")) { slope = value; Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope); Edit(); } }
                GUILayout.EndHorizontal();
                bool aligned = ToggleRow(alignFoot, "Align sole to ground"); if (aligned != alignFoot) { alignFoot = aligned; Edit(); }
            }
            if (job == 2)
            {
                GUILayout.Label("Joint stops", muted); GUILayout.BeginHorizontal();
                if (Button("Tight ±20°")) { jointLimit = 20; Edit(); HomeView(); } if (Button("Wide ±125°")) { jointLimit = 125; Edit(); HomeView(); } GUILayout.EndHorizontal();
            }
            if (Button("Try a failure")) Failure();
            moreControls = GUILayout.Toggle(moreControls, "Camera and keyboard controls", toggle);
            if (moreControls)
            {
                if (Button("Frame interaction  [H]")) HomeView();
                GUILayout.Label("Empty drag / Q,E: orbit\nWheel / +,−: zoom\nArrows: move target\nPgUp / PgDn: depth", muted);
            }
        }
        void DrawLabMenu()
        {
            GUILayout.Label("ENGINEERING LABS", kicker); if (Button("Back to the interaction")) SetMenu(false);
            menuScroll = GUILayout.BeginScrollView(menuScroll);
            var names = EngineeringLab.Missions.LabScenes.Names; var titles = EngineeringLab.Missions.LabScenes.Titles;
            for (int i = 0; i < names.Length; i++) if (Button(titles[i])) { if (names[i] == "IKStudio") SetMenu(false); else SceneManager.LoadScene(names[i]); }
            GUILayout.EndScrollView();
        }
        void Tag(Vector3 point, string label, float dx, float dy, Color color, Transform target = null)
        {
            var v = sceneCamera.WorldToScreenPoint(point); if (v.z <= 0) return;
            var canvas = InteractionPixelRect;
            float left = canvas.x / UIScale + 8, right = canvas.xMax / UIScale - 8, top = canvas.y / UIScale + 8, bottom = canvas.yMax / UIScale - 8;
            float width = Mathf.Clamp(muted.CalcSize(new GUIContent(label)).x / UIScale + 18, 110, 176), height = 28;
            float x = Mathf.Clamp(v.x / UIScale + dx, left, right - width), y = Mathf.Clamp((ViewHeight - v.y) / UIScale + dy, top, bottom - height);
            var rect = new Rect(x, y, width, height);
            for (int attempt = 0; attempt < 7; attempt++)
            {
                bool overlap = false; for (int i = 0; i < labelCount; i++) overlap |= rect.Overlaps(labelRects[i]); if (!overlap) break;
                rect.y = Mathf.Clamp(y + (attempt / 2 + 1) * (attempt % 2 == 0 ? 32 : -32), top, bottom - height);
            }
            if (labelCount < labelRects.Length) { labelRects[labelCount] = rect; labelTargets[labelCount] = target; labelCount++; }
            Panel(rect); var old = GUI.color; GUI.color = color; GUI.Label(Pixels(new Rect(rect.x + 7, rect.y + 4, rect.width - 14, 22)), label, muted); GUI.color = old;
        }
        void WorldLabels()
        {
            labelCount = 0; var mint = new Color(.5f, .95f, .82f); var copper = new Color(1, .67f, .44f);
            Tag(Active.target.position, job == 0 ? "DRAG HANDLE" : job == 1 ? "PLACE CONTACT" : "DRAG WORKPIECE", 18, -30, copper, Active.target);
            if (Active.hint) Tag(Active.hint.position, job == 0 ? "ELBOW GUIDE" : "KNEE GUIDE", -145, 12, mint, Active.hint);
            if (job == 1 && solved && showReference) Tag(contactPoint + contactNormal * .45f, "GROUND NORMAL", 12, -24, mint);
        }
        Transform LabelTarget(Vector2 mouse)
        {
            for (int i = 0; i < labelCount; i++) if (labelTargets[i] && labelRects[i].Contains(mouse / UIScale)) return labelTargets[i];
            return null;
        }
        Rect Pixels(Rect rect) => new Rect(Mathf.Round(rect.x * UIScale), Mathf.Round(rect.y * UIScale), Mathf.Round(rect.width * UIScale), Mathf.Round(rect.height * UIScale));
        void Panel(Rect rect)
        {
            rect = Pixels(rect); var old = GUI.color;
            GUI.color = new Color(.18f, .28f, .31f); GUI.DrawTexture(rect, Texture2D.whiteTexture);
            rect.x++; rect.y++; rect.width -= 2; rect.height -= 2;
            GUI.color = new Color(.035f, .07f, .09f); GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = old;
        }
    }
}
