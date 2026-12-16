using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;

public class PlaybackManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource original;
    [SerializeField] private AudioSource normalized;

    [SerializeField] DynamicsSampler dynamicsSampler;
    [SerializeField] DynamicsController dynamicsController;

    [SerializeField] private int nrOfTransitions = 5;
    [SerializeField] private int secondsToReact = 5;
    private List<TransitionPoint> transitionPoints;

    private bool initialized;
    private int nextTransitionIndex;
    private int nextWarningIndex;
    private double songStartDspTime;
    private bool playbackStarted;

    private bool transitionReady;
    private bool waitingAtTransition;


    [SerializeField] private UnityEvent<int> onTransitionWarning = new UnityEvent<int>();
    
    void Awake()
    {
        dynamicsSampler = new DynamicsSampler(normalized, original, nrOfTransitions);
        transitionPoints = dynamicsSampler.CalculateTransitions();
        if(transitionPoints.Count > 0) initialized = true;
        else Debug.LogError("No transition points found");
    }

    private void Start()
    {
        StartPlay();
    }

    private void StartPlay()
    {
        nextTransitionIndex = 0;
        nextWarningIndex = 0;

        float delay = Mathf.Max(
            0f,
            secondsToReact - transitionPoints[0].TimeSeconds);

        songStartDspTime = AudioSettings.dspTime + delay;
        normalized.time = 0f;
        normalized.PlayScheduled(songStartDspTime);
        playbackStarted = true;
    }

    public void ContinuePlayback()
    {
        transitionReady = true;

        if (waitingAtTransition)
        {
            waitingAtTransition = false;
            normalized.UnPause();
        }
    }

    private void Update()
    {
        if (!initialized || !playbackStarted)
            return;

        float time = AudioSettings.dspTime < songStartDspTime
                    ? (float)(AudioSettings.dspTime - songStartDspTime)
                    : normalized.time;

        while (nextWarningIndex < transitionPoints.Count &&
            transitionPoints[nextWarningIndex].TimeSeconds - secondsToReact <= time)
        {
            onTransitionWarning.Invoke(transitionPoints[nextWarningIndex].direction);
            nextWarningIndex++;
        }

      while (nextTransitionIndex < transitionPoints.Count &&
       transitionPoints[nextTransitionIndex].TimeSeconds <= time)
        {
            if (!transitionReady)
            {
                waitingAtTransition = true;
                normalized.Pause();
                return;
            }

            transitionReady = false;
            dynamicsController.SetVolumeDb(
                transitionPoints[nextTransitionIndex].targetDb);
            nextTransitionIndex++;
        }
    }

}
