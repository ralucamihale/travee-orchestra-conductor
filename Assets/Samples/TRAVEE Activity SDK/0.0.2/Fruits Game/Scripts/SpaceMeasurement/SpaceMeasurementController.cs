using SpaceMeasurement;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using Travee.Systems;
using Travee.Systems.PatientFileData;
using Travee.Systems.SpaceMeasurement;

namespace FruitsGame
{
    [Serializable]
    public class MeasuredVolumeTransforms
    {
        public Transform CenterTransform;
        public Transform BottomLimitTransform;
        public Transform TopLimitTransform;

        public Transform CylinderTransform;
    }

    /// <summary>
    /// The measured space of the game, on top of the space measurement of the TRAVEE package
    /// (<see cref="SpaceMeasurementSession"/>): one space per hand, downloaded when the activity starts and
    /// saved by the package. The hand comes from <see cref="InputData.BodySide"/>.
    /// </summary>
    public class SpaceMeasurementController : MonoBehaviour
    {
        [SerializeField]
        protected Transform _leftHandTransform;
        [SerializeField]
        protected Transform _rightHandTransform;
        [SerializeField]
        protected MeasuredVolumeTransforms _measuredVolumeTransforms;

        // Shown on the cylinder: a copy of the space of the active hand.
        [SerializeField]
        protected RenderTexture _renderTexture;

        protected InputData _inputData;

        protected HandTrackersController _leftHandTrackersController;
        protected HandTrackersController _rightHandTrackersController;

        // The fruits are placed in the space of the active hand, each with its own sampler.
        protected readonly Dictionary<SpaceMeasurementHand, SpaceMeasurementDataSampler> _samplers =
            new Dictionary<SpaceMeasurementHand, SpaceMeasurementDataSampler>();

        protected bool _isLoading;
        protected bool _isActive;

        public Transform LeftHandTransform
        {
            get { return _leftHandTransform; }
        }

        public Transform RightHandTransform
        {
            get { return _rightHandTransform; }
        }

        /// <summary>Whether the measured space is still being downloaded.</summary>
        public bool IsPreparation
        {
            get { return _isLoading; }
        }

        /// <summary>Whether the active hand has a measured space, which the game can extend.</summary>
        public bool IsReady
        {
            get {
                var session = SpaceMeasurementSession.Current;

                return _isLoading == false && session != null && session.IsReady && session.HasMeasurement;
            }
        }

        /// <summary>Whether the fruits can be placed in the measured space of the active hand.</summary>
        public bool IsInitialized
        {
            get {
                var session = SpaceMeasurementSession.Current;

                return session != null &&
                    _samplers.TryGetValue(session.ActiveHand, out var sampler) &&
                    sampler.IsInitialized;
            }
        }

        /// <summary>
        /// Waits for the measured space of the hand of <paramref name="inputData"/>. The callback gets
        /// Success when that hand has a measured space. Without access to the space measurement, or when the
        /// hand has no measurement yet, the callback gets an error.
        /// </summary>
        public void Init(
            InputData inputData,
            Action<UnityWebRequest.Result> onResponse
        )
        {
            _inputData = inputData;

            InitHandTrackersControllers();

            _isActive = false;

            var session = SpaceMeasurementSession.Current;

            if (session == null) {
                Debug.LogWarning("[SpaceMeasurementController] The activity has no access to the measured space.");

                onResponse?.Invoke(UnityWebRequest.Result.ProtocolError);

                return;
            }

            _isLoading = true;

            session.OnLoaded(
                (isReady) => {
                    _isLoading = false;

                    UpdateActiveHand();

                    if (IsReady == false) {
                        Debug.LogWarning($"[SpaceMeasurementController] The {session.ActiveHand} hand has no measured space.");

                        onResponse?.Invoke(UnityWebRequest.Result.ProtocolError);

                        return;
                    }

                    onResponse?.Invoke(UnityWebRequest.Result.Success);
                }
            );
        }

        public void UpdateGame(InputData inputData)
        {
            _inputData = inputData;

            if (_isLoading == false) {
                UpdateActiveHand();
            }
        }

