using UnityEngine;

// Optional pulsing marker for a selected landing zone.
public class LandingZoneMarker : MonoBehaviour
{
    public Transform target;
    public float pulseSpeed = 2f;
    public float minScale = 0.8f;
    public float maxScale = 1.2f;

    void Update()
    {
        if (target == null) return;
        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        float scale = Mathf.Lerp(minScale, maxScale, t);
        target.localScale = Vector3.one * scale;
    }
}