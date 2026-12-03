using SpaceMeasurement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Travee.Activity;
using Travee.Systems;
using Travee.Systems.HandMotion;

namespace FruitsGame
{
    public class FruitsDistributionController : MonoBehaviour
    {
        [SerializeField]
        protected List<GameObject> _fruitPrefabs;
        [SerializeField]
        protected Transform _fruitsContainer;
        [SerializeField]
        protected Transform _basketTransform;
        [SerializeField]
        protected CapsuleCollider _basketCapsuleCollider;
        [SerializeField]
        protected Transform _takenFruitsContainerTransform;
        [SerializeField]
        protected FruitsGatherController _fruitsGatherController;

        [SerializeField]
        protected Transform _leftHandPalmTransform;
        [SerializeField]
        protected Transform _rightHandPalmTransform;

        [SerializeField]
        protected Transform _fallTargetTransform;

        [SerializeField]
        protected Transform _bodyBottomLimit;
        [SerializeField]
        protected Transform _bodyCenter;
        [SerializeField]
        protected Transform _bodyTopLimit;

        [SerializeField]
        protected float _minPatientDistance;

        protected InputData _inputData;
        protected SpaceMeasurementController _spaceMeasurementController;

        protected List<GameObject> _fruitInstances;
        protected int _lastFruitId;

        protected UnityAction _onStartVibration;

        FruitsDistributionController()
        {
            _fruitInstances = new List<GameObject>();
        }


        public void Init(
            InputData inputData,
            SpaceMeasurementController spaceMeasurementController,
            UnityAction onStartVibration
        )
        {
            _inputData = inputData;

            _spaceMeasurementController = spaceMeasurementController;

            _onStartVibration = onStartVibration;
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;
        }

        public void DistributeFruits ()
        {
            for (int i= 0; i < _inputData.NrFructe; i++) {
                DistributeFruit();
            }
        }

        public void DistributeFruit()
        {
            StartCoroutine(DistributeFruitAsync());
        }

        public void DestroyFruitInstances()
        {
            foreach(var fruitInstance in _fruitInstances) {
                Destroy(fruitInstance);
            }

            _fruitInstances.Clear();
        }

        protected IEnumerator DistributeFruitAsync()
        {
            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) { 
                while (_spaceMeasurementController.IsInitialized == false) { 
                    yield return new WaitForEndOfFrame();
                }
            }

            DistributeRandomFruit();
        }

        protected void DistributeRandomFruit()
        {
            var fruitPrefab = GetRandomFruitPrefab();

            BodySide fruitBodySide;

            var generatedSpaceFruitPosition =
                GetRandonFruitPosition(fruitPrefab, out fruitBodySide);
            var fruitPosition = Vector3.zero;
            
            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                fruitPosition = generatedSpaceFruitPosition + _bodyBottomLimit.position;
            }

