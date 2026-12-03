using System.Collections.Generic;
using UnityEngine;

namespace RoadGame
{
    /// <summary>
    /// A unit hemisphere: flat side on the XY plane at the origin, dome towards +Z.
    /// </summary>
    public static class HemisphereMesh
    {
        private const int Segments = 32;
        private const int Rings = 8;

        private static Mesh _mesh;

        public static Mesh Get()
        {
            if (_mesh == null) _mesh = Build();
            return _mesh;
        }

        private static Mesh Build()
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var triangles = new List<int>();

            for (int ring = 0; ring <= Rings; ring++) {
                // 0 at the rim (equator), PI / 2 at the tip of the dome
                float latitude = ring / (float)Rings * Mathf.PI * 0.5f;

                for (int segment = 0; segment <= Segments; segment++) {
                    float longitude = segment / (float)Segments * Mathf.PI * 2f;

                    var point = new Vector3(
                        Mathf.Cos(latitude) * Mathf.Cos(longitude),
                        Mathf.Cos(latitude) * Mathf.Sin(longitude),
                        Mathf.Sin(latitude));

                    vertices.Add(point);
                    normals.Add(point);
                    uvs.Add(new Vector2(segment / (float)Segments, ring / (float)Rings));
                }
            }

            int rowLength = Segments + 1;
            for (int ring = 0; ring < Rings; ring++) {
                for (int segment = 0; segment < Segments; segment++) {
                    int a = ring * rowLength + segment;
                    int b = a + 1;
                    int c = a + rowLength;
                    int d = c + 1;

                    // clockwise when seen from outside, so the faces point outwards
                    triangles.Add(a); triangles.Add(b); triangles.Add(c);
                    triangles.Add(b); triangles.Add(d); triangles.Add(c);
                }
            }

            var mesh = new Mesh {
                name = "Hemisphere",
                hideFlags = HideFlags.HideAndDontSave
            };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }
    }
}
