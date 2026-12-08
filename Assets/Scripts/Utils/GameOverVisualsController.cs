using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng cấp giao diện Game Over Panel thành bảng tổng kết trận đấu pixel-art đồng bộ với Save Earth:
/// hiển thị màn chơi đạt được, độ khó, thời gian sống sót, kỷ lục cá nhân, cấp độ
/// cùng cụm nút Try Again / Main Menu sắc nét.
/// </summary>
public class GameOverVisualsController : MonoBehaviour
{
    private const float OpenAnimDuration = 0.22f;

    private static readonly Color BackdropBaseColor = new Color(0.04f, 0.01f, 0.03f, 0.86f);
    private static readonly Color CardBorderColor = new Color(0.96f, 0.34f, 0.42f, 0.94f);
    private static readonly Color CardFillColor = new Color(0.08f, 0.03f, 0.07f, 0.97f);
    private static readonly Color SubCardBorderColor = new Color(0.76f, 0.28f, 0.36f, 0.58f);
    private static readonly Color SubCardFillColor = new Color(0.04f, 0.02f, 0.05f, 0.94f);
    private static readonly Color TileBorderColor = new Color(0.55f, 0.24f, 0.32f, 0.48f);
    private static readonly Color TileFillColor = new Color(0.07f, 0.03f, 0.08f, 0.90f);

    private bool isInitialized;
    private Image backdropImage;
    private RectTransform modalCardRect;
    private CanvasGroup modalCanvasGroup;
    private Image cardAuraImage;
    private Image earthIconImage;
    private Sprite[] earthFrames;

    private TMP_FontAsset pixelFont;
    private Material pixelFontMaterial;
    private TMP_FontAsset unicodeFont;

    private TMP_Text stageValueText;
    private TMP_Text timeValueText;
    private TMP_Text recordBadgeText;
    private TMP_Text difficultyValueText;
    private TMP_Text levelValueText;

    private bool pendingHasData;
    private bool pendingIsNewRecord;
    private float pendingBestTime;

    private float openAnimElapsed;
    private bool isAnimatingOpen;
    private float earthAnimTimer;
    private int earthFrameIndex;

    public void Initialize()
    {
        if (isInitialized) return;
        isInitialized = true;

        Sprite squareSprite = ProceduralArtHelper.CreateSquareSprite();
        Sprite diskSprite = ProceduralArtHelper.CreateDiskSprite(48);
        earthFrames = ProceduralArtHelper.CreatePixelEarthFrames(16, 28);

        TMP_Text titleText = FindChildText("Title");
        ResolveTemplateFonts(titleText, FindButtonByNamePart("Restart"));

        backdropImage = GetComponent<Image>();
        PixelModalUIHelper.ConfigureFullScreenBackdrop(GetComponent<RectTransform>(), backdropImage, squareSprite, BackdropBaseColor);

        PixelModalUIHelper.ModalFrameRefs frameRefs = PixelModalUIHelper.CreateFramedModalCard(
            transform,
            "GameOverModalCard",
            new Vector2(860f, 630f),
            CardBorderColor,
            CardFillColor,
            new Color(1f, 0.42f, 0.48f, 0.92f),
            new Color(1f, 0.82f, 0.36f, 0.92f),
            new Color(0.88f, 0.18f, 0.28f, 0.18f),
            squareSprite,
            diskSprite);
        modalCardRect = frameRefs.CardRect;
        modalCanvasGroup = frameRefs.CanvasGroup;
        cardAuraImage = frameRefs.AuraImage;

        BuildHeader(titleText);
        BuildDebriefSection();
        BuildButtonsAndFooter();
    }

    public void SetSummaryData(bool isNewRecord, float bestTime)
    {
        pendingHasData = true;
        pendingIsNewRecord = isNewRecord;
        pendingBestTime = bestTime;
        if (isInitialized && gameObject.activeInHierarchy)
        {
            RefreshDebriefStats();
        }
    }

    private void Awake()
    {
        Initialize();
    }

    private void OnEnable()
    {
        Initialize();
        RefreshDebriefStats();

        openAnimElapsed = 0f;
        isAnimatingOpen = true;
        ApplyOpenAnimationProgress(0f);
    }

