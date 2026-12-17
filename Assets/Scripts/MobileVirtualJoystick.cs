using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Multi-touch virtual joystick. Attach to the joystick background Image.
[RequireComponent(typeof(RectTransform))]
public class MobileVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public ThirdPersonPlayer player;
    public RectTransform handle;
    [Range(20f, 120f)] public float handleRange = 55f;
    [Range(0f, 0.5f)] public float deadZone = 0.12f;

    private RectTransform rectTransform;
    private Canvas rootCanvas;
    private int activePointerId = int.MinValue;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas) rootCanvas = rootCanvas.rootCanvas;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue) return;
        activePointerId = eventData.pointerId;
        UpdateJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        UpdateJoystick(eventData);
    }

    private void UpdateJoystick(PointerEventData eventData)
    {
        if (!player || !rectTransform) return;

        Camera eventCamera = rootCanvas && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? rootCanvas.worldCamera : null;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, eventData.position, eventCamera, out Vector2 localPoint))
            return;

        Vector2 radius = rectTransform.rect.size * 0.5f;
        Vector2 normalized = new Vector2(
            radius.x > 0f ? localPoint.x / radius.x : 0f,
            radius.y > 0f ? localPoint.y / radius.y : 0f);

        normalized = Vector2.ClampMagnitude(normalized, 1f);
        if (normalized.magnitude < deadZone) normalized = Vector2.zero;

        player.mobileHorizontal = normalized.x;
        player.mobileVertical = normalized.y;

        if (handle)
            handle.anchoredPosition = normalized * handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        ResetJoystick();
    }

    private void OnDisable()
    {
        ResetJoystick();
    }

    private void ResetJoystick()
    {
        activePointerId = int.MinValue;
        if (player)
        {
            player.mobileHorizontal = 0f;
            player.mobileVertical = 0f;
        }
        if (handle) handle.anchoredPosition = Vector2.zero;
    }
}
