using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Add this component once to a scene GameObject. It builds a multi-touch Android HUD at runtime
// and connects it to the existing player, camera and weapon components.
public class MobileControlsBootstrap : MonoBehaviour
{
    public ThirdPersonPlayer player;
    public ThirdPersonCamera gameplayCamera;
    public WeaponController weapon;
    public CombatHUD combatHUD;
    public bool createOnlyOnMobile = true;
    public bool forceShowInEditor = false;
    [Range(0.75f, 1.5f)] public float uiScale = 1f;
    public bool respectSafeArea = true;

    private Canvas controlsCanvas;
    private RectTransform safeAreaRect;
    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    private void Start()
    {
        if (createOnlyOnMobile && !forceShowInEditor && !Application.isMobilePlatform)
            return;

        Input.multiTouchEnabled = true;

        ResolveReferences();
        if (!player)
        {
            Debug.LogWarning("MobileControlsBootstrap: Player with ThirdPersonPlayer was not found. Assign it in the Inspector.");
            return;
        }

        EnsureEventSystem();
        if (combatHUD) combatHUD.showTouchButtons = false;
        BuildControls();
    }

    private void Update()
    {
        if (!respectSafeArea || !safeAreaRect) return;
        if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
            ApplySafeArea();
    }

    private void ResolveReferences()
    {
        if (!player)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject) player = playerObject.GetComponent<ThirdPersonPlayer>();
            if (!player) player = FindComponentInScene<ThirdPersonPlayer>();
        }
        if (!gameplayCamera) gameplayCamera = FindComponentInScene<ThirdPersonCamera>();
        if (!gameplayCamera && Camera.main)
            gameplayCamera = Camera.main.GetComponent<ThirdPersonCamera>();
        if (!weapon && player) weapon = player.GetComponentInChildren<WeaponController>();
        if (!combatHUD) combatHUD = FindComponentInScene<CombatHUD>();

        if (gameplayCamera && !gameplayCamera.target && player)
            gameplayCamera.target = player.transform;
        if (player && !player.cameraTransform && gameplayCamera)
            player.cameraTransform = gameplayCamera.transform;
    }

    private static T FindComponentInScene<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return FindFirstObjectByType<T>();
#else
        return FindObjectOfType<T>();
