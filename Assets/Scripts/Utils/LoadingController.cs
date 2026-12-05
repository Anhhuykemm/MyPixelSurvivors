using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Màn hình Loading khởi động đầu game: cấu hình FPS/điện thoại,
/// chạy hiệu ứng nhân vật cùng thanh tiến trình Image Filled và chuyển sang OpeningCutscene.
/// </summary>
public class LoadingController : MonoBehaviour
{
    [Header("Next Scene")]
    [SerializeField] private string nextSceneName = "OpeningCutscene";
    [SerializeField] private float minDisplayDuration = 2.35f;

    [Header("Visuals & Font")]
    [SerializeField] private TMP_FontAsset pixelFont;
    [SerializeField] private Sprite barBgSprite;
    [SerializeField] private Sprite barFillSprite;
    [SerializeField] private Sprite[] heroRunFrames;

    private Image progressFillImage;
    private TMP_Text statusLabel;
    private TMP_Text percentLabel;
    private Image heroIcon;
    private RectTransform heroRect;
    private Image fadeCurtain;

    private static readonly string[] LoadingTips =
    {
        "AWAKENING EARTH'S LAST CHAMPION...",
        "SUMMONING THREE ELEMENTAL GUARDIANS...",
        "PREPARING LAUNCH TO SAVE EARTH..."
    };

    private void Awake()
    {
        Application.targetFrameRate = 60;
        if (Application.isMobilePlatform)
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
        Time.timeScale = 1f;
    }

    private void Start()
    {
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

        // Nền tối sâu + dải ánh sáng nhẹ ở giữa
        Image bg = CreateUiImage("Backdrop", root, new Color(0.043f, 0.055f, 0.102f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        bg.raycastTarget = false;

        CreateStarfield(root);

        // Tiêu đề game
        TMP_Text title = CreateUiText("GameTitle", root, "SAVE EARTH", 96, new Color(1f, 0.85f, 0.34f, 1f), new Vector2(0f, 165f), new Vector2(1400f, 120f));
        title.fontStyle = FontStyles.Bold;

        TMP_Text sub = CreateUiText("Subtitle", root, "THREE GUARDIANS THREATEN OUR PLANET", 32, new Color(0.68f, 0.78f, 0.96f, 0.92f), new Vector2(0f, 88f), new Vector2(1100f, 55f));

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

        progressFillImage = CreateUiImage("BarFill", barContainer, new Color(0.28f, 0.88f, 0.96f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        progressFillImage.sprite = barFillSprite;
        progressFillImage.type = Image.Type.Filled;
        progressFillImage.fillMethod = Image.FillMethod.Horizontal;
        progressFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        progressFillImage.fillAmount = 0f;
        progressFillImage.raycastTarget = false;

        statusLabel = CreateUiText("StatusText", root, LoadingTips[0], 30, new Color(0.88f, 0.93f, 1f, 0.9f), new Vector2(0f, -220f), new Vector2(900f, 50f));
        percentLabel = CreateUiText("PercentText", root, "0%", 28, new Color(1f, 0.9f, 0.45f, 1f), new Vector2(0f, -155f), new Vector2(180f, 44f));

        fadeCurtain = CreateUiImage("FadeCurtain", root, new Color(0f, 0f, 0f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fadeCurtain.raycastTarget = false;
    }

    private IEnumerator LoadNextSceneRoutine()
    {
        yield return FadeCurtain(1f, 0f, 0.35f);

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(nextSceneName);
        if (loadOp != null)
        {
            loadOp.allowSceneActivation = false;
        }

        float elapsed = 0f;
        int frameIndex = 0;
        float animTimer = 0f;

        while (true)
        {
            elapsed += Time.unscaledDeltaTime;
            float timeProgress = Mathf.Clamp01(elapsed / Mathf.Max(0.5f, minDisplayDuration));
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
                int tipIdx = Mathf.Clamp(Mathf.FloorToInt(shownProgress * LoadingTips.Length), 0, LoadingTips.Length - 1);
                statusLabel.text = LoadingTips[tipIdx];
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

            if (shownProgress >= 0.999f && elapsed >= minDisplayDuration)
            {
                break;
            }
            yield return null;
        }

        yield return FadeCurtain(0f, 1f, 0.35f);

        if (loadOp != null)
        {
            loadOp.allowSceneActivation = true;
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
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

    private TMP_Text CreateUiText(string name, Transform parent, string text, float fontSize, Color color, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (pixelFont != null) tmp.font = pixelFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        return tmp;
    }
}
