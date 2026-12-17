using UnityEngine;

// Step 6/10: area damage plus optional visual and audio feedback.
public class ExplosionEffect : MonoBehaviour
{
    public float radius = 5f;
    public float damage = 60f;
    public float lifetime = 2f;
    public GameObject visualEffect;

    private bool detonated;

    void Start()
    {
        Detonate();
    }

    public void Detonate()
    {
        if (detonated) return;
        detonated = true;

        if (visualEffect)
        {
            GameObject visual = Instantiate(visualEffect, transform.position, Quaternion.identity);
            Destroy(visual, Mathf.Max(0.1f, lifetime));
        }
        if (BattleAudioManager.Instance) BattleAudioManager.Instance.PlayExplosion();

        Collider[] hits = Physics.OverlapSphere(transform.position, Mathf.Max(0f, radius));
        foreach (Collider hit in hits)
        {
            Health hp = hit.GetComponentInParent<Health>();
            if (hp && hp.CurrentHealth > 0f)
                hp.TakeDamage(Mathf.Max(0f, damage));
        }
        Destroy(gameObject, Mathf.Max(0.1f, lifetime));
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.35f, 0.05f, 0.8f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
