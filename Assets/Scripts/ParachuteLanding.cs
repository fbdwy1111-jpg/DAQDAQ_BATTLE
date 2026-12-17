using UnityEngine;

// Basic prototype descent controller. Attach to the player.
// Requires a CharacterController component.
[RequireComponent(typeof(CharacterController))]
public class ParachuteLanding : MonoBehaviour
{
    public float normalFallSpeed = 18f;
    public float parachuteFallSpeed = 5f;
    public float horizontalControl = 5f;
    public KeyCode deployKey = KeyCode.E;

    private CharacterController controller;
    private bool deployed;
    private bool landed;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        if (landed) return;
        if (Input.GetKeyDown(deployKey)) deployed = true;

        float fallSpeed = deployed ? parachuteFallSpeed : normalFallSpeed;
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(
            x * horizontalControl, -fallSpeed, z * horizontalControl);

        controller.Move(movement * Time.deltaTime);

        if (controller.isGrounded)
        {
            landed = true;
            enabled = false;
        }
    }

    public void DeployParachute() { deployed = true; }
}