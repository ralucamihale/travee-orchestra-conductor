using UnityEngine;

namespace SpaceMeasurement
{
    [ExecuteInEditMode]
    public class ProceduralCylinder : MonoBehaviour
    {
        [Range(3, 256)] public int radialSegments = 64;
        [Range(1, 128)] public int heightSegments = 32;
        public float radius = 2f;

        public Transform TopLimitTransform;
        public Transform BottomLimitTransform;

        public void Generate()
        {
            if (TopLimitTransform == null || BottomLimitTransform == null)
            {
                Debug.LogError("Please assign TopLimitTransform and BottomLimitTransform!");
                return;
            }

            float height = Vector3.Distance(BottomLimitTransform.position, TopLimitTransform.position);
            Mesh mesh = GenerateCylinder(radialSegments, heightSegments, height, radius, BottomLimitTransform.position, TopLimitTransform.position);

            MeshFilter mf = GetComponent<MeshFilter>();
            if (mf == null) mf = gameObject.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;

            MeshRenderer mr = GetComponent<MeshRenderer>();
            if (mr == null) mr = gameObject.AddComponent<MeshRenderer>();
            if (mr.sharedMaterial == null)
                mr.sharedMaterial = new Material(Shader.Find("Standard"));
        }

        Mesh GenerateCylinder(int radialSegments, int heightSegments, float height, float radius, Vector3 bottomPos, Vector3 topPos)
        {
            Mesh mesh = new Mesh();
            mesh.name = "ProceduralCylinder";

            int vertexCount = (radialSegments + 1) * (heightSegments + 1);
            Vector3[] vertices = new Vector3[vertexCount];
            Vector3[] normals = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];

            int index = 0;
            for (int y = 0; y <= heightSegments; y++)
            {
                float v = (float)y / heightSegments;
                Vector3 posY = Vector3.Lerp(bottomPos, topPos, v);

                for (int x = 0; x <= radialSegments; x++)
                {
                    float u = (float)x / radialSegments;
                    float angle = u * Mathf.PI * 2f;

                    float posX = Mathf.Cos(angle) * radius;
                    float posZ = Mathf.Sin(angle) * radius;

                    vertices[index] = posY + new Vector3(posX, 0, posZ);
                    normals[index] = -new Vector3(posX, 0, posZ).normalized; // inverted normals
                    uvs[index] = new Vector2(u, v);

                    index++;
                }
            }

            int[] triangles = new int[radialSegments * heightSegments * 6];
            int triIndex = 0;

            for (int y = 0; y < heightSegments; y++)
            {
                for (int x = 0; x < radialSegments; x++)
                {
                    int i0 = y * (radialSegments + 1) + x;
                    int i1 = i0 + 1;
                    int i2 = i0 + (radialSegments + 1);
                    int i3 = i2 + 1;

                    // reversed winding order
                    triangles[triIndex++] = i0;
                    triangles[triIndex++] = i1;
                    triangles[triIndex++] = i2;

                    triangles[triIndex++] = i1;
                    triangles[triIndex++] = i3;
                    triangles[triIndex++] = i2;
                }
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;

            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
