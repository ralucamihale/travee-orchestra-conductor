using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;
using float3 = Unity.Mathematics.float3;

namespace RoadGame
{
    public class CurveGenerationController : MonoBehaviour
    {
        [SerializeField]
        private SplineMeshTiling _splineMesh;
        [SerializeField]
        private List<GameObject> _curveCollisionSamples;
        [SerializeField]
        private GameObject _collisionSamplesContainer;

        private List<GameObject> _curveColliderInstances;

        public CurveGenerationController()
        {
            _curveColliderInstances = new List<GameObject>();
        }

        public int GenerateCurve (InputData inputData,
            RoadCompletionController roadCompletionController
        )
        {
            ResetCurve();

            var spline = _splineMesh.Spline;

            // Broken keeps the tangents exactly as given (no automatic re-alignment).
            foreach (var knot in GenerateRandomKnots(inputData)) {
                spline.Add(knot, TangentMode.Broken);
            }

            return GenerateCurveCollisionSamples(inputData, roadCompletionController);
        }

        private void ResetCurve()
        {
            foreach(var curveColliderInstance in _curveColliderInstances) {
                Destroy(curveColliderInstance);
            }

            _curveColliderInstances.Clear();

            _splineMesh.Spline.Clear();
        }

        /// <summary>
        /// Builds the knots of the road: it starts at the bottom left, alternates between high and low
        /// random points and ends on the right side of the play area.
        /// The tangents are the same as in the previous (SplineMesh) version of the game.
        /// </summary>
        private List<BezierKnot> GenerateRandomKnots(
            InputData inputData
        )
        {
            var positions = new List<Vector3>();

            var playAreaWidth = inputData.RoadWidth / 100.0f * 5;
            var playAreaStartX = (5 - playAreaWidth) / 2;

            var playAreaHeight = (0.5f + inputData.RoadHeight / 100.0f * 0.5f) * 5;

            positions.Add(new Vector3(playAreaStartX, 0));

            for (int i = 1; i <= inputData.ChangeDirectionPointsCount; i++) {

                float segmentSize = playAreaWidth / (inputData.ChangeDirectionPointsCount + 2);
                float x = playAreaStartX + i * segmentSize;

                float y = i % 2 == 1 ?
                    Random.Range(playAreaHeight / 2, playAreaHeight) :
                    Random.Range(0, playAreaHeight / 2);

                positions.Add(new Vector3(x, y, 0));
            }

            // The end of the road is high when the last turn goes down, and back on the ground otherwise.
            float endHeight = inputData.ChangeDirectionPointsCount % 2 == 0 ?
                Random.Range(playAreaHeight / 2, playAreaHeight) :
                0;

            positions.Add(new Vector3(playAreaStartX + playAreaWidth, endHeight));

            // When the road ends on the ground, it comes down vertically into its last point.
            bool endsGoingDown = inputData.ChangeDirectionPointsCount % 2 == 1;

            return BuildKnots(positions, endsGoingDown);
        }

        /// <summary>
        /// Length of the horizontal tangent of every inner knot (as in the previous version).
        /// </summary>
        private const float InnerTangentLength = 0.5f;

        /// <summary>
        /// Length of the vertical tangent of the last knot when the road ends on the ground.
        /// </summary>
        private const float EndTangentLength = 0.5f;

        /// <summary>
        /// Creates one knot per position, with the tangents of the previous version:
        /// - the first knot has no tangent;
        /// - inner knots have a horizontal tangent of fixed length;
        /// - the last knot has no tangent, or a vertical one (coming from above) when the road ends going down.
        /// </summary>
        private static List<BezierKnot> BuildKnots(List<Vector3> positions, bool endsGoingDown)
        {
            var knots = new List<BezierKnot>(positions.Count);
            int lastIndex = positions.Count - 1;

            for (int i = 0; i < positions.Count; i++) {
                float3 tangentIn = float3.zero;
                float3 tangentOut = float3.zero;

                if (i > 0 && i < lastIndex) {
                    tangentIn = new float3(-InnerTangentLength, 0, 0);
                    tangentOut = new float3(InnerTangentLength, 0, 0);
                }

                if (i == lastIndex && endsGoingDown) {
                    tangentIn = new float3(0, EndTangentLength, 0);
                    tangentOut = new float3(0, -EndTangentLength, 0);
                }

                knots.Add(new BezierKnot(positions[i], tangentIn, tangentOut));
            }

            return knots;
        }

        private int GenerateCurveCollisionSamples(InputData inputData,
            RoadCompletionController roadCompletionController
        )
        {
            int curveSamplesCount = 0;

            var spline = _splineMesh.Spline;
            float splineLength = spline.GetLength();

            // Samples every 10 cm, plus one exactly on the end of the curve.
            for (float distanceStep = 0; ; distanceStep += 0.1f) {
                distanceStep = Mathf.Min(distanceStep, splineLength);
                bool isLastSample = distanceStep >= splineLength;

                Vector3 samplePosition = SplineUtility.EvaluatePosition(spline, distanceStep / splineLength);

                var curveCollisionSample = _curveCollisionSamples[
                    Random.Range(0, _curveCollisionSamples.Count)
                ];

                var collisionSample = Instantiate(curveCollisionSample);
                collisionSample.transform.parent = _collisionSamplesContainer.transform;
                collisionSample.transform.localPosition = samplePosition;
                collisionSample.transform.localScale = Vector3.one * Random.Range(0.3f, 0.4f);
                collisionSample.transform.localRotation = Random.rotation;

                collisionSample.GetComponent<CurveSampleCollider>().Init(
                    inputData, roadCompletionController
                );

                _curveColliderInstances.Add(collisionSample);

                curveSamplesCount++;

                if (isLastSample) break;
            }

            return curveSamplesCount;
        }
    }
}
