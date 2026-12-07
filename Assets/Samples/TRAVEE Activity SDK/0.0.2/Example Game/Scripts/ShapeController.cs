using System;
using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace ExampleGame
{
    [RequireComponent(typeof(LineRenderer))]
    public class ShapeController : MonoBehaviour
    {
        [Header("Referinte")]
        [SerializeField] private PointUI circlePrefab;

        [Header("Scalare Canvas")]
        [Tooltip("Factor conversie din InputData in pixeli pe Canvas (la scale 0.001: 100px = 10cm).")]
        [SerializeField] private float sizeMultiplier = 1f;

        private LineRenderer _lineRenderer;
        private readonly List<PointUI> _spawnedPoints = new List<PointUI>();

        public IReadOnlyList<PointUI> Points => _spawnedPoints;
        public event Action<int> OnPointTouched;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        public void GenerateShape(InputData inputData)
        {
            Debug.Log($"[SHAPE] NumPoints={inputData.NumPoints}, W={inputData.ShapeWidth}, H={inputData.ShapeHeight}, Mult={sizeMultiplier}");
            ClearShape();

            int numPoints = Mathf.Clamp(inputData.NumPoints, 2, 4);
            float halfWidth = (inputData.ShapeWidth * sizeMultiplier) * 0.5f;
            float halfHeight = (inputData.ShapeHeight * sizeMultiplier) * 0.5f;
            float xMirror = (inputData.BodySide == BodySide.BODY_SIDE_LEFT) ? -1f : 1f;

            Vector2[] normalizedPositions = GetNormalizedPositions(numPoints);

            _lineRenderer.useWorldSpace = false;
            _lineRenderer.loop = true;
            _lineRenderer.positionCount = normalizedPositions.Length;

            for (int i = 0; i < normalizedPositions.Length; i++)
            {
                Vector2 anchoredPos = new Vector2(
                    normalizedPositions[i].x * halfWidth * xMirror,
                    normalizedPositions[i].y * halfHeight
                );

                PointUI point = Instantiate(circlePrefab, transform);
                point.GetComponent<RectTransform>().anchoredPosition = anchoredPos;
                point.name = $"BeatCircle_{i + 1}";
                point.Initialize(i, HandlePointTrigger);

                _spawnedPoints.Add(point);
                _lineRenderer.SetPosition(i, new Vector3(anchoredPos.x, anchoredPos.y, 2f));
            }
        }

        public void SetAllPointsState(PointVisualState state)
        {
            foreach (var point in _spawnedPoints)
            {
                if (point != null) point.SetVisualState(state);
            }
        }

        public void SetPointState(int index, PointVisualState state)
        {
            if (index >= 0 && index < _spawnedPoints.Count)
            {
                _spawnedPoints[index].SetVisualState(state);
            }
        }

        public void ClearShape()
        {
            foreach (var point in _spawnedPoints)
            {
                if (point != null) Destroy(point.gameObject);
            }
            _spawnedPoints.Clear();
            _lineRenderer.positionCount = 0;
        }

        private void HandlePointTrigger(int index)
        {
            OnPointTouched?.Invoke(index);
        }

        private Vector2[] GetNormalizedPositions(int numPoints)
        {
            switch (numPoints)
            {
                case 2:
                    return new Vector2[] { new Vector2(0f, -1f), new Vector2(0f, 1f) };
                case 3:
                    return new Vector2[] { new Vector2(0f, -1f), new Vector2(1f, 0f), new Vector2(0f, 1f) };
                case 4:
                default:
                    return new Vector2[] { new Vector2(0f, -1f), new Vector2(-1f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f) };
            }
        }
    }
}