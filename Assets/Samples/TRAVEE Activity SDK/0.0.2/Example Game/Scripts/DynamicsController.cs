using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class DynamicsController : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string exposedParameter = "MelodyVolume";

    [SerializeField] public float minDb = -10f;
    [SerializeField] public float maxDb = 10f;

    [SerializeField] public float fadeTime = 1f;

    public void SetVolumeDb(float decibels)
    {
        StopAllCoroutines();
        StartCoroutine(FadeToDb(Mathf.Clamp(decibels, minDb, maxDb)));
    }

    private IEnumerator FadeToDb(float targetDb)
    {
        if (!mixer.GetFloat(exposedParameter, out float startDb))
        {
            Debug.LogWarning($"Could not read mixer parameter '{exposedParameter}'.");
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / fadeTime);
            if (!mixer.SetFloat(exposedParameter, Mathf.Lerp(startDb, targetDb, t)))
            {
                Debug.LogWarning($"Could not set mixer parameter '{exposedParameter}'.");
                yield break;
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        mixer.SetFloat(exposedParameter, targetDb);
    }
}