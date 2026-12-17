using UnityEngine;

// Step 11: central environment lighting and atmospheric fog controls.
// Assign a Directional Light in the Inspector; all other settings are optional.
public class IslandEnvironmentController : MonoBehaviour
{
    [Header("Lighting")]
    public Light sun;
    public Color sunlightColor = new Color(1f, 0.91f, 0.76f, 1f);
    [Range(0f, 3f)] public float sunlightIntensity = 1.15f;
    public Vector3 sunEulerAngles = new Vector3(48f, -32f, 0f);
    public Color ambientColor = new Color(0.48f, 0.52f, 0.58f, 1f);

    [Header("Atmosphere")]
    public bool enableFog = true;
    public Color fogColor = new Color(0.62f, 0.70f, 0.74f, 1f);
    [Range(0.0001f, 0.03f)] public float fogDensity = 0.0045f;

    [Header("Optional scene references")]
    public Camera gameplayCamera;
    public Color cameraBackground = new Color(0.45f, 0.65f, 0.82f, 1f);

    private void Start()
    {
        ApplyEnvironment();
    }

    public void ApplyEnvironment()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
        RenderSettings.fog = enableFog;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = Mathf.Max(0.0001f, fogDensity);

        if (sun)
        {
            sun.transform.rotation = Quaternion.Euler(sunEulerAngles);
            sun.color = sunlightColor;
            sun.intensity = Mathf.Max(0f, sunlightIntensity);
        }

        if (gameplayCamera)
            gameplayCamera.backgroundColor = cameraBackground;
    }

    private void OnValidate()
    {
        fogDensity = Mathf.Max(0.0001f, fogDensity);
        sunlightIntensity = Mathf.Max(0f, sunlightIntensity);
    }
}
