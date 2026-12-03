using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Travee.Activity;

namespace FruitsGame
{
    public class CylinderController : MonoBehaviour
    {
        [SerializeField]
        protected GameObject _cylinderGO;

        protected InputData _inputData;

        public void Init(InputData inputData)
        {
            _inputData = inputData;

            UpdateCylinderGO();
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;

            UpdateCylinderGO();
        }

        protected void UpdateCylinderGO()
        {
            if (_inputData.ConfigurationType == ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) { 
                if (_inputData.ShowMeasureSpace == true) {
                    _cylinderGO.SetActive(true);
                }

                if (_inputData.ShowMeasureSpace == false) {
                    _cylinderGO.SetActive(false);
                }
            }

            if (_inputData.ConfigurationType != ConfigurationType.CONFIGURATION_TYPE_AUTOMATED) {
                _cylinderGO.SetActive(false);
            }
        }
    }
}
