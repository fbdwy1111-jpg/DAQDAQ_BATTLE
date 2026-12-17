using UnityEngine;

// Prototype aircraft flyover and player drop sequence.
// Assign player, startPoint, endPoint and parachute in the Inspector.
public class AircraftDropSequence : MonoBehaviour
{
    public Transform player;
    public ParachuteLanding parachute;
    public Transform startPoint;
    public Transform endPoint;
    public float flightSpeed = 35f;
    public KeyCode dropKey = KeyCode.Space;
    public bool allowAutoDrop = false;
    public float autoDropDelay = 8f;

    private bool flying;
    private bool dropped;
    private float elapsed;

    void Start()
    {
        if (startPoint != null) transform.position = startPoint.position;
        flying = true;
    }

    void Update()
    {
        if (!flying) return;
        elapsed += Time.deltaTime;

        if (endPoint != null)
            transform.position = Vector3.MoveTowards(
                transform.position, endPoint.position, flightSpeed * Time.deltaTime);

        if (!dropped && (Input.GetKeyDown(dropKey) ||
            (allowAutoDrop && elapsed >= autoDropDelay)))
            DropPlayer();

        if (endPoint != null &&
            Vector3.Distance(transform.position, endPoint.position) < 0.5f)
            flying = false;
    }

    public void DropPlayer()
    {
        if (dropped || player == null) return;
        dropped = true;
        player.position = transform.position + transform.forward * 3f + Vector3.down * 2f;
        if (parachute != null) parachute.enabled = true;
    }
}