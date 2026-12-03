using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;
using UnityEngine.Events;
using Travee.Systems;
using Travee.Systems.HandMotion;
using Travee.Translation;

namespace FruitsGame
{
    public class HomeUseController : GameManagerBase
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

        protected InputData _inputData;

        protected const string _spaceMeasurementLoadId = "SPACE_MEASUREMENT_LOAD";
        protected const string _spaceMeasurementSaveId = "SPACE_MEASUREMENT_SAVE";
        protected const string _handMotionSaveId = "HAND_MOTION_SAVE";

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
            // TODO: ?
            if (_inputData != null) {
                return;
            }

            _inputData = inputData;

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                LoadSpaceMeasurement();
            }

            _fruitsController.Init(
                _inputData,
                _spaceMeasurementController,
                OnAllFruitsGathered,
                null
            );
            _basketController.Init(_inputData);
            _timeController.Init(_inputData, OnTimeFinished);
            _scoreController.Init();

            _cylinderController.Init(_inputData);

            StartIteration();
        }

        public void StartIteration()
        {
            _finishExercisePanelsController.Hide(FinishExercisePanelType.PANEL_TYPE_HOME_USE);

            StartHandMotionRecording();

            _basketController.StartGame();
            _fruitsController.StartGame();

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                _spaceMeasurementController.StartGame();
            }

            _scoreController.StartGame();
            _timeController.StartTime();
            _timerController.StartTimer();
        }

        public void StopGame()
        {
            _timeController.StopTime();

            OnGameFinished("Stopped", () => {
                ExitGame();
            });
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
                }
            );
        }

        public void ExitGame()
        {
            StartCoroutine(ExitGameAsync());
        }

        protected IEnumerator ExitGameAsync()
        {
            var handMotionRecordingSystem = HandMotionRecordingSystem.Current;

            if (handMotionRecordingSystem != null) {
                yield return new WaitWhile(() => handMotionRecordingSystem.IsSaving);
            }

            SessionContainer.OnStop();
        }

        protected void OnAllFruitsGathered()
        {
            SessionContainer.OnIterationCompleted();

            _timeController.StopTime();

            OnGameFinished("AllFruitsGathered");
        }

        protected void OnTimeFinished ()
        {
            OnGameFinished("TimeFinished");
        }

        protected void OnGameFinished(string finishReason, UnityAction onSpaceMeasurementSaved = null)
        {
            _timerController.StopTimer();

            SaveHandMotionRecording(finishReason);

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_MANUAL) {
                FinishGame();
            }

            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                _spaceMeasurementController.StopGame();

                var reason = TranslationSystem.CreateTranslatableText(
                    new List<TranslatableText.TextLanguageOption>() {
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

                        onSpaceMeasurementSaved?.Invoke();
                    }
                );
            }
        }

        protected void FinishGame()
        {
            _finishExercisePanelsController.Show(FinishExercisePanelType.PANEL_TYPE_HOME_USE);

            _outputDataController.PushGameSession(
                new GameSessionOutputData() {
                    StartTime = _timerController.StartDateTime,
                    FinishTime = _timerController.FinishDateTime.Value,
                    BodySide = _inputData.BodySide.ToString(),
                    LoadedFruitCount = _fruitsController.LoadedFruitCount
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
