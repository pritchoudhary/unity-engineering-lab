using UnityEditor;
using UnityEngine;

namespace EngineeringLab.IK.Editor
{
    public static partial class IKStudioEditor
    {
        static void Jacket(Transform stage, Vector3 position)
        {
            string path = ArtPath + "/TailoredTorso.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                // Original tapered, bevelled cross-section; no imported character assets.
                var vertices = new Vector3[34]; var triangles = new int[192]; int index = 0;
                float[] y = { -.3f, -.23f, .19f, .3f }, x = { .15f, .21f, .23f, .15f }, z = { .1f, .14f, .13f, .09f };
                for (int ring = 0; ring < 4; ring++) for (int side = 0; side < 8; side++)
                { float angle = (side * 45 + 22.5f) * Mathf.Deg2Rad; vertices[ring * 8 + side] = new Vector3(Mathf.Cos(angle) * x[ring], y[ring], Mathf.Sin(angle) * z[ring]); }
                vertices[32] = Vector3.down * .3f; vertices[33] = Vector3.up * .3f;
                for (int ring = 0; ring < 3; ring++) for (int side = 0; side < 8; side++)
                {
                    int a = ring * 8 + side, b = ring * 8 + (side + 1) % 8, c = a + 8, d = b + 8;
                    triangles[index++] = a; triangles[index++] = c; triangles[index++] = b;
                    triangles[index++] = b; triangles[index++] = c; triangles[index++] = d;
                }
                for (int side = 0; side < 8; side++)
                { triangles[index++] = 32; triangles[index++] = side; triangles[index++] = (side + 1) % 8; triangles[index++] = 33; triangles[index++] = 24 + (side + 1) % 8; triangles[index++] = 24 + side; }
                mesh = new Mesh { name = "Original bevelled mannequin torso", vertices = vertices, triangles = triangles }; mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh, path);
            }
            var go = new GameObject("Tailored mannequin jacket"); go.transform.SetParent(stage, false); go.transform.localPosition = position;
            go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = dark;
            Box("Jacket zip", stage, position + new Vector3(0, 0, -.137f), new Vector3(.012f, .4f, .012f), metal);
            Box("Chest identifier", stage, position + new Vector3(.09f, .1f, -.124f), new Vector3(.085f, .032f, .015f), orange);
            Box("Belt", stage, position + Vector3.down * .24f, new Vector3(.32f, .055f, .22f), metal);
        }
        static LineRenderer Line(string name, Transform parent, Color color, float width)
        {
            string path = ArtPath + "/" + name.Replace(" ", "") + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(Shader.Find("EngineeringLab/IKComparison")); AssetDatabase.CreateAsset(m, path); } m.shader = Shader.Find("EngineeringLab/IKComparison"); m.color = color; EditorUtility.SetDirty(m);
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var line = go.AddComponent<LineRenderer>(); line.sharedMaterial = m; line.useWorldSpace = true;
            line.startWidth = line.endWidth = width; line.numCapVertices = 4; line.numCornerVertices = 4;
            line.enabled = false; line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; line.receiveShadows = false; return line;
        }
        static void Reference(IKStudio.Rig rig, Vector3 root, float[] lengths)
        {
            rig.comparison = Line("Fixed comparison", rig.stage.transform, new Color(.94f, .5f, .8f), .018f);
            if (lengths.Length == 2) rig.normal = Line("Queried normal", rig.stage.transform, new Color(.3f, .95f, .8f), .018f);
            rig.referenceJoints = new Transform[lengths.Length];
            for (int i = 0; i < lengths.Length; i++)
            {
                var t = new GameObject("Comparison joint " + i).transform;
                t.SetParent(i == 0 ? rig.stage.transform : rig.referenceJoints[i - 1], false);
                t.localPosition = i == 0 ? root : (rig.joints.Length == 3 ? Vector3.up : Vector3.down) * lengths[i - 1]; t.localRotation = rig.rest[i]; rig.referenceJoints[i] = t;
            }
            rig.referenceTip = new GameObject("Comparison endpoint").transform; rig.referenceTip.SetParent(rig.referenceJoints[lengths.Length - 1], false); rig.referenceTip.localPosition = (rig.joints.Length == 3 ? Vector3.up : Vector3.down) * lengths[lengths.Length - 1];
        }
        static void Beam(string name, Transform stage, Vector3 a, Vector3 b, float width, Material m)
        {
            var shape = Shape(name, stage, PrimitiveType.Capsule, (a + b) * .5f, new Vector3(width, Vector3.Distance(a, b) * .5f, width), m);
            shape.rotation = Quaternion.FromToRotation(Vector3.up, b - a);
        }
        static void Detail(IKStudio.Rig rig, int job)
        {
            var stage = rig.stage.transform;
            foreach (var joint in rig.joints)
            {
                var hub = Shape("Joint axis housing", joint, PrimitiveType.Cylinder, Vector3.zero, new Vector3(job == 2 ? .24f : .13f, .035f, job == 2 ? .24f : .13f), metal);
                hub.localRotation = Quaternion.Euler(90, 0, 0);
                Box("Joint axis stripe", joint, new Vector3(0, 0, -.075f), new Vector3(.07f, .012f, .015f), teal);
            }
            if (job == 0)
            {
                Box("Workshop back panel", stage, new Vector3(-.6f, 1.1f, 1), new Vector3(1.35f, 2.2f, .06f), metal);
                Box("Service shelf", stage, new Vector3(-.72f, .75f, .85f), new Vector3(1.15f, .06f, .35f), dark);
                for (int i = 0; i < 4; i++)
                {
                    Box("Tool shadow", stage, new Vector3(-1.1f + i * .24f, 1.35f, .94f), new Vector3(.06f, .38f, .025f), cream);
                    Shape("Fastener", stage, PrimitiveType.Sphere, new Vector3(-1.15f + i * .29f, 2.05f, .94f), Vector3.one * .035f, orange);
                }
                Box("Cabinet upper seam", stage, new Vector3(.65f, 1.74f, .52f), new Vector3(.72f, .018f, .025f), metal);
                Box("Cabinet lower seam", stage, new Vector3(.65f, .55f, .52f), new Vector3(.72f, .018f, .025f), metal);
                for (int i = 0; i < 4; i++) Box("Cabinet foot", stage, new Vector3(.32f + (i % 2) * .66f, .07f, .62f + (i / 2) * .35f), new Vector3(.06f, .14f, .06f), metal);
                rig.grasp = new GameObject("Articulated finger group").transform; rig.grasp.SetParent(rig.tip, false);
                for (int i = 0; i < 4; i++) Shape("Finger", rig.grasp, PrimitiveType.Capsule, new Vector3(-.055f + .035f * i, -.1f, 0), new Vector3(.027f, .065f, .027f), cream);
            }
            else if (job == 1)
            {
                Box("Left support pad", stage, new Vector3(-.65f, .06f, -.65f), new Vector3(.6f, .12f, .55f), metal);
                Beam("Fixed left thigh", stage, new Vector3(-.49f, 1.25f, .03f), new Vector3(-.64f, .73f, -.3f), .14f, cream);
                Beam("Fixed left shin", stage, new Vector3(-.64f, .73f, -.3f), new Vector3(-.65f, .24f, -.64f), .12f, cream);
                Box("Fixed left boot", stage, new Vector3(-.65f, .18f, -.69f), new Vector3(.24f, .12f, .32f), metal);
                Beam("Left sleeve", stage, new Vector3(-.58f, 1.76f, .08f), new Vector3(-.74f, 1.22f, -.05f), .12f, cream);
                Beam("Right sleeve", stage, new Vector3(-.06f, 1.76f, .08f), new Vector3(.06f, 1.3f, -.03f), .12f, cream);
                Box("Hiker pack", stage, new Vector3(-.32f, 1.6f, .3f), new Vector3(.3f, .43f, .18f), orange);
                Box("Pack strap", stage, new Vector3(-.43f, 1.65f, -.04f), new Vector3(.04f, .36f, .035f), orange);
                for (int i = -1; i <= 1; i += 2)
                {
                    Shape("Ramp actuator", stage, PrimitiveType.Cylinder, new Vector3(.2f + .85f * i, .24f, .6f), new Vector3(.15f, .25f, .15f), metal);
                    Box("Ramp mount", stage, new Vector3(.2f + .85f * i, .03f, .6f), new Vector3(.42f, .06f, .4f), metal);
                }
                Box("Ramp side stripe", rig.ground.transform, new Vector3(0, .5f, -.51f), new Vector3(.96f, .12f, .015f), orange);
                Shape("Contact ankle cuff", rig.tip, PrimitiveType.Cylinder, Vector3.zero, new Vector3(.13f, .07f, .13f), cream);
            }
            else
            {
                Shape("Base rotation collar", stage, PrimitiveType.Cylinder, new Vector3(-.65f, .38f, 0), new Vector3(.5f, .06f, .5f), metal);
                for (int i = 0; i < 4; i++) Shape("Base bolt", stage, PrimitiveType.Cylinder, new Vector3(-.85f + i % 2 * .4f, .37f, -.2f + i / 2 * .4f), new Vector3(.045f, .02f, .045f), cream);
                Box("Controller pedestal", stage, new Vector3(-1.2f, .35f, .7f), new Vector3(.4f, .7f, .3f), dark);
                Box("Status instrument", stage, new Vector3(-1.2f, .64f, .53f), new Vector3(.3f, .21f, .04f), metal);
                Box("Instrument display", stage, new Vector3(-1.2f, .66f, .5f), new Vector3(.24f, .11f, .01f), teal);
                Box("Back safety rail", stage, new Vector3(1, 1.08f, .85f), new Vector3(1.04f, .03f, .03f), orange);
                for (int i = 0; i < 3; i++) Box("Fixture alignment groove", stage, new Vector3(.75f + .22f * i, .767f, .45f), new Vector3(.012f, .012f, .65f), cream);
                Box("Gripper jaw A", rig.tip, new Vector3(-.12f, -.05f, 0), new Vector3(.05f, .22f, .08f), cream);
                Box("Gripper jaw B", rig.tip, new Vector3(.12f, -.05f, 0), new Vector3(.05f, .22f, .08f), cream);
                Box("Workpiece", rig.target, Vector3.zero, new Vector3(1.4f, .65f, .65f), metal);
            }
        }
    }
}
