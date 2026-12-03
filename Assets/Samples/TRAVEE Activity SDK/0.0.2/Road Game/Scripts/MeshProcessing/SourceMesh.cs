using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadGame
{
    /// <summary>
    /// A transformed version of a source mesh plus the data needed to bend it along a curve.
    /// Immutable: use <see cref="Build(Mesh)"/> then <see cref="Translate(Vector3)"/>,
    /// <see cref="Rotate"/> and <see cref="Scale(Vector3)"/> fluently.
    /// </summary>
    public sealed class SourceMesh
    {
        private Vector3 _translation = Vector3.zero;
        private Quaternion _rotation = Quaternion.identity;
        private Vector3 _scale = Vector3.one;

        private List<MeshVertex> _vertices;
        private int[] _triangles;
        private float _minX;
        private float _length;
        private float _maxRadius;

        internal Mesh Mesh { get; }

        internal List<MeshVertex> Vertices {
            get {
                if (_vertices == null) BuildData();
                return _vertices;
            }
        }

        internal int[] Triangles {
            get {
                if (_vertices == null) BuildData();
                return _triangles;
            }
        }

        internal float MinX {
            get {
                if (_vertices == null) BuildData();
                return _minX;
            }
        }

        /// <summary>
        /// Size of the transformed mesh along X.
        /// </summary>
        internal float Length {
            get {
                if (_vertices == null) BuildData();
                return _length;
            }
        }

        /// <summary>
        /// Largest distance of a vertex from the X axis (the radius of a tube-like mesh).
        /// </summary>
        internal float MaxRadius {
            get {
                if (_vertices == null) BuildData();
                return _maxRadius;
            }
        }

        private SourceMesh(Mesh mesh)
        {
            Mesh = mesh;
        }

        private SourceMesh(SourceMesh other)
        {
            Mesh = other.Mesh;
            _translation = other._translation;
            _rotation = other._rotation;
            _scale = other._scale;
        }

        public static SourceMesh Build(Mesh mesh)
        {
            return new SourceMesh(mesh);
        }

        public SourceMesh Translate(Vector3 translation)
        {
            return new SourceMesh(this) { _translation = translation };
        }

        public SourceMesh Rotate(Quaternion rotation)
        {
            return new SourceMesh(this) { _rotation = rotation };
        }

        public SourceMesh Scale(Vector3 scale)
        {
            return new SourceMesh(this) { _scale = scale };
        }

        public bool SameAs(SourceMesh other)
        {
            return other != null &&
                Mesh == other.Mesh &&
                _translation == other._translation &&
                _rotation == other._rotation &&
                _scale == other._scale;
        }

        private void BuildData()
        {
            // A mirroring scale (odd number of negative axes) flips the faces: invert the winding to compensate.
            bool reversed = _scale.x < 0;
            if (_scale.y < 0) reversed = !reversed;
            if (_scale.z < 0) reversed = !reversed;
            _triangles = reversed ? MeshUtility.GetReversedTriangles(Mesh) : Mesh.triangles;

            Vector3[] sourceVertices = Mesh.vertices;
            Vector3[] sourceNormals = Mesh.normals;

            _vertices = new List<MeshVertex>(sourceVertices.Length);
            float minX = float.MaxValue;
            float maxX = float.MinValue;

            for (int i = 0; i < sourceVertices.Length; i++) {
                Vector3 position = _rotation * sourceVertices[i];
                Vector3 normal = _rotation * sourceNormals[i];

                position = Vector3.Scale(position, _scale) + _translation;
                normal = Vector3.Scale(normal, _scale).normalized;

                _vertices.Add(new MeshVertex(position, normal));

                maxX = Math.Max(maxX, position.x);
                minX = Math.Min(minX, position.x);
                _maxRadius = Math.Max(_maxRadius, new Vector2(position.y, position.z).magnitude);
            }

            _minX = minX;
            _length = Math.Abs(maxX - minX);
        }
    }
}