#endif
    }

    private static Font GetBuiltinFont()
    {
#if UNITY_2022_2_OR_NEWER
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font) return font;
#endif
        return Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current) return;
        GameObject eventSystem = new GameObject("Mobile EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    private void BuildControls()
    {
        float clampedScale = Mathf.Clamp(uiScale, 0.75f, 1.5f);

        GameObject canvasObject = new GameObject("Runtime Mobile Controls",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        controlsCanvas = canvasObject.GetComponent<Canvas>();
        controlsCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        controlsCanvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject safeAreaGo = new GameObject("SafeAreaRoot", typeof(RectTransform));
        safeAreaGo.transform.SetParent(canvasObject.transform, false);
        safeAreaRect = safeAreaGo.GetComponent<RectTransform>();
        safeAreaRect.anchorMin = Vector2.zero;
        safeAreaRect.anchorMax = Vector2.one;
        safeAreaRect.offsetMin = Vector2.zero;
        safeAreaRect.offsetMax = Vector2.zero;
        if (respectSafeArea) ApplySafeArea();

        // Touch-look surface is created first so visible controls receive input above it.
        GameObject look = CreateImage("Touch Look Area", safeAreaRect,
            new Vector2(0.38f, 0f), new Vector2(1f, 1f),
            new Vector2(0.5f, 0.5f), Vector2.zero, new Color(1f, 1f, 1f, 0.001f));
        MobileTouchLook lookInput = look.AddComponent<MobileTouchLook>();
        lookInput.targetCamera = gameplayCamera;

        GameObject joystick = CreateImage("Virtual Joystick", safeAreaRect,
            new Vector2(0f, 0f), new Vector2(0f, 0f),
            new Vector2(0.5f, 0.5f), new Vector2(220f, 220f),
            new Color(0.05f, 0.08f, 0.12f, 0.45f));
        RectTransform joystickRect = joystick.GetComponent<RectTransform>();
        joystickRect.anchoredPosition = new Vector2(220f, 195f);
        joystickRect.localScale = Vector3.one * clampedScale;
        AddOutline(joystick, new Color(0.85f, 0.92f, 1f, 0.35f), new Vector2(2f, -2f));

        MobileVirtualJoystick stick = joystick.AddComponent<MobileVirtualJoystick>();
        stick.player = player;
        stick.handleRange = 60f;

        // Centered knob anchors (0.5, 0.5) so sizeDelta (92x92) is preserved properly.
        GameObject handle = CreateImage("Joystick Handle", joystick.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(92f, 92f),
            new Color(0.82f, 0.92f, 1f, 0.78f));
        handle.GetComponent<Image>().raycastTarget = false;
        stick.handle = handle.GetComponent<RectTransform>();

        CreateAction("Fire", safeAreaRect, new Vector2(1f, 0f),
            new Vector2(-150f, 150f), new Vector2(158f, 130f),
            MobileActionButton.ActionType.Fire, "إطلاق",
            new Color(0.68f, 0.14f, 0.14f, 0.76f), clampedScale);
        CreateAction("Jump", safeAreaRect, new Vector2(1f, 0f),
            new Vector2(-150f, 312f), new Vector2(128f, 108f),
            MobileActionButton.ActionType.Jump, "قفز",
            new Color(0.06f, 0.14f, 0.24f, 0.74f), clampedScale);
        CreateAction("Sprint", safeAreaRect, new Vector2(1f, 0f),
            new Vector2(-338f, 156f), new Vector2(128f, 98f),
            MobileActionButton.ActionType.Sprint, "ركض",
            new Color(0.06f, 0.14f, 0.24f, 0.74f), clampedScale);
        CreateAction("Reload", safeAreaRect, new Vector2(1f, 0f),
            new Vector2(-338f, 294f), new Vector2(128f, 94f),
            MobileActionButton.ActionType.Reload, "تلقيم",
            new Color(0.12f, 0.18f, 0.10f, 0.74f), clampedScale);

        Debug.Log("Mobile touch controls created. Multi-touch movement, camera look, safe-area layout and action buttons are active.");
    }

    private void ApplySafeArea()
    {
        if (!safeAreaRect) return;
        lastSafeArea = Screen.safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        if (Screen.width <= 0 || Screen.height <= 0) return;

        Vector2 anchorMin = lastSafeArea.position;
        Vector2 anchorMax = lastSafeArea.position + lastSafeArea.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        safeAreaRect.anchorMin = anchorMin;
        safeAreaRect.anchorMax = anchorMax;
    }

    private void CreateAction(string objectName, Transform parent, Vector2 anchor,
        Vector2 anchoredPosition, Vector2 size, MobileActionButton.ActionType action,
        string caption, Color bgColor, float scale)
    {
        GameObject buttonObject = CreateImage(objectName, parent, anchor, anchor,
            new Vector2(0.5f, 0.5f), size, bgColor);
        AddOutline(buttonObject, new Color(1f, 1f, 1f, 0.35f), new Vector2(2f, -2f));

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchoredPosition = anchoredPosition;
        rect.localScale = Vector3.one * scale;

        MobileActionButton actionButton = buttonObject.AddComponent<MobileActionButton>();
        actionButton.action = action;
        actionButton.player = player;
        actionButton.weapon = weapon;
        actionButton.RefreshVisualBase();

        Text label = new GameObject("Label", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        label.text = caption;
        label.alignment = TextAnchor.MiddleCenter;
        label.font = GetBuiltinFont();
        label.fontSize = 34;
        label.fontStyle = FontStyle.Bold;
        label.color = Color.white;
        label.raycastTarget = false;
    }

    private static void AddOutline(GameObject target, Color color, Vector2 effectDistance)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = effectDistance;
    }

    private GameObject CreateImage(string objectName, Transform parent,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Color color)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        if (anchorMin == anchorMax)
            rect.sizeDelta = size;
        else
        {
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = true;
        return go;
    }

    private void OnDestroy()
    {
        if (controlsCanvas) Destroy(controlsCanvas.gameObject);
    }
}
