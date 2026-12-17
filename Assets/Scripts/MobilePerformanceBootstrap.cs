using UnityEngine;

// Step 11: mobile-friendly runtime quality and frame-rate configuration.
// Attach once to a bootstrap GameObject in the first gameplay scene.
public class MobilePerformanceBootstrap : MonoBehaviour
{
    public enum GraphicsPreset { Low = 0, Medium = 1, High = 2 }

    [Header("Performance")]
    public GraphicsPreset preset = GraphicsPreset.Medium;
    [Range(30, 120)] public int targetFrameRate = 60;
    public bool enableMultitouch = true;
    public bool preventScreenSleep = true;

    [Header("Optional overrides")]
    public bool overrideShadowDistance = true;
    [Range(0f, 100f)] public float lowShadowDistance = 18f;
    [Range(0f, 150f)] public float mediumShadowDistance = 35f;
    [Range(0f, 250f)] public float highShadowDistance = 65f;

    private void Awake()
    {
        ApplySettings();
    }

    public void ApplySettings()
    {
        int qualityIndex = Mathf.Clamp((int)preset, 0, Mathf.Max(0, QualitySettings.names.Length - 1));
        if (QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(qualityIndex, true);

        Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 120);
        QualitySettings.vSyncCount = 0; // Mobile devices use targetFrameRate instead.
        Input.multiTouchEnabled = enableMultitouch;
        Screen.sleepTimeout = preventScreenSleep ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;

        if (overrideShadowDistance)
        {
            float distance = lowShadowDistance;
            if (preset == GraphicsPreset.Medium) distance = mediumShadowDistance;
            else if (preset == GraphicsPreset.High) distance = highShadowDistance;
            QualitySettings.shadowDistance = Mathf.Max(0f, distance);
        }

        // Keep expensive anti-aliasing conservative on lower presets.
        QualitySettings.antiAliasing = preset == GraphicsPreset.High ? 2 : 0;
    }

    public void SetPreset(int value)
    {
        preset = (GraphicsPreset)Mathf.Clamp(value, 0, 2);
        ApplySettings();
    }

    private void OnValidate()
    {
        targetFrameRate = Mathf.Clamp(targetFrameRate, 30, 120);
        lowShadowDistance = Mathf.Max(0f, lowShadowDistance);
        mediumShadowDistance = Mathf.Max(lowShadowDistance, mediumShadowDistance);
        highShadowDistance = Mathf.Max(mediumShadowDistance, highShadowDistance);
    }
}
