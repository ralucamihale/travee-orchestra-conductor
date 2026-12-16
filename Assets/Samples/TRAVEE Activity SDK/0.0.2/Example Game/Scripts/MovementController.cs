using System;
using System.Collections;
using UnityEngine;

namespace ExampleGame
{
    public class MovementController : MonoBehaviour
    {
        [Header("Referinte")]
        [SerializeField] private ShapeController _shapeController;

        [Header("Permisivitate & Feedback")]
        [Tooltip("Pauza minima intre atingeri pentru a ignora tremorul.")]
        [SerializeField] private float antiTremorCooldown = 0.3f;
        [Tooltip("Cat timp raman punctele aurii dupa completarea unei miscari.")]
        [SerializeField] private float completedFeedbackDuration = 0.8f;

        // Eveniment declansat cand pacientul termina toate iteratiile
        public event Action OnGameCompleted;

        // Metrici inregistrate pentru OutputData
        public int TotalPointsTouched { get; private set; }
        public int CompletedCycles { get; private set; }

        private int _currentTargetIndex = 0;
        private int _targetIterations = 0; // 0 = nelimitat (se opreste doar din timer sau StopGame)
        private float _lastTouchTime = -10f;
        private bool _isPlaying = false;
        private bool _isShowingCompletedFeedback = false;

        private void OnEnable()
        {
            if (_shapeController != null)
                _shapeController.OnPointTouched += HandlePointTouched;
        }

        private void OnDisable()
        {
            if (_shapeController != null)
                _shapeController.OnPointTouched -= HandlePointTouched;
        }

        public void StartTracking(InputData inputData)
        {
            StopAllCoroutines();
            TotalPointsTouched = 0;
            CompletedCycles = 0;
            _currentTargetIndex = 0;
            _targetIterations = inputData.IterationCount;
            _isShowingCompletedFeedback = false;
            _isPlaying = true;

            _shapeController.SetAllPointsState(PointVisualState.Pending);
        }

        public void StopTracking()
        {
            _isPlaying = false;
            StopAllCoroutines();
        }

        private void HandlePointTouched(int touchedIndex)
        {
            Debug.Log($"[MOVEMENT] Primit index={touchedIndex} | isPlaying={_isPlaying} | target={_currentTargetIndex} | feedback={_isShowingCompletedFeedback}");

            if (!_isPlaying || _isShowingCompletedFeedback) return;
            if (touchedIndex != _currentTargetIndex) return;
            if (Time.time - _lastTouchTime < antiTremorCooldown) return;

            _lastTouchTime = Time.time;
            TotalPointsTouched++;

            // Punctul atins devine alb opac
            _shapeController.SetPointState(_currentTargetIndex, PointVisualState.Touched);
            _currentTargetIndex++;

            // Verificam daca toate punctele din forma au fost atinse
            if (_currentTargetIndex >= _shapeController.Points.Count)
            {
                CompletedCycles++;
                StartCoroutine(CompleteCycleRoutine());
            }
        }

        private IEnumerator CompleteCycleRoutine()
        {
            _isShowingCompletedFeedback = true;

            // Toate punctele devin aurii
            _shapeController.SetAllPointsState(PointVisualState.Completed);

            yield return new WaitForSeconds(completedFeedbackDuration);

            // Verificam conditia de finalizare a jocului (daca exista IterationCount > 0)
            if (_targetIterations > 0 && CompletedCycles >= _targetIterations)
            {
                _isPlaying = false;
                OnGameCompleted?.Invoke();
                yield break;
            }

            // Resetam pentru urmatorul ciclu
            _currentTargetIndex = 0;
            _shapeController.SetAllPointsState(PointVisualState.Pending);
            _isShowingCompletedFeedback = false;
        }
    }
}