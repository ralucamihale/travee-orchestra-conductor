using UnityEngine;
using UnityEngine.Splines;

namespace RoadGame
{
    /// <summary>
    /// Position and orientation of a point on a <see cref="Spline"/> (in the spline's local space),
    /// plus the logic to bend a mesh vertex onto that point.
    /// The curve is assumed to lie in the local XY plane (which is how the road is generated),
    /// so the orientation is built from the tangent and the plane normal (Z).
    /// </summary>
    public readonly struct CurveSample
    {
        public readonly Vector3 Location;
        public readonly Vector3 Tangent;
        public readonly Quaternion Rotation;

        private CurveSample(Vector3 location, Vector3 tangent)
        {
            Location = location;
            Tangent = tangent;

            // In-plane normal. Unlike using world "up", it never degenerates when the
            // curve goes vertical, so the bent mesh does not twist on steep sections.
            Vector3 up = Vector3.Cross(Vector3.forward, tangent);
            Rotation = up.sqrMagnitude > 1e-6f
                ? Quaternion.LookRotation(tangent, up)
                : Quaternion.LookRotation(tangent);
        }

        /// <summary>
        /// Samples the spline at a given arc-length distance (0..spline length).
        /// </summary>
        public static CurveSample AtDistance(Spline spline, float distance)
        {
            float length = spline.GetLength();
            float t = length > 0f ? Mathf.Clamp01(distance / length) : 0f;

            // Spline "t" is normalized by arc length, so equal steps in t are equal distances.
            Vector3 location = SplineUtility.EvaluatePosition(spline, t);
            Vector3 tangent = SplineUtility.EvaluateTangent(spline, t);

            // At a knot without tangent (the two ends of the road) the derivative is zero:
            // take the direction from two nearby points instead, so the end of the mesh stays
            // perpendicular to the curve instead of being cut at an angle.
            if (tangent.magnitude < 1e-4f * Mathf.Max(length, 1e-4f)) {
                const float step = 1e-3f;
                Vector3 before = SplineUtility.EvaluatePosition(spline, Mathf.Clamp01(t - step));
                Vector3 after = SplineUtility.EvaluatePosition(spline, Mathf.Clamp01(t + step));
                tangent = after - before;
            }

            tangent = tangent.sqrMagnitude > 1e-12f ? tangent.normalized : Vector3.right;
            return new CurveSample(location, tangent);
        }

        public MeshVertex GetBent(MeshVertex vert)
        {
            // The source mesh is laid out along X: X is the distance along the curve,
            // Y/Z are the cross-section, so X is dropped before orienting onto the curve.
            Vector3 position = new Vector3(0, vert.position.y, vert.position.z);

            Quaternion q = Rotation * Quaternion.Euler(0, -90, 0);
            return new MeshVertex(q * position + Location, q * vert.normal, vert.uv);
        }
    }
}
