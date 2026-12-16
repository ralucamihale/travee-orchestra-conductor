using UnityEngine;
using UnityEngine.UI;
using System;

namespace ExampleGame
{
    public enum PointVisualState
    {
        Pending,
        Touched,
        Completed
    }

    [RequireComponent(typeof(Image))]
    [RequireComponent(typeof(BoxCollider))]
    public class PointUI : MonoBehaviour
    {
        [Header("State Colors")]
        [SerializeField] private Color pendingColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color touchedColor = new Color(1f, 1f, 1f, 1f);
        [SerializeField] private Color completedColor = new Color(1f, 0.84f, 0f, 1f);

        [Header("Permisivitate")]
        [SerializeField] private string handTag = "ConductorHand";

        private Image _circleImage;
        private int _pointIndex;
        private Action<int> _onTouched;

        private void Awake()
        {
            _circleImage = GetComponent<Image>();
            GetComponent<BoxCollider>().isTrigger = true;
        }

        public void Initialize(int index, Action<int> onTouchedCallback)
        {
            _pointIndex = index;
            _onTouched = onTouchedCallback;
            SetVisualState(PointVisualState.Pending);
        }

        public void SetVisualState(PointVisualState state)
        {
            if (_circleImage == null) return;

            switch (state)
            {
                case PointVisualState.Pending:
                    _circleImage.color = pendingColor;
                    break;
                case PointVisualState.Touched:
                    _circleImage.color = touchedColor;
                    break;
                case PointVisualState.Completed:
                    _circleImage.color = completedColor;
                    break;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"[COLIZIUNE] {name} a fost atins de '{other.name}' cu Tag='{other.tag}'");

            if (other.CompareTag(handTag))
            {
                Debug.Log($"[TAG OK] Trimit indexul {_pointIndex} mai departe.");
                _onTouched?.Invoke(_pointIndex);
            }
        }
    }
}