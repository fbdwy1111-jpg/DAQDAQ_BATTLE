using UnityEngine;

// Step 4: simple parachute descent controller.
// Attach to the player. Call DeployParachute from a UI button.
[RequireComponent(typeof(CharacterController))]
public class ParachuteController : MonoBehaviour
{
    public float safeFallSpeed = 4.5f;
    public float normalGravity = -22f;
    public float steerSpeed = 5f;
    public GameObject parachuteVisual;

    private CharacterController controller;
    private bool deployed;
    private float verticalSpeed;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (parachuteVisual) parachuteVisual.SetActive(false);
    }

    void Update()
    {
        if (!deployed) return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(h, 0, v).normalized;

        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 5f * Time.deltaTime);

        verticalSpeed = -safeFallSpeed;
        Vector3 motion = direction * steerSpeed + Vector3.up * verticalSpeed;
        controller.Move(motion * Time.deltaTime);

        if (controller.isGrounded) CloseParachute();
    }

    public void DeployParachute()
    {
        if (deployed || controller.isGrounded) return;
        deployed = true;
        verticalSpeed = -safeFallSpeed;
        if (parachuteVisual) parachuteVisual.SetActive(true);
    }

    public void CloseParachute()
    {
        deployed = false;
        if (parachuteVisual) parachuteVisual.SetActive(false);
    }

    public bool IsDeployed() { return deployed; }
}
