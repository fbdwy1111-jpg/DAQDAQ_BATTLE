using UnityEngine;

// Third-person follow camera with obstacle avoidance and touch-look support.
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
    public float followSmooth = 10f;
    public float lookHeight = 1.4f;

    [Header("Mobile look")]
    public float touchLookSensitivity = 0.16f;
    public float minPitch = -15f;
    public float maxPitch = 65f;
    public bool invertTouchY = false;

    [Header("Camera collision")]
    public bool avoidObstacles = true;
    [Range(0.05f, 0.5f)] public float collisionRadius = 0.22f;
    [Range(0f, 0.5f)] public float collisionPadding = 0.08f;
    public LayerMask collisionLayers = ~0;

    private readonly RaycastHit[] collisionHits = new RaycastHit[8];
    private float yaw;
    private float pitch;
    private float distance;
    private bool orbitInitialized;
    private Transform orbitTarget;

    private void Awake()
    {
        distance = Mathf.Max(0.5f, offset.magnitude);
        InitializeOrbit();
    }

    private void InitializeOrbit()
    {
        if (!target || (orbitInitialized && orbitTarget == target)) return;
        yaw = target.eulerAngles.y;
        Vector3 localOffset = offset;
        pitch = Mathf.Atan2(localOffset.y, Mathf.Max(0.001f, -localOffset.z)) * Mathf.Rad2Deg;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        orbitTarget = target;
        orbitInitialized = true;
    }

    // Call from a right-side touch-look surface. Delta is measured in screen pixels.
    public void AddLookInput(Vector2 screenDelta)
    {
        InitializeOrbit();
        yaw += screenDelta.x * touchLookSensitivity;
        float vertical = invertTouchY ? screenDelta.y : -screenDelta.y;
        pitch = Mathf.Clamp(pitch + vertical * touchLookSensitivity, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (!target) return;
        InitializeOrbit();

        Vector3 focus = target.position + Vector3.up * lookHeight;
        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desired = focus + orbit * (Vector3.back * distance);

        if (avoidObstacles && distance > 0.001f)
        {
            Vector3 toCamera = desired - focus;
            float desiredDistance = toCamera.magnitude;
            Vector3 direction = toCamera / desiredDistance;
            Vector3 castOrigin = focus + Vector3.up * 0.15f;
            int hitCount = Physics.SphereCastNonAlloc(castOrigin, collisionRadius, direction,
                collisionHits, desiredDistance, collisionLayers, QueryTriggerInteraction.Ignore);
            float nearestDistance = desiredDistance;
            bool foundObstacle = false;
            for (int i = 0; i < hitCount; i++)
            {
                Transform hitTransform = collisionHits[i].transform;
                if (!hitTransform || hitTransform == target || hitTransform.IsChildOf(target))
                    continue;
                if (collisionHits[i].distance < nearestDistance)
                {
                    nearestDistance = collisionHits[i].distance;
                    foundObstacle = true;
                }
            }
            if (foundObstacle)
                desired = castOrigin + direction * Mathf.Max(0.35f, nearestDistance - collisionPadding);
        }

        transform.position = Vector3.Lerp(transform.position, desired, followSmooth * Time.deltaTime);
        transform.LookAt(focus);
    }
}
