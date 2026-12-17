using UnityEngine;

// Add to the player. Assign the player's CharacterController and camera.
// Enter/exit is triggered by calling ToggleVehicle from a UI button or E key.
public class VehicleSeatInteraction : MonoBehaviour
{
    public float enterDistance = 3.5f;
    public CharacterController characterController;
    public Camera playerCamera;
    public ThirdPersonPlayer playerMovement;

    private VehicleController currentVehicle;
    private Transform originalParent;
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    void Awake()
    {
        if (!characterController) characterController = GetComponent<CharacterController>();
        if (!playerMovement) playerMovement = GetComponent<ThirdPersonPlayer>();
        if (!playerCamera) playerCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) ToggleVehicle();
    }

    public void ToggleVehicle()
    {
        if (currentVehicle) ExitVehicle();
        else TryEnterVehicle();
    }

    void TryEnterVehicle()
    {
        VehicleController[] vehicles = FindObjectsOfType<VehicleController>();
        VehicleController nearest = null;
        float bestDistance = enterDistance;

        foreach (VehicleController vehicle in vehicles)
        {
            float d = Vector3.Distance(transform.position, vehicle.transform.position);
            if (d < bestDistance) { bestDistance = d; nearest = vehicle; }
        }

        if (!nearest) return;
        currentVehicle = nearest;
        originalParent = transform.parent;
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        if (characterController) characterController.enabled = false;
        if (playerMovement) playerMovement.enabled = false;

        Transform seat = currentVehicle.transform.Find("DriverSeat");
        transform.SetParent(seat ? seat : currentVehicle.transform);
        transform.localPosition = seat ? Vector3.zero : new Vector3(0, 1.2f, 0);
        transform.localRotation = Quaternion.identity;
        currentVehicle.SetDriving(true);

        if (playerCamera) playerCamera.transform.SetParent(currentVehicle.transform);
    }

    void ExitVehicle()
    {
        VehicleController oldVehicle = currentVehicle;
        currentVehicle = null;
        oldVehicle.SetDriving(false);

        transform.SetParent(originalParent);
        transform.position = oldVehicle.transform.position + oldVehicle.transform.right * 2.2f + Vector3.up * 0.3f;
        transform.rotation = originalRotation;

        if (characterController) characterController.enabled = true;
        if (playerMovement) playerMovement.enabled = true;
        if (playerCamera)
        {
            playerCamera.transform.SetParent(null);
        }
    }
}
