using UnityEngine;

// Step 5: simple spawn/landing locations for the offline prototype.
public class IslandSpawnManager : MonoBehaviour
{
    public Transform[] landingPoints;
    public Transform player;

    public void SpawnPlayer(int pointIndex)
    {
        if (!player || landingPoints == null || landingPoints.Length == 0) return;
        int index = Mathf.Clamp(pointIndex, 0, landingPoints.Length - 1);

        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller) controller.enabled = false;

        player.SetPositionAndRotation(
            landingPoints[index].position,
            landingPoints[index].rotation
        );

        if (controller) controller.enabled = true;
    }

    public int LandingPointCount
    {
        get { return landingPoints == null ? 0 : landingPoints.Length; }
    }
}
