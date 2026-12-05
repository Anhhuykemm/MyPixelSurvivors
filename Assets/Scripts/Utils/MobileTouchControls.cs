using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Tạo và điều khiển Virtual Joystick + nút Dash + nút Pause cho điện thoại Android/TouchScreen
/// mà không làm vướng người chơi PC dùng bàn phím (tự hiện trên thiết bị di động hoặc khi chạm màn hình).
/// </summary>
public class MobileTouchControls : MonoBehaviour
{
    public static MobileTouchControls Instance { get; private set; }

    [SerializeField] private bool forceShowControls = false;

    public Vector2 MoveDirection { get; private set; }

    private GameObject controlsRoot;
    private RectTransform joystickBgRect;
    private RectTransform joystickKnobRect;
    private Image dashButtonFill;
    private bool dashPressedQueued;
    private float maxKnobRadius = 72f;
    private bool hasShownOnce;

    public static void EnsureInitialized()
    {
        if (Instance != null) return;
        GameObject obj = new GameObject("MobileTouchControls");
        obj.AddComponent<MobileTouchControls>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        BuildTouchUi();
    }

    public bool ConsumeDashPressed()
    {
        if (!dashPressedQueued) return false;
        dashPressedQueued = false;
        return true;
    }

    public void UpdateDashFill(float remaining, float total)
    {
        if (dashButtonFill == null) return;
        dashButtonFill.fillAmount = total > 0f ? Mathf.Clamp01(1f - (remaining / total)) : 1f;
    }

    private void Update()
    {
        bool shouldUseTouch = ShouldDisplayTouchControls();
        if (controlsRoot != null)
        {
            bool gameplayVisible = shouldUseTouch
                && GameManager.Instance != null
                && GameManager.Instance.gameActive
                && Time.timeScale > 0f
                && (PlayerController.Instance == null || !PlayerController.Instance.IsCutsceneLocked);

            if (controlsRoot.activeSelf != gameplayVisible)
            {
                controlsRoot.SetActive(gameplayVisible);
                if (!gameplayVisible)
                {
                    MoveDirection = Vector2.zero;
                    ResetKnob();
                }
            }
        }
    }

    private bool ShouldDisplayTouchControls()
    {
        if (forceShowControls || Application.isMobilePlatform) return true;
#if UNITY_ANDROID || UNITY_IOS
        return true;
#else
        if (Input.touchCount > 0) hasShownOnce = true;
        return hasShownOnce;
#endif
    }

