using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Màn hình Loading khởi động đầu game và Cutscene Loading khi chọn độ khó chuẩn bị vào trận:
/// hiển thị Trái Đất pixel xoay, nhân vật chạy tiến vào cổng ánh sáng trời cùng thanh Filled 2 lớp.
/// </summary>
public class LoadingController : MonoBehaviour
{
    public static bool IsGameplayLaunchRequested { get; private set; }
    private static string pendingTargetScene = "Game";
    private static float pendingDuration = 2.5f;

    public static void RequestGameplayLoading(string targetScene = "Game", float duration = 2.5f)
    {
        IsGameplayLaunchRequested = true;
        pendingTargetScene = string.IsNullOrEmpty(targetScene) ? "Game" : targetScene;
        pendingDuration = Mathf.Max(1.2f, duration);
    }

    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "OpeningCutscene";
    [SerializeField] private float minDisplayDuration = 2.35f;

    [Header("Visuals & Font")]
    [SerializeField] private TMP_FontAsset pixelFont;
    [SerializeField] private Font unicodeSourceFont;
    [SerializeField] private Sprite barBgSprite;
    [SerializeField] private Sprite barFillSprite;
    [SerializeField] private Sprite[] heroRunFrames;

    private TMP_FontAsset unicodeFont;
    private bool isGameplayMode;
    private string activeTargetScene;
    private float activeDuration;

    private Image progressFillImage;
    private TMP_Text statusLabel;
    private TMP_Text percentLabel;
    private Image heroIcon;
    private RectTransform heroRect;
    private Image portalBeamGlow;
    private RectTransform portalBeamRect;
    private Image earthIcon;
    private Sprite[] earthFrames;
    private Image fadeCurtain;

    private static readonly string[] BootTips =
    {
        "AWAKENING EARTH'S LAST CHAMPION...",
        "SUMMONING THREE ELEMENTAL GUARDIANS...",
        "PREPARING LAUNCH TO SAVE EARTH..."
    };

    private static readonly string[] GameplayTips =
    {
        "ĐANG MỞ CỔNG ÁNH SÁNG TRÊN BẦU TRỜI...",
        "ĐANG TRIỆU HỒI VŨ KHÍ BẢO VỆ TRÁI ĐẤT...",
        "CHUẨN BỊ ĐÁP XUỐNG CHIẾN TRƯỜNG!"
    };

    private void Awake()
    {
        Application.targetFrameRate = 60;
        if (Application.isMobilePlatform)
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
        Time.timeScale = 1f;

        if (IsGameplayLaunchRequested)
        {
            isGameplayMode = true;
            IsGameplayLaunchRequested = false;
            activeTargetScene = pendingTargetScene;
            activeDuration = pendingDuration;
        }
        else
        {
            isGameplayMode = false;
            activeTargetScene = nextSceneName;
            activeDuration = minDisplayDuration;
        }
    }

    private void Start()
    {
        unicodeFont = RuntimeFontHelper.GetUnicodeTmpFont(unicodeSourceFont);
        RuntimeFontHelper.RegisterVietnameseFallback(pixelFont, unicodeSourceFont);

        BuildLoadingUi();
        StartCoroutine(LoadNextSceneRoutine());
    }

