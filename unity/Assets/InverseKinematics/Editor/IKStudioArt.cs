using UnityEditor;
using UnityEngine;

namespace EngineeringLab.IK.Editor
{
    public static partial class IKStudioEditor
    {
        static void Jacket(Transform stage, Vector3 position)
        {
            string path = ArtPath + "/RefinedMannequinTorso.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                // Original tapered, bevelled cross-section; no imported character assets.
                const int sides = 16;
                var vertices = new Vector3[66]; var triangles = new int[384]; int index = 0;
                float[] y = { -.3f, -.22f, .18f, .3f }, x = { .17f, .2f, .255f, .16f }, z = { .105f, .14f, .145f, .095f };
                for (int ring = 0; ring < 4; ring++) for (int side = 0; side < sides; side++)
                { float angle = (side * 360f / sides + 11.25f) * Mathf.Deg2Rad; vertices[ring * sides + side] = new Vector3(Mathf.Cos(angle) * x[ring], y[ring], Mathf.Sin(angle) * z[ring]); }
                vertices[64] = Vector3.down * .3f; vertices[65] = Vector3.up * .3f;
                for (int ring = 0; ring < 3; ring++) for (int side = 0; side < sides; side++)
                {
                    int a = ring * sides + side, b = ring * sides + (side + 1) % sides, c = a + sides, d = b + sides;
                    triangles[index++] = a; triangles[index++] = c; triangles[index++] = b;
                    triangles[index++] = b; triangles[index++] = c; triangles[index++] = d;
                }
                for (int side = 0; side < sides; side++)
                { triangles[index++] = 64; triangles[index++] = side; triangles[index++] = (side + 1) % sides; triangles[index++] = 65; triangles[index++] = 48 + (side + 1) % sides; triangles[index++] = 48 + side; }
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
        // Geometry remains original and editable. These are render meshes, never query colliders.
        static Mesh SoftBox()
        {
            string path = ArtPath + "/RefinedBevelBox.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (mesh) return mesh;
            var vertices = new Vector3[96]; var normals = new Vector3[96]; var triangles = new int[324];
            float[] marks = { -.5f, -.42f, .42f, .5f }; int t = 0;
            Vector3[] normal = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            Vector3[] right = { Vector3.back, Vector3.forward, Vector3.right, Vector3.right, Vector3.right, Vector3.left };
            for (int face = 0; face < 6; face++)
            {
                Vector3 up = Vector3.Cross(normal[face], right[face]);
                for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++)
                {
                    var p = normal[face] * .5f + right[face] * marks[x] + up * marks[y];
                    var inner = new Vector3(Mathf.Clamp(p.x, -.42f, .42f), Mathf.Clamp(p.y, -.42f, .42f), Mathf.Clamp(p.z, -.42f, .42f));
                    int i = face * 16 + y * 4 + x; normals[i] = (p - inner).normalized; vertices[i] = inner + normals[i] * .08f;
                }
                for (int y = 0; y < 3; y++) for (int x = 0; x < 3; x++)
                {
                    int a = face * 16 + y * 4 + x;
                    triangles[t++] = a; triangles[t++] = a + 1; triangles[t++] = a + 5;
                    triangles[t++] = a; triangles[t++] = a + 5; triangles[t++] = a + 4;
                }
            }
            mesh = new Mesh { name = "Original soft-edge industrial form", vertices = vertices, normals = normals, triangles = triangles };
            mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh, path); return mesh;
        }
        static Material Finish(string name, Color color, float metalness, float gloss)
        {
            var m = Material(name, color, metalness); m.SetFloat("_Glossiness", gloss); return m;
        }
        static void Paint(Transform root, string name, Material m)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true)) if (r.name == name) r.sharedMaterial = m;
        }
        static void Hide(Transform root, string name)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true)) if (r.name == name) r.enabled = false;
        }
        static void Hub(Transform parent, Vector3 point, float radius, Material body, Material face)
        {
            var h = Shape("Articulated joint housing", parent, PrimitiveType.Cylinder, point, new Vector3(radius, .028f, radius), body);
            h.localRotation = Quaternion.Euler(90, 0, 0);
            Shape("Joint axis inset", h, PrimitiveType.Cylinder, new Vector3(0, .72f, 0), new Vector3(.58f, .28f, .58f), face);
        }
        static void Detail(IKStudio.Rig rig, int job)
        {
            var stage = rig.stage.transform;
            var ceramic = Finish("StudioWarmCeramic", new Color(.61f, .67f, .68f), .08f, .48f);
            var cloth = Finish("StudioDeepSlate", new Color(.12f, .22f, .27f), .12f, .29f);
            var graphite = Finish("StudioGraphite", new Color(.075f, .105f, .13f), .3f, .4f);
            var aluminum = Finish("StudioBrushedAlloy", new Color(.35f, .44f, .49f), .65f, .5f);
            var copper = Finish("StudioSignalCopper", new Color(.84f, .29f, .105f), .22f, .4f);
            var mint = Finish("StudioSignalMint", new Color(.12f, .69f, .58f), .18f, .4f);
            var deck = stage.Find("Raised demonstration deck");
            deck.localScale = new Vector3(2.95f, .1f, 2f); deck.localPosition = new Vector3(0, -.09f, 0);
            Paint(stage, "Raised demonstration deck", graphite);
            Hide(stage, "Deck seam"); Hide(stage, "Front edge / copper inlay");
            Paint(stage, "Tailored mannequin jacket", cloth); Paint(stage, "Jacket zip", aluminum);
            Paint(stage, "Belt", graphite); Paint(stage, "Chest identifier", copper);
            Paint(stage, "Head", ceramic); Paint(stage, "Neck", graphite); Paint(stage, "Visor", graphite);
            Paint(stage, "Boot", graphite); Paint(stage, "Grasp pad", ceramic); Paint(stage, "Boot sole", graphite);
            foreach (var joint in rig.joints)
            {
                Paint(joint, joint.name + " bearing", graphite);
                Paint(joint, "Rigid link", job == 2 ? copper : ceramic);
                Hub(joint, Vector3.zero, job == 2 ? .265f : .15f, aluminum, graphite);
                if (job == 2)
                {
                    var link = joint.Find("Rigid link");
                    Box("Recessed link panel", link, new Vector3(0, 0, -.51f), new Vector3(.56f, .78f, .055f), graphite);
                }
            }
            // The target's original collider and transform are unchanged; the collar clarifies where to grab.
            Paint(stage, rig.target.name, copper);
            if (rig.hint) Paint(stage, rig.hint.name, mint);
            if (job == 0)
            {
                Hide(stage, "Trouser leg"); Hide(stage, "Other arm"); Hide(stage, "Boot");
                for (int side = 0; side < 2; side++)
                {
                    float x = -.73f + .25f * side;
                    Beam("Mannequin thigh", stage, new Vector3(x, .98f, .05f), new Vector3(x, .57f, .05f), .15f, cloth);
                    Hub(stage, new Vector3(x, .57f, .05f), .135f, graphite, aluminum);
                    Beam("Mannequin shin", stage, new Vector3(x, .55f, .05f), new Vector3(x, .18f, .02f), .13f, cloth);
                    Box("Boot toe", stage, new Vector3(x, .08f, -.12f), new Vector3(.2f, .14f, .31f), graphite);
                }
                Beam("Resting upper sleeve", stage, new Vector3(-.87f, 1.5f, .05f), new Vector3(-.95f, 1.15f, .05f), .135f, ceramic);
                Hub(stage, new Vector3(-.95f, 1.15f, .05f), .12f, graphite, aluminum);
                Beam("Resting forearm", stage, new Vector3(-.95f, 1.14f, .05f), new Vector3(-.9f, .84f, -.02f), .115f, ceramic);
                Box("Resting hand", stage, new Vector3(-.9f, .8f, -.02f), new Vector3(.12f, .17f, .09f), ceramic);
                Paint(stage, "Cupboard housing", graphite); Paint(stage, "Door face", cloth);
                Box("Cabinet side trim", stage, new Vector3(.25f, .96f, .525f), new Vector3(.025f, 1.62f, .03f), aluminum);
                Box("Cabinet top trim", stage, new Vector3(.65f, 1.76f, .525f), new Vector3(.78f, .025f, .03f), aluminum);
                for (int i = 0; i < 2; i++)
                    Box("Cabinet hinge", stage, new Vector3(1.025f, .45f + i * .95f, .515f), new Vector3(.04f, .1f, .045f), aluminum);
                rig.grasp = new GameObject("Articulated finger group").transform; rig.grasp.SetParent(rig.tip, false);
                for (int i = 0; i < 4; i++)
                    Shape("Finger", rig.grasp, PrimitiveType.Capsule, new Vector3(-.05f + .033f * i, -.1f, 0), new Vector3(.027f, .065f, .027f), ceramic);
            }
            else if (job == 1)
            {
                Paint(stage, "Pelvis", cloth); Paint(stage, "Queryable ramp / actual collider", graphite);
                Box("Left support pad", stage, new Vector3(-.65f, .06f, -.65f), new Vector3(.48f, .12f, .48f), graphite);
                Beam("Fixed left thigh", stage, new Vector3(-.49f, 1.25f, .03f), new Vector3(-.64f, .73f, -.3f), .15f, cloth);
                Hub(stage, new Vector3(-.64f, .73f, -.3f), .145f, graphite, aluminum);
                Beam("Fixed left shin", stage, new Vector3(-.64f, .73f, -.3f), new Vector3(-.65f, .24f, -.64f), .13f, cloth);
                Box("Fixed left boot", stage, new Vector3(-.65f, .18f, -.69f), new Vector3(.24f, .12f, .32f), graphite);
                Beam("Left sleeve", stage, new Vector3(-.58f, 1.76f, .08f), new Vector3(-.74f, 1.22f, -.05f), .13f, ceramic);
                Beam("Right sleeve", stage, new Vector3(-.06f, 1.76f, .08f), new Vector3(.06f, 1.3f, -.03f), .13f, ceramic);
                Box("Hiker pack", stage, new Vector3(-.32f, 1.6f, .3f), new Vector3(.34f, .45f, .18f), copper);
                for (int side = -1; side <= 1; side += 2)
                    Box("Pack shoulder strap", stage, new Vector3(-.32f + side * .105f, 1.64f, -.055f), new Vector3(.035f, .36f, .025f), copper);
                for (int side = -1; side <= 1; side += 2)
                {
                    Shape("Ramp actuator", stage, PrimitiveType.Cylinder, new Vector3(.2f + .85f * side, .24f, .6f), new Vector3(.13f, .25f, .13f), aluminum);
                    Box("Ramp mount", stage, new Vector3(.2f + .85f * side, .03f, .6f), new Vector3(.3f, .06f, .3f), graphite);
                }
                Box("Ramp side stripe", rig.ground.transform, new Vector3(0, .5f, -.51f), new Vector3(.96f, .1f, .015f), copper);
                Shape("Contact ankle cuff", rig.tip, PrimitiveType.Cylinder, Vector3.zero, new Vector3(.14f, .07f, .14f), ceramic);
            }
            else
            {
                Paint(stage, "Machine pedestal", graphite); Paint(stage, "Assembly fixture", cloth);
                Paint(stage, "Fixture top", aluminum); Paint(stage, "Safety post", copper);
                Shape("Base rotation collar", stage, PrimitiveType.Cylinder, new Vector3(-.65f, .38f, 0), new Vector3(.5f, .06f, .5f), aluminum);
                for (int i = 0; i < 4; i++)
                    Shape("Base bolt", stage, PrimitiveType.Cylinder, new Vector3(-.85f + i % 2 * .4f, .37f, -.2f + i / 2 * .4f), new Vector3(.045f, .02f, .045f), graphite);
                Box("Fixture calibration insert", stage, new Vector3(1, .767f, .45f), new Vector3(.65f, .014f, .5f), graphite);
                for (int i = 0; i < 3; i++)
                    Box("Fixture alignment groove", stage, new Vector3(.78f + .22f * i, .78f, .45f), new Vector3(.012f, .008f, .4f), aluminum);
                Box("Gripper jaw A", rig.tip, new Vector3(-.12f, -.05f, 0), new Vector3(.05f, .22f, .08f), ceramic);
                Box("Gripper jaw B", rig.tip, new Vector3(.12f, -.05f, 0), new Vector3(.05f, .22f, .08f), ceramic);
                Box("Workpiece", rig.target, Vector3.zero, new Vector3(1.4f, .65f, .65f), aluminum);
            }
            var bevel = SoftBox();
            foreach (var filter in stage.GetComponentsInChildren<MeshFilter>(true))
                if (filter.sharedMesh && filter.sharedMesh.name == "Cube") filter.sharedMesh = bevel;
        }
    }
}
