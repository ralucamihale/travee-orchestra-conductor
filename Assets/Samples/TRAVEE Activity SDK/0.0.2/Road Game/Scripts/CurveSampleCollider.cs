using UnityEngine;
using Travee.Activity;

namespace RoadGame
{
    public class CurveSampleCollider : MonoBehaviour
    {
        [SerializeField]
        public MeshRenderer InteractableRenderer;

        private RoadCompletionController _roadCompletionController;
        private bool _loaded;
        private BodySide _bodySide;

        public void Init(InputData inputData,
            RoadCompletionController roadCompletionController
        )
        {
            _bodySide = inputData.BodySide;
            _roadCompletionController = roadCompletionController;

            _loaded = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_loaded == true) {
                return;
            }

            string correctHandGOName = _bodySide == BodySide.BODY_SIDE_LEFT ?
                    "OVRLeftHandVisual" : "OVRRightHandVisual";
            string parentName = other.transform.parent.parent.parent.name;

            if (parentName == correctHandGOName) {

                _loaded = true;

                InteractableRenderer.enabled = true;

                _roadCompletionController.OnCurveSampleLoaded(this);
            }
        }
    }
}
