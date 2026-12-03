using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FruitsGame
{
    public class BasketController : MonoBehaviour
    {
        [SerializeField]
        protected Transform _basketTransform;

        private InputData _inputData;

        private Vector3 _initialBasketPosition;
        private Vector3 _initialBasketScale;
        private Vector3 _basketDirection;

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            _initialBasketPosition = _basketTransform.position;
            _initialBasketScale = _basketTransform.localScale;

            _basketDirection = new Vector3(
                _initialBasketPosition.x,
                0f,
                _initialBasketPosition.z
            );
            _basketDirection.Normalize();

            if (_basketDirection == Vector3.zero) {
                _basketDirection = Vector3.forward;
            }

            UpdateBasketData(_inputData);
        }

        public void UpdateBasket(InputData inputData)
        {
            _inputData = inputData;

            UpdateBasketData(_inputData);
        }

        public void StartGame()
        {
            if (_inputData.ExerciseType == ExerciseType.EXERCISE_TYPE_TOUCH) {
                _basketTransform.gameObject.SetActive(false);
            }

            if (_inputData.ExerciseType == ExerciseType.EXERCISE_TYPE_TARGET) { 
                if (_inputData.GameType == TargetType.GAME_TYPE_BASKET) {
                    _basketTransform.gameObject.SetActive(true);
                }

                if (_inputData.GameType != TargetType.GAME_TYPE_BASKET) {
                    _basketTransform.gameObject.SetActive(false);
                }
            }
        }

        protected void UpdateBasketData(InputData inputData)
        {
            SetBasketPosition(inputData);
            SetBasketScale(inputData);
        }

        protected void SetBasketPosition(InputData inputData)
        {
            var basketPosition = new Vector3(
                0.0f,
                _initialBasketPosition.y + (inputData.BasketOffsetY / 100.0f),
                0.0f
            );

            basketPosition += _basketDirection * (inputData.BasketPatientDistance / 100.0f);

            _basketTransform.position = basketPosition;
        }

        protected void SetBasketScale(InputData inputData)
        {
            List<Transform> children = new List<Transform>();

            foreach(Transform child in _basketTransform) {
                if (child.gameObject.name != "Cylinder.001" &&
                    child.gameObject.name != "Basket") {
                    children.Add(child);
                }
            }

            foreach(Transform child in children) {
                child.SetParent(null);
            }

            float basketScale = inputData.BasketScale / 100.0f;
            _basketTransform.localScale = new Vector3(
                _initialBasketScale.x * basketScale,
                _initialBasketScale.y * basketScale,
                _initialBasketScale.z
            );

            foreach(Transform child in children) {
                child.SetParent(_basketTransform, true);
            }
        }
    }
}
