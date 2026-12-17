using UnityEngine;
using UnityEngine.AI;

// Step 3: bot follows and attacks the player when in range.
// Requires NavMeshAgent and Health on the bot.
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class BotCombat : MonoBehaviour
{
    public Transform target;
    public float detectionRange = 28f;
    public float attackRange = 16f;
    public float damage = 8f;
    public float shotsPerSecond = 0.8f;
    public float turnSpeed = 7f;

    private NavMeshAgent agent;
    private float nextShotTime;
    private Health targetHealth;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        FindPlayerIfNeeded();
    }

    void Update()
    {
        if (!target) FindPlayerIfNeeded();
        if (!target) return;

        float distance = Vector3.Distance(transform.position, target.position);
        if (distance > detectionRange)
        {
            agent.isStopped = false;
            agent.ResetPath();
            return;
        }

        Vector3 flatDirection = target.position - transform.position;
        flatDirection.y = 0f;

        if (flatDirection.sqrMagnitude > 0.05f)
        {
            Quaternion look = Quaternion.LookRotation(flatDirection.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        if (distance > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
        else
        {
            agent.isStopped = true;
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (Time.time < nextShotTime) return;
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);

        if (!targetHealth) targetHealth = target.GetComponentInParent<Health>();
        if (targetHealth)
            targetHealth.TakeDamage(damage);
    }

    void FindPlayerIfNeeded()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player) target = player.transform;
        if (target) targetHealth = target.GetComponentInParent<Health>();
    }
}