            // ?
            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_MANUAL) {
                fruitPosition = generatedSpaceFruitPosition + new Vector3(0, _basketTransform.position.y, 0);
            }

            var fruitRotation = Random.rotation;
            var fruitScale = Random.Range(0.8f, 1.2f) * 0.25f;

            var instantiatedFruitGO = GameObject.Instantiate(fruitPrefab);
            instantiatedFruitGO.transform.position = fruitPosition;
            instantiatedFruitGO.transform.rotation = fruitRotation;
            instantiatedFruitGO.transform.localScale = new Vector3(fruitScale, fruitScale, fruitScale);

            instantiatedFruitGO.transform.SetParent(_fruitsContainer, true);

            var handPalmTransform = GetHandPalmTransform();

            int fruitId = ++_lastFruitId;

            instantiatedFruitGO.GetComponent<TouchInteractable>().Init(
                _inputData, fruitId, fruitBodySide, _basketTransform,
                _takenFruitsContainerTransform, _fruitsGatherController,
                handPalmTransform, _fallTargetTransform, _onStartVibration
            );

            _fruitInstances.Add(instantiatedFruitGO);

            HandMotionRecordingSystem.RecordEvent(
                "FruitSpawned",
                new Dictionary<string, object>() {
                    { "FruitId", fruitId },
                    { "Hand", (int) fruitBodySide },
                    { "Position", HandMotionRecordingSystem.ToRecordingPosition(fruitPosition) }
                }
            );
        }

        protected GameObject GetRandomFruitPrefab ()
        {
            int fruitPrefabIndex = Random.Range(0, _fruitPrefabs.Count);

            return _fruitPrefabs[fruitPrefabIndex];
        }

        protected Vector3 GetRandonFruitPosition (
            GameObject fruitPrefab, out BodySide fruitBodySide
        )
        {
            var touchInteractable = fruitPrefab.GetComponent<TouchInteractable>();
            var fruitPrefabBBoxRadius = touchInteractable.InteractableCollider.bounds.extents.magnitude;

            // A crowded space may have no free position: after the attempts, the last position is used.
            const int maxAttempts = 100;
            var fruitPrefabPosition = Vector3.zero;
            fruitBodySide = default;

            for (int attempt = 0; attempt < maxAttempts; attempt++) {

                fruitPrefabPosition = ComputeRandomFruitPosition(out fruitBodySide);

                bool validPosition = true;

                foreach (var instantiatedFruitPrefab in _fruitInstances) {
                    var instantiatedTouchInteractable = instantiatedFruitPrefab.GetComponent<TouchInteractable>();
                    var iFruitPrefabBBoxRadius = instantiatedTouchInteractable.InteractableCollider.bounds.extents.magnitude;

                    var iFruitPrefabPosition = instantiatedFruitPrefab.transform.position;

                    if (Vector3.Distance(fruitPrefabPosition, iFruitPrefabPosition) <
                        fruitPrefabBBoxRadius + iFruitPrefabBBoxRadius) {

                        validPosition = false;
                        break;
                    }
                }

                if (validPosition == true) { 
                    if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                        if (_inputData.ExerciseType == ExerciseType.EXERCISE_TYPE_TARGET) {
                            if (_inputData.GameType == TargetType.GAME_TYPE_BASKET) {

                                if (IsPointInsideCapsule (_basketCapsuleCollider, fruitPrefabPosition)) {
                                    validPosition = false;
                                }
                            }
                        }
                    }
                }

                if (validPosition) {
                    return fruitPrefabPosition;
                }
            }

            Debug.LogWarning($"[FruitsDistributionController] No free position for a fruit after {maxAttempts} attempts; it may overlap another fruit.");

            return fruitPrefabPosition;
        }

        protected bool IsPointInsideCapsule(CapsuleCollider capsule, Vector3 point)
        {
            Vector3 closest = capsule.ClosestPoint(point);

            return Vector3.Distance(closest, point) < 0.0001f;
        }

        protected Vector3 ComputeRandomFruitPosition (out BodySide fruitBodySide)
        {
            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                return ComputeRandomFruitPositionAutomated(out fruitBodySide);
            }

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_MANUAL) {
                return ComputeRandomFruitPositionManual(out fruitBodySide);
            }

            // ...
            throw new System.Exception("Error");
        }

        protected Vector3 ComputeRandomFruitPositionAutomated(out BodySide fruitBodySide)
        {
            fruitBodySide = BodySide.BODY_SIDE_LEFT;

            var headDirection = new Vector3(
                _bodyCenter.forward.x,
                0,
                _bodyCenter.forward.z
            );

            var sample = _spaceMeasurementController.Sample(
                sample => {
                    var direction = new Vector3(
                        sample.Direction.x,
                        0,
                        sample.Direction.y
                    );

                    // TODO: Change this
                    return Vector3.Dot(headDirection, direction) > 0;

                    //if (_inputData.BodySide == BodySide.BODY_SIDE_LEFT) {
                    //    return Vector3.Cross(headDirection, direction).y < 0;
                    //}

                    //if (_inputData.BodySide == BodySide.BODY_SIDE_RIGHT) {
                    //    return Vector3.Cross(headDirection, direction).y > 0;
                    //}

                    //if (_inputData.BodySide == BodySide.BODY_SIDE_BOTH) {
                    //    return true;
                    //}

                    // ??
                    //return false;
                }
            );

            var direction = new Vector3(
                sample.Direction.x,
                0,
                sample.Direction.y
            );

            // TODO: ?
            fruitBodySide = _inputData.BodySide;

            float minDistance = _inputData.MinDistancePlacementPercent * sample.Distance;
            float maxDistance = _inputData.MaxDistancePlacementPercent * sample.Distance;

            float patientDistance = Mathf.Max(
                Random.Range(minDistance, maxDistance),
                _minPatientDistance
            );

            var fruitPosition = Vector3.up * sample.Height +
                new Vector3(sample.Direction.x, 0, sample.Direction.y) *
                patientDistance;

            return fruitPosition;
        }

        protected Vector3 ComputeRandomFruitPositionManual (out BodySide fruitBodySide)
        {
            var depth = Random.Range(
                _inputData.MinDistancePlacement / 100.0f,
                _inputData.MaxDistancePlacement / 100.0f
            );

            var abductionAngle = Random.Range(_inputData.MinAngleAbduction, _inputData.MaxAngleAbduction);

            fruitBodySide = BodySide.BODY_SIDE_LEFT;
            if (_inputData.BodySide == BodySide.BODY_SIDE_LEFT) {
                abductionAngle += 90;
            }

            if (_inputData.BodySide == BodySide.BODY_SIDE_RIGHT) {
                abductionAngle = 90 - abductionAngle;

                fruitBodySide = BodySide.BODY_SIDE_RIGHT;
            }

            if (_inputData.BodySide == BodySide.BODY_SIDE_BOTH) {
                int random = Random.Range(0, 2);

                if (random == 0) {
                    abductionAngle += 90;

                    fruitBodySide = BodySide.BODY_SIDE_LEFT;
                }

                if (random == 1) {
                    abductionAngle = 90 - abductionAngle;

                    fruitBodySide = BodySide.BODY_SIDE_RIGHT;
                }
            }

            var dir = Quaternion.Euler(0, abductionAngle, 0) * new Vector3(1, 0, 0);
            dir = (new Vector3 (dir.x, 0, -dir.z).normalized) * depth;

            var distributionMinHeightDegrees = Mathf.Tan(Mathf.Deg2Rad * (_inputData.MinAngleFlexion - 90));
            var distributionMaxHeightDegrees = Mathf.Tan(Mathf.Deg2Rad * (_inputData.MaxAngleFlexion - 90));

            var distributionMinHeight = 0.5f + distributionMinHeightDegrees * 0.5f;
            var distributionMaxHeight = 0.5f + distributionMaxHeightDegrees * 0.5f;
            var y = Random.Range(distributionMinHeight, distributionMaxHeight);

            return new Vector3(dir.x, y, dir.z);
        }

        protected Transform GetHandPalmTransform()
        {
            if (_inputData.BodySide == BodySide.BODY_SIDE_LEFT) {
                return _leftHandPalmTransform;
            }

            if (_inputData.BodySide == BodySide.BODY_SIDE_RIGHT) { 
                return _rightHandPalmTransform;
            }

            // ?
            return null;
        }
    }
}
