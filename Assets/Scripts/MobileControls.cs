using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileControls : MonoBehaviour
{
    public static Vector2 MoveInput { get; private set; }

    public static void SetMoveInput(Vector2 value) { MoveInput = value; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateControls()
    {
        if (FindObjectOfType<MobileControls>() != null) return;

        GameObject root = new GameObject("MobileControls");
        root.AddComponent<MobileControls>();
    }

    void Awake()
    {
        MoveInput = Vector2.zero;
        EnsureEventSystem();

        GameObject canvasObject = new GameObject("Mobile HUD Canvas");
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        CreateJoystick(canvasObject.transform);
        CreateAttackButton(canvasObject.transform);
    }

    void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() != null) return;

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    RectTransform MakePanel(Transform parent, string name, Vector2 anchor,
        Vector2 size, Vector2 anchoredPosition, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image image = go.AddComponent<Image>();
        image.color = color;
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
        return rect;
    }

    void CreateJoystick(Transform parent)
    {
        RectTransform baseRect = MakePanel(parent, "Movement Joystick",
            new Vector2(0f, 0f), new Vector2(260f, 260f),
            new Vector2(190f, 190f), new Color(1f, 1f, 1f, 0.22f));

        GameObject handle = new GameObject("Joystick Handle");
        handle.transform.SetParent(baseRect, false);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(1f, 1f, 1f, 0.55f);

        RectTransform handleRect = handle.GetComponent<RectTransform>();
        handleRect.anchorMin = new Vector2(0.5f, 0.5f);
        handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(105f, 105f);
        handleRect.anchoredPosition = Vector2.zero;

        VirtualJoystick joystick = baseRect.gameObject.AddComponent<VirtualJoystick>();
        joystick.handle = handleRect;
        joystick.radius = 95f;
    }

    void CreateAttackButton(Transform parent)
    {
        RectTransform rect = MakePanel(parent, "ATTACK",
            new Vector2(1f, 0f), new Vector2(190f, 150f),
            new Vector2(-190f, 165f), new Color(0.75f, 0.08f, 0.08f, 0.82f));

        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.3f, 0.2f, 1f);
        colors.pressedColor = new Color(0.5f, 0.02f, 0.02f, 1f);
        button.colors = colors;

        Text label = new GameObject("Label").AddComponent<Text>();
        label.transform.SetParent(rect, false);
        label.text = "ATTACK";
        label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 34;
        label.fontStyle = FontStyle.Bold;
        label.color = Color.white;
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        button.onClick.AddListener(() =>
        {
            PlayerCombat combat = FindObjectOfType<PlayerCombat>();
            if (combat) combat.Attack();
        });
    }
}

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public float radius = 95f;

    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData) { UpdateInput(eventData); }
    public void OnDrag(PointerEventData eventData) { UpdateInput(eventData); }

    public void OnPointerUp(PointerEventData eventData)
    {
        MobileControlsInputReset();
        if (handle) handle.anchoredPosition = Vector2.zero;
    }

    void UpdateInput(PointerEventData eventData)
    {
        Vector2 localPoint;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, eventData.position, eventData.pressEventCamera, out localPoint))
            return;

        Vector2 input = Vector2.ClampMagnitude(localPoint / radius, 1f);
        if (handle) handle.anchoredPosition = input * radius;
        SetInput(input);
    }

    void SetInput(Vector2 value)
    {
        MobileControls.SetMoveInput(value);
    }

    void MobileControlsInputReset()
    {
        MobileControlsInputBridge.Set(Vector2.zero);
    }
}

