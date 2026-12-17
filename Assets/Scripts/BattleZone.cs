using UnityEngine;

// Prototype shrinking battle zone. Assign a player Transform and a visual ring in the Inspector.
public class BattleZone : MonoBehaviour
{
    public Transform player;
    public Transform zoneVisual;
    public float startRadius = 180f;
    public float endRadius = 18f;
    public float shrinkDelay = 45f;
    public float shrinkDuration = 240f;
    public float damagePerSecond = 5f;
    public float damageTick = 1f;

    float elapsed;
    float tick;
    float CurrentRadius
    {
        get {
            float t = Mathf.Clamp01((elapsed - shrinkDelay) / Mathf.Max(1f, shrinkDuration));
            return Mathf.Lerp(startRadius, endRadius, t);
        }
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        if (zoneVisual) {
            float diameter = CurrentRadius * 2f;
            zoneVisual.localScale = new Vector3(diameter, zoneVisual.localScale.y, diameter);
        }
        if (!player || elapsed < shrinkDelay) return;
        Vector3 a = player.position; a.y = 0;
        Vector3 b = transform.position; b.y = 0;
        if (Vector3.Distance(a, b) > CurrentRadius) {
            tick += Time.deltaTime;
            if (tick >= damageTick) {
                tick = 0;
                Health hp = player.GetComponent<Health>();
                if (hp) hp.TakeDamage(damagePerSecond * damageTick);
            }
        } else tick = 0;
    }
}
