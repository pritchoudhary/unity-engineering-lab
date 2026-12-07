using UnityEngine;

namespace EngineeringLab.IK
{
    // Native 3D transform solvers. The browser's planar teaching model is separate.
    public static class IKSpatial
    {
        public static float TwoBone(Transform root, Transform middle, Transform tip,
            Vector3 target, Vector3 hint)
        {
            Vector3 origin = root.position;
            float a = Vector3.Distance(origin, middle.position);
            float b = Vector3.Distance(middle.position, tip.position);
            if (a < 1e-5f || b < 1e-5f) return Vector3.Distance(tip.position, target);
            Vector3 offset = target - origin;
            Vector3 direction = offset.sqrMagnitude > 1e-10f ? offset.normalized : Vector3.down;
            Vector3 bend = Vector3.ProjectOnPlane(hint - origin, direction);
            if (bend.sqrMagnitude < 1e-8f)
                bend = Vector3.ProjectOnPlane(Mathf.Abs(direction.y) < .9f ? Vector3.up : Vector3.forward, direction);
            bend.Normalize();
            float distance = Mathf.Clamp(offset.magnitude, Mathf.Abs(a - b) + 1e-5f, a + b - 1e-5f);
            float along = (a * a - b * b + distance * distance) / (2 * distance);
            Vector3 elbow = origin + direction * along + bend * Mathf.Sqrt(Mathf.Max(0, a * a - along * along));
            root.rotation = Quaternion.FromToRotation(middle.position - origin, elbow - origin) * root.rotation;
            Vector3 end = origin + direction * distance;
            middle.rotation = Quaternion.FromToRotation(tip.position - middle.position, end - middle.position) * middle.rotation;
            return Vector3.Distance(tip.position, target);
        }

        // Hinge-only CCD: local Z stops are enforced after every joint update.
        // A finite sweep budget is a local search, not a global reachability proof.
        public static float HingeCCD(Transform[] joints, Transform tip, Vector3 target,
            float[] angles, int sweeps, float limit)
        {
            for (int pass = 0; pass < sweeps; pass++)
            {
                for (int j = joints.Length - 1; j >= 0; j--)
                {
                    Vector3 axis = joints[j].TransformDirection(Vector3.forward);
                    Vector3 from = Vector3.ProjectOnPlane(tip.position - joints[j].position, axis);
                    Vector3 to = Vector3.ProjectOnPlane(target - joints[j].position, axis);
                    if (from.sqrMagnitude < 1e-10f || to.sqrMagnitude < 1e-10f) continue;
                    angles[j] = Mathf.Clamp(angles[j] + Vector3.SignedAngle(from, to, axis), -limit, limit);
                    joints[j].localRotation = Quaternion.AngleAxis(angles[j], Vector3.forward);
                }
                if (Vector3.Distance(tip.position, target) < .002f) break;
            }
            return Vector3.Distance(tip.position, target);
        }
    }
}
