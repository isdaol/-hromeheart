using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class LastHeartFeedback : MonoBehaviour
{
    [Min(0f)] [SerializeField] private float hitStopDuration = 0.05f;
    [Min(0f)] [SerializeField] private float shakeDuration = 0.18f;
    [Min(0f)] [SerializeField] private float shakeDistance = 0.16f;
    [Min(0f)] [SerializeField] private float shakeFrequency = 10f;

    private static LastHeartFeedback instance;
    private Camera shakeCamera;
    private Vector3 shakeOffset;
    private double startedAt;
    private float? previousTimeScale;

    private void OnEnable() => instance = this;

    private void OnDisable()
    {
        Finish();
        if (instance == this)
            instance = null;
    }

    public static void Play()
    {
        if (instance == null || Time.timeScale <= 0f)
            return;

        instance.RemoveShakeOffset();
        instance.startedAt = Time.realtimeSinceStartupAsDouble;
        instance.shakeCamera = Camera.main;
        if (instance.shakeCamera == null)
            instance.shakeCamera = FindAnyObjectByType<Camera>();

        if (instance.hitStopDuration > 0f)
        {
            instance.previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
        }
    }

    public static void Cancel()
    {
        if (instance != null)
            instance.Finish();
    }

    private void Update()
    {
        // Remove the last offset before CameraFollow computes its new position.
        RemoveShakeOffset();
        if (Time.realtimeSinceStartupAsDouble - startedAt >= hitStopDuration)
            RestoreTime();
    }

    private void LateUpdate()
    {
        if (shakeCamera == null)
            return;

        float elapsed = (float)(Time.realtimeSinceStartupAsDouble - startedAt);
        if (elapsed >= shakeDuration)
        {
            shakeCamera = null;
            return;
        }

        float phase = elapsed * shakeFrequency * (2f * Mathf.PI);
        float strength = shakeDistance * (1f - elapsed / shakeDuration);
        shakeOffset = new Vector3(Mathf.Cos(phase), 0.6f * Mathf.Sin(phase * 1.35f), 0f) * strength;
        shakeCamera.transform.position += shakeOffset;
    }

    private void Finish()
    {
        RemoveShakeOffset();
        shakeCamera = null;
        RestoreTime();
    }

    private void RemoveShakeOffset()
    {
        if (shakeCamera != null)
            shakeCamera.transform.position -= shakeOffset;

        shakeOffset = Vector3.zero;
    }

    private void RestoreTime()
    {
        if (previousTimeScale.HasValue && Time.timeScale == 0f)
            Time.timeScale = previousTimeScale.Value;

        previousTimeScale = null;
    }
}
