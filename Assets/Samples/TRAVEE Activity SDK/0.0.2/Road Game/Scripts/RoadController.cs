using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace RoadGame
{
    public class RoadController : MonoBehaviour
    {
        [SerializeField]
        private GameObject _curveContainer;

        private InputData _inputData;

        private Vector3 _initialRoadLocalPosition;

        private void Awake()
        {
            var generatedRoadTransform = _curveContainer.transform.GetChild(0);
            _initialRoadLocalPosition = generatedRoadTransform.localPosition;
        }

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            Debug.Log(_inputData.BodySide);

            SetCurveContainer(_inputData);
            SetRoadOffset(_inputData);
            SetRoadSlope(_inputData);
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;

            SetCurveContainer(_inputData);
            SetRoadOffset(_inputData);
            SetRoadSlope(_inputData);
        }

        private void SetCurveContainer(InputData inputData)
        {
            //if (inputData.Orientare == RoadOrientation.ORIENTATION_VERTICAL) {
            if (inputData.BodySide == BodySide.BODY_SIDE_LEFT) {
                _curveContainer.transform.localPosition = new Vector3(-0.05f, 0, 0.0f);
                _curveContainer.transform.eulerAngles = new Vector3(0, -7, 0);
            }

            if (inputData.BodySide == BodySide.BODY_SIDE_RIGHT) {
                _curveContainer.transform.localPosition = new Vector3(0.15f, 0, 0.0f);
                _curveContainer.transform.eulerAngles = new Vector3(0, 25, 0);
            }
            //}

            //if (inputData.Orientare == RoadOrientation.ORIENTATION_HORIZONTAL) {
            //    if (inputData.bodySide == BodySide.BODY_SIDE_LEFT) {
            //        _curveContainer.transform.position = new Vector3(0.1f, 0.6f, -0.4f);
            //        _curveContainer.transform.eulerAngles = new Vector3(90, -30, 0);
            //    }
            //}
        }

        private void SetRoadSlope(InputData inputData)
        {
            foreach (Transform generatedRoadGO in _curveContainer.transform) {
                var rotation = generatedRoadGO.eulerAngles;
                rotation.x = 90 - inputData.RoadSlope;
            
                generatedRoadGO.eulerAngles = rotation;
            }
        }

        private void SetRoadOffset(InputData inputData)
        {
            //var playerDirection = -new Vector3 (_initialRoadPosition.x, 0, _initialRoadPosition.z).normalized;

            var offsetX = inputData.OffsetX / 100.0f;
            var offsetY = inputData.OffsetY / 100.0f;
            var distanceZ = inputData.DistanceZ / 100.0f;

            //var horizontalOffset = Vector3.Cross(playerDirection, Vector3.up) * offsetZ;
            //var verticalOffset = Vector3.up * offsetY;
            //var depthOffset = playerDirection * offsetX;

            var horizontalOffset = Vector3.right * offsetX;
            var verticalOffset = Vector3.up * offsetY;
            var depthDistance = Vector3.forward * distanceZ;

            foreach (Transform generatedRoadTransform in _curveContainer.transform) {
                generatedRoadTransform.localPosition = _initialRoadLocalPosition
                    + horizontalOffset + verticalOffset + depthDistance;
            }
        }
    }
}
