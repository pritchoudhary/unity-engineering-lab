using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EngineeringLab.IK
{
    // Replacement native experience, kept separate from IKLab until physical/visual review passes.
    public sealed partial class IKStudio : MonoBehaviour
    {
        [Serializable] public sealed class Rig
        {
            public GameObject stage;
            public Transform[] joints;
            public Transform tip, target, hint;
            public Collider ground;
            public Quaternion[] rest;
            public float[] angles;
            public Transform[] referenceJoints;
            public Transform referenceTip;
            public LineRenderer comparison, normal;
            public Transform grasp;
        }
        public Rig[] rigs;
        public Camera sceneCamera;
        public int job;
        [NonSerialized] public int gameWidth, gameHeight, focusLossCount;
        public bool solved, alignFoot = true, liveDrag = true, showReference = true, taskChecked;
        public float gap, soleAngle, slope = 15, jointLimit = 125, referenceGap, edgeA, edgeB;
        Vector3 contactPoint, contactNormal;
        readonly Vector3[] wire = new Vector3[5];
        readonly float[] referenceAngles = new float[3];
        public string feedback = "Drag the orange handle, then Reach. The elbow follows the mint guide.";
        float yaw = -18, pitch = 15, distance = 4.3f;
        Vector3 framedFocus;
        Vector3[] homeCorners;
        float homeDistance = 4.3f, framedAspect;
        bool hasFramedFocus, atHomeView;
        Transform dragged;
        Plane dragPlane;
        Vector3 dragOffset;
        Vector2 orbitPointer, dragScreenOffset;
        bool orbit, focused = true;
        public bool PointerCaptured => dragged || orbit;
        public Vector3 ViewAngles => new Vector3(yaw, pitch, distance);
        GUIStyle heading, text, muted, action;
        Texture2D flat, hover;
        const float Header = 96, BottomHint = 32;
        float InspectorLogicalWidth => ViewWidth / UIScale < 1100 ? 280 : 310;
        public Rect InteractionPixelRect => new Rect(12 * UIScale, (Header + 8) * UIScale,
            Mathf.Max(120 * UIScale, ViewWidth - (InspectorLogicalWidth + 36) * UIScale), Mathf.Max(120 * UIScale, ViewHeight - (Header + BottomHint + 8) * UIScale));
        float ViewWidth => gameWidth > 0 ? gameWidth : Screen.width;
        float ViewHeight => gameHeight > 0 ? gameHeight : Screen.height;
        float UIScale => Mathf.Max(1, ViewWidth / 1280f);
        static readonly string[] Titles = { "REACH / CHARACTER", "CONTACT / FOOT PLACEMENT", "ASSEMBLY / ROBOT ARM" };
        static readonly string[] Instructions = {
            "Drag the orange handle to pose the arm. Move the mint guide to choose the elbow bend.",
            "Click the ramp to place the foot. Change the slope and compare a level sole.",
            "Drag the workpiece. The tool must reach it without exceeding the joint stops." };
        public Rig Active => rigs[job];

        void Start() { SuppressLegacyLabels(); Select(0); }
        void OnEnable()
        {
            SuppressLegacyLabels();
            if (Application.isPlaying && sceneCamera && rigs != null && rigs.Length == 3) HomeView();
        }
        void SuppressLegacyLabels()
        {
            if (rigs == null) return;
            foreach (var rig in rigs) if (rig != null && rig.stage)
                foreach (var label in rig.stage.GetComponentsInChildren<TextMesh>(true))
                { var renderer = label.GetComponent<Renderer>(); if (renderer) renderer.enabled = false; }
        }
        public void Select(int value)
        {
            menu = help = moreControls = false; inspectorScroll = Vector2.zero; dragged = null; dragScreenOffset = Vector2.zero; orbit = false; job = Mathf.Clamp(value, 0, 2);
            for (int i = 0; i < rigs.Length; i++) rigs[i].stage.SetActive(i == job);
            slope = 15; jointLimit = 125; alignFoot = true; liveDrag = showReference = true; taskChecked = false;
            yaw = -18; pitch = 15; distance = job == 1 ? 4.5f : 4.3f;
            if (Active.ground) Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope);
            Restore();
            Active.target.position = job == 0 ? new Vector3(.52f, 1.4f, .32f) : job == 1 ? new Vector3(.33f, 1, .3f) : new Vector3(.9f, 1.15f, 0);
            if (Active.hint) Active.hint.position = job == 0 ? new Vector3(-.65f, .9f, -.85f) : new Vector3(.5f, .9f, -.8f);
            Invalidate(); HomeView();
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
            solved = false; taskChecked = false; gap = soleAngle = referenceGap = edgeA = edgeB = 0;
            if (Active.comparison) Active.comparison.enabled = false;
            if (Active.normal) Active.normal.enabled = false;
            feedback = Instructions[job] + (liveDrag ? " Dragging updates the pose; release freezes it." : " Press Solve once after editing.");
        }
        public void Solve()
        {
            if (menu || help) return;
            taskChecked = false; Restore();
            if (job == 1)
            {
                Physics.SyncTransforms(); // A slope edit and Solve may occur in the same GUI event.
                var ray = new Ray(new Vector3(Active.target.position.x, 3, Active.target.position.z), Vector3.down);
                if (!Active.ground.Raycast(ray, out RaycastHit hit, 6))
                {
                    solved = false; feedback = "No ramp below this footprint. Move it back onto the surface."; return;
                }
                contactPoint = hit.point; contactNormal = hit.normal;
                Active.target.position = hit.point + hit.normal * .11f;
                gap = IKSpatial.TwoBone(Active.joints[0], Active.joints[1], Active.tip, Active.target.position, Active.hint.position);
                Active.tip.rotation = alignFoot ? Quaternion.FromToRotation(Vector3.up, hit.normal) : Quaternion.identity;
                soleAngle = Vector3.Angle(Active.tip.up, hit.normal);
                edgeA = Vector3.Dot(Active.tip.TransformPoint(new Vector3(-.19f, -.11f, 0)) - hit.point, hit.normal);
                edgeB = Vector3.Dot(Active.tip.TransformPoint(new Vector3(.19f, -.11f, 0)) - hit.point, hit.normal);
            }
            else if (job == 0)
                gap = IKSpatial.TwoBone(Active.joints[0], Active.joints[1], Active.tip, Active.target.position, Active.hint.position);
            else gap = IKSpatial.HingeCCD(Active.joints, Active.tip, Active.target.position, Active.angles, 32, jointLimit);
            solved = true; UpdateComparison();
            if (Active.grasp) Active.grasp.localRotation = Quaternion.Euler(0, 0, gap < .02f ? -25 : 0);
            feedback = gap > .02f ? (job == 0 ? "The handle is beyond this arm. The bones keep their lengths; move the handle closer." : job == 1 ? "This leg cannot reach with the body fixed. Move the contact closer to the hip." : "The tool cannot reach inside these hinge stops. Compare pink, then relax the stop or move the part.")
                : job == 1 && soleAngle > 2 ? "The ankle reaches, but the sole disagrees with the ground. Enable normal alignment."
                : job == 0 ? "The hand meets the handle. Now move the elbow guide: the same hand position allows another bend."
                : job == 1 ? "The foot reaches and aligns with the queried ramp normal. Try changing the slope."
                : "The tool reaches within 2 cm while every hinge stays inside its stop.";
        }
        public void Failure()
        {
            if (job == 1) { alignFoot = false; slope = 30; Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope); }
            else if (job == 2) jointLimit = 20;
            else Active.target.position = new Vector3(1.2f, 1.7f, .32f);
            Invalidate(); Solve(); HomeView();
        }
        public void Edit() { Invalidate(); if (liveDrag) Solve(); }
        public bool Accepted => solved && gap <= .02f && (job != 1 || (soleAngle <= 2 && Mathf.Min(edgeA, edgeB) >= -.005f));
        public void CheckTask()
        {
            taskChecked = Accepted;
            feedback = taskChecked ? "Task checked. " + (job == 0 ? "The hand meets the handle; compare the alternate elbow bend." : job == 1 ? "Both sole edges clear the surface and the sole follows its normal." : "The tool reaches inside the selected stops. Compare the fixed ±125° rig.")
                : !solved ? "Solve or drag the target first, then check the task." : "Not yet: inspect the highlighted gap, sole edges or joint stops, then repair this setup.";
        }
        public void MoveTarget(Vector3 delta)
        {
            if (menu || help) return;
            if (job == 2 && Mathf.Abs(delta.z) > 0 && delta.x == 0 && delta.y == 0) { feedback = "This rig has coplanar hinges. Depth stays on its work plane; use X/Y to position the part."; return; }
            var p = Active.target.position + delta;
            Active.target.position = new Vector3(Mathf.Clamp(p.x, -1.8f, 2.3f), Mathf.Clamp(p.y, .12f, 2.4f), job == 2 ? 0 : Mathf.Clamp(p.z, -.8f, .45f)); Edit();
        }
        public void CancelPointer() { dragged = null; dragScreenOffset = Vector2.zero; orbit = false; }
        public bool IsPrimaryInteractionRenderer(Renderer renderer)
        {
            if (!renderer || !renderer.enabled || !renderer.gameObject.activeInHierarchy || renderer.GetComponent<TextMesh>()) return false;
            // The floor/set dressing establishes context; it must not shrink the hand, foot or tool interaction.
            switch (renderer.name)
            {
                case "Raised demonstration deck": case "Front edge / copper inlay": case "Deck seam":
                case "Workshop back panel": case "Service shelf": case "Tool shadow": case "Fastener":
                case "Controller pedestal": case "Status instrument": case "Instrument display": return false;
                default: return true;
            }
        }
        public void HomeView()
        {
            yaw = -18; pitch = 15; atHomeView = true; hasFramedFocus = false; framedAspect = 0;
            SuppressLegacyLabels();
            var points = new System.Collections.Generic.List<Vector3>();
            if (rigs != null && job >= 0 && job < rigs.Length && Active.stage)
                foreach (var renderer in Active.stage.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!IsPrimaryInteractionRenderer(renderer)) continue;
                    var bounds = renderer.bounds;
                    for (int i = 0; i < 8; i++) points.Add(new Vector3((i & 1) == 0 ? bounds.min.x : bounds.max.x,
                        (i & 2) == 0 ? bounds.min.y : bounds.max.y, (i & 4) == 0 ? bounds.min.z : bounds.max.z));
                }
            homeCorners = points.ToArray(); FrameCamera();
        }
        public void OrbitView(float x, float y) { atHomeView = false; yaw = Mathf.Clamp(yaw + x, -65, 65); pitch = Mathf.Clamp(pitch + y, 8, 45); FrameCamera(); }
        public void ZoomView(float delta) { atHomeView = false; distance = Mathf.Clamp(distance + delta, 3, Mathf.Max(7, homeDistance * 1.5f)); FrameCamera(); }
        void UpdateComparison()
        {
            var r = Active;
            if (!r.comparison) return;
            r.comparison.enabled = showReference;
            if (job == 1)
            {
                r.comparison.positionCount = 5;
                Vector3 c = r.target.position + Vector3.down * .11f;
                wire[0] = c + new Vector3(-.19f, 0, -.13f); wire[1] = c + new Vector3(.19f, 0, -.13f);
                wire[2] = c + new Vector3(.19f, 0, .13f); wire[3] = c + new Vector3(-.19f, 0, .13f); wire[4] = wire[0];
                r.comparison.SetPositions(wire); referenceGap = 0;
                r.normal.enabled = showReference; r.normal.SetPosition(0, contactPoint); r.normal.SetPosition(1, contactPoint + contactNormal * .45f);
            }
            else
            {
                for (int i = 0; i < r.referenceJoints.Length; i++) { r.referenceJoints[i].localRotation = r.rest[i]; referenceAngles[i] = Mathf.DeltaAngle(0, r.rest[i].eulerAngles.z); }
                if (job == 0) referenceGap = IKSpatial.TwoBone(r.referenceJoints[0], r.referenceJoints[1], r.referenceTip, r.target.position, new Vector3(-.65f, .9f, .85f));
                else referenceGap = IKSpatial.HingeCCD(r.referenceJoints, r.referenceTip, r.target.position, referenceAngles, 32, 125);
                r.comparison.positionCount = r.referenceJoints.Length + 1;
                for (int i = 0; i < r.referenceJoints.Length; i++) r.comparison.SetPosition(i, r.referenceJoints[i].position);
                r.comparison.SetPosition(r.referenceJoints.Length, r.referenceTip.position);
            }
        }
        Vector3 Focus => hasFramedFocus ? framedFocus : new Vector3(job == 0 ? .02f : .1f, job == 1 ? 1.03f : .97f, .08f);
        void FitHomeGeometry(float aspect)
        {
            if (homeCorners == null || homeCorners.Length == 0) return;
            var rotation = Quaternion.Euler(pitch, yaw, 0); var inverse = Quaternion.Inverse(rotation);
            var min = Vector3.one * float.PositiveInfinity; var max = Vector3.one * float.NegativeInfinity;
            foreach (var point in homeCorners) { var local = inverse * point; min = Vector3.Min(min, local); max = Vector3.Max(max, local); }
            var center = (min + max) * .5f; framedFocus = rotation * center; hasFramedFocus = true;
            // Perspective constraints for every real mesh bound corner, leaving 8% on each viewport edge.
            float tanY = Mathf.Tan(sceneCamera.fieldOfView * .5f * Mathf.Deg2Rad), tanX = tanY * aspect;
            float required = 3;
            foreach (var point in homeCorners)
            {
                var local = inverse * point - center;
                required = Mathf.Max(required, Mathf.Abs(local.x) / (tanX * .84f) - local.z);
                required = Mathf.Max(required, Mathf.Abs(local.y) / (tanY * .84f) - local.z);
                required = Mathf.Max(required, sceneCamera.nearClipPlane + .05f - local.z);
            }
            distance = homeDistance = required + .03f; framedAspect = aspect;
        }
        void FrameCamera()
        {
            if (!sceneCamera) return;
            var canvas = InteractionPixelRect;
            sceneCamera.rect = new Rect(canvas.x / ViewWidth, 1 - canvas.yMax / ViewHeight, canvas.width / ViewWidth, canvas.height / ViewHeight);
            float aspect = ViewWidth * sceneCamera.rect.width / (ViewHeight * sceneCamera.rect.height);
            sceneCamera.aspect = aspect;
            if (atHomeView && (!hasFramedFocus || Mathf.Abs(framedAspect - aspect) > .0001f)) FitHomeGeometry(aspect);
            sceneCamera.transform.position = Focus + Quaternion.Euler(pitch, yaw, 0) * new Vector3(0, 0, -distance);
            sceneCamera.transform.LookAt(Focus);
        }
        void OnApplicationFocus(bool focus) { focused = focus; if (!focus) { focusLossCount++; CancelPointer(); } }
        void OnDisable() { CancelPointer(); }
        void Update()
        {
            FrameCamera();
            if (focused && Input.GetKeyDown(KeyCode.Escape)) { menu = help = false; CancelPointer(); return; }
            if (menu || help) return;
            if (!focused || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand) || Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) return;
            if (Input.GetKeyDown(KeyCode.R)) Solve();
            Vector3 delta = Vector3.zero;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) delta.x -= .05f;
            if (Input.GetKeyDown(KeyCode.RightArrow)) delta.x += .05f;
            if (Input.GetKeyDown(KeyCode.UpArrow)) delta.y += .05f;
            if (Input.GetKeyDown(KeyCode.DownArrow)) delta.y -= .05f;
            if (Input.GetKeyDown(KeyCode.PageUp)) delta.z += .05f;
            if (Input.GetKeyDown(KeyCode.PageDown)) delta.z -= .05f;
            if (job == 1 && delta.y != 0) { delta.z += delta.y; delta.y = 0; }
            if (delta != Vector3.zero) MoveTarget(delta);
            if (Input.GetKeyDown(KeyCode.H)) HomeView();
            if (Input.GetKeyDown(KeyCode.Q)) OrbitView(-10, 0);
            if (Input.GetKeyDown(KeyCode.E)) OrbitView(10, 0);
            if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus)) ZoomView(-.3f);
            if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus)) ZoomView(.3f);
        }
        void Pointer(Event e)
        {
            bool inStage = InteractionPixelRect.Contains(e.mousePosition);
            var pointer = e.mousePosition + (dragged ? dragScreenOffset : Vector2.zero);
            var ray = sceneCamera.ScreenPointToRay(new Vector3(pointer.x, Screen.height - pointer.y));
            if (e.type == EventType.MouseDown && inStage)
            {
                if (e.button == 1) { orbit = true; orbitPointer = e.mousePosition; e.Use(); return; }
                if (e.button != 0) return;
                var labelTarget = LabelTarget(e.mousePosition);
                if (labelTarget)
                {
                    var p = sceneCamera.WorldToScreenPoint(labelTarget.position);
                    var offset = new Vector2(p.x, Screen.height - p.y) - e.mousePosition;
                    var adjusted = e.mousePosition + offset;
                    BeginHandleDrag(labelTarget, sceneCamera.ScreenPointToRay(new Vector3(adjusted.x, Screen.height - adjusted.y)), offset);
                    e.Use(); return;
                }
                if (Physics.Raycast(ray, out RaycastHit hit, 100))
                {
                    if (hit.transform == Active.target || hit.transform == Active.hint)
                    {
                        BeginHandleDrag(hit.transform, ray, Vector2.zero); e.Use();
                    }
                    else if (job == 1 && hit.collider == Active.ground)
                    { Active.target.position = hit.point + hit.normal * .11f; Edit(); e.Use(); }
                }
                if (e.type != EventType.Used) { orbit = true; orbitPointer = e.mousePosition; e.Use(); }
            }
            if (e.type == EventType.MouseDrag)
            {
                if (orbit) { var delta = e.mousePosition - orbitPointer; orbitPointer = e.mousePosition; OrbitView(delta.x * .35f, delta.y * .3f); e.Use(); }
                else if (dragged && dragPlane.Raycast(ray, out float enter))
                {
                    var p = ray.GetPoint(enter) + dragOffset;
                    if (dragged == Active.target && job == 1)
                    {
                        if (Active.ground.Raycast(ray, out RaycastHit surface, 100)) { Active.target.position = surface.point + surface.normal * .11f; Edit(); }
                    }
                    else if (dragged == Active.target) MoveTarget(p - Active.target.position);
                    else { dragged.position = new Vector3(Mathf.Clamp(p.x, -1.8f, 2.3f), Mathf.Clamp(p.y, .12f, 2.4f), Mathf.Clamp(p.z, -1.3f, 1.3f)); Edit(); }
                    e.Use();
                }
            }
            if (e.rawType == EventType.MouseUp || e.type == EventType.Ignore) CancelPointer();
            if (e.type == EventType.ScrollWheel && inStage) { ZoomView(e.delta.y * .12f); e.Use(); }
        }
        void BeginHandleDrag(Transform handle, Ray ray, Vector2 screenOffset)
        {
            dragged = handle; dragScreenOffset = screenOffset;
            dragPlane = job == 2 ? new Plane(Vector3.forward, Vector3.zero) : new Plane(-sceneCamera.transform.forward, handle.position);
            dragPlane.Raycast(ray, out float enter); dragOffset = handle.position - ray.GetPoint(enter);
        }
        void OnDestroy() { if (flat) Destroy(flat); if (hover) Destroy(hover); if (primaryFill) Destroy(primaryFill); }
    }
}
