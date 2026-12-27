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
        new GameObject("MobileControls").AddComponent<MobileControls>();
    }

    void Awake()
    {
        MoveInput = Vector2.zero;
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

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

    RectTransform Panel(Transform parent, string name, Vector2 anchor,
        Vector2 size, Vector2 position, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image image = go.AddComponent<Image>();
        image.color = color;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        return rt;
    }

    void CreateJoystick(Transform parent)
    {
        RectTransform baseRt = Panel(parent, "Movement Joystick",
            Vector2.zero, new Vector2(270, 270), new Vector2(190, 190),
            new Color(1, 1, 1, 0.22f));

        GameObject knob = new GameObject("Joystick Handle");
        knob.transform.SetParent(baseRt, false);
        knob.AddComponent<Image>().color = new Color(1, 1, 1, 0.6f);
        RectTransform knobRt = knob.GetComponent<RectTransform>();
        knobRt.anchorMin = knobRt.anchorMax = new Vector2(0.5f, 0.5f);
        knobRt.sizeDelta = new Vector2(105, 105);
        knobRt.anchoredPosition = Vector2.zero;

        VirtualJoystick joystick = baseRt.gameObject.AddComponent<VirtualJoystick>();
        joystick.handle = knobRt;
        joystick.radius = 95f;
    }

    void CreateAttackButton(Transform parent)
    {
        RectTransform rt = Panel(parent, "ATTACK",
            new Vector2(1, 0), new Vector2(190, 150),
            new Vector2(-190, 165), new Color(0.72f, 0.06f, 0.06f, 0.88f));

        Button button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = rt.GetComponent<Image>();

        Text label = new GameObject("Label").AddComponent<Text>();
        label.transform.SetParent(rt, false);
        label.text = "ATTACK";
        label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 34;
        label.fontStyle = FontStyle.Bold;
        label.color = Color.white;
        RectTransform labelRt = label.GetComponent<RectTransform>();
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = labelRt.offsetMax = Vector2.zero;

        button.onClick.AddListener(() =>
        {
            PlayerCombat combat = FindObjectOfType<PlayerCombat>();
            if (combat) combat.Attack();
        });
    }
}

public class VirtualJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public float radius = 95f;
    RectTransform rect;

    void Awake() { rect = GetComponent<RectTransform>(); }
    public void OnPointerDown(PointerEventData e) { UpdateJoystick(e); }
    public void OnDrag(PointerEventData e) { UpdateJoystick(e); }

    public void OnPointerUp(PointerEventData e)
    {
        MobileControls.SetMoveInput(Vector2.zero);
        if (handle) handle.anchoredPosition = Vector2.zero;
    }

    void UpdateJoystick(PointerEventData e)
    {
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rect, e.position, e.pressEventCamera, out local)) return;
        Vector2 value = Vector2.ClampMagnitude(local / radius, 1f);
        MobileControls.SetMoveInput(value);
        if (handle) handle.anchoredPosition = value * radius;
    }
}
