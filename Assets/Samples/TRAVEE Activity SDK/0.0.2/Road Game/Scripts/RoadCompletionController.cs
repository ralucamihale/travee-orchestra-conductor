using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoadGame
{
    public enum RoadCompletionState
    {
        Unfinished = 0,
        Completed = 1
    }

    public delegate void OnWholeRoadCompleted();

    public class RoadCompletionController : MonoBehaviour
    {
        [SerializeField]
        private CurveGenerationController _curveGenerationController;
        [SerializeField]
        private ScoreController _scoreController;
        [SerializeField]
        private GameObject _roadGO;

        private InputData _inputData;

        private int _curveSamplesCount;
        private int _loadedCurveSamplesCount;

        private RoadCompletionState _roadCompletionState;

        protected OnWholeRoadCompleted _onWholeRoadCompleted;

        public void Init(InputData inputData, OnWholeRoadCompleted onWholeRoadCompleted)
        {
            _inputData = inputData;

            _onWholeRoadCompleted = onWholeRoadCompleted;
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;
        }

        public void StartGame()
        {
            _loadedCurveSamplesCount = 0;
            _roadCompletionState = RoadCompletionState.Unfinished;

            _roadGO.SetActive(true);

            _curveSamplesCount = _curveGenerationController.GenerateCurve(_inputData, this);
        }

        public void OnCurveSampleLoaded(CurveSampleCollider curveSampleCollider)
        {
            _loadedCurveSamplesCount++;

            float score = 100.0f * (float)_loadedCurveSamplesCount / _curveSamplesCount;

            float score2 = Mathf.Min(100.0f, score * 1.03f);

            _scoreController.SetScore(score2);

            //if (_leavesTouchAudioSource.isPlaying == false) {
            //    var audioClip = RoadGameContainer.Instance.LeavesTouchSounds[
            //        Random.Range(0, RoadGameContainer.Instance.LeavesTouchSounds.Count)
            //    ];

            //    _leavesTouchAudioSource.clip = audioClip;
            //    _leavesTouchAudioSource.Play();
            //}

            if (_roadCompletionState == RoadCompletionState.Completed) {
                return;
            }

            if (score2 == 100.0f) {
                _roadCompletionState = RoadCompletionState.Completed;

                _onWholeRoadCompleted();
            }
        }
    }
}
