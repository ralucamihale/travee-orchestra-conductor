using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RoadGame
{
    public class RoadGameContainer : MonoBehaviour
    {
        [SerializeField]
        public float PlayAreaWidth;
        [SerializeField]
        public float PlayAreaHeight;

        [SerializeField]
        public List<AudioClip> LeavesTouchSounds;

        private static RoadGameContainer _instance;

        public static RoadGameContainer Instance
        {
            get {
                return _instance;
            }
        }

        private void Awake()
        {
            _instance = this;
        }
    }
}