    private void BuildLoadingUi()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("LoadingCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        RectTransform root = canvas.GetComponent<RectTransform>();

        Color bgColor = isGameplayMode
            ? new Color(0.03f, 0.06f, 0.14f, 1f)
            : new Color(0.043f, 0.055f, 0.102f, 1f);
        Image bg = CreateUiImage("Backdrop", root, bgColor, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        bg.raycastTarget = false;

        CreateStarfield(root);

        if (isGameplayMode)
        {
            BuildGameplayDecor(root);
        }

        // Tiêu đề game
        TMP_Text title = CreateUiText("GameTitle", root, "SAVE EARTH", 96, new Color(1f, 0.85f, 0.34f, 1f), new Vector2(0f, isGameplayMode ? 195f : 165f), new Vector2(1400f, 120f), useUnicode: false);
        title.fontStyle = FontStyles.Bold;

        string subMessage = isGameplayMode
            ? $"KHỞI HÀNH CHIẾN TRƯỜNG  •  ĐỘ KHÓ: {GetDifficultyLabelVi()}"
            : "THREE GUARDIANS THREATEN OUR PLANET";
        TMP_Text sub = CreateUiText("Subtitle", root, subMessage, isGameplayMode ? 34 : 32, new Color(0.68f, 0.86f, 1f, 0.95f), new Vector2(0f, isGameplayMode ? 105f : 88f), new Vector2(1300f, 58f), useUnicode: isGameplayMode);
        if (isGameplayMode) sub.fontStyle = FontStyles.Bold;

        // Nhân vật chạy phía trên thanh loading
        if (heroRunFrames != null && heroRunFrames.Length > 0)
        {
            GameObject heroObj = new GameObject("HeroRunner");
            heroRect = heroObj.AddComponent<RectTransform>();
            heroRect.SetParent(root, false);
            heroRect.sizeDelta = new Vector2(96f, 96f);
            heroRect.anchoredPosition = new Vector2(-340f, -68f);

            heroIcon = heroObj.AddComponent<Image>();
            heroIcon.sprite = heroRunFrames[0];
            heroIcon.preserveAspect = true;
            heroIcon.raycastTarget = false;
        }

        // Thanh tiến trình kiểu 2 Image chồng nhau (Background + Fill Filled Horizontal)
        RectTransform barContainer = new GameObject("LoadingBar").AddComponent<RectTransform>();
        barContainer.SetParent(root, false);
        barContainer.sizeDelta = new Vector2(760f, 44f);
        barContainer.anchoredPosition = new Vector2(0f, -155f);

        Image barBg = CreateUiImage("BarBg", barContainer, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        barBg.sprite = barBgSprite;
        barBg.type = barBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        barBg.raycastTarget = false;

        Color fillColor = isGameplayMode
            ? new Color(1f, 0.84f, 0.34f, 1f)
            : new Color(0.28f, 0.88f, 0.96f, 1f);
        progressFillImage = CreateUiImage("BarFill", barContainer, fillColor, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        progressFillImage.sprite = barFillSprite;
        progressFillImage.type = Image.Type.Filled;
        progressFillImage.fillMethod = Image.FillMethod.Horizontal;
        progressFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        progressFillImage.fillAmount = 0f;
        progressFillImage.raycastTarget = false;

        string[] activeTips = isGameplayMode ? GameplayTips : BootTips;
        statusLabel = CreateUiText("StatusText", root, activeTips[0], 30, new Color(0.92f, 0.96f, 1f, 0.95f), new Vector2(0f, -225f), new Vector2(1200f, 54f), useUnicode: isGameplayMode);
        if (isGameplayMode) statusLabel.fontStyle = FontStyles.Bold;
        percentLabel = CreateUiText("PercentText", root, "0%", 28, new Color(1f, 0.95f, 0.65f, 1f), new Vector2(0f, -155f), new Vector2(180f, 44f), useUnicode: false);

        fadeCurtain = CreateUiImage("FadeCurtain", root, new Color(0f, 0f, 0f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fadeCurtain.raycastTarget = false;
    }

    private void BuildGameplayDecor(RectTransform root)
    {
        Sprite disk = ProceduralArtHelper.CreateDiskSprite(48);
        Sprite beam = ProceduralArtHelper.CreateBeamSprite();
        earthFrames = ProceduralArtHelper.CreatePixelEarthFrames(12, 36);

        Image earthGlow = CreateUiImage("EarthGlow", root, disk, new Color(0.24f, 0.82f, 1f, 0.25f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 345f), new Vector2(260f, 260f));
        earthGlow.raycastTarget = false;

        earthIcon = CreateUiImage("EarthMini", root, earthFrames[0], new Color(1f, 1f, 1f, 0.95f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 345f), new Vector2(145f, 145f));
        earthIcon.raycastTarget = false;

        // Cổng luồng sáng trời chờ ở cuối thanh chạy bên phải để nhân vật tiến vào rồi giáng xuống map
        portalBeamGlow = CreateUiImage("SkyPortalBeam", root, beam, new Color(1f, 0.93f, 0.55f, 0.52f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(345f, 190f), new Vector2(150f, 680f));
        portalBeamGlow.raycastTarget = false;
        portalBeamRect = portalBeamGlow.rectTransform;

        Image portalFloor = CreateUiImage("SkyPortalFloor", root, disk, new Color(1f, 0.94f, 0.60f, 0.45f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(345f, -110f), new Vector2(190f, 64f));
        portalFloor.raycastTarget = false;
    }

    private IEnumerator LoadNextSceneRoutine()
    {
        yield return FadeCurtain(1f, 0f, 0.35f);

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(activeTargetScene);
        if (loadOp != null)
        {
            loadOp.allowSceneActivation = false;
        }

        float elapsed = 0f;
        int frameIndex = 0;
        float animTimer = 0f;
        int earthFrame = 0;
        float earthTimer = 0f;
        string[] activeTips = isGameplayMode ? GameplayTips : BootTips;

        while (true)
        {
            elapsed += Time.unscaledDeltaTime;
            float timeProgress = Mathf.Clamp01(elapsed / Mathf.Max(0.5f, activeDuration));
            float asyncProgress = loadOp != null ? Mathf.Clamp01(loadOp.progress / 0.9f) : 1f;
            float shownProgress = Mathf.Min(timeProgress, asyncProgress);

            if (progressFillImage != null)
            {
                progressFillImage.fillAmount = shownProgress;
            }
            if (percentLabel != null)
            {
                percentLabel.text = $"{Mathf.RoundToInt(shownProgress * 100f)}%";
            }
            if (statusLabel != null)
            {
                int tipIdx = Mathf.Clamp(Mathf.FloorToInt(shownProgress * activeTips.Length), 0, activeTips.Length - 1);
                statusLabel.text = activeTips[tipIdx];
            }

            if (earthIcon != null && earthFrames != null && earthFrames.Length > 0)
            {
                earthTimer += Time.unscaledDeltaTime;
                if (earthTimer >= 0.14f)
                {
                    earthTimer = 0f;
                    earthFrame = (earthFrame + 1) % earthFrames.Length;
                    earthIcon.sprite = earthFrames[earthFrame];
                }
            }

            if (portalBeamGlow != null && portalBeamRect != null)
            {
                float pulse = 0.85f + 0.25f * Mathf.Sin(elapsed * 7f) + shownProgress * 0.4f;
                portalBeamRect.sizeDelta = new Vector2(130f * pulse, 680f);
            }

            if (heroIcon != null && heroRunFrames != null && heroRunFrames.Length > 0)
            {
                animTimer += Time.unscaledDeltaTime;
                if (animTimer >= 0.09f)
                {
                    animTimer = 0f;
                    frameIndex = (frameIndex + 1) % heroRunFrames.Length;
                    heroIcon.sprite = heroRunFrames[frameIndex];
                }
                if (heroRect != null)
                {
                    heroRect.anchoredPosition = new Vector2(Mathf.Lerp(-340f, 340f, shownProgress), -68f);
                }
            }

            if (shownProgress >= 0.999f && elapsed >= activeDuration)
            {
                break;
            }
            yield return null;
        }

        if (isGameplayMode && fadeCurtain != null)
        {
            // Chớp sáng vàng trắng nối liền mạch vào hiệu ứng luồng sáng từ trên trời rơi xuống ở Scene Game
            fadeCurtain.color = new Color(1f, 0.97f, 0.84f, 0f);
            yield return FadeCurtain(0f, 1f, 0.35f);
        }
        else
        {
            yield return FadeCurtain(0f, 1f, 0.35f);
        }

        if (loadOp != null)
        {
            loadOp.allowSceneActivation = true;
        }
        else
        {
            SceneManager.LoadScene(activeTargetScene);
        }
    }

    private static string GetDifficultyLabelVi()
    {
        switch (MapSelectionManager.SelectedDifficulty)
        {
            case GameDifficulty.Easy: return "DỄ";
            case GameDifficulty.Hard: return "KHÓ";
            default: return "THƯỜNG";
        }
    }

    private IEnumerator FadeCurtain(float from, float to, float duration)
    {
        if (fadeCurtain == null) yield break;
        Color c = fadeCurtain.color;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            fadeCurtain.color = c;
            yield return null;
        }
        c.a = to;
        fadeCurtain.color = c;
    }

    private void CreateStarfield(Transform parent)
    {
        for (int i = 0; i < 36; i++)
        {
            Vector2 pos = new Vector2(Random.Range(-920f, 920f), Random.Range(-480f, 480f));
            float sz = Random.Range(4f, 9f);
            float alpha = Random.Range(0.25f, 0.78f);
            Image star = CreateUiImage($"Star_{i}", parent, new Color(0.85f, 0.92f, 1f, alpha), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
            star.raycastTarget = false;
        }
    }

    private Image CreateUiImage(string name, Transform parent, Sprite sprite, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        Image img = CreateUiImage(name, parent, color, anchorMin, anchorMax, anchoredPos, sizeDelta);
        img.sprite = sprite;
        return img;
    }

    private Image CreateUiImage(string name, Transform parent, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        Image img = go.AddComponent<Image>();
        img.color = color;
        return img;
    }

    private TMP_Text CreateUiText(string name, Transform parent, string text, float fontSize, Color color, Vector2 anchoredPos, Vector2 sizeDelta, bool useUnicode = false)
    {
        GameObject go = new GameObject(name);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (useUnicode && unicodeFont != null)
        {
            tmp.font = unicodeFont;
        }
        else if (pixelFont != null)
        {
            tmp.font = pixelFont;
        }
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }
}
