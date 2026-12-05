using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [Header("Shock Shake Settings")]
    public float defaultDuration = 0.25f;
    public float defaultMagnitude = 0.25f;
    public float shakeFrequency = 35f;

    private Coroutine shakeCoroutine;

    public void TriggerShockShake(float duration = -1f, float magnitude = -1f)
    {
        float activeDuration = duration > 0f ? duration : defaultDuration;
        float activeMagnitude = magnitude > 0f ? magnitude : defaultMagnitude;

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(ShakeRoutine(activeDuration, activeMagnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float decay = 1f - Mathf.Clamp01(elapsed / duration);

            float x = (Mathf.PerlinNoise(Time.time * shakeFrequency, 0f) * 2f - 1f) * magnitude * decay;
            float y = (Mathf.PerlinNoise(0f, Time.time * shakeFrequency) * 2f - 1f) * magnitude * decay;

            transform.localPosition = new Vector3(x, y, transform.localPosition.z);
            yield return null;
        }

        transform.localPosition = new Vector3(0f, 0f, transform.localPosition.z);
        shakeCoroutine = null;
    }
}