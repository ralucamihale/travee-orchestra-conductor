using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace RoadGame
{
    public class HomeUseController : GameManagerBase
    {
        protected InputData _inputData;

        [SerializeField]
        protected RoadController _roadController;
        [SerializeField]
        protected RoadCompletionController _roadCompletionController;
        [SerializeField]
        protected ScoreController _scoreController;
        [SerializeField]
        protected HomeUseAdjustmentController _homeUseAdjustmentController;
        [SerializeField]
        private FinishExercisePanelsController _finishExercisePanelsController;

        //public void Init(HomeUseInputData homeUseInputData)
        public void Init(InputData inputData)
        {
            _inputData = inputData;

            _roadController.Init(_inputData);
            _roadCompletionController.Init(_inputData, OnWholeRoadCompleted);

            StartGame();

            _homeUseAdjustmentController.Init(_inputData);
        }

        public void StopGame()
        {
            OnGameFinished();

            ExitGame();
        }

        public void ExitGame()
        {
            SessionContainer.OnStop();
        }

        public void StartIteration()
        {
            _finishExercisePanelsController.Hide(FinishExercisePanelType.PANEL_TYPE_HOME_USE);

            _roadCompletionController.StartGame();

            _scoreController.StartGame();
            _timerController.StartTimer();
        }

        public void StartAdjustmentSession(InputData inputData)
        {
            _homeUseAdjustmentController.StartAdjustmentSession(inputData);
        }

        public void OnAdjustmentUpdate(string json, bool runtimeUpdate)
        {
            _homeUseAdjustmentController.OnAdjustmentUpdate(json, runtimeUpdate);
        }

        public void FinishAdjustmentSession()
        {

        }

        protected void StartGame()
        {
            StartIteration();
        }

        protected void OnWholeRoadCompleted()
        {
            SessionContainer.OnIterationCompleted();

            _finishExercisePanelsController.Show(FinishExercisePanelType.PANEL_TYPE_HOME_USE);

            OnGameFinished();
        }

        protected void OnGameFinished()
        {
            _timerController.StopTimer();

            _outputDataController.PushGameSession(
                new GameSessionOutputData() {
                    StartTime = _timerController.StartDateTime,
                    FinishTime = _timerController.FinishDateTime.Value,
                    BodySide = _inputData.BodySide.ToString(),
                    ChangeDirectionPointsCount = _inputData.ChangeDirectionPointsCount,
                    RoadWidth = _inputData.RoadWidth,
                    RoadHeight = _inputData.RoadHeight,
                    RoadCompletionPercentage = _scoreController.Score
                }
            );
        }

        private SessionContainer SessionContainer
        {
            get {
                return GameObject.Find("SessionContainer").GetComponent<SessionContainer>();
            }
        }
    }
}
