using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Travee.Activity;
using Travee.Systems;
using Travee.Systems.HandMotion;
using Travee.Translation;

namespace FruitsGame
{
    public class ClinicalUseController : GameManagerBase
    {
        [SerializeField]
        protected FruitsController _fruitsController;
        [SerializeField]
        protected BasketController _basketController;
        [SerializeField]
        protected TimerController _timeController;
        [SerializeField]
        protected ScoreController _scoreController;
        [SerializeField]
        protected SpaceMeasurementController _spaceMeasurementController;
        [SerializeField]
        protected CylinderController _cylinderController;
        [SerializeField]
        protected FinishExercisePanelsController _finishExercisePanelsController;

        protected const string _spaceMeasurementLoadId = "SPACE_MEASUREMENT_LOAD";
        protected const string _spaceMeasurementSaveId = "SPACE_MEASUREMENT_SAVE";
        protected const string _handMotionSaveId = "HAND_MOTION_SAVE";

        protected InputData _inputData;

        protected ConfigurationType _lastConfigurationType;

        // The measured space state last sent in the events; null until the space is loaded.
        protected bool? _isMeasuredSpaceAvailable;

        public bool Pause
        {
            get { return _timeController.Pause; }
            set {
                _timeController.Pause = value;
            }
        }

        public int Score
        {
            get { return _scoreController.Score; }
        }

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            _lastConfigurationType = _inputData.ConfigurationType;

            _eventsManager.EventName = "onNoGameIsPlaying";

            LoadSpaceMeasurement();

            _fruitsController.Init(
                _inputData,
                _spaceMeasurementController,
                OnAllFruitsGathered,
                OnStartVibration
            );
            _basketController.Init(_inputData);
            _timeController.Init(_inputData, OnTimeFinished);
            _scoreController.Init();

            _cylinderController.Init(_inputData);
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;

            // The hand may have changed: the events follow the measured space of the active hand.
            _spaceMeasurementController.UpdateGame(_inputData);

            if (_spaceMeasurementController.IsPreparation == false) {
                OnMeasuredSpaceAvailable(_spaceMeasurementController.IsReady);
            }

            _fruitsController.UpdateGame(_inputData);
            _basketController.UpdateBasket(_inputData);

            _timeController.UpdateTime(_inputData);

            _cylinderController.UpdateGame(_inputData);

            HandMotionRecordingSystem.RecordEvent("InputUpdated", _inputData);
        }

        protected void LoadSpaceMeasurement()
        {
            var reason = TranslationSystem.CreateTranslatableText(
                new List<TranslatableText.TextLanguageOption> () { 
                    new TranslatableText.TextLanguageOption() {
                        language = Language.English,
                        value = "The space measurement is loaded..."
                    },
                    new TranslatableText.TextLanguageOption() {
                        language = Language.Romanian,
                        value = "Spațiul măsurat este descărcat..."
                    }
                }
            );

            LockUI(_spaceMeasurementLoadId, reason);

            _spaceMeasurementController.Init(_inputData,
                (response) => {
                    UnlockUI(_spaceMeasurementLoadId);

                    OnMeasuredSpaceAvailable(response == UnityWebRequest.Result.Success);
                }
            );
        }

        // Each change of the events is sent to the launcher at once, so they change only when the state changes,
        // and the new event is added before the old one is removed: the launcher never gets a list without one.
        protected void OnMeasuredSpaceAvailable(bool isAvailable)
        {
            if (_isMeasuredSpaceAvailable == isAvailable) {
                return;
            }

            _isMeasuredSpaceAvailable = isAvailable;

            if (isAvailable == true) {
                _eventsManager.PushEvent("onMeasuredSpaceAvailable");
                _eventsManager.RemoveEvent("onNoMeasuredSpaceAvailable");
            }

            if (isAvailable == false) {
                _eventsManager.PushEvent("onNoMeasuredSpaceAvailable");
                _eventsManager.RemoveEvent("onMeasuredSpaceAvailable");
            }
        }

        public void StartGame()
        {
            _finishExercisePanelsController.Hide(FinishExercisePanelType.PANEL_TYPE_CLINICAL_USE);

            StartHandMotionRecording();

            _basketController.StartGame();
            _fruitsController.StartGame();

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                _spaceMeasurementController.StartGame();
            }

            _scoreController.StartGame();
            _timeController.StartTime();
            _timerController.StartTimer();