    private void Update()
    {
        float unscaledDt = Time.unscaledDeltaTime;

        if (isAnimatingOpen)
        {
            openAnimElapsed += unscaledDt;
            float progress = Mathf.Clamp01(openAnimElapsed / OpenAnimDuration);
            ApplyOpenAnimationProgress(progress);
            if (progress >= 1f)
            {
                isAnimatingOpen = false;
            }
        }

        if (earthIconImage != null && earthFrames != null && earthFrames.Length > 0)
        {
            earthAnimTimer += unscaledDt;
            if (earthAnimTimer >= 0.16f)
            {
                earthAnimTimer -= 0.16f;
                earthFrameIndex = (earthFrameIndex + 1) % earthFrames.Length;
                earthIconImage.sprite = earthFrames[earthFrameIndex];
            }
        }

        if (cardAuraImage != null && !isAnimatingOpen)
        {
            float pulse = 0.15f + 0.06f * Mathf.Sin(Time.unscaledTime * 1.8f);
            cardAuraImage.color = new Color(0.88f, 0.18f, 0.28f, pulse);
        }
    }

    private void ApplyOpenAnimationProgress(float progress)
    {
        float eased = PixelModalUIHelper.EaseOutBack(progress);
        float alpha = Mathf.SmoothStep(0f, 1f, progress);

        if (modalCardRect != null)
        {
            float scale = Mathf.Lerp(0.88f, 1f, eased);
            modalCardRect.localScale = new Vector3(scale, scale, 1f);
        }
        if (modalCanvasGroup != null)
        {
            modalCanvasGroup.alpha = alpha;
        }
        if (backdropImage != null)
        {
            backdropImage.color = new Color(BackdropBaseColor.r, BackdropBaseColor.g, BackdropBaseColor.b, BackdropBaseColor.a * alpha);
        }
    }

    private void BuildHeader(TMP_Text titleText)
    {
        Image pillBg = PixelModalUIHelper.CreateImage(
            "MissionFailedBadge",
            modalCardRect,
            ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, new Color(1f, 0.42f, 0.48f, 0.78f), new Color(0.16f, 0.05f, 0.10f, 0.96f)),
            Color.white,
            new Vector2(0f, 264f),
            new Vector2(410f, 36f));
        pillBg.type = Image.Type.Sliced;
        pillBg.pixelsPerUnitMultiplier = 1.5f;
        pillBg.raycastTarget = false;

        if (earthFrames != null && earthFrames.Length > 0)
        {
            earthIconImage = PixelModalUIHelper.CreateImage("FallenEarthIcon", pillBg.rectTransform, earthFrames[0], new Color(0.86f, 0.48f, 0.52f, 1f), new Vector2(-158f, 0f), new Vector2(24f, 24f));
            earthIconImage.preserveAspect = true;
            earthIconImage.raycastTarget = false;
        }

        TMP_Text badgeText = PixelModalUIHelper.CreateText("FailedBadgeText", pillBg.rectTransform, "SAVE EARTH  -  MISSION FAILED", 18, new Color(1f, 0.74f, 0.76f, 0.98f), new Vector2(14f, 0f), new Vector2(335f, 30f), pixelFont, pixelFontMaterial);
        badgeText.fontStyle = FontStyles.Bold;
        badgeText.characterSpacing = 1.4f;

        if (titleText != null)
        {
            RectTransform rt = titleText.rectTransform;
            rt.SetParent(modalCardRect, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 206f);
            rt.sizeDelta = new Vector2(740f, 78f);

            titleText.text = "GAME OVER";
            titleText.enableAutoSizing = false;
            titleText.fontSize = 64f;
            titleText.fontStyle = FontStyles.Bold;
            titleText.characterSpacing = 6f;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.white;
            titleText.enableVertexGradient = true;
            titleText.colorGradient = new VertexGradient(
                new Color(1f, 1f, 1f, 1f),
                new Color(1f, 1f, 1f, 1f),
                new Color(1f, 0.38f, 0.46f, 1f),
                new Color(1f, 0.38f, 0.46f, 1f));
            titleText.raycastTarget = false;
        }

