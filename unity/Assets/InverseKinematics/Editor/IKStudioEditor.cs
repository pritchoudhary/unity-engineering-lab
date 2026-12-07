using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EngineeringLab.IK.Editor
{
    public static partial class IKStudioEditor
    {
        const string ScenePath = "Assets/Scenes/IKStudio.unity";
        const string ArtPath = "Assets/InverseKinematics/StudioArt";
        static Material dark, cream, orange, teal, metal;
        static Material Material(string name, Color color, float metallic = 0)
        {
            string path = ArtPath + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
            m.color = color; m.SetFloat("_Metallic", metallic); m.SetFloat("_Glossiness", .35f);
            EditorUtility.SetDirty(m); return m;
        }
        static Transform Shape(string name, Transform parent, PrimitiveType type, Vector3 p, Vector3 scale, Material m, bool collider = false)
        {
            var g = GameObject.CreatePrimitive(type); g.name = name; g.transform.SetParent(parent, false);
            g.transform.localPosition = p; g.transform.localScale = scale;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
            return g.transform;
        }
        static Transform Box(string name, Transform parent, Vector3 p, Vector3 scale, Material m, bool collider = false)
            => Shape(name, parent, PrimitiveType.Cube, p, scale, m, collider);
        static Transform Joint(string name, Transform parent, Vector3 position)
        {
            var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = position;
            Shape(name + " bearing", t, PrimitiveType.Sphere, Vector3.zero, Vector3.one * .16f, metal);
            return t;
        }
        static void Link(Transform joint, float length, Material m, float width)
            => Shape("Rigid link", joint, width > .12f ? PrimitiveType.Cube : PrimitiveType.Capsule, new Vector3(0, -length / 2, 0), new Vector3(width, width > .12f ? length - .08f : (length - .03f) / 2, width), m);
        static void Label(Transform parent, string value, Vector3 p)
        {
            var go = new GameObject(value); go.transform.SetParent(parent, false); go.transform.localPosition = p;
            go.transform.localRotation = Quaternion.identity;
            var label = go.AddComponent<TextMesh>(); label.text = value; label.fontSize = 64; label.characterSize = .025f;
            label.anchor = TextAnchor.MiddleCenter; label.color = new Color(.65f, .79f, .8f);
        }
        static IKStudio.Rig Build(int job)
        {
            var rig = new IKStudio.Rig { stage = new GameObject(new[] { "01 Character reach", "02 Ground contact", "03 Assembly cell" }[job]) };
            var stage = rig.stage.transform;
            Box("Raised demonstration deck", stage, new Vector3(0, -.13f, 0), new Vector3(3.6f, .2f, 2.4f), dark);
            Box("Front edge / copper inlay", stage, new Vector3(0, -.02f, -1.15f), new Vector3(3.35f, .025f, .035f), orange);
            for (int i = -3; i <= 3; i++) Box("Deck seam", stage, new Vector3(i * .5f, -.025f, 0), new Vector3(.006f, .008f, 2.2f), metal);
            Label(stage, new[] { "01 / REACH", "02 / CONTACT", "03 / ASSEMBLY" }[job], new Vector3(0, .13f, 1.25f));
            Vector3 root = job == 0 ? new Vector3(-.35f, 1.5f, 0) : job == 1 ? new Vector3(-.15f, 1.25f, 0) : new Vector3(-.65f, .45f, 0);
            float[] lengths = job == 2 ? new[] { .8f, .7f, .5f } : job == 0 ? new[] { .52f, .46f } : new[] { .58f, .57f };
            rig.joints = new Transform[lengths.Length]; rig.rest = new Quaternion[lengths.Length]; rig.angles = new float[lengths.Length];
            for (int i = 0; i < lengths.Length; i++)
            {
                rig.joints[i] = Joint(job == 2 ? "Hinge " + (i + 1) : i == 0 ? job == 0 ? "Shoulder" : "Hip" : job == 0 ? "Elbow" : "Knee", i == 0 ? stage : rig.joints[i - 1], i == 0 ? root : new Vector3(0, (job == 2 ? 1 : -1) * lengths[i - 1], 0));
                Link(rig.joints[i], lengths[i], i == 0 ? cream : orange, job == 2 ? .16f : .11f);
                if (job == 2) rig.joints[i].Find("Rigid link").localPosition *= -1;
                float angle = job == 2 ? new[] { -60f, -40f, -35f }[i] : job == 0 ? new[] { 65f, -65f }[i] : new[] { 8f, -16f }[i];
                rig.joints[i].localRotation = rig.rest[i] = Quaternion.Euler(0, 0, angle); rig.angles[i] = angle;
            }
            rig.tip = new GameObject(job == 0 ? "Hand" : job == 1 ? "Sole frame" : "Tool centre").transform;
            rig.tip.SetParent(rig.joints[lengths.Length - 1], false); rig.tip.localPosition = new Vector3(0, (job == 2 ? 1 : -1) * lengths[lengths.Length - 1], 0);
            Box(job == 0 ? "Grasp pad" : job == 1 ? "Boot sole" : "Tool gripper", rig.tip, job == 1 ? new Vector3(0, -.07f, -.04f) : Vector3.zero, job == 1 ? new Vector3(.38f, .08f, .26f) : new Vector3(.16f, .14f, .16f), metal);
            rig.target = Shape(job == 0 ? "DRAG / cupboard handle" : job == 1 ? "DRAG / footprint" : "DRAG / workpiece", stage, PrimitiveType.Sphere, Vector3.zero, Vector3.one * .18f, orange, true);
            if (job < 2) rig.hint = Shape("DRAG / bend guide", stage, PrimitiveType.Sphere, Vector3.zero, Vector3.one * .13f, teal, true);
            if (job == 0)
            {
                Jacket(stage, new Vector3(-.6f, 1.22f, .05f));
                Shape("Neck", stage, PrimitiveType.Cylinder, new Vector3(-.6f, 1.59f, 0), new Vector3(.12f, .09f, .12f), metal);
                Shape("Head", stage, PrimitiveType.Sphere, new Vector3(-.6f, 1.82f, 0), new Vector3(.28f, .34f, .28f), cream);
                Box("Visor", stage, new Vector3(-.6f, 1.85f, -.14f), new Vector3(.2f, .06f, .04f), metal);
                for (int side = 0; side < 2; side++)
                {
                    Shape("Trouser leg", stage, PrimitiveType.Capsule, new Vector3(-.73f + .25f * side, .52f, .05f), new Vector3(.17f, .45f, .18f), cream);
                    Box("Boot", stage, new Vector3(-.73f + .25f * side, .07f, -.04f), new Vector3(.2f, .14f, .35f), metal);
                }
                Box("Cupboard housing", stage, new Vector3(.65f, .9f, .8f), new Vector3(.85f, 1.8f, .45f), dark);
                Box("Door face", stage, new Vector3(.65f, .94f, .55f), new Vector3(.77f, 1.65f, .035f), cream);
                Box("Handle / grab prop", rig.target, Vector3.zero, new Vector3(.22f, 1.7f, .35f), metal);
                Shape("Other arm", stage, PrimitiveType.Capsule, new Vector3(-.91f, 1.13f, .05f), new Vector3(.14f, .315f, .14f), cream);
            }
            else if (job == 1)
            {
                Box("Pelvis", stage, new Vector3(-.32f, 1.3f, .08f), new Vector3(.42f, .2f, .3f), dark);
                Jacket(stage, new Vector3(-.32f, 1.59f, .08f));
                Shape("Neck", stage, PrimitiveType.Cylinder, new Vector3(-.32f, 1.92f, .08f), new Vector3(.12f, .07f, .12f), metal);
                Shape("Head", stage, PrimitiveType.Sphere, new Vector3(-.32f, 2.08f, .08f), new Vector3(.27f, .32f, .27f), cream);
                rig.ground = Box("Queryable ramp / actual collider", stage, new Vector3(.2f, .75f, .35f), new Vector3(2.6f, .16f, .9f), dark, true).GetComponent<Collider>();
                Box("Ramp centre stripe", rig.ground.transform, new Vector3(0, .505f, 0), new Vector3(.9f, .01f, .04f), teal);
            }
            else
            {
                Box("Machine pedestal", stage, new Vector3(-.65f, .18f, 0), new Vector3(.6f, .36f, .6f), dark);
                Box("Assembly fixture", stage, new Vector3(1, .35f, .45f), new Vector3(.85f, .7f, .7f), dark);
                Box("Fixture top", stage, new Vector3(1, .73f, .45f), new Vector3(.95f, .06f, .8f), metal);
                for (int side = -1; side <= 1; side += 2) Box("Safety post", stage, new Vector3(1 + side * .5f, .55f, .85f), new Vector3(.035f, 1.1f, .035f), orange);
            }
            Detail(rig, job);
            Reference(rig, root, lengths);
            return rig;
        }

        [MenuItem("Tools/Engineering Lab/Create IK Practice Scene")]
        public static void CreatePractice() { Create(); }

        [MenuItem("Tools/Engineering Lab/Open IK Practice Scene")]
        public static void OpenPractice() { Open(); }

        [MenuItem("Tools/Engineering Lab/Create IK Spatial Studio (Review)")]
        public static void Create()
        {
            if (EditorApplication.isPlaying) throw new Exception("Stop Play before creating the review scene.");
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.IsValidFolder(ArtPath)) AssetDatabase.CreateFolder("Assets/InverseKinematics", "StudioArt");
            dark = Material("Petrol", new Color(.075f, .15f, .18f)); cream = Material("Ceramic", new Color(.82f, .85f, .82f));
            orange = Material("Copper", new Color(.92f, .4f, .18f), .35f); teal = Material("Mint", new Color(.2f, .8f, .67f), .2f);
            metal = Material("Graphite", new Color(.24f, .3f, .34f), .7f);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var controller = new GameObject("IK spatial studio / review").AddComponent<IKStudio>();
            controller.rigs = new[] { Build(0), Build(1), Build(2) };
            var camera = new GameObject("Studio camera"); camera.tag = "MainCamera"; controller.sceneCamera = camera.AddComponent<Camera>();
            controller.sceneCamera.backgroundColor = new Color(.025f, .04f, .055f); controller.sceneCamera.clearFlags = CameraClearFlags.SolidColor;
            controller.sceneCamera.fieldOfView = 39; controller.sceneCamera.nearClipPlane = .05f;
            var key = new GameObject("Warm key").AddComponent<Light>(); key.type = LightType.Directional;
            key.transform.rotation = Quaternion.Euler(45, -35, 0); key.intensity = 1.25f; key.shadows = LightShadows.Soft;
            var fill = new GameObject("Cool rim").AddComponent<Light>(); fill.type = LightType.Directional;
            fill.transform.rotation = Quaternion.Euler(35, 135, 0); fill.color = new Color(.5f, .75f, 1); fill.intensity = .65f;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.32f, .36f, .4f);
            controller.Select(0); EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath)) list.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
            Debug.Log("IK_STUDIO_CREATED saved 3D contexts, original geometry, comparisons and references.");
        }

        [MenuItem("Tools/Engineering Lab/Validate IK Spatial Studio Play")]
        public static void Validate()
        {
            if (!EditorApplication.isPlaying) throw new Exception("Enter IKStudio Play first.");
            var studio = UnityEngine.Object.FindAnyObjectByType<IKStudio>();
            if (!studio) throw new Exception("Open IKStudio.");
            int count = 0; Action<bool, string> check = (ok, why) => { if (!ok) throw new Exception(why); count++; };
            studio.liveDrag = studio.showReference = true;
            for (int job = 0; job < 3; job++)
            {
                studio.Select(job); Physics.SyncTransforms();
                var r = studio.Active;
                check(!studio.solved && !r.comparison.enabled, "Deliberate start / no stale comparison");
                var lengths = new float[r.joints.Length];
                for (int i = 0; i < lengths.Length; i++) lengths[i] = Vector3.Distance(r.joints[i].position, i + 1 < lengths.Length ? r.joints[i + 1].position : r.tip.position);
                studio.CheckTask(); check(!studio.taskChecked, "No unsolved task acceptance");
                studio.Solve(); check(studio.Accepted, "Default accepted geometry " + job + ": " + studio.gap);
                for (int i = 0; i < lengths.Length; i++) check(Mathf.Abs(Vector3.Distance(r.joints[i].position, i + 1 < lengths.Length ? r.joints[i + 1].position : r.tip.position) - lengths[i]) < 1e-4f, "Rigid link length");
                check(r.comparison.enabled, "Visible reference after solve");
                if (job == 0) check(Vector3.Distance(r.joints[1].position, r.referenceJoints[1].position) > .02f && studio.referenceGap < .02f, "Distinct elbow solution / same target");
                if (job == 1) check(studio.soleAngle < .01f && Mathf.Min(studio.edgeA, studio.edgeB) > -.0001f, "Queried normal / both sole edges clear");
                if (job == 2) foreach (float angle in r.angles) check(Mathf.Abs(angle) <= studio.jointLimit + .001f, "Hinge stop");
                studio.CheckTask(); check(studio.taskChecked, "Measured task acceptance");
                studio.MoveTarget(Vector3.right * .02f); check(studio.solved && !studio.taskChecked, "Live edit updates pose / clears task evidence");
                studio.liveDrag = false; studio.MoveTarget(Vector3.left * .02f); check(!studio.solved && !r.comparison.enabled, "Manual edit hides stale reference");
                Vector3 target = r.target.position; studio.SetMenu(true); studio.MoveTarget(Vector3.right); studio.Solve();
                check(!studio.solved && r.target.position == target, "Menu gates movement and solve"); studio.SetMenu(false);
                studio.Select(job); studio.Failure(); check(job == 1 ? studio.soleAngle > 20 && Mathf.Min(studio.edgeA, studio.edgeB) < -.02f : studio.gap > .02f, "Controlled failure " + job);
                if (job == 2) check(studio.referenceGap < .02f && studio.jointLimit == 20, "Fixed 125-degree reference reaches same constrained target");
                studio.CheckTask(); check(!studio.taskChecked, "Failure not accepted");
                studio.Select(job); check(!studio.solved && !studio.PointerCaptured, "Reset clears measurement / capture");
                var home = studio.ViewAngles; studio.OrbitView(500, 500); studio.ZoomView(-500);
                check(studio.ViewAngles.x <= 65 && studio.ViewAngles.y <= 45 && studio.ViewAngles.z >= 3, "Camera bounded");
                studio.HomeView(); check(studio.ViewAngles == home, "Reproducible framing");
                studio.liveDrag = true;
            }
            studio.Select(1);
            foreach (float slope in new[] { 0f, 15f, 30f })
            { studio.slope = slope; studio.Active.ground.transform.rotation = Quaternion.Euler(0, 0, slope); studio.Solve(); check(studio.Accepted, "Plant on actual " + slope + " degree collider"); }
            studio.Select(2); studio.MoveTarget(Vector3.forward); check(studio.Active.target.position.z == 0, "Hinge target depth constraint");
            studio.Select(0); studio.SendMessage("OnApplicationFocus", false); check(!studio.PointerCaptured, "Focus loss cancels capture"); studio.SendMessage("OnApplicationFocus", true);
            Debug.Log("IK_STUDIO_PLAY_PASS " + count + " native interaction/transform/contact checks; Game=" + studio.gameWidth + "x" + studio.gameHeight + "; physical review separate.");
        }

        [MenuItem("Tools/Engineering Lab/Validate IK Studio Home Framing")]
        public static void ValidateHomeFraming()
        {
            if (!EditorApplication.isPlaying) throw new Exception("Enter IKStudio Play first.");
            var studio = UnityEngine.Object.FindAnyObjectByType<IKStudio>();
            if (!studio) throw new Exception("Open IKStudio.");
            int corners = 0, labels = 0;
            for (int job = 0; job < 3; job++)
            {
                studio.Select(job); studio.HomeView();
                var minimum = Vector2.one * float.PositiveInfinity; var maximum = Vector2.one * float.NegativeInfinity;
                foreach (var renderer in studio.Active.stage.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!studio.IsPrimaryInteractionRenderer(renderer)) continue;
                    var bounds = renderer.bounds;
                    for (int i = 0; i < 8; i++)
                    {
                        var p = studio.sceneCamera.WorldToViewportPoint(new Vector3((i & 1) == 0 ? bounds.min.x : bounds.max.x,
                            (i & 2) == 0 ? bounds.min.y : bounds.max.y, (i & 4) == 0 ? bounds.min.z : bounds.max.z));
                        if (p.z <= 0 || p.x < .07f || p.x > .93f || p.y < .07f || p.y > .93f)
                            throw new Exception("IK home frame clips " + job + "/" + renderer.name + ": " + p);
                        minimum = Vector2.Min(minimum, new Vector2(p.x, p.y)); maximum = Vector2.Max(maximum, new Vector2(p.x, p.y));
                        corners++;
                    }
                }
                if (Mathf.Max(maximum.x - minimum.x, maximum.y - minimum.y) < .60f)
                    throw new Exception("IK primary interaction is too small in the canvas: " + job);
                if (studio.InteractionPixelRect.height < studio.gameHeight * .65f)
                    throw new Exception("IK interaction canvas lost its vertical space.");
                foreach (var label in studio.Active.stage.GetComponentsInChildren<TextMesh>(true))
                {
                    if (label.GetComponent<Renderer>().enabled || !label.gameObject.activeSelf)
                        throw new Exception("IK decorative label must retain its object but disable its renderer.");
                    labels++;
                }
            }
            studio.Select(0);
            Debug.Log("IK_STUDIO_INTERACTION_FRAME_PASS " + corners + " primary interaction mesh corners / " + labels + " decorative label renderers disabled; Game=" + studio.gameWidth + "x" + studio.gameHeight + "; decorative platform may crop; physical review separate.");
        }

        [MenuItem("Tools/Engineering Lab/Profile IK Spatial Solves")]
        public static void ProfileSolves()
        {
            if (!EditorApplication.isPlaying) throw new Exception("Enter IKStudio Play first.");
            var studio = UnityEngine.Object.FindAnyObjectByType<IKStudio>();
            for (int job = 0; job < 3; job++)
            {
                studio.Select(job); for (int i = 0; i < 30; i++) studio.Solve();
                var timer = new System.Diagnostics.Stopwatch(); long before = GC.GetAllocatedBytesForCurrentThread(); timer.Start();
                for (int i = 0; i < 1000; i++) studio.Solve();
                timer.Stop(); long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                Debug.Log("IK_STUDIO_PROFILE job=" + job + " solves=1000 elapsed_ms=" + timer.Elapsed.TotalMilliseconds.ToString("F3", System.Globalization.CultureInfo.InvariantCulture) + " thread_allocated_bytes=" + allocated + " includes_controller_reference_and_queries; excludes_frame_render_and_GUI; not_FPS");
            }
            studio.Select(0);
        }

        [MenuItem("Tools/Engineering Lab/Log IK Spatial Input State")]
        public static void InputState()
        {
            var s = UnityEngine.Object.FindAnyObjectByType<IKStudio>(); if (!s) throw new Exception("Open IKStudio.");
            Debug.Log("IK_STUDIO_INPUT job=" + s.job + " target=" + s.Active.target.position.ToString("F3") + " hint=" + (s.Active.hint ? s.Active.hint.position.ToString("F3") : "none") + " tip=" + s.Active.tip.position.ToString("F3") + " view=" + s.ViewAngles.ToString("F3") + " solved=" + s.solved + " gap=" + s.gap.ToString("F4") + " sole=" + s.soleAngle.ToString("F2") + " accepted=" + s.Accepted + " checked=" + s.taskChecked + " captured=" + s.PointerCaptured + " live=" + s.liveDrag + " focus_losses=" + s.focusLossCount);
        }

        [MenuItem("Tools/Engineering Lab/Validate Saved IK Spatial Scene")]
        public static void SavedScene()
        {
            if (EditorApplication.isPlaying) throw new Exception("Stop Play first.");
            Open(); var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            var controllers = UnityEngine.Object.FindObjectsByType<IKStudio>(FindObjectsSortMode.None);
            if (scene.path != ScenePath || controllers.Length != 1) throw new Exception("Expected one saved studio controller.");
            int components = 0, renderers = 0;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var component in root.GetComponentsInChildren<Component>(true)) { if (!component) throw new Exception("Missing script reference."); components++; }
                foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                { if (!renderer.sharedMaterial || !renderer.sharedMaterial.shader || !renderer.sharedMaterial.shader.isSupported) throw new Exception("Missing/unsupported saved material."); renderers++; }
            }
            foreach (var rig in controllers[0].rigs)
            {
                if (!rig.stage || !rig.target || !rig.tip || !rig.comparison || !rig.referenceTip || rig.referenceJoints.Length != rig.joints.Length) throw new Exception("Missing saved rig references.");
                foreach (var joint in rig.joints) if (!joint) throw new Exception("Missing saved joint.");
            }
            Debug.Log("IK_STUDIO_SAVED_PASS components=" + components + " renderers=" + renderers + " saved references/materials/shader supported.");
        }

        [MenuItem("Tools/Engineering Lab/Open IK Spatial Studio (Review)")]
        public static void Open()
        {
            if (!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Tools/Engineering Lab/Validate IK Spatial Geometry")]
        public static void Geometry()
        {
            var root = new GameObject("Temporary spatial geometry validation");
            root.hideFlags = HideFlags.HideAndDontSave;
            var mid = new GameObject("Middle").transform; mid.SetParent(root.transform, false); mid.localPosition = Vector3.down * .7f;
            var tip = new GameObject("Tip").transform; tip.SetParent(mid, false); tip.localPosition = Vector3.down * .5f;
            int checks = 0;
            try
            {
                for (int i = 0; i < 120; i++)
                {
                    root.transform.position = new Vector3(.3f, 1.2f, -.4f);
                    root.transform.rotation = Quaternion.Euler(i * 7, i * 11, i * 3); mid.localRotation = Quaternion.identity;
                    Vector3 direction = Quaternion.Euler(i * 13, i * 17, 0) * Vector3.right;
                    float distance = i % 4 == 0 ? 0 : i % 4 == 1 ? .1f : i % 4 == 2 ? .8f : 1.8f;
                    Vector3 target = root.transform.position + direction * distance;
                    Vector3 hint = i % 3 == 0 ? target : root.transform.position + Vector3.forward;
                    float gap = IKSpatial.TwoBone(root.transform, mid, tip, target, hint);
                    float expected = Mathf.Max(.2f - distance, distance - 1.2f, 0);
                    if (float.IsNaN(gap) || Mathf.Abs(gap - expected) > .0001f) throw new Exception("3D annulus projection " + i + " / " + gap);
                    if (Mathf.Abs(Vector3.Distance(root.transform.position, mid.position) - .7f) > .0001f || Mathf.Abs(Vector3.Distance(mid.position, tip.position) - .5f) > .0001f) throw new Exception("3D rigid lengths " + i);
                    checks += 2;
                }
                Debug.Log("IK_SPATIAL_GEOMETRY_PASS " + checks + " actual Transform checks / 120 rotated, coincident, collinear-hint, inner and outer reach cases.");
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
    }
}
