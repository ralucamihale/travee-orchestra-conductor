using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace RoadGame
{
    public class ClinicalUseController : GameManagerBase
    {
        [SerializeField]
        private ScoreController _scoreController;
        [SerializeField]
        private AudioSource _leavesTouchAudioSource;
        [SerializeField]
        private RoadController _roadController;
        [SerializeField]
        private RoadCompletionController _roadCompletionController;
        [SerializeField]
        private FinishExercisePanelsController _finishExercisePanelsController;

        private InputData _inputData;

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            _roadController.Init(_inputData);
            _roadCompletionController.Init(_inputData, OnWholeRoadCompleted);

            _eventsManager.EventName = "onNoGameIsPlaying";
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;

            _roadController.UpdateGame(_inputData);
            _roadCompletionController.UpdateGame(_inputData);
        }

        public void StartGame()
        {
            _finishExercisePanelsController.Hide(FinishExercisePanelType.PANEL_TYPE_CLINICAL_USE);

            _roadCompletionController.StartGame();

            _scoreController.StartGame();
            _timerController.StartTimer();

            _eventsManager.EventName = "onGameIsPlaying";

            _outputDataController.SendNoteInformation(
                "Start sesiune joc."
                + " Număr puncte: " + _inputData.ChangeDirectionPointsCount + "."
                + " Lățime curbă: " + _inputData.RoadWidth + " cm."
                + " Înălțime curbă: " + _inputData.RoadHeight + " cm."
            );
        }

        public void StopGame()
        {
            OnGameFinished();
        }

        public void OnWholeRoadCompleted()
        {
            OnGameFinished();
        }

        private void OnGameFinished()
        {
            _finishExercisePanelsController.Show(FinishExercisePanelType.PANEL_TYPE_CLINICAL_USE);

            _timerController.StopTimer();

            _eventsManager.EventName = "onNoGameIsPlaying";

            _outputDataController.SendNoteInformation(
                "Stop sesiune joc. "
                + "Timp execuție: " + _timerController.GameDuration.ToString("m' min 's' sec'") + ". "
                + "Procent completare curbă: " + _scoreController.Score + "%."
            );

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
    }
}
