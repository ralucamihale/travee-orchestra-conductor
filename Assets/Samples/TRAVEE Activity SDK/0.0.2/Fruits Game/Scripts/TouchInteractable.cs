using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Travee.Systems;
using Travee.Systems.HandMotion;

namespace FruitsGame
{
    public enum FruitState
    {
        FRUIT_STATE_IDLE = 0,
        FRUIT_STATE_DISAPPEAR_ANIMATION = 1,
        FRUIT_STATE_HAND_LOCKED = 2,
        FRUIT_STATE_FALL = 3,
        FRUIT_STATE_PLACED = 4,
        FRUIT_STATE_APPROACH_HAND = 5
    }

    public class TouchInteractable : MonoBehaviour
    {
        [SerializeField]
        public Collider InteractableCollider;

        [SerializeField]
        protected float _disappearTotalTime = 1.0f;
        [SerializeField]
        protected Vector3 _destinationScale = new Vector3(0f, 0f, 0f);
        [SerializeField]
        protected Vector3 _destinationRotation = new Vector3(0f, 0f, 0f);

        [SerializeField]
        protected float _movementSpeed = 0.5f;
        [SerializeField]
        protected float _rotationSpeed = 360.0f;

        protected FruitState _currentState;

        protected float _currentDisappearTime;
        protected Vector3 _initialScale;
        protected Quaternion _initialRotation;

        private float _fallAcceleration = 0.5f;
        private float _fallSpeed = 0.0f;
        private Vector3 _fallTargetPosition;

        protected static bool _lockedFruit;

        protected InputData _inputData;

        protected int _fruitId;
        protected BodySide _bodySide;
        protected Transform _basketTransform;
        protected Transform _takenFruitsContainerTransform;
        protected FruitsGatherController _fruitsGatherController;
        protected Transform _handPalmTransform;
        protected Transform _fallTargetTransform;

        protected UnityEvent _onStartVibration;

        // Start is called before the first frame update
        public void Init(InputData inputData, int fruitId, BodySide fruitBodySide,
            Transform basketTransform, Transform takenFruitsContainerTransform,
            FruitsGatherController fruitsGatherController, Transform handPalmTransform,
            Transform fallTargetTransform, UnityAction onStartVibrationAction)
        {
            _inputData = inputData;
            _fruitId = fruitId;
            _bodySide = fruitBodySide;
            _basketTransform = basketTransform;
            _takenFruitsContainerTransform = takenFruitsContainerTransform;
            _fruitsGatherController = fruitsGatherController;
            _handPalmTransform = handPalmTransform;
            _fallTargetTransform = fallTargetTransform;

            _lockedFruit = false;

            _currentState = FruitState.FRUIT_STATE_IDLE;

            _onStartVibration = new UnityEvent();
            if (onStartVibrationAction != null) {
                _onStartVibration.AddListener(onStartVibrationAction);
            }
        }

        void Update()
        {
            if (_currentState == FruitState.FRUIT_STATE_IDLE) {
                return;
            }

            if (_currentState == FruitState.FRUIT_STATE_DISAPPEAR_ANIMATION) {

                _currentDisappearTime += Time.deltaTime;

                float t = _currentDisappearTime / _disappearTotalTime;

                if (t < 1) {
                    transform.rotation = _initialRotation *
                        Quaternion.Euler(
                            _destinationRotation * t * t * t
                        );

                    transform.localScale = Vector3.Lerp(
                        _initialScale,
                        _destinationScale,
                        t  * t * t
                    );
                }

                if (t >= 1) {
                    _lockedFruit = false;

                    OnFruitDelivered();

                    transform.parent = _takenFruitsContainerTransform;
                    gameObject.SetActive(false);
                }

                //if (
            }

            if (_currentState == FruitState.FRUIT_STATE_HAND_LOCKED) {

                if (transform.localPosition.magnitude != 0) {
                    var moveDirection = -transform.localPosition;
                    var moveSize = moveDirection.normalized * _movementSpeed * Time.deltaTime;

                    if (moveSize.magnitude > moveDirection.magnitude) {
                        transform.localPosition = new Vector3(0, 0, 0);
                    }
                
                    if (moveSize.magnitude <= moveDirection.magnitude) {
                        transform.localPosition += moveDirection.normalized * _movementSpeed * Time.deltaTime;
                    }
                }

                if (Quaternion.Angle (transform.localRotation, Quaternion.identity) > 1.0f) {
                    var rotation = Quaternion.RotateTowards(
                        transform.localRotation, Quaternion.identity,
                        _rotationSpeed * Time.deltaTime
                    );

                    transform.localRotation = rotation;
                }

                if (_inputData.GameType != TargetType.GAME_TYPE_BASKET) {
                    return;
                }

                return;
            }

            if (_currentState == FruitState.FRUIT_STATE_FALL) {

                _fallSpeed += Time.deltaTime * _fallAcceleration;
                var fallDirection = Vector3.Normalize(
                    _fallTargetPosition - transform.position
                );
                transform.position += fallDirection * _fallSpeed * Time.deltaTime;

                if (Vector3.Distance(_fallTargetPosition, transform.position) < 0.01f) {
                    transform.position = _fallTargetPosition;

                    _currentState = FruitState.FRUIT_STATE_PLACED;

                    transform.SetParent(_basketTransform, true);

                    OnFruitDelivered();
                }
            }
        }

