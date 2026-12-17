using UnityEngine;

// First milestone: third-person character movement.
// Add this script and a CharacterController to the Player object.
[RequireComponent(typeof(CharacterController))]
public class ThirdPersonPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5.0f;
    public float sprintSpeed = 7.0f;
    public float jumpHeight = 1.4f;
    public float gravity = -22f;
    public Transform cameraTransform;

    [Header("Mobile input (0..1)")]
    [Range(-1, 1)] public float mobileHorizontal;
    [Range(-1, 1)] public float mobileVertical;
    public bool mobileSprint;
    public bool mobileJump;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal") + mobileHorizontal;
        float v = Input.GetAxisRaw("Vertical") + mobileVertical;
        Vector2 input = Vector2.ClampMagnitude(new Vector2(h, v), 1f);

        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();

        Vector3 move = forward * input.y + right * input.x;
        float speed = (Input.GetKey(KeyCode.LeftShift) || mobileSprint) ? sprintSpeed : moveSpeed;

        if (move.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
        }

        controller.Move(move * speed * Time.deltaTime);

        bool jumpPressed = Input.GetButtonDown("Jump") || mobileJump;
        if (controller.isGrounded && verticalVelocity.y < 0)
            verticalVelocity.y = -2f;

        if (jumpPressed && controller.isGrounded)
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        mobileJump = false;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
