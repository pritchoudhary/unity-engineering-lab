using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EngineeringLab
{
    public sealed partial class SpringStudio
    {
        static readonly string[] TerminalNames = { "Model", "Lighting", "Audio" };
        static readonly string[] Titles = { "RELEASE / CARGO DOCK", "INTERRUPT / SELECTION", "FOLLOW / CAMERA" };
        static readonly string[] Introductions = {
            "Drag orange to set the release. Mint is critical damping with the same mass, stiffness and input.",
            "Select the actual workbench stations mid-motion. The selection updates now; the highlight keeps its velocity.",
            "Drive one actor, watch two real cameras. Left uses your spring; right keeps stiffness25 / critical damping." };
        static readonly string[] Explanation = {
            "HOW / WHY\nA stretched spring accelerates the carriage toward the dock. Damping removes motion energy. Too little leaves repeated crossings; too much takes longer to return. Mint is critical damping with the same mass, stiffness and release.\n\nTRY\nUse Replay at Bouncy, Critical and Heavy. Change only damping. Drag a different release while paused, or add an identical +2m/s impulse to both while running.\n\nUSE / AVOID\nUseful for response tuning, docking mechanisms and explaining suspension recovery. This original1D integrator drives native Transforms; it is not a Unity Joint, contact solver or safety simulation. Decorative rails are not collision stops. The display pauses if motion exceeds its illustrated travel.",
            "HOW / WHY\nA new selection changes the active content immediately. The highlight has position and velocity; an interrupted move retains both. The mint highlight receives exactly the same destination commands with critical damping. Motion must not delay input state.\n\nTRY\nClick Model, then Audio before the highlight arrives. Replay uses commands at0,0.35 and0.70seconds. Compare one damping choice at a time. The native selected signal is independent of the animated highlight.\n\nUSE / AVOID\nUseful for interruptible highlights, menus and spatial controls. Keep actual selection immediate, offer reduced motion and constrain visual overshoot in production. These world-space station props and native IMGUI controls demonstrate the response; they are not a production UI Toolkit skin.",
            "HOW / WHY\nWASD/arrows drive one actual actor. Two Unity Cameras follow that same actor through the original spring integrator. Left uses your damping/stiffness; right keeps1kg, stiffness25N/m and critical damping. A reversal exposes lag and recovery. Full actor renderer bounds are checked against a5% safe margin.\n\nTRY\nReplay the fixed reversal, pause and compare lag in metres. Change damping or stiffness and replay the identical input. Click either view's floor to move the actor directly.\n\nUSE / AVOID\nUseful for follow cameras, aim smoothing and motion feel. This is not a complete collision-aware camera, Cinemachine implementation or rigidbody controller. The actor is moved by Transform; props do not block it. The whole scene/frame performance is separate from solver cost." };
        GUIStyle heading, body, small, button;
        Texture2D flat, over;
        float styledScale;
        const float Header = 136, Footer = 208;
        Vector2 scroll;
        float Scale => Mathf.Max(1, (gameWidth > 0 ? gameWidth : Screen.width) / 1280f);
        void Styles()
        {
            if (heading == null)
            {
                heading = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold };
                body = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
                small = new GUIStyle(body) { fontSize = 12 };
                button = new GUIStyle(GUI.skin.button) { fontSize = 14, fixedHeight = 33, margin = new RectOffset(3, 3, 2, 2), padding = new RectOffset(8, 8, 3, 3) };
                flat = new Texture2D(1, 1); flat.SetPixel(0, 0, new Color(.15f, .23f, .27f)); flat.Apply();
                over = new Texture2D(1, 1); over.SetPixel(0, 0, new Color(.25f, .36f, .4f)); over.Apply();
                button.normal.background = flat; button.hover.background = button.active.background = button.focused.background = over; button.border = new RectOffset();
                heading.normal.textColor = body.normal.textColor = new Color(.93f, .95f, .94f); small.normal.textColor = new Color(.65f, .76f, .77f);
                button.normal.textColor = button.hover.textColor = button.active.textColor = button.focused.textColor = Color.white;
            }
            if (Mathf.Abs(styledScale - Scale) < .001f) return;
            styledScale = Scale;
            heading.fontSize = Mathf.RoundToInt(24 * Scale);
            body.fontSize = Mathf.RoundToInt(16 * Scale);
            small.fontSize = Mathf.RoundToInt(14 * Scale);
            button.fontSize = Mathf.RoundToInt(15 * Scale);
            button.fixedHeight = Mathf.Round(34 * Scale);
            button.margin = new RectOffset(Mathf.RoundToInt(3 * Scale), Mathf.RoundToInt(3 * Scale), Mathf.RoundToInt(2 * Scale), Mathf.RoundToInt(2 * Scale));
            button.padding = new RectOffset(Mathf.RoundToInt(8 * Scale), Mathf.RoundToInt(8 * Scale), Mathf.RoundToInt(3 * Scale), Mathf.RoundToInt(3 * Scale));
        }
        bool Button(string label, float width = 0) => width == 0 ? GUILayout.Button(label, button) : GUILayout.Button(label, button, GUILayout.Width(Mathf.Round(width * Scale)));
        Rect Pixels(Rect rect) => new Rect(Mathf.Round(rect.x * Scale), Mathf.Round(rect.y * Scale), Mathf.Round(rect.width * Scale), Mathf.Round(rect.height * Scale));
        void Panel(Rect rect)
        {
            rect = Pixels(rect);
            var color = GUI.color; GUI.color = new Color(.22f, .32f, .37f); GUI.DrawTexture(rect, Texture2D.whiteTexture);
            rect.x++; rect.y++; rect.width -= 2; rect.height -= 2; GUI.color = new Color(.035f, .07f, .09f, .98f); GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = color;
        }
        void Pointer(Event e)
        {
            bool stage = e.mousePosition.y > (Header + 8) * Scale && e.mousePosition.y < Screen.height - (Footer + 8) * Scale;
            Camera camera = job == 2 && e.mousePosition.x > Screen.width * .5f ? referenceView : view;
            var ray = camera.ScreenPointToRay(new Vector3(e.mousePosition.x, Screen.height - e.mousePosition.y));
            if (e.type == EventType.MouseDown && e.button == 0 && stage)
            {
                if (job == 0 && cargo.GetComponent<Collider>().Raycast(ray, out RaycastHit hit, 100))
                {
                    var plane = new Plane(Vector3.up, cargo.position); plane.Raycast(ray, out float cargoDistance); dragOffset = cargo.position - ray.GetPoint(cargoDistance);
                    dragging = true; resumeAfterDrag = playing; playing = false; e.Use();
                }
                else if (job == 1 && Physics.Raycast(ray, out hit, 100))
                { int index = Array.IndexOf(terminals, hit.transform); if (index >= 0) { SelectTerminal(index); e.Use(); } }
                else if (job == 2 && new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float floorDistance))
                { var p = ray.GetPoint(floorDistance); SetActor(p.x, p.z); e.Use(); }
            }
            if (e.type == EventType.MouseDrag && dragging)
            {
                if (new Plane(Vector3.up, cargo.position).Raycast(ray, out float dragDistance)) SetCargo(ray.GetPoint(dragDistance).x + dragOffset.x);
                e.Use();
            }
            if (e.rawType == EventType.MouseUp && dragging) { playing = resumeAfterDrag; CancelPointer(); }
            if (e.type == EventType.Ignore) { playing = false; CancelPointer(); }
        }
        void OnGUI()
        {
            if (stages == null || stages.Length != 3 || !view) return;
            gameWidth = Screen.width; gameHeight = Screen.height; Styles();
            float width = Screen.width / Scale, height = Screen.height / Scale;
            Panel(new Rect(12, 12, width - 24, 124));
            GUILayout.BeginArea(Pixels(new Rect(30, 21, width - 60, 112)));
            GUILayout.BeginHorizontal(); GUILayout.Label("SPRING / RESPONSE STUDIO", heading); GUILayout.FlexibleSpace();
            if (Button("How / why", 110)) { help = !help; menu = false; playing = false; CancelPointer(); }
            if (Button("All labs", 90)) SetMenu(!menu);
            if (Button("Legacy lab", 110)) SceneManager.LoadScene("SpringLab");
            GUILayout.EndHorizontal(); GUILayout.BeginHorizontal();
            for (int i = 0; i < 3; i++) { GUI.color = i == job ? new Color(.45f, .87f, .8f) : Color.white; if (Button(Titles[i])) Select(i); }
            GUI.color = Color.white; GUILayout.EndHorizontal(); GUILayout.Label(Introductions[job], body); GUILayout.EndArea();
            if (job == 2 && !menu && !help)
            {
                GUI.Label(Pixels(new Rect(24, Header + 10, width * .5f - 32, 26)), "YOUR CAMERA / k " + stiffness + " / ζ " + ratio.ToString("F2"), small);
                GUI.Label(Pixels(new Rect(width * .5f + 12, Header + 10, width * .5f - 32, 26)), "FIXED REFERENCE / k25 / ζ1.00", small);
            }
            Panel(new Rect(12, height - Footer, width - 24, Footer - 12));
            GUILayout.BeginArea(Pixels(new Rect(30, height - Footer + 8, width - 60, Footer - 30)));
            GUILayout.BeginHorizontal();
            if (Button(playing ? "Pause" : "Run", 85)) RunTrial();
            if (Button(job == 0 ? "Replay release" : job == 1 ? "Replay interrupts" : "Replay reversal", 145)) Replay();
            if (Button("Reset", 70)) ResetTrial(); if (Button("Check task", 110)) CheckTask();
            if (job == 0 && Button("Impulse +2m/s", 140)) Impulse();
            GUILayout.FlexibleSpace(); GUILayout.Label(elapsed.ToString("F2") + " s / " + (playing ? "RUNNING" : "HELD"), body); GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal(); GUILayout.Label("Damping ζ", small, GUILayout.Width(70 * Scale));
            if (Button("−", 28)) Tune(ratio - .1f, mass, stiffness); GUILayout.Label(ratio.ToString("F2"), body, GUILayout.Width(40 * Scale)); if (Button("+", 28)) Tune(ratio + .1f, mass, stiffness);
            if (Button("Bouncy .25", 95)) Tune(.25f, mass, stiffness); if (Button("Critical 1", 90)) Tune(1, mass, stiffness); if (Button("Heavy 1.8", 95)) Tune(1.8f, mass, stiffness);
            if (Button("No damping", 100)) Tune(0, mass, stiffness);
            if (job == 0 && Button("Load " + mass + "kg", 90)) Tune(ratio, mass == .5f ? 1 : mass == 1 ? 2 : .5f, stiffness);
            if (job == 2 && Button("Stiffness " + stiffness, 110)) Tune(ratio, mass, stiffness == 15 ? 25 : stiffness == 25 ? 45 : 15);
            GUILayout.FlexibleSpace(); GUILayout.EndHorizontal();
            GUILayout.Label(feedback, body);
            GUILayout.Label(job == 2 ? "Lag " + Lag.ToString("F2") + " m  ·  reference " + ReferenceLag.ToString("F2") + " m  ·  speed " + Math.Sqrt(velocity * velocity + vz * vz).ToString("F2") + " m/s  ·  safe frame " + (samples == 0 ? "no samples" : (VisibleFraction * 100).ToString("F1") + "%") + "  ·  reversals " + reversals
                : "Position " + x.ToString("F2") + " m  ·  speed " + velocity.ToString("F2") + " m/s  ·  reference " + referenceX.ToString("F2") + " m  ·  settled " + stable.ToString("F1") + " s", small);
            GUILayout.Label(checkedTask ? "TASK CHECKED / actual state" : job == 0 ? "Load " + mass + " kg  ·  stiffness " + stiffness + " N/m  ·  damping " + Damping.ToString("F2") + " N·s/m  ·  reference damping " + ReferenceDamping.ToString("F2") + " N·s/m"
                : job == 1 ? "Selected " + TerminalNames[selection] + "  ·  commands " + commands + "  ·  velocity at switch " + interruptedVelocity.ToString("F2") + " m/s"
                : "Drive with WASD / arrows or click the floor. Replay gives the same reversal each time.", small);
            GUILayout.EndArea();
            if (!help && !menu) WorldLabels();
            if (help || menu)
            {
                float cardWidth = Mathf.Min(640, width - 60); Panel(new Rect((width - cardWidth) * .5f, Header + 9, cardWidth, height - Header - Footer - 16));
                GUILayout.BeginArea(Pixels(new Rect((width - cardWidth) * .5f + 18, Header + 19, cardWidth - 36, height - Header - Footer - 36))); scroll = GUILayout.BeginScrollView(scroll);
                if (help) GUILayout.Label(Explanation[job], body);
                else
                {
                    var names = Missions.LabScenes.Names; var titles = Missions.LabScenes.Titles;
                    for (int i = 0; i < names.Length; i++) if (Button(titles[i])) { if (names[i] == "SpringStudio") SetMenu(false); else SceneManager.LoadScene(names[i]); }
                }
                GUILayout.EndScrollView(); GUILayout.EndArea();
            }
            if (!menu && !help && focused) Pointer(Event.current);
        }
        void WorldLabels()
        {
            if (job == 2) return;
            if (job == 0)
            {
                WorldTag(cargo.position + Vector3.up * .65f, "YOUR LOAD", false, -20);
                WorldTag(referenceCargo.position + Vector3.up * .9f, "CRITICAL REFERENCE", false, 20);
            }
            else for (int i = 0; i < terminals.Length; i++)
                if (WorldTag(terminals[i].position + Vector3.up * 1.65f, TerminalNames[i], true, 0)) SelectTerminal(i);
        }
        bool WorldTag(Vector3 point, string label, bool selectable, float dx)
        {
            var p = view.WorldToScreenPoint(point);
            if (p.z <= 0) return false;
            float w = Mathf.Max((selectable ? 105 : 130) * Scale, button.CalcSize(new GUIContent(label)).x + 18 * Scale), h = 34 * Scale;
            var r = new Rect(Mathf.Round(Mathf.Clamp(p.x - w / 2 + dx * Scale, 18 * Scale, Screen.width - w - 18 * Scale)),
                Mathf.Round(Mathf.Clamp(Screen.height - p.y - h / 2, (Header + 12) * Scale, Screen.height - (Footer + 12) * Scale - h)), Mathf.Round(w), Mathf.Round(h));
            if (selectable) return GUI.Button(r, label, button);
            GUI.DrawTexture(r, flat); GUI.Label(new Rect(r.x + 8 * Scale, r.y + 6 * Scale, r.width - 16 * Scale, r.height), label, small); return false;
        }
        void OnDestroy() { if (flat) Destroy(flat); if (over) Destroy(over); }
    }
}