        protected void OnFruitDelivered()
        {
            RecordFruitEvent("FruitDelivered");

            _fruitsGatherController.OnFruitLoaded();
        }

        protected void RecordFruitEvent(string eventName)
        {
            HandMotionRecordingSystem.RecordEvent(
                eventName,
                new Dictionary<string, object>() {
                    { "FruitId", _fruitId },
                    { "Hand", (int) _bodySide },
                    { "Position", HandMotionRecordingSystem.ToRecordingPosition(transform.position) }
                }
            );
        }

        protected void OnTriggerEnter(Collider other)
        {
            if (_currentState == FruitState.FRUIT_STATE_IDLE && _lockedFruit == false) {

                string correctHandGOName = _bodySide == BodySide.BODY_SIDE_LEFT ?
                        "OVRLeftHandVisual" : "OVRRightHandVisual";
                string parentName = other.gameObject.name.Contains("CapsuleCollider") ?
                    other.transform.parent.parent.parent.name : "";

                if (parentName == correctHandGOName) {

                    _lockedFruit = true;

                    RecordFruitEvent("FruitTouched");

                    if (_inputData.ExerciseType == ExerciseType.EXERCISE_TYPE_TOUCH) {

                        _currentState = FruitState.FRUIT_STATE_DISAPPEAR_ANIMATION;

                        _currentDisappearTime = 0.0f;
                        _initialScale = transform.localScale;
                        _initialRotation = transform.rotation;
                    }

                    if (_inputData.ExerciseType == ExerciseType.EXERCISE_TYPE_TARGET) {

                        _currentState = FruitState.FRUIT_STATE_HAND_LOCKED;

                        transform.SetParent(_handPalmTransform);
                    }

                    //
                    if (_inputData.Haptic == true) {
                        _onStartVibration.Invoke();
                    }
                }
            }

            if (_currentState == FruitState.FRUIT_STATE_HAND_LOCKED) {
                if (_inputData.ExerciseType == ExerciseType.EXERCISE_TYPE_TARGET) {
                    if (_inputData.GameType == TargetType.GAME_TYPE_BASKET) {
                        if (other.gameObject.name == "Basket") {
                            transform.SetParent(null);

                            RecordFruitEvent("FruitReleased");

                            _currentState = FruitState.FRUIT_STATE_FALL;

                            _fallSpeed = _fallAcceleration;

                            Vector2 fallTarget2D = Random.insideUnitCircle * 0.05f
                                * _inputData.BasketScale / 100.0f;
                            _fallTargetPosition = new Vector3(
                                _fallTargetTransform.position.x + fallTarget2D.x,
                                _fallTargetTransform.position.y,
                                _fallTargetTransform.position.z + fallTarget2D.y
                            );

                            _lockedFruit = false;
                        }
                    }

                    if (_inputData.GameType == TargetType.GAME_TYPE_MOUTH) {
                        if (other.gameObject.name == "CenterEyeAnchor") {
                            gameObject.SetActive(false);

                            _currentState = FruitState.FRUIT_STATE_PLACED;

                            _lockedFruit = false;

                            OnFruitDelivered();
                        }
                    }
                }
            }
        }
    }
}
