using UnityEngine;

// Optional: attach to a bot and assign its Health component.
// The bot object is removed when its health reaches zero.
[RequireComponent(typeof(Health))]
public class BotDeath : MonoBehaviour
{
    public float destroyDelay = 2f;
    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        health.onDied.AddListener(Die);
    }

    void Die()
    {
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider c in colliders) c.enabled = false;

        UnityEngine.AI.NavMeshAgent agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent) agent.enabled = false;

        BotCombat combat = GetComponent<BotCombat>();
        if (combat) combat.enabled = false;

        SimpleBot simpleBot = GetComponent<SimpleBot>();
        if (simpleBot) simpleBot.enabled = false;

        Destroy(gameObject, destroyDelay);
    }

    void OnDestroy()
    {
        if (health) health.onDied.RemoveListener(Die);
    }
}
