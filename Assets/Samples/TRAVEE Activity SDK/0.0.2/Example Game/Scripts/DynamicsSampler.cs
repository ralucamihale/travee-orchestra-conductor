using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public struct TransitionPoint
{
    public int SampleOffset;
    public float TimeSeconds;
    public float targetDb;
    public int direction;
}


public class DynamicsSampler
{
    private AudioSource original;
    private AudioSource normalized;

    [Header("Sampling")]
    [SerializeField] private int sampleCount = 1024;
    [SerializeField] private float minRms = 0.00001f;

    private int nrOfTransitions;
    private readonly List<TransitionPoint> transitionPoints = new();

    public DynamicsSampler(AudioSource normal, AudioSource original, int transNr)
    {
        this.normalized = normal;
        this.original = original;
        this.nrOfTransitions = transNr;
    }

    public List<TransitionPoint> GetTransitionPoints()
    {
        return transitionPoints;
    }
    // private void Update()
    // {
    //     if (!initialized)
    //         return;
    //     float playheadSeconds = normalized.time;

    //     while (nextTransitionIndex < transitionPoints.Count &&
    //         transitionPoints[nextTransitionIndex].TimeSeconds <= playheadSeconds)
    //     {
    //         dynamicsController.SetVolumeDb(
    //             transitionPoints[nextTransitionIndex].targetDb);
    //         nextTransitionIndex++;
    //     }
    // }

    private static float GetRMS(float[] samples)
    {
        float sum = 0f;

        foreach (float sample in samples)
            sum += sample * sample;

        return Mathf.Sqrt(sum / samples.Length);
    }
    
    private void AddTransitionPoint(TransitionPoint point)
    {
        transitionPoints.Add(point);

        Debug.Log(
            $"Transition point: offset={point.SampleOffset}, " +
            $"time={point.TimeSeconds:F2}s, " +
            $"targetDb={point.targetDb:F2} dB, " + 
            $"direction={point.direction:D}");
    }

    public List<TransitionPoint> CalculateTransitions()
    {
        float[] originalSamples = new float[sampleCount * original.clip.channels];
        float[] normalSamples = new float[sampleCount * normalized.clip.channels];
        List<TransitionPoint> sampledPoints = new();

        for (int offset = 0; offset + sampleCount <= original.clip.samples; offset += sampleCount)
        {
            if (!original.clip.GetData(originalSamples, offset))
            {
                Debug.LogWarning($"Could not read audio data at sample offset {offset}.");
                continue;
            }

            if (!normalized.clip.GetData(normalSamples, offset))
            {
                Debug.LogWarning($"Could not read audio data at sample offset {offset}.");
                continue;
            }

            float originalRms = GetRMS(originalSamples);
            float normalRms = GetRMS(normalSamples);

            if (originalRms < minRms || normalRms < minRms)
                continue;

            float targetDb = 20f * Mathf.Log10(originalRms / normalRms);
            sampledPoints.Add(new TransitionPoint
            {
                SampleOffset = offset,
                TimeSeconds = (float)offset / original.clip.frequency,
                targetDb = targetDb
            });
        }

        if (sampledPoints.Count == 0)
        {
            Debug.LogWarning("Could not read any audio samples to calculate transitions.");
            return null;
        }

        float[] smoothedSamples = SmoothDbSamples(sampledPoints, 8.0f);
        float[] edges = ComputeSobelGainSizes(smoothedSamples);

        int bucketCount = Mathf.Min(nrOfTransitions, edges.Length);
        for (int bucket = 0; bucket < bucketCount; bucket++)
        {
            int start = bucket * edges.Length / bucketCount;
            int end = (bucket + 1) * edges.Length / bucketCount;
            int strongestIndex = start;

            for (int index = start + 1; index < end; index++)
            {
                if (math.abs(edges[index]) > math.abs(edges[strongestIndex]))
                    strongestIndex = index;
            }
            TransitionPoint strongestPoint = sampledPoints[strongestIndex];
            strongestPoint.direction = Math.Sign(edges[strongestIndex]);
            sampledPoints[strongestIndex] = strongestPoint;
            AddTransitionPoint(strongestPoint);
        }
        return transitionPoints;
    }

    private static float[] SmoothDbSamples(List<TransitionPoint> samples, float sigma)
    {
        float[] smoothed = new float[samples.Count];
     
        int radius = Mathf.CeilToInt(3f * sigma);
        int kernelSize = 2 * radius + 1;
        float[] kernel = new float[kernelSize];
        float weightSum = 0f;

        for (int i = -radius; i <= radius; i++) {
            float weight = Mathf.Exp(-0.5f * (i * i) / (sigma * sigma));
            kernel[i + radius] = weight;
            weightSum += weight;
        }
        for (int i = 0; i < kernelSize; i++) {
            kernel[i] /= weightSum;
        }

        for (int i = 0; i < samples.Count; i++) {
            float smoothedValue = 0f;

            for (int k = -radius; k <= radius; k++) {
                int neighborIndex = i + k;

                if (neighborIndex < 0) neighborIndex = 0;
                if (neighborIndex >= samples.Count) neighborIndex = samples.Count - 1;

                smoothedValue += samples[neighborIndex].targetDb * kernel[k + radius];
            }

            smoothed[i] = (float)smoothedValue;
        }
        return smoothed;
    }

    private static float[] ComputeSobelGainSizes(float[] smoothedDb)
    {
        int n = smoothedDb.Length;
        float[] sobelOutput = new float[n]; 

        if (n < 2) {
            if (n == 1) sobelOutput[0] = 0.0f;
            return sobelOutput;
        }

        sobelOutput[0] = smoothedDb[1] - smoothedDb[0];
        sobelOutput[n - 1] = smoothedDb[n - 1] - smoothedDb[n - 2];

        for (int i = 1; i < n - 1; i++) {
            sobelOutput[i] = (smoothedDb[i + 1] - smoothedDb[i - 1]) * 0.5f;

        }
        return sobelOutput;
    }
}