            _eventsManager.RemoveEvent("onNoGameIsPlaying");
            _eventsManager.RemoveEvent("onGameIsPlaying");
            _eventsManager.PushEvent("onGameIsPlaying");

            _outputDataController.SendNoteInformation(
                "Start sesiune joc."
                + " Număr total fructe: " + _inputData.NrTotalFructe + "."
                + " Număr fructe vizibile: " + _inputData.NrFructe + "."
                + " Tip joc: " + _inputData.GameType.ToString() + "."
            );
        }

        public void StopGame()
        {
            _timeController.StopTime();

            OnGameFinished("Stopped");
        }

        protected void OnAllFruitsGathered()
        {
            _timeController.StopTime();

            OnGameFinished("AllFruitsGathered");
        }

        protected void OnTimeFinished ()
        {
            OnGameFinished("TimeFinished");
        }

        protected void StartHandMotionRecording()
        {
            var handMotionRecordingSystem = HandMotionRecordingSystem.Current;

            if (handMotionRecordingSystem == null) {
                return;
            }

            handMotionRecordingSystem.StartRecording(
                _spaceMeasurementController.LeftHandTransform,
                _spaceMeasurementController.RightHandTransform
            );

            handMotionRecordingSystem.AddEvent("ActivityStarted", _inputData);
        }

        protected void SaveHandMotionRecording(string reason)
        {
            var handMotionRecordingSystem = HandMotionRecordingSystem.Current;

            if (handMotionRecordingSystem == null ||
                handMotionRecordingSystem.IsRecording == false) {
                return;
            }

            handMotionRecordingSystem.AddEvent(
                "ActivityStopped",
                new Dictionary<string, object>() {
                    { "Reason", reason },
                    { "LoadedFruitCount", _fruitsController.LoadedFruitCount }
                }
            );

            var lockReason = TranslationSystem.CreateTranslatableText(
                new List<TranslatableText.TextLanguageOption> () {
                    new TranslatableText.TextLanguageOption() {
                        language = Language.English,
                        value = "The hand motion is saved..."
                    },
                    new TranslatableText.TextLanguageOption() {
                        language = Language.Romanian,
                        value = "Mișcarea mâinilor este salvată..."
                    }
                }
            );

            LockUI(_handMotionSaveId, lockReason);

            handMotionRecordingSystem.StopRecording(
                (result) => {
                    UnlockUI(_handMotionSaveId);
                }
            );
        }

        private void OnGameFinished(string finishReason)
        {
            _timerController.StopTimer();

            SaveHandMotionRecording(finishReason);

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_MANUAL) {
                FinishGame();
            }

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                _spaceMeasurementController.StopGame();

                var reason = TranslationSystem.CreateTranslatableText(
                    new List<TranslatableText.TextLanguageOption> () { 
                        new TranslatableText.TextLanguageOption() {
                            language = Language.English,
                            value = "The space measurement is saved..."
                        },
                        new TranslatableText.TextLanguageOption() {
                            language = Language.Romanian,
                            value = "Spațiul măsurat este salvat..."
                        }
                    }
                );

                LockUI(_spaceMeasurementSaveId, reason);

                _spaceMeasurementController.SaveSpaceMeasurementAsync(
                    () => {
                        UnlockUI(_spaceMeasurementSaveId);

                        FinishGame();
                    }
                );
            }
        }

        protected void FinishGame()
        {
            _finishExercisePanelsController.Show(FinishExercisePanelType.PANEL_TYPE_CLINICAL_USE);

            _eventsManager.RemoveEvent("onGameIsPlaying");
            _eventsManager.RemoveEvent("onNoGameIsPlaying");
            _eventsManager.PushEvent("onNoGameIsPlaying");

            _outputDataController.SendNoteInformation(
                "Stop sesiune joc. "
                + "Timp execuție: " + _timerController.GameDuration.ToString("m' min 's' sec'") + ". "
                + "Număr fructe culese: " + _fruitsController.LoadedFruitCount + "."
            );

            _outputDataController.PushGameSession(
                new GameSessionOutputData() {
                    StartTime = _timerController.StartDateTime,
                    FinishTime = _timerController.FinishDateTime.Value,
                    BodySide = _inputData.BodySide.ToString(),
                    LoadedFruitCount = _fruitsController.LoadedFruitCount
                }
            );
        }

        protected void OnStartVibration()
        {
            SendHDCMessage("START_VIBRATION");
        }
    }
}