    private void BuildTouchUi()
    {
        GameObject canvasObj = new GameObject("TouchControlsCanvas");
        canvasObj.transform.SetParent(transform, false);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();

        controlsRoot = canvasObj;
        RectTransform root = canvasObj.GetComponent<RectTransform>();

        Sprite circleSprite = CreateCircleSprite(64);
        Sprite ringSprite = CreateRingSprite(64);

        // 1. Virtual Joystick (Bottom-Left)
        GameObject joyArea = new GameObject("TouchJoystick");
        joystickBgRect = joyArea.AddComponent<RectTransform>();
        joystickBgRect.SetParent(root, false);
        joystickBgRect.anchorMin = new Vector2(0f, 0f);
        joystickBgRect.anchorMax = new Vector2(0f, 0f);
        joystickBgRect.pivot = new Vector2(0.5f, 0.5f);
        joystickBgRect.anchoredPosition = new Vector2(205f, 195f);
        joystickBgRect.sizeDelta = new Vector2(220f, 220f);

        Image joyBgImg = joyArea.AddComponent<Image>();
        joyBgImg.sprite = ringSprite;
        joyBgImg.color = new Color(1f, 1f, 1f, 0.42f);

        GameObject knobObj = new GameObject("Knob");
        joystickKnobRect = knobObj.AddComponent<RectTransform>();
        joystickKnobRect.SetParent(joystickBgRect, false);
        joystickKnobRect.sizeDelta = new Vector2(92f, 92f);
        Image knobImg = knobObj.AddComponent<Image>();
        knobImg.sprite = circleSprite;
        knobImg.color = new Color(0.85f, 0.95f, 1f, 0.72f);
        knobImg.raycastTarget = false;

        TouchJoystickZone zone = joyArea.AddComponent<TouchJoystickZone>();
        zone.Init(joystickBgRect, maxKnobRadius, OnJoystickMoved);

        // 2. Touch Dash Button (Bottom-Right)
        GameObject dashObj = new GameObject("TouchDashButton");
        RectTransform dashRt = dashObj.AddComponent<RectTransform>();
        dashRt.SetParent(root, false);
        dashRt.anchorMin = new Vector2(1f, 0f);
        dashRt.anchorMax = new Vector2(1f, 0f);
        dashRt.pivot = new Vector2(0.5f, 0.5f);
        dashRt.anchoredPosition = new Vector2(-185f, 185f);
        dashRt.sizeDelta = new Vector2(156f, 156f);

        Image dashBg = dashObj.AddComponent<Image>();
        dashBg.sprite = circleSprite;
        dashBg.color = new Color(0.08f, 0.14f, 0.24f, 0.68f);

        GameObject dashFillObj = new GameObject("DashFill");
        RectTransform fillRt = dashFillObj.AddComponent<RectTransform>();
        fillRt.SetParent(dashRt, false);
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.sizeDelta = new Vector2(-12f, -12f);

        dashButtonFill = dashFillObj.AddComponent<Image>();
        dashButtonFill.sprite = circleSprite;
        dashButtonFill.color = new Color(0.24f, 0.78f, 0.96f, 0.75f);
        dashButtonFill.type = Image.Type.Filled;
        dashButtonFill.fillMethod = Image.FillMethod.Radial360;
        dashButtonFill.fillOrigin = (int)Image.Origin360.Top;
        dashButtonFill.fillAmount = 1f;
        dashButtonFill.raycastTarget = false;

        GameObject labelObj = new GameObject("DashLabel");
        RectTransform labelRt = labelObj.AddComponent<RectTransform>();
        labelRt.SetParent(dashRt, false);
        labelRt.anchorMin = Vector2.zero;
        labelRt.anchorMax = Vector2.one;
        labelRt.sizeDelta = Vector2.zero;
        TextMeshProUGUI label = labelObj.AddComponent<TextMeshProUGUI>();
        label.text = "DASH";
        label.fontSize = 34f;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;

        Button dashBtn = dashObj.AddComponent<Button>();
        dashBtn.targetGraphic = dashBg;
        dashBtn.onClick.AddListener(() => dashPressedQueued = true);

        // 3. Touch Pause Button (Top-Right)
        GameObject pauseObj = new GameObject("TouchPauseButton");
        RectTransform pauseRt = pauseObj.AddComponent<RectTransform>();
        pauseRt.SetParent(root, false);
        pauseRt.anchorMin = new Vector2(1f, 1f);
        pauseRt.anchorMax = new Vector2(1f, 1f);
        pauseRt.pivot = new Vector2(1f, 1f);
        pauseRt.anchoredPosition = new Vector2(-28f, -26f);
        pauseRt.sizeDelta = new Vector2(88f, 88f);

        Image pauseBg = pauseObj.AddComponent<Image>();
        pauseBg.sprite = circleSprite;
        pauseBg.color = new Color(0.1f, 0.12f, 0.2f, 0.72f);

        GameObject pTxtObj = new GameObject("PauseIcon");
        RectTransform pTxtRt = pTxtObj.AddComponent<RectTransform>();
        pTxtRt.SetParent(pauseRt, false);
        pTxtRt.anchorMin = Vector2.zero;
        pTxtRt.anchorMax = Vector2.one;
        pTxtRt.sizeDelta = Vector2.zero;
        TextMeshProUGUI pTmp = pTxtObj.AddComponent<TextMeshProUGUI>();
        pTmp.text = "||";
        pTmp.fontSize = 36f;
        pTmp.fontStyle = FontStyles.Bold;
        pTmp.color = Color.white;
        pTmp.alignment = TextAlignmentOptions.Center;
        pTmp.raycastTarget = false;

        Button pauseBtn = pauseObj.AddComponent<Button>();
        pauseBtn.targetGraphic = pauseBg;
        pauseBtn.onClick.AddListener(() => GameManager.Instance?.Pause());

        controlsRoot.SetActive(false);
    }

    private void OnJoystickMoved(Vector2 dir, Vector2 knobOffset)
    {
        MoveDirection = dir;
        if (joystickKnobRect != null)
        {
            joystickKnobRect.anchoredPosition = knobOffset;
        }
    }

    private void ResetKnob()
    {
        if (joystickKnobRect != null)
        {
            joystickKnobRect.anchoredPosition = Vector2.zero;
        }
    }

    private static Sprite CreateCircleSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float a = d <= 0.96f ? 1f : Mathf.Clamp01((1f - d) / 0.04f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite CreateRingSprite(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float fill = d <= 0.96f ? 0.35f : 0f;
                float border = Mathf.Exp(-Mathf.Pow((d - 0.91f) / 0.055f, 2f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(fill + border)));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private class TouchJoystickZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private RectTransform area;
        private float maxRadius;
        private System.Action<Vector2, Vector2> callback;

        public void Init(RectTransform targetArea, float radius, System.Action<Vector2, Vector2> onMoved)
        {
            area = targetArea;
            maxRadius = radius;
            callback = onMoved;
        }

        public void OnPointerDown(PointerEventData eventData) => Process(eventData);
        public void OnDrag(PointerEventData eventData) => Process(eventData);

        public void OnPointerUp(PointerEventData eventData)
        {
            callback?.Invoke(Vector2.zero, Vector2.zero);
        }

        private void Process(PointerEventData eventData)
        {
            if (area == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(area, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                return;
            }
            Vector2 clamped = Vector2.ClampMagnitude(localPoint, maxRadius);
            Vector2 normalized = clamped / Mathf.Max(1f, maxRadius);
            if (normalized.magnitude < 0.14f) normalized = Vector2.zero;
            callback?.Invoke(normalized, clamped);
        }
    }
}
