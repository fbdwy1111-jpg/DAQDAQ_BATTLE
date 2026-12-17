using UnityEngine;

// Optional event bridge for custom UI layouts. The runtime MobileControlsBootstrap
// can create and wire a complete touch HUD automatically.
public class MobileInputBridge : MonoBehaviour
{
    public ThirdPersonPlayer player;
    public ThirdPersonCamera gameplayCamera;
    public WeaponController weapon;

    public void SetMove(Vector2 value)
    {
        if (!player) return;
        Vector2 clamped = Vector2.ClampMagnitude(value, 1f);
        player.mobileHorizontal = clamped.x;
        player.mobileVertical = clamped.y;
    }
    public void MoveLeftDown() { if (player) player.mobileHorizontal = -1f; }
    public void MoveRightDown() { if (player) player.mobileHorizontal = 1f; }
    public void MoveForwardDown() { if (player) player.mobileVertical = 1f; }
    public void MoveBackDown() { if (player) player.mobileVertical = -1f; }
    public void StopHorizontal() { if (player) player.mobileHorizontal = 0f; }
    public void StopVertical() { if (player) player.mobileVertical = 0f; }
    public void Jump() { if (player) player.mobileJump = true; }
    public void SprintOn() { if (player) player.mobileSprint = true; }
    public void SprintOff() { if (player) player.mobileSprint = false; }
    public void FireDown() { if (weapon) weapon.StartFiring(); }
    public void FireUp() { if (weapon) weapon.StopFiring(); }
    public void Fire() { if (weapon) weapon.FireButton(); }
    public void Reload() { if (weapon) weapon.Reload(); }
    public void Look(Vector2 screenDelta) { if (gameplayCamera) gameplayCamera.AddLookInput(screenDelta); }
}
