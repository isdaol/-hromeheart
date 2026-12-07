using TMPro;
using UnityEngine;

public sealed class FpsCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField, Min(0.1f)] private float refreshInterval = 0.5f;

    private double sampleStart;
    private int frames;
    private int displayedFps;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void SetMobileFrameRate()
    {
        if (Application.isMobilePlatform)
            Application.targetFrameRate = 60;
    }

    private void OnEnable()
    {
        if (label == null)
        {
            enabled = false;
            return;
        }

        ResetSample();
    }

    private void OnApplicationPause(bool paused)
    {
        if (isActiveAndEnabled && !paused)
            ResetSample();
    }

    private void Update()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        double elapsed = now - sampleStart;
        frames++;
        if (elapsed < refreshInterval)
            return;

        int fps = Mathf.RoundToInt((float)(frames / elapsed));
        if (fps != displayedFps)
        {
            label.SetText("{0:0} FPS", fps);
            displayedFps = fps;
        }

        sampleStart = now;
        frames = 0;
    }

    private void ResetSample()
    {
        sampleStart = Time.realtimeSinceStartupAsDouble;
        frames = 0;
        displayedFps = -1;
        label.SetText("-- FPS");
    }
}
