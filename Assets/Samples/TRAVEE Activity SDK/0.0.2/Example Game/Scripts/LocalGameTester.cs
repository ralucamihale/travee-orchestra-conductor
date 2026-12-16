using UnityEngine;
using Travee.Activity;

namespace ExampleGame
{
    public class LocalGameTester : MonoBehaviour
    {
        [Header("Referinte")]
        [SerializeField] private ClinicalUseController clinicalController;

        [Header("Parametri de test")]
        [Range(2, 4)]
        [SerializeField] private int numPoints = 4;
        [SerializeField] private int shapeWidth = 400;
        [SerializeField] private int shapeHeight = 400;
        [SerializeField] private int iterationCount = 3;

        private void Start()
        {
            // Asteptam 0.5s ca sa treaca apelul initial cu 0, 0, 0 din TRAVEE SDK
            Invoke(nameof(TestStart), 0.5f);
        }

        private void TestStart()
        {
            if (clinicalController == null)
            {
                Debug.LogError("LocalGameTester: Nu ai tras ClinicalUseController in Inspector!");
                return;
            }

            InputData testData = new InputData
            {
                NumPoints = numPoints,
                ShapeWidth = shapeWidth,
                ShapeHeight = shapeHeight,
                IterationCount = iterationCount
            };

            clinicalController.Init(testData);
            clinicalController.StartGame();
            Debug.Log($"LocalGameTester: Jocul a pornit local cu {numPoints} puncte ({shapeWidth}x{shapeHeight}).");
        }
    }
}