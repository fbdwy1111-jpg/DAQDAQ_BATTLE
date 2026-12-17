using UnityEngine;
using UnityEngine.AI;

// Prototype bot: add a NavMeshAgent and bake a NavMesh in the scene.
[RequireComponent(typeof(NavMeshAgent))]
public class SimpleBot : MonoBehaviour
{
    public Transform target;
    public float noticeDistance = 25f;
    private NavMeshAgent agent;

    void Awake() { agent = GetComponent<NavMeshAgent>(); }

    void Update()
    {
        if (!target) return;
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance <= noticeDistance)
            agent.SetDestination(target.position);
        else
            agent.ResetPath();
    }
}