        TMP_Text subCaption = PixelModalUIHelper.CreateText(
            "DefeatSubtitle",
            modalCardRect,
            "Chiến binh bảo vệ Trái Đất đã ngã xuống giữa vòng vây hắc ám",
            21f,
            new Color(1f, 0.80f, 0.82f, 0.95f),
            new Vector2(0f, 150f),
            new Vector2(760f, 34f),
            unicodeFont != null ? unicodeFont : pixelFont,
            unicodeFont != null ? null : pixelFontMaterial);
        subCaption.fontStyle = FontStyles.Bold;
    }

    private void BuildDebriefSection()
    {
        Image debriefBox = PixelModalUIHelper.CreateImage(
            "MissionDebriefCard",
            modalCardRect,
            ProceduralArtHelper.CreatePixelCardSprite(36, 24, 2, SubCardBorderColor, SubCardFillColor),
            Color.white,
            new Vector2(0f, 20f),
            new Vector2(764f, 212f));
        debriefBox.type = Image.Type.Sliced;
        debriefBox.pixelsPerUnitMultiplier = 1.5f;
        debriefBox.raycastTarget = false;

        TMP_Text header = PixelModalUIHelper.CreateText("DebriefHeader", debriefBox.rectTransform, "MISSION DEBRIEF", 20f, new Color(1f, 0.84f, 0.38f, 0.98f), new Vector2(0f, 80f), new Vector2(400f, 28f), pixelFont, pixelFontMaterial);
        header.fontStyle = FontStyles.Bold;
        header.characterSpacing = 3f;

        stageValueText = CreateStatTile(debriefBox.rectTransform, "StageTile", "STAGE REACHED", new Vector2(-180f, 24f), new Color(0.55f, 0.90f, 1f, 1f));
        timeValueText = CreateStatTile(debriefBox.rectTransform, "TimeTile", "SURVIVAL TIME", new Vector2(180f, 24f), new Color(1f, 0.92f, 0.56f, 1f), out recordBadgeText);

        difficultyValueText = CreateStatTile(debriefBox.rectTransform, "DifficultyTile", "DIFFICULTY", new Vector2(-180f, -54f), Color.white);
        levelValueText = CreateStatTile(debriefBox.rectTransform, "LevelTile", "HERO LEVEL", new Vector2(180f, -54f), new Color(0.46f, 0.96f, 0.72f, 1f));
    }

    private TMP_Text CreateStatTile(RectTransform parent, string tileName, string caption, Vector2 pos, Color valueColor)
    {
        return CreateStatTile(parent, tileName, caption, pos, valueColor, out _);
    }

    private TMP_Text CreateStatTile(RectTransform parent, string tileName, string caption, Vector2 pos, Color valueColor, out TMP_Text noteText)
    {
        Image tileBg = PixelModalUIHelper.CreateImage(
            tileName,
            parent,
            ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, TileBorderColor, TileFillColor),
            Color.white,
            pos,
            new Vector2(342f, 66f));
        tileBg.type = Image.Type.Sliced;
        tileBg.pixelsPerUnitMultiplier = 1.5f;
        tileBg.raycastTarget = false;

        TMP_Text label = PixelModalUIHelper.CreateText("Label", tileBg.rectTransform, caption, 14f, new Color(0.76f, 0.66f, 0.78f, 0.92f), new Vector2(0f, 20f), new Vector2(316f, 18f), pixelFont, pixelFontMaterial);
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 1.2f;

        TMP_Text value = PixelModalUIHelper.CreateText("Value", tileBg.rectTransform, "-", 25f, valueColor, new Vector2(0f, -4f), new Vector2(316f, 28f), pixelFont, pixelFontMaterial);
        value.fontStyle = FontStyles.Bold;
        value.textWrappingMode = TextWrappingModes.NoWrap;
        value.enableAutoSizing = true;
        value.fontSizeMin = 15f;
        value.fontSizeMax = 25f;

        noteText = PixelModalUIHelper.CreateText("Note", tileBg.rectTransform, "", 12f, new Color(1f, 0.84f, 0.32f, 1f), new Vector2(0f, -22f), new Vector2(316f, 16f), pixelFont, pixelFontMaterial);
        noteText.fontStyle = FontStyles.Bold;
        return value;
    }

    private void BuildButtonsAndFooter()
    {
        Button restartButton = FindButtonByNamePart("Restart");
        Button mainMenuButton = FindButtonByNamePart("Main Menu");

        if (restartButton != null)
        {
            restartButton.transform.SetParent(modalCardRect, false);
            PixelModalUIHelper.ConfigureActionButton(
                restartButton,
                "TRY AGAIN",
                new Color(0.10f, 0.44f, 0.31f, 1f),
                new Color(0.36f, 1f, 0.72f, 1f),
                new Color(0.95f, 1f, 0.97f, 1f),
                new Vector2(-178f, -148f),
                new Vector2(336f, 74f),
                31f);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.transform.SetParent(modalCardRect, false);
            PixelModalUIHelper.ConfigureActionButton(
                mainMenuButton,
                "MAIN MENU",
                new Color(0.30f, 0.10f, 0.15f, 1f),
                new Color(1f, 0.46f, 0.54f, 1f),
                new Color(1f, 0.92f, 0.94f, 1f),
                new Vector2(178f, -148f),
                new Vector2(336f, 74f),
                31f);
        }

        TMP_Text footerTip = PixelModalUIHelper.CreateText(
            "FooterEncourageText",
            modalCardRect,
            "Mỗi thất bại là một bước tiến — Hãy thử lại và giải cứu Trái Đất!",
            19f,
            new Color(0.78f, 0.70f, 0.80f, 0.90f),
            new Vector2(0f, -238f),
            new Vector2(760f, 34f),
            unicodeFont != null ? unicodeFont : pixelFont,
            unicodeFont != null ? null : pixelFontMaterial);
        footerTip.fontStyle = FontStyles.Normal;
    }

    private void RefreshDebriefStats()
    {
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        int totalStages = spawner != null ? spawner.TotalStages : 3;
        int currentStage = Mathf.Clamp(MapSelectionManager.SelectedMapIndex + 1, 1, totalStages);
        string stageName = spawner != null ? spawner.CurrentStageName : "";
        if (stageValueText != null)
        {
            stageValueText.text = string.IsNullOrEmpty(stageName)
                ? $"STAGE {currentStage}/{totalStages}"
                : $"{currentStage}/{totalStages} - {stageName.ToUpper()}";
        }

        float survival = GameManager.Instance != null ? GameManager.Instance.gameTime : 0f;
        if (timeValueText != null)
        {
            timeValueText.text = LeaderboardManager.FormatTime(survival);
        }

        if (recordBadgeText != null)
        {
            if (pendingHasData && pendingIsNewRecord)
            {
                recordBadgeText.text = "NEW BEST RECORD!";
                recordBadgeText.color = new Color(1f, 0.86f, 0.30f, 1f);
            }
            else
            {
                float best = pendingBestTime;
                if (best <= 0f)
                {
                    var top = LeaderboardManager.GetTopTimes(MapSelectionManager.SelectedDifficulty);
                    if (top.Count > 0) best = top[0];
                }
                recordBadgeText.text = best > 0f ? $"BEST: {LeaderboardManager.FormatTime(best)}" : "";
                recordBadgeText.color = new Color(0.72f, 0.80f, 0.92f, 0.85f);
            }
        }

        if (difficultyValueText != null)
        {
            GameDifficulty diff = MapSelectionManager.SelectedDifficulty;
            difficultyValueText.text = diff.ToString().ToUpper();
            difficultyValueText.color = diff == GameDifficulty.Easy
                ? new Color(0.45f, 0.96f, 0.65f, 1f)
                : (diff == GameDifficulty.Hard ? new Color(1f, 0.48f, 0.42f, 1f) : new Color(0.45f, 0.88f, 1f, 1f));
        }

        if (levelValueText != null)
        {
            int lv = PlayerController.Instance != null ? PlayerController.Instance.currentLevel : 1;
            levelValueText.text = $"LV {lv}";
        }
    }

    private void ResolveTemplateFonts(TMP_Text primaryText, Button fallbackButton)
    {
        if (primaryText != null && primaryText.font != null)
        {
            pixelFont = primaryText.font;
            pixelFontMaterial = primaryText.fontSharedMaterial;
        }
        else if (fallbackButton != null)
        {
            TMP_Text btnText = fallbackButton.GetComponentInChildren<TMP_Text>(true);
            if (btnText != null && btnText.font != null)
            {
                pixelFont = btnText.font;
                pixelFontMaterial = btnText.fontSharedMaterial;
            }
        }

        unicodeFont = RuntimeFontHelper.GetUnicodeTmpFont();
        if (pixelFont != null)
        {
            RuntimeFontHelper.RegisterVietnameseFallback(pixelFont);
        }
    }

    private TMP_Text FindChildText(string childName)
    {
        Transform t = transform.Find(childName);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    private Button FindButtonByNamePart(string namePart)
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null && buttons[i].gameObject.name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return buttons[i];
            }
        }
        return null;
    }
}
