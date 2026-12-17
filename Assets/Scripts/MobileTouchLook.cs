using UnityEngine;
using UnityEngine.EventSystems;

// Multi-touch camera look surface. Attach to a transparent UI Image covering the right side of the screen.
public class MobileTouchLook : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IPointerExitHandler
{
    public ThirdPersonCamera targetCamera;
    [Range(0.1f, 3f)] public float sensitivityMultiplier = 1f;

    private int activePointerId = int.MinValue;
    private Vector2 lastPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue) return;
        activePointerId = eventData.pointerId;
        lastPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId || !targetCamera) return;
        Vector2 delta = eventData.position - lastPosition;
        lastPosition = eventData.position;
        targetCamera.AddLookInput(delta * sensitivityMultiplier);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        ResetLook();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        ResetLook();
    }

    private void OnDisable()
    {
        ResetLook();
    }

    private void ResetLook()
    {
        activePointerId = int.MinValue;
    }
}
