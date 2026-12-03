using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RoadGame
{
    public class ScoreController : MonoBehaviour
    {
        [SerializeField]
        private Image timeImage;
        [SerializeField]
        private TMP_Text timeText;

        private int _gameDuration;
        private int _score;

        public int Time
        {
            get { return _gameDuration; }
        }

        public int Score
        {
            get { return _score; }
        }

        public void StartGame()
        {
            _score = 0;

            SetScore(0.0f);
        }

        public void SetScore(float percent)
        {
            _score = (int) percent;

            timeImage.fillAmount = percent / 100.0f;
            timeText.text = percent.ToString("0.0") + "%";
        }
    }
}
