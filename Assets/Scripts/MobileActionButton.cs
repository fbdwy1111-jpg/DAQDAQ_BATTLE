using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Multi-touch action button routing press/release events to existing gameplay scripts.
public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionType { Jump, Sprint, Fire, Reload }
    public ActionType action;
    public ThirdPersonPlayer player;
    public WeaponController weapon;
    [Tooltip("If enabled, Sprint toggles on/off on tap instead of requiring hold.")]
    public bool toggleSprint = false;

    private int activePointerId = int.MinValue;
    private Vector3 baseScale = Vector3.one;
    private Image targetImage;
    private Color baseColor = Color.white;
    private bool sprintToggled;

    private void Awake()
    {
        baseScale = transform.localScale;
        targetImage = GetComponent<Image>();
        if (targetImage) baseColor = targetImage.color;
    }

    public void RefreshVisualBase()
    {
        baseScale = transform.localScale;
        if (targetImage) baseColor = targetImage.color;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue) return;
        activePointerId = eventData.pointerId;
        SetPressedVisual(true);

        switch (action)
        {
            case ActionType.Jump:
                if (player) player.mobileJump = true;
                break;
            case ActionType.Sprint:
                if (player)
                {
                    if (toggleSprint)
                    {
                        sprintToggled = !sprintToggled;
                        player.mobileSprint = sprintToggled;
                    }
                    else
                    {
                        player.mobileSprint = true;
                    }
                }
                break;
            case ActionType.Fire:
                if (weapon) weapon.StartFiring();
                break;
            case ActionType.Reload:
                if (weapon) weapon.Reload();
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        ReleaseHeldAction();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        // Keep Fire active even if the thumb drifts slightly while pressed until finger lifts.
        if (action == ActionType.Fire) return;
        ReleaseHeldAction();
    }

    private void OnDisable()
    {
        sprintToggled = false;
        ReleaseHeldAction();
    }

    private void ReleaseHeldAction()
    {
        activePointerId = int.MinValue;
        SetPressedVisual(action == ActionType.Sprint && toggleSprint && sprintToggled);

        if (action == ActionType.Sprint && player && !toggleSprint)
            player.mobileSprint = false;
        if (action == ActionType.Fire && weapon)
            weapon.StopFiring();
    }

    private void SetPressedVisual(bool pressed)
    {
        transform.localScale = pressed ? baseScale * 0.92f : baseScale;
        if (targetImage)
        {
            Color c = baseColor;
            c.a = pressed ? Mathf.Clamp01(baseColor.a + 0.2f) : baseColor.a;
            targetImage.color = c;
        }
    }
}
