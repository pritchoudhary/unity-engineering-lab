using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EngineeringLab.Editor
{
    public static class SpringStudioEditor
    {
        const string Folder = "Assets/SpringLab/StudioArt", ScenePath = "Assets/Scenes/SpringStudio.unity";
        static Material dark, light, orange, mint, metal;
        static Material Mat(string name, Color color)
        {
            string path = Folder + "/" + name + ".mat"; var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material) { material = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(material, path); }
            material.color = color; material.SetFloat("_Glossiness", .3f); EditorUtility.SetDirty(material); return material;
        }
        static Transform Shape(string name, Transform parent, PrimitiveType type, Vector3 p, Vector3 scale, Material material, bool collide = false)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(parent, false); go.transform.localPosition = p; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material; if (!collide) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>()); return go.transform;
        }
        static Transform Box(string name, Transform parent, Vector3 p, Vector3 scale, Material m, bool collide = false) => Shape(name, parent, PrimitiveType.Cube, p, scale, m, collide);
        static Transform Empty(string name, Transform parent, Vector3 p)
        { var t = new GameObject(name).transform; t.SetParent(parent, false); t.localPosition = p; return t; }
        static void Label(string value, Transform parent, Vector3 p, float size = .035f)
        {
            var t = Empty(value, parent, p); var text = t.gameObject.AddComponent<TextMesh>(); text.text = value; text.anchor = TextAnchor.MiddleCenter;
            text.fontSize = 64; text.characterSize = size; text.color = new Color(.78f, .86f, .88f);
        }
        static LineRenderer Line(string name, Transform parent, Material m)
        {
            var line = Empty(name, parent, Vector3.zero).gameObject.AddComponent<LineRenderer>(); line.positionCount = 65; line.useWorldSpace = true;
            line.sharedMaterial = m; line.startWidth = line.endWidth = .025f; line.generateLightingData = true; line.shadowCastingMode = ShadowCastingMode.Off; return line;
        }
        static Transform Stage(string name, Vector3 size)
        {
            var t = new GameObject(name).transform; Box("Purpose-built deck", t, new Vector3(0, -.13f, 0), size, dark);
            Box("Copper leading edge", t, new Vector3(0, -.02f, -size.z / 2), new Vector3(size.x - .15f, .025f, .025f), orange); return t;
        }
        static void Cargo(SpringStudio studio)
        {
            var stage = Stage("01 / controlled loading dock", new Vector3(6.2f, .2f, 2.9f)); studio.stages[0] = stage.gameObject;
            for (int track = 0; track < 2; track++)
            {
                float z = track == 0 ? -.55f : .55f; Material color = track == 0 ? orange : mint;
                Box("Guide rail", stage, new Vector3(0, .16f, z), new Vector3(5.6f, .12f, .16f), metal);
                Box("Dock landing", stage, new Vector3(0, .23f, z), new Vector3(.16f, .025f, .7f), color);
                Box("Spring anchor", stage, new Vector3(-2.7f, .6f, z), new Vector3(.16f, .85f, .65f), metal);
                var body = Box(track == 0 ? "DRAG / loaded carriage" : "Fixed critical carriage", stage, new Vector3(1.5f, .57f, z), new Vector3(.56f, .55f, .55f), color, track == 0);
                Box("Cargo lid", body, new Vector3(0, .5f, 0), new Vector3(.92f, .06f, .92f), light);
                Box("Cargo restraint", body, Vector3.zero, new Vector3(1.04f, .12f, 1.04f), dark);
                if (track == 0) { studio.cargo = body; studio.coil = Line("Actual spring coil", stage, orange); }
                else { studio.referenceCargo = body; studio.referenceCoil = Line("Reference spring coil", stage, mint); }
                for (int tick = -5; tick <= 5; tick++) Box("Half-metre mark", stage, new Vector3(tick * .5f, .23f, z - .25f), new Vector3(.02f, .02f, .12f), light);
            }
            Label("YOUR LOAD", stage, new Vector3(-1.5f, .4f, -1.15f)); Label("CRITICAL REFERENCE", stage, new Vector3(-1.3f, .4f, 1.08f), .025f);
            Box("Service console", stage, new Vector3(2.6f, .45f, 1.1f), new Vector3(.5f, .9f, .4f), metal);
            Box("Console screen", stage, new Vector3(2.6f, .78f, .88f), new Vector3(.34f, .2f, .03f), mint);
        }
        static void Selection(SpringStudio studio)
        {
            var stage = Stage("02 / live selection workbench", new Vector3(5.3f, .2f, 2.9f)); studio.stages[1] = stage.gameObject;
            studio.terminals = new Transform[3]; studio.selectionSignals = new GameObject[3];
            string[] labels = { "MODEL", "LIGHTING", "AUDIO" };
            for (int i = 0; i < 3; i++)
            {
                var station = Empty("SELECT / " + labels[i], stage, new Vector3((i - 1) * 1.4f, 0, 0)); studio.terminals[i] = station;
                var hit = station.gameObject.AddComponent<BoxCollider>(); hit.center = new Vector3(0, .68f, 0); hit.size = new Vector3(1.1f, 1.3f, .85f);
                Box("Workbench", station, new Vector3(0, .36f, .12f), new Vector3(1.05f, .72f, .8f), metal);
                Box("Instrument top", station, new Vector3(0, .74f, .12f), new Vector3(1.1f, .05f, .9f), light);
                Label(labels[i], station, new Vector3(0, .62f, -.41f), .025f);
                var signal = Box("Actual selected content signal", station, new Vector3(0, .79f, -.3f), new Vector3(.85f, .04f, .05f), mint); studio.selectionSignals[i] = signal.gameObject; signal.gameObject.SetActive(i == 0);
                if (i == 0)
                {
                    var sculpture = Box("Model mesh preview", station, new Vector3(0, 1.06f, .1f), Vector3.one * .4f, orange); sculpture.localRotation = Quaternion.Euler(20, 35, 15);
                    Shape("Turntable", station, PrimitiveType.Cylinder, new Vector3(0, .81f, .12f), new Vector3(.65f, .04f, .65f), dark);
                }
                else if (i == 1)
                {
                    Shape("Luminaire stand", station, PrimitiveType.Cylinder, new Vector3(0, .95f, .1f), new Vector3(.07f, .18f, .07f), dark);
                    var lamp = Shape("Luminaire housing", station, PrimitiveType.Cylinder, new Vector3(0, 1.15f, .05f), new Vector3(.4f, .2f, .4f), orange); lamp.localRotation = Quaternion.Euler(60, 0, 0);
                }
                else for (int side = -1; side <= 1; side += 2)
                {
                    Box("Monitor speaker", station, new Vector3(side * .23f, .98f, .12f), new Vector3(.32f, .45f, .3f), dark);
                    var speaker = Shape("Speaker cone", station, PrimitiveType.Cylinder, new Vector3(side * .23f, .98f, -.04f), new Vector3(.22f, .02f, .22f), light); speaker.localRotation = Quaternion.Euler(90, 0, 0);
                }
            }
            Box("Highlight travel rail", stage, new Vector3(0, .19f, -.82f), new Vector3(4.6f, .04f, .2f), metal);
            studio.highlight = Box("Animated selection highlight", stage, new Vector3(-1.4f, .34f, -.82f), new Vector3(.85f, .08f, .24f), orange);
            studio.referenceHighlight = Box("Critical reference highlight", stage, new Vector3(-1.4f, .24f, -.82f), new Vector3(.85f, .035f, .24f), mint);
        }
        static void CameraFollow(SpringStudio studio)
        {
            var stage = Stage("03 / actor rehearsal stage", new Vector3(9, .2f, 8)); studio.stages[2] = stage.gameObject;
            for (int x = -4; x <= 4; x++) Box("Metre grid X", stage, new Vector3(x, -.02f, 0), new Vector3(.018f, .01f, 7.8f), metal);
            for (int z = -3; z <= 3; z++) Box("Metre grid Z", stage, new Vector3(0, -.02f, z), new Vector3(8.8f, .01f, .018f), metal);
            for (int side = -1; side <= 1; side += 2)
            {
                Box("Rehearsal mark", stage, new Vector3(side * 1.4f, .005f, 0), new Vector3(.08f, .025f, .8f), mint);
                Box("Stage edge post", stage, new Vector3(side * 3.8f, .45f, 2.5f), new Vector3(.15f, .9f, .15f), orange);
                Box("Set wall", stage, new Vector3(side * 3.4f, .6f, 3.4f), new Vector3(1.5f, 1.2f, .15f), metal);
            }
            studio.runner = Empty("DRIVE / actor", stage, new Vector3(-1.4f, 0, 0));
            Shape("Actor jacket", studio.runner, PrimitiveType.Capsule, new Vector3(0, .72f, 0), new Vector3(.38f, .34f, .28f), orange);
            Shape("Actor head", studio.runner, PrimitiveType.Sphere, new Vector3(0, 1.18f, 0), new Vector3(.26f, .3f, .26f), light);
            for (int side = -1; side <= 1; side += 2) Shape("Actor leg", studio.runner, PrimitiveType.Capsule, new Vector3(side * .1f, .27f, 0), new Vector3(.14f, .27f, .16f), light);
            Box("Actor facing marker", studio.runner, new Vector3(0, .75f, -.16f), new Vector3(.18f, .12f, .04f), dark);
        }
        [MenuItem("Tools/Engineering Lab/Create Spring Response Studio (Review)")]
        public static void Create()
        {
            if (EditorApplication.isPlaying) throw new Exception("Stop Play first.");
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/SpringLab", "StudioArt");
            dark = Mat("Petrol", new Color(.07f, .14f, .17f)); light = Mat("Ceramic", new Color(.82f, .85f, .82f));
            orange = Mat("Copper", new Color(.94f, .42f, .18f)); mint = Mat("Mint", new Color(.25f, .78f, .66f)); metal = Mat("Graphite", new Color(.24f, .3f, .34f));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var studio = new GameObject("Spring response studio / three native applications").AddComponent<SpringStudio>(); studio.stages = new GameObject[3];
            Cargo(studio); Selection(studio); CameraFollow(studio);
            studio.view = new GameObject("Your spring camera").AddComponent<Camera>(); studio.view.tag = "MainCamera";
            studio.referenceView = new GameObject("Fixed critical reference camera").AddComponent<Camera>();
            foreach (var camera in new[] { studio.view, studio.referenceView }) { camera.fieldOfView = 40; camera.backgroundColor = new Color(.025f, .04f, .055f); camera.clearFlags = CameraClearFlags.SolidColor; camera.nearClipPlane = .05f; }
            var key = new GameObject("Soft warm key").AddComponent<Light>(); key.type = LightType.Directional; key.intensity = 1.15f; key.shadows = LightShadows.Soft; key.transform.rotation = Quaternion.Euler(45, -35, 0);
            var rim = new GameObject("Cool fill").AddComponent<Light>(); rim.type = LightType.Directional; rim.intensity = .55f; rim.color = new Color(.55f, .75f, 1); rim.transform.rotation = Quaternion.Euler(35, 135, 0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.3f, .35f, .39f);
            studio.Select(0); EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); if (!list.Exists(x => x.path == ScenePath)) list.Add(new EditorBuildSettingsScene(ScenePath, true)); EditorBuildSettings.scenes = list.ToArray();
            Debug.Log("SPRING_STUDIO_CREATED three saved native settings / original art / separate actual cameras.");
        }
        [MenuItem("Tools/Engineering Lab/Open Spring Response Studio (Review)")]
        public static void Open() { if (!EditorApplication.isPlaying && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath); }
    }
}
