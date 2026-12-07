using UnityEngine;
using UnityEngine.SceneManagement;

namespace EngineeringLab.IK
{
    public sealed partial class IKStudio
    {
        bool help, menu;
        Vector2 menuScroll;
        float styledScale;
        readonly Rect[] labelRects = new Rect[3];
        int labelCount;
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
            heading = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold };
            text = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            muted = new GUIStyle(text) { fontSize = 12 };
            action = new GUIStyle(GUI.skin.button) { fontSize = 14, fixedHeight = 33, padding = new RectOffset(9, 9, 3, 3) };
            flat = new Texture2D(1, 1); flat.SetPixel(0, 0, new Color(.15f, .23f, .27f)); flat.Apply();
            hover = new Texture2D(1, 1); hover.SetPixel(0, 0, new Color(.25f, .36f, .4f)); hover.Apply();
            action.normal.background = flat; action.hover.background = hover; action.active.background = hover; action.focused.background = hover;
            action.border = new RectOffset(); action.normal.textColor = action.hover.textColor = action.active.textColor = action.focused.textColor = Color.white;
            heading.normal.textColor = text.normal.textColor = new Color(.93f, .95f, .94f);
            muted.normal.textColor = new Color(.74f, .82f, .82f);
            }
            if (Mathf.Abs(styledScale - UIScale) < .001f) return;
            styledScale = UIScale;
            heading.fontSize = Mathf.RoundToInt(24 * UIScale);
            text.fontSize = Mathf.RoundToInt(16 * UIScale);
            muted.fontSize = Mathf.RoundToInt(14 * UIScale);
            action.fontSize = Mathf.RoundToInt(15 * UIScale);
            action.fixedHeight = Mathf.Round(34 * UIScale);
            action.padding = new RectOffset(Mathf.RoundToInt(9 * UIScale), Mathf.RoundToInt(9 * UIScale), Mathf.RoundToInt(3 * UIScale), Mathf.RoundToInt(3 * UIScale));
        }
        bool Button(string label, float width = 0)
        {
            return width == 0 ? GUILayout.Button(label, action) : GUILayout.Button(label, action, GUILayout.Width(Mathf.Round(width * UIScale)));
        }
        void OnGUI()
        {
            if (rigs == null || rigs.Length != 3 || !sceneCamera) return;
            gameWidth = Screen.width; gameHeight = Screen.height;
            Styles(); if (!menu && !help && focused) Pointer(Event.current);
            float width = Screen.width / UIScale, height = Screen.height / UIScale;
            Panel(new Rect(12, 12, width - 24, 126));
            GUILayout.BeginArea(Pixels(new Rect(30, 21, width - 60, 112)));
            GUILayout.BeginHorizontal(); GUILayout.Label("IK / SPATIAL STUDIO", heading); GUILayout.FlexibleSpace();
            if (Button("How / why", 110)) { help = !help; menu = false; CancelPointer(); }
            if (Button("All labs", 90)) SetMenu(!menu);
            if (Button("Analysis", 90)) SceneManager.LoadScene("IKLab");
            GUILayout.EndHorizontal(); GUILayout.BeginHorizontal();
            for (int i = 0; i < 3; i++) { GUI.color = i == job ? new Color(.45f, .87f, .8f) : Color.white; if (Button(Titles[i])) { help = menu = false; Select(i); } }
            GUI.color = Color.white; GUILayout.EndHorizontal(); GUILayout.Label(Context[job], text); GUILayout.EndArea();
            if (!help && !menu) WorldLabels();
            Panel(new Rect(12, height - Footer + 4, width - 24, Footer - 16));
            GUILayout.BeginArea(Pixels(new Rect(30, height - Footer + 13, width - 60, Footer - 30)));
            GUILayout.BeginHorizontal(); GUI.backgroundColor = new Color(.25f, .75f, .64f);
            if (Button(job == 1 ? "Plant foot [R]" : "Solve once [R]", 140)) Solve(); GUI.backgroundColor = Color.white;
            if (Button("Reset", 70)) Select(job);
            if (Button("Try failure", 100)) Failure();
            if (Button(liveDrag ? "Live drag: on" : "Live drag: off", 125)) { liveDrag = !liveDrag; CancelPointer(); }
            if (Button(showReference ? "Reference: on" : "Reference: off", 130)) { showReference = !showReference; if (solved) UpdateComparison(); }
            if (Button("Frame [H]", 100)) HomeView();
            GUILayout.FlexibleSpace(); GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (job == 1)
            {
                if (Button("Slope " + slope + "°", 110)) { slope = slope == 0 ? 15 : slope == 15 ? 30 : 0; Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope); Edit(); }
                if (Button(alignFoot ? "Sole: aligned" : "Sole: level", 125)) { alignFoot = !alignFoot; Edit(); }
            }
            else if (job == 2 && Button("Stop ±" + jointLimit + "°", 125)) { jointLimit = jointLimit == 125 ? 20 : 125; Edit(); }
            else if (job == 0 && Button("Flip elbow guide", 140)) { Active.hint.position = new Vector3(-.65f, .9f, -Active.hint.position.z); Edit(); }
            if (Button("Check task", 110)) CheckTask();
            GUILayout.FlexibleSpace(); GUI.color = taskChecked ? new Color(.45f, .87f, .8f) : Color.white;
            GUILayout.Label(!solved ? "READY / NO MEASUREMENT" : (Accepted ? "CONTACT" : "NEEDS ADJUSTMENT") + "   GAP " + (gap * 100).ToString("F1") + " cm" + (job == 1 ? "   SOLE " + soleAngle.ToString("F1") + "°" : ""), text); GUI.color = Color.white;
            GUILayout.EndHorizontal();
            GUILayout.Label(feedback, text);
            GUILayout.Label(solved && showReference ? job == 1 ? "PINK X-RAY: level sole, same ankle  /  edge clearance " + (edgeA * 100).ToString("F1") + " / " + (edgeB * 100).ToString("F1") + " cm (negative = penetration)" : job == 0 ? "PINK: fixed +Z guide / x-ray, same target and lengths" : "PINK X-RAY: fixed ±125° stops / 32 sweeps / gap " + (referenceGap * 100).ToString("F1") + " cm" : Task[job], muted);
            GUILayout.Label("Drag handles · Empty drag / Q/E: orbit · Wheel / +/-: zoom · Arrows / PgUp/PgDn: move", muted);
            GUILayout.EndArea();
            if (help || menu)
            {
                float cardWidth = Mathf.Min(width - 60, 640); Panel(new Rect((width - cardWidth) / 2, 150, cardWidth, height - Footer - 160));
                GUILayout.BeginArea(Pixels(new Rect((width - cardWidth) / 2 + 18, 160, cardWidth - 36, height - Footer - 180)));
                menuScroll = GUILayout.BeginScrollView(menuScroll);
                if (help) { GUILayout.Label("UNDERSTAND THE TASK", heading); GUILayout.Label(Task[job], text); GUILayout.Space(10 * UIScale); GUILayout.Label(Why[job], text); }
                else
                {
                    GUILayout.Label("CHOOSE A LAB", heading);
                    var names = EngineeringLab.Missions.LabScenes.Names; var titles = EngineeringLab.Missions.LabScenes.Titles;
                    for (int i = 0; i < names.Length; i++) if (Button(titles[i])) { if (names[i] == "IKStudio") SetMenu(false); else SceneManager.LoadScene(names[i]); }
                }
                GUILayout.EndScrollView(); GUILayout.EndArea();
            }
        }
        void Tag(Vector3 p, string label, float dx, float dy, Color color)
        {
            var v = sceneCamera.WorldToScreenPoint(p); if (v.z <= 0) return;
            float x = Mathf.Clamp(v.x / UIScale + dx, 24, Screen.width / UIScale - 220);
            float y = Mathf.Clamp((Screen.height - v.y) / UIScale + dy, 148, Screen.height / UIScale - Footer - 34);
            var rect = new Rect(x, y, 204, 30);
            float originalY = y;
            for (int attempt = 0; attempt < 7; attempt++)
            {
                bool overlap = false; for (int i = 0; i < labelCount; i++) overlap |= rect.Overlaps(labelRects[i]);
                if (!overlap) break;
                int offset = (attempt / 2 + 1) * (attempt % 2 == 0 ? 34 : -34);
                rect.y = Mathf.Clamp(originalY + offset, 148, Screen.height / UIScale - Footer - 34);
            }
            if (labelCount < labelRects.Length) labelRects[labelCount++] = rect;
            Panel(rect); var old = GUI.color; GUI.color = color;
            GUI.Label(Pixels(new Rect(rect.x + 7, rect.y + 4, rect.width - 14, 24)), label, muted); GUI.color = old;
        }
        void WorldLabels()
        {
            labelCount = 0;
            var mint = new Color(.5f, .95f, .82f); var copper = new Color(1, .67f, .44f);
            Tag(Active.target.position, job == 0 ? "DRAG / HANDLE" : job == 1 ? "DRAG / CONTACT" : "DRAG / PART (XY)", 18, -28, copper);
            if (Active.hint) Tag(Active.hint.position, job == 0 ? "DRAG / ELBOW GUIDE" : "DRAG / KNEE GUIDE", -182, 10, mint);
            if (job == 1 && solved && showReference) Tag(contactPoint + contactNormal * .45f, "RAYCAST NORMAL", 12, -25, mint);
        }
        Rect Pixels(Rect rect) => new Rect(Mathf.Round(rect.x * UIScale), Mathf.Round(rect.y * UIScale), Mathf.Round(rect.width * UIScale), Mathf.Round(rect.height * UIScale));
        void Panel(Rect rect)
        {
            rect = Pixels(rect);
            var color = GUI.color; GUI.color = new Color(.22f, .32f, .37f, .96f); GUI.DrawTexture(rect, Texture2D.whiteTexture);
            rect.x += 1; rect.y += 1; rect.width -= 2; rect.height -= 2;
            GUI.color = new Color(.035f, .07f, .09f, .97f); GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = color;
        }
    }
}
