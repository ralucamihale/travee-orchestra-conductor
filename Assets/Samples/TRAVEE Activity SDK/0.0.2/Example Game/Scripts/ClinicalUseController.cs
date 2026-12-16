using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace ExampleGame
{
    /// <summary>
    /// Data type used for the object assigned with controlling game
    /// behavior in a clinical context.
    /// </summary>
    public class ClinicalUseController : GameManagerBase
    {
        /// <summary>
        /// A GameObject that contains a panel with a game-over message.
        /// </summary>
        [SerializeField]
        private FinishExercisePanelsController _finishExercisePanelsController;

        /// <summary>
        /// Object that contains the input parameter values for the game.
        /// </summary>
        private InputData _inputData;

        [SerializeField] private ShapeController _shapeController;
        [SerializeField] private MovementController _movementController;

        private void OnEnable()
        {
            if (_movementController != null)
                _movementController.OnGameCompleted += OnGameFinished;
        }

        private void OnDisable()
        {
            if (_movementController != null)
                _movementController.OnGameCompleted -= OnGameFinished;
        }

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            // Game logic
            Debug.Log(_inputData.BodySide);
            Debug.Log(_inputData.ExampleBool);
            Debug.Log(_inputData.ExampleList);

            _shapeController.GenerateShape(_inputData);
            _eventsManager.EventName = "onNoGameIsPlaying";
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;
            _shapeController.GenerateShape(_inputData);

            // Game logic
            Debug.Log(_inputData.BodySide);
            Debug.Log(_inputData.ExampleBool);
            Debug.Log(_inputData.ExampleList);
        }

        public void StartGame()
        {
            _finishExercisePanelsController.Hide();
            _shapeController.GenerateShape(_inputData);
            _movementController.StartTracking(_inputData);

            // Game logic
            Debug.Log(_inputData.BodySide);
            Debug.Log(_inputData.ExampleBool);
            Debug.Log(_inputData.ExampleList);

            _timerController.StartTimer();

            _eventsManager.EventName = "onGameIsPlaying";

            _outputDataController.SendNoteInformation(
                "Start sesiune joc."
                + " Body side: " + _inputData.BodySide + "."
                + " ExampleBool: " + _inputData.ExampleBool + "."
                + " ExampleList: " + _inputData.ExampleList + "."
            );
        }

        public void StopGame()
        {
            OnGameFinished();
        }

        protected void OnTimeFinished()
        {
            OnGameFinished();
        }

        private void OnGameFinished()
        {
            // Game logic
            // ...
            _movementController.StopTracking();


            _finishExercisePanelsController.Show(FinishExercisePanelType.PANEL_TYPE_CLINICAL_USE);

            _timerController.StopTimer();

            _eventsManager.EventName = "onNoGameIsPlaying";

            _outputDataController.SendNoteInformation(
                "Stop sesiune joc. "
                + "Timp execuție: " + _timerController.GameDuration.ToString("m' min 's' sec'") + ". "
                + "Cicluri de mișcare completate: " + _movementController.CompletedCycles + "." /* Anything relevant to the outcome of the game session. */
                + "Total puncte atinse: " + _movementController.TotalPointsTouched + "." /* Anything relevant to the outcome of the game session. */
                + "ExampleList: " + (new List<string>() { "Bine", "Foarte bine", "Excelent" }).ToString() + "." /* Anything relevant to the outcome of the game session. */
            );

            _outputDataController.PushGameSession(
                new GameSessionOutputData()
                {
                    StartTime = _timerController.StartDateTime,
                    FinishTime = _timerController.FinishDateTime.Value,
                    BodySide = _inputData.BodySide.ToString(),
                    ExampleBool = true /* Anything relevant to the outcome of the game session. */,
                    ExampleList = new List<string>() { "Bine", "Foarte bine", "Excelent" } /* Anything relevant to the outcome of the game session. */
                }
            );
        }
    }
}
