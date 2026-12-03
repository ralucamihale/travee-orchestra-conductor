using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace ExampleGame
{
    public class HomeUseController : GameManagerBase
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

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            // Game logic
            Debug.Log(_inputData.BodySide);
            Debug.Log(_inputData.ExampleInt);
            Debug.Log(_inputData.ExampleBool);
            Debug.Log(_inputData.ExampleList);

            StartIteration();
        }

        public void StartIteration()
        {
            _finishExercisePanelsController.Hide();

            // Game logic
            Debug.Log(_inputData.BodySide);
            Debug.Log(_inputData.ExampleInt);
            Debug.Log(_inputData.ExampleBool);
            Debug.Log(_inputData.ExampleList);

            _timerController.StartTimer();
        }

        public void StopGame()
        {
            OnGameFinished();

            ExitGame();
        }

        public void ExitGame()
        {
            SessionContainerBase.Current?.OnStop();
        }

        protected void OnTimeFinished ()
        {
            OnGameFinished();
        }

        protected void OnGameFinished()
        {
            // Game logic
            // ...

            _finishExercisePanelsController.Show(FinishExercisePanelType.PANEL_TYPE_HOME_USE);

            _timerController.StopTimer();

            _outputDataController.PushGameSession(
                new GameSessionOutputData() {
                    StartTime = _timerController.StartDateTime,
                    FinishTime = _timerController.FinishDateTime.Value,
                    BodySide = _inputData.BodySide.ToString(),
                    ExampleInt = 100 /* Anything relevant to the outcome of the game session. */,
                    ExampleBool = true /* Anything relevant to the outcome of the game session. */,
                    ExampleList = new List<string>() { "Bine", "Foarte bine", "Excelent" } /* Anything relevant to the outcome of the game session. */
                }
            );
        }
    }

}
