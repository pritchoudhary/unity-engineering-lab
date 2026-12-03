using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EngineeringLab.IK
{
    // Replacement native experience, kept separate from IKLab until physical/visual review passes.
    public sealed class IKStudio : MonoBehaviour
    {
        [Serializable] public sealed class Rig
        {
            public GameObject stage;
            public Transform[] joints;
            public Transform tip, target, hint;
            public Collider ground;
            public Quaternion[] rest;
            public float[] angles;
        }
        public Rig[] rigs;
        public Camera sceneCamera;
        public int job;
        public bool solved, alignFoot = true;
        public float gap, soleAngle, slope = 15, jointLimit = 125;
        public string feedback = "Drag the orange handle, then Reach. The elbow follows the mint guide.";
        float yaw = -22, pitch = 18, distance = 5.3f;
        Transform dragged;
        Plane dragPlane;
        Vector3 dragOffset;
        bool orbit;
        GUIStyle heading, text, muted, action;
        Texture2D flat, hover;
        float UIScale => Mathf.Max(1, Screen.width / 1280f);
        static readonly string[] Titles = { "REACH / CHARACTER", "CONTACT / FOOT PLACEMENT", "ASSEMBLY / ROBOT ARM" };
        static readonly string[] Instructions = {
            "Drag the orange handle. Move the mint elbow guide to choose how the arm bends.",
            "Click the ramp to place a footprint. Change the slope, then plant the foot.",
            "Drag the workpiece. The tool must reach it without exceeding the joint stops." };
        public Rig Active => rigs[job];

        void Start() { Select(0); }
        public void Select(int value)
        {
            dragged = null; orbit = false; job = Mathf.Clamp(value, 0, 2);
            for (int i = 0; i < rigs.Length; i++) rigs[i].stage.SetActive(i == job);
            slope = 15; jointLimit = 125; alignFoot = true;
            if (Active.ground) Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope);
            Restore();
            Active.target.position = job == 0 ? new Vector3(.52f, 1.4f, .32f) : job == 1 ? new Vector3(.33f, .5f, 0) : new Vector3(.9f, 1.15f, 0);
            if (Active.hint) Active.hint.position = job == 0 ? new Vector3(-.65f, .9f, .85f) : new Vector3(.5f, .9f, -.8f);
            Invalidate(); FrameCamera();
        }
        void Restore()
        {
            for (int i = 0; i < Active.joints.Length; i++)
            {
                Active.joints[i].localRotation = Active.rest[i];
                Active.angles[i] = Mathf.DeltaAngle(0, Active.rest[i].eulerAngles.z);
            }
            Active.tip.localRotation = Quaternion.identity;
        }
        public void Invalidate()
        {
            solved = false; gap = soleAngle = 0;
            feedback = Instructions[job] + " Changes wait for your next solve.";
        }
        public void Solve()
        {
            Restore();
            if (job == 1)
            {
                Physics.SyncTransforms(); // A slope edit and Solve may occur in the same GUI event.
                var ray = new Ray(new Vector3(Active.target.position.x, 3, Active.target.position.z), Vector3.down);
                if (!Active.ground.Raycast(ray, out RaycastHit hit, 6))
                {
                    solved = false; feedback = "No ramp below this footprint. Move it back onto the surface."; return;
                }
                Active.target.position = hit.point + hit.normal * .11f;
                gap = IKSpatial.TwoBone(Active.joints[0], Active.joints[1], Active.tip, Active.target.position, Active.hint.position);
                Active.tip.rotation = alignFoot ? Quaternion.FromToRotation(Vector3.up, hit.normal) : Quaternion.identity;
                soleAngle = Vector3.Angle(Active.tip.up, hit.normal);
            }
            else if (job == 0)
                gap = IKSpatial.TwoBone(Active.joints[0], Active.joints[1], Active.tip, Active.target.position, Active.hint.position);
            else gap = IKSpatial.HingeCCD(Active.joints, Active.tip, Active.target.position, Active.angles, 32, jointLimit);
            solved = true;
            feedback = gap > .02f ? "The target stays out of reach. The links keep their lengths; move it closer or relax the robot stops."
                : job == 1 && soleAngle > 2 ? "The ankle reaches, but the sole disagrees with the ground. Enable normal alignment."
                : job == 0 ? "The hand meets the handle. Now move the elbow guide: the same hand position allows another bend."
                : job == 1 ? "The foot reaches and aligns with the queried ramp normal. Try changing the slope."
                : "The tool reaches within 2 cm while every hinge stays inside its stop.";
        }
        public void Failure()
        {
            if (job == 1) { alignFoot = false; slope = 30; Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope); }
            else Active.target.position = new Vector3(2.5f, 2, 0);
            Invalidate(); Solve();
        }
        Vector3 Focus => new Vector3(0, job == 1 ? 1.3f : 1, 0);
        void FrameCamera()
        {
            if (!sceneCamera) return;
            float bottom = 152 * UIScale / Screen.height, top = 142 * UIScale / Screen.height;
            sceneCamera.rect = new Rect(0, bottom, 1, Mathf.Max(.1f, 1 - top - bottom));
            sceneCamera.transform.position = Focus + Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, -distance);
            sceneCamera.transform.LookAt(Focus);
        }
        void OnApplicationFocus(bool focus) { if (!focus) { dragged = null; orbit = false; } }
        void OnDisable() { dragged = null; orbit = false; }
        void Update()
        {
            FrameCamera();
            if (Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) return;
            if (Input.GetKeyDown(KeyCode.R)) Solve();
            Vector3 delta = Vector3.zero;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) delta.x -= .05f;
            if (Input.GetKeyDown(KeyCode.RightArrow)) delta.x += .05f;
            if (Input.GetKeyDown(KeyCode.UpArrow)) delta.y += .05f;
            if (Input.GetKeyDown(KeyCode.DownArrow)) delta.y -= .05f;
            if (Input.GetKeyDown(KeyCode.PageUp)) delta.z += .05f;
            if (Input.GetKeyDown(KeyCode.PageDown)) delta.z -= .05f;
            if (delta != Vector3.zero) { Active.target.position += delta; Invalidate(); }
        }
        void Pointer(Event e)
        {
            bool inStage = e.mousePosition.y > 142 * UIScale && e.mousePosition.y < Screen.height - 152 * UIScale;
            var ray = sceneCamera.ScreenPointToRay(new Vector3(e.mousePosition.x, Screen.height - e.mousePosition.y));
            if (e.type == EventType.MouseDown && inStage)
            {
                if (e.button == 1) { orbit = true; e.Use(); return; }
                if (e.button != 0) return;
                if (Physics.Raycast(ray, out RaycastHit hit, 100))
                {
                    if (hit.transform == Active.target || hit.transform == Active.hint)
                    {
                        dragged = hit.transform; dragPlane = new Plane(-sceneCamera.transform.forward, dragged.position);
                        dragPlane.Raycast(ray, out float enter); dragOffset = dragged.position - ray.GetPoint(enter); e.Use();
                    }
                    else if (job == 1 && hit.collider == Active.ground)
                    { Active.target.position = hit.point + hit.normal * .11f; Invalidate(); e.Use(); }
                }
            }
            if (e.type == EventType.MouseDrag)
            {
                if (orbit) { yaw += e.delta.x * .35f; pitch = Mathf.Clamp(pitch + e.delta.y * .3f, 5, 65); FrameCamera(); e.Use(); }
                else if (dragged && dragPlane.Raycast(ray, out float enter))
                {
                    var p = ray.GetPoint(enter) + dragOffset;
                    dragged.position = new Vector3(Mathf.Clamp(p.x, -2.6f, 2.6f), Mathf.Clamp(p.y, .12f, 2.6f), Mathf.Clamp(p.z, -1.3f, 1.3f));
                    Invalidate(); e.Use();
                }
            }
            if (e.rawType == EventType.MouseUp) { dragged = null; orbit = false; }
            if (e.type == EventType.ScrollWheel && inStage) { distance = Mathf.Clamp(distance + e.delta.y * .12f, 3.5f, 8); FrameCamera(); e.Use(); }
        }
        void Styles()
        {
            if (heading != null) return;
            heading = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold };
            text = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            muted = new GUIStyle(text) { fontSize = 12 };
            action = new GUIStyle(GUI.skin.button) { fontSize = 14, fixedHeight = 34 };
            flat = new Texture2D(1, 1); flat.SetPixel(0, 0, new Color(.15f, .23f, .27f)); flat.Apply();
            hover = new Texture2D(1, 1); hover.SetPixel(0, 0, new Color(.25f, .36f, .4f)); hover.Apply();
            action.normal.background = flat; action.hover.background = hover; action.active.background = hover;
            action.border = new RectOffset(); action.normal.textColor = action.hover.textColor = action.active.textColor = Color.white;
            heading.normal.textColor = text.normal.textColor = new Color(.93f, .95f, .94f);
            muted.normal.textColor = new Color(.65f, .76f, .77f);
        }
        void OnGUI()
        {
            if (rigs == null || rigs.Length != 3 || !sceneCamera) return;
            Styles(); Pointer(Event.current);
            var previous = GUI.matrix; GUI.matrix = Matrix4x4.Scale(Vector3.one * UIScale);
            float width = Screen.width / UIScale, height = Screen.height / UIScale;
            Panel(new Rect(12, 12, width - 24, 126));
            GUILayout.BeginArea(new Rect(30, 21, width - 60, 112));
            GUILayout.BeginHorizontal(); GUILayout.Label("IK / SPATIAL STUDIO", heading); GUILayout.FlexibleSpace();
            if (GUILayout.Button("Analytical lab", action, GUILayout.Width(145))) SceneManager.LoadScene("IKLab");
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            for (int i = 0; i < 3; i++) { GUI.color = i == job ? new Color(.45f, .87f, .8f) : Color.white; if (GUILayout.Button(Titles[i], action)) Select(i); }
            GUI.color = Color.white; GUILayout.EndHorizontal();
            GUILayout.Label(Instructions[job], text); GUILayout.EndArea();
            Panel(new Rect(12, height - 148, width - 24, 136));
            GUILayout.BeginArea(new Rect(30, height - 140, width - 60, 127));
            GUILayout.BeginHorizontal(); GUI.backgroundColor = new Color(.25f, .75f, .64f);
            if (GUILayout.Button(job == 1 ? "Plant foot [R]" : "Reach [R]", action, GUILayout.Width(140))) Solve();
            GUI.backgroundColor = Color.white;
            if (GUILayout.Button("Reset", action, GUILayout.Width(80))) Select(job);
            if (GUILayout.Button("Try a failure", action, GUILayout.Width(120))) Failure();
            if (job == 1)
            {
                if (GUILayout.Button("Slope " + slope + "°", action, GUILayout.Width(110))) { slope = slope == 0 ? 15 : slope == 15 ? 30 : 0; Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope); Invalidate(); }
                if (GUILayout.Button(alignFoot ? "Sole: aligned" : "Sole: level", action, GUILayout.Width(125))) { alignFoot = !alignFoot; Invalidate(); }
            }
            else if (job == 2 && GUILayout.Button("Stop ±" + jointLimit + "°", action, GUILayout.Width(125))) { jointLimit = jointLimit == 125 ? 45 : 125; Invalidate(); }
            else if (job == 0 && GUILayout.Button("Flip elbow guide", action, GUILayout.Width(140))) { Active.hint.position = new Vector3(-.65f, .9f, -Active.hint.position.z); Invalidate(); }
            GUILayout.FlexibleSpace(); GUILayout.Label(solved ? "GAP " + (gap * 100).ToString("F1") + " cm" + (job == 1 ? " / SOLE " + soleAngle.ToString("F1") + "°" : "") : "AWAITING SOLVE", text);
            GUILayout.EndHorizontal(); GUILayout.Label(feedback, text);
            GUILayout.Label("Drag orange target / mint bend guide  ·  Right-drag orbit  ·  Wheel zoom  ·  Arrows move target  ·  Page Up/Down depth", muted);
            GUILayout.EndArea();
            GUI.matrix = previous;
        }
        void Panel(Rect rect)
        {
            var color = GUI.color; GUI.color = new Color(.22f, .32f, .37f, .96f); GUI.DrawTexture(rect, Texture2D.whiteTexture);
            rect.x += 1; rect.y += 1; rect.width -= 2; rect.height -= 2;
            GUI.color = new Color(.035f, .07f, .09f, .97f); GUI.DrawTexture(rect, Texture2D.whiteTexture); GUI.color = color;
        }
        void OnDestroy() { if (flat) Destroy(flat); if (hover) Destroy(hover); }
    }
}
