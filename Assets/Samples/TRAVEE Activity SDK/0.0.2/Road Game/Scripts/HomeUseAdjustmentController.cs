using RoadGame;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoadGame
{
    public class HomeUseAdjustmentController : MonoBehaviour
    {
        protected InputData _inputData;

        //[SerializeField]
        //protected HomeUseParametersPanelController _parametersPanelController;

        [SerializeField]
        protected RoadController _roadController;
        [SerializeField]
        protected RoadCompletionController _roadCompletionController;

        protected string json = "{\r\n    \"inputParameters\": [\r\n        {\r\n            \"name\": \"BodySide\",\r\n            \"text\": \"Side\",\r\n            \"type\": \"list\",\r\n            \"value\": [\r\n                {\r\n                    \"text\": \"Left\",\r\n                    \"value\": \"0\"\r\n                },\r\n                {\r\n                    \"text\": \"Right\",\r\n                    \"value\": \"1\"\r\n                }\r\n            ],\r\n            \"defaultValue\": \"0\",\r\n            \"isImplicit\": true,\r\n            \"observedEvents\": [\r\n                {\r\n                    \"name\": \"enable\",\r\n                    \"activeEventNames\": [\r\n                        \"onNoGameIsPlaying\"\r\n                    ]\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"IterationCount\",\r\n            \"text\": \"Iterations\",\r\n            \"finalText\": \"roads\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"1\",\r\n            \"minValue\": \"1\",\r\n            \"maxValue\": \"50\",\r\n            \"implicite\": true,\r\n            \"homeUseOnly\": true\r\n        },\r\n        {\r\n            \"name\": \"ChangeDirectionPointsCount\",\r\n            \"text\": \"Turns\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"3\",\r\n            \"minValue\": \"0\",\r\n            \"maxValue\": \"10\",\r\n            \"runtimeUpdate\": false,\r\n            \"category\": \"Road\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Întoarceri\",\r\n            \"observedEvents\": [\r\n                {\r\n                    \"name\": \"enable\",\r\n                    \"activeEventNames\": [\r\n                        \"onNoGameIsPlaying\"\r\n                    ]\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"RoadSlope\",\r\n            \"text\": \"Slope\",\r\n            \"finalText\": \"°\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"90\",\r\n            \"minValue\": \"0\",\r\n            \"maxValue\": \"90\",\r\n            \"runtimeUpdate\": true,\r\n            \"category\": \"Road\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Înclinare\"\r\n        },\r\n        {\r\n            \"name\": \"RoadWidth\",\r\n            \"text\": \"Width\",\r\n            \"finalText\": \"cm\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"70\",\r\n            \"minValue\": \"30\",\r\n            \"maxValue\": \"100\",\r\n            \"runtimeUpdate\": false,\r\n            \"category\": \"Size\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Lățime\",\r\n            \"observedEvents\": [\r\n                {\r\n                    \"name\": \"enable\",\r\n                    \"activeEventNames\": [\r\n                        \"onNoGameIsPlaying\"\r\n                    ]\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"RoadHeight\",\r\n            \"text\": \"Height\",\r\n            \"finalText\": \"cm\",   \r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"50\",\r\n            \"minValue\": \"1\",\r\n            \"maxValue\": \"100\",\r\n            \"runtimeUpdate\": false,\r\n            \"category\": \"Size\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Înălțime\",\r\n            \"observedEvents\": [\r\n                {\r\n                    \"name\": \"enable\",\r\n                    \"activeEventNames\": [\r\n                        \"onNoGameIsPlaying\"\r\n                    ]\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"OffsetX\",\r\n            \"text\": \"X\",\r\n            \"finalText\": \"cm\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"0\",\r\n            \"minValue\": \"-100\",\r\n            \"maxValue\": \"100\",\r\n            \"runtimeUpdate\": true,\r\n            \"category\": \"Position\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Orizontal\"\r\n        },\r\n        {\r\n            \"name\": \"OffsetY\",\r\n            \"text\": \"Y\",\r\n            \"finalText\": \"cm\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"0\",\r\n            \"minValue\": \"-100\",\r\n            \"maxValue\": \"100\",\r\n            \"runtimeUpdate\": true,\r\n            \"category\": \"Position\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Vertical\"\r\n        },\r\n        {\r\n            \"name\": \"DistanceZ\",\r\n            \"text\": \"Z\",\r\n            \"finalText\": \"cm\",\r\n            \"type\": \"int\",\r\n            \"defaultValue\": \"30\",\r\n            \"minValue\": \"0\",\r\n            \"maxValue\": \"150\",\r\n            \"runtimeUpdate\": true,\r\n            \"category\": \"Position\",\r\n            \"allowHomeUseAdjustment\": true,\r\n            \"homeUseText\": \"Distanță\"\r\n        }\r\n    ],\r\n    \"outputParameters\": [\r\n        {\r\n            \"name\": \"TimpRezolvare\",\r\n            \"type\": \"int\"\r\n        }\r\n    ],\r\n    \"buttons\" : [\r\n        {\r\n            \"name\": \"startgame\",\r\n            \"text\": \"Start Game\",\r\n            \"type\": \"start\",\r\n            \"observedEvents\": [\r\n                {\r\n                    \"name\": \"show\",\r\n                    \"activeEventNames\": [\r\n                        \"onNoGameIsPlaying\"\r\n                    ]\r\n                }\r\n            ]\r\n        },\r\n        {\r\n            \"name\": \"stopgame\",\r\n            \"text\": \"Stop Game\",\r\n            \"type\": \"stop\",\r\n            \"observedEvents\": [\r\n                {\r\n                    \"name\": \"show\",\r\n                    \"activeEventNames\": [\r\n                        \"onGameIsPlaying\"\r\n                    ]\r\n                }\r\n            ]\r\n        }\r\n    ]\r\n}";

        public void Init(InputData inputData)
        {
            _inputData = inputData;
        }

        public void StartAdjustmentSession(InputData inputData)
        {
            var initialPropertyValues = ObjectToDictionary(_inputData);

            //_parametersPanelController.Init(json, initialPropertyValues);

            _roadController.Init(_inputData);
        }

        public void OnAdjustmentUpdate(string json, bool runtimeUpdate)
        {
            _inputData = JsonUtility.FromJson<InputData>(json);

            if (runtimeUpdate == false) {
                _roadController.Init(_inputData);
                _roadCompletionController.Init(_inputData, null);

                _roadCompletionController.StartGame();
            }

            if (runtimeUpdate == true) {
                _roadController.UpdateGame(_inputData);
                _roadCompletionController.UpdateGame(_inputData);
            }
        }

        public void OnAdjustedParametersSave()
        {
            //TODO
        }

        public static Dictionary<string, string> ObjectToDictionary(object obj)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();

            // Obține toate câmpurile publice
            foreach (var field in obj.GetType().GetFields())
            {
                string name = field.Name;
                object value = field.GetValue(obj);

                if (value is Enum) {
                    dict[name] = ((int)value).ToString();
                }

                if (value is not Enum) {
                    dict[name] = value?.ToString() ?? "null";
                }
            }

            return dict;
        }
    }
}