        public void StartGame()
        {
            _isActive = true;
        }

        public void StopGame()
        {
            _isActive = false;
        }

        /// <summary>
        /// Saves the measured spaces that changed. The callback is called also on failure; the package tries
        /// again when the activity sends its result.
        /// </summary>
        public void SaveSpaceMeasurementAsync(Action onDone)
        {
            var session = SpaceMeasurementSession.Current;

            if (session == null) {
                onDone?.Invoke();

                return;
            }

            session.SaveIfChanged(onDone);
        }

        public SpaceMeasurementSampleData Sample(
            Predicate<SpaceMeasurementSampleData> predicate
        )
        {
            var session = SpaceMeasurementSession.Current;

            if (session == null || _samplers.TryGetValue(session.ActiveHand, out var sampler) == false) {
                return null;
            }

            return sampler.Sample(predicate);
        }

        protected void InitHandTrackersControllers()
        {
            _leftHandTrackersController = new HandTrackersController();
            _rightHandTrackersController = new HandTrackersController();

            _leftHandTrackersController.Init(_leftHandTransform);
            _rightHandTrackersController.Init(_rightHandTransform);
        }

        // Only LEFT and RIGHT name a hand; with the other body sides the hand stays as it was.
        protected void UpdateActiveHand()
        {
            var session = SpaceMeasurementSession.Current;

            if (session == null || _inputData == null) {
                return;
            }

            if (_inputData.BodySide == BodySide.BODY_SIDE_LEFT) {
                session.SetActiveHand(SpaceMeasurementHand.Left);
            }

            if (_inputData.BodySide == BodySide.BODY_SIDE_RIGHT) {
                session.SetActiveHand(SpaceMeasurementHand.Right);
            }

            ShowActiveSpace();
            InitSampler();
        }

        protected void InitSampler()
        {
            var session = SpaceMeasurementSession.Current;

            if (IsReady == false || _samplers.ContainsKey(session.ActiveHand)) {
                return;
            }

            var sampler = gameObject.AddComponent<SpaceMeasurementDataSampler>();
            _samplers[session.ActiveHand] = sampler;

            sampler.Init(
                new SpaceMeasurementData() {
                    CylinderMinimumRadius = session.CylinderMinimumRadius,
                    CylinderHeight = session.CylinderHeight,
                    HeightMap = session.HeightMap
                },
                null
            );
        }

        protected void ShowActiveSpace()
        {
            var session = SpaceMeasurementSession.Current;

            if (_renderTexture == null || session == null || session.HeightMap == null) {
                return;
            }

            Graphics.Blit(session.HeightMap, _renderTexture);
        }

        protected void Update()
        {
            if (_isActive == false || IsReady == false) {
                return;
            }

            UpdateSpaceData();
        }

        protected void UpdateSpaceData()
        {
            if (_inputData.BodySide == BodySide.BODY_SIDE_LEFT) {
                UpdateSpaceData(_leftHandTrackersController);
            }

            if (_inputData.BodySide == BodySide.BODY_SIDE_RIGHT) {
                UpdateSpaceData(_rightHandTrackersController);
            }
        }

        protected void UpdateSpaceData(HandTrackersController handTrackersController)
        {
            // The package sets the radius and the height of the cylinder from the space of the active hand.
            var measuredVolumeLimits = new MeasuredVolumeLimits() {
                CenterPosition = _measuredVolumeTransforms.CenterTransform.position,
                TopLimitPosition = _measuredVolumeTransforms.TopLimitTransform.position,
                BottomLimitPosition = _measuredVolumeTransforms.BottomLimitTransform.position,

                CylinderPosition = _measuredVolumeTransforms.CylinderTransform.position
            };

            SpaceMeasurementSession.Current.Dig(
                handTrackersController,
                measuredVolumeLimits,
                null,
                (changedPixelsPercentage, trackMarkerData) => {
                    if (changedPixelsPercentage > 0) {
                        ShowActiveSpace();
                    }
                }
            );
        }
    }
}
