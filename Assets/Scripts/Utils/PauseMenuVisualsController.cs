using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng cấp giao diện Pause Panel thành bảng modal pixel-art đồng bộ với Save Earth:
/// nền tối mờ toàn màn hình, thẻ viền pixel phát sáng, tóm tắt màn chơi trực tiếp,
/// cụm chỉnh âm lượng hiển thị % theo thời gian thực và bộ nút Resume / Restart / Main Menu.
/// </summary>
public class PauseMenuVisualsController : MonoBehaviour
{
    private const float OpenAnimDuration = 0.16f;

    private static readonly Color BackdropBaseColor = new Color(0.02f, 0.04f, 0.10f, 0.80f);
    private static readonly Color CardBorderColor = new Color(0.42f, 0.86f, 1f, 0.94f);
    private static readonly Color CardFillColor = new Color(0.05f, 0.09f, 0.21f, 0.97f);
    private static readonly Color SubCardBorderColor = new Color(0.28f, 0.56f, 0.86f, 0.60f);
    private static readonly Color SubCardFillColor = new Color(0.03f, 0.06f, 0.14f, 0.94f);

    private bool isInitialized;
    private Image backdropImage;
    private RectTransform modalCardRect;
    private CanvasGroup modalCanvasGroup;
    private Image cardAuraImage;
    private Image earthIconImage;
    private Sprite[] earthFrames;

    private TMP_Text statsSummaryText;
    private TMP_Text footerHintText;
    private TMP_Text musicPercentText;
    private TMP_Text sfxPercentText;

    private AudioSettingsUI audioSettings;
    private FilledVolumeBar musicBar;
    private FilledVolumeBar sfxBar;
    private TMP_FontAsset uiFont;
    private Material uiFontMaterial;

    private Sprite squareSprite;
    private float openAnimElapsed;
    private bool isAnimatingOpen;
    private float earthAnimTimer;
    private int earthFrameIndex;

    public void Initialize()
    {
        if (isInitialized) return;
        isInitialized = true;

        squareSprite = ProceduralArtHelper.CreateSquareSprite();
        Sprite diskSprite = ProceduralArtHelper.CreateDiskSprite(48);
        earthFrames = ProceduralArtHelper.CreatePixelEarthFrames(16, 28);

        audioSettings = GetComponent<AudioSettingsUI>();
        TMP_Text titleText = FindChildText("Title");
        TMP_Text legacyHintText = FindChildText("Title (1)");
        TMP_Text musicLabel = FindChildText("Music Label");
        TMP_Text sfxLabel = FindChildText("SFX Label");
        Button mainMenuButton = FindMainMenuButton();

        musicBar = audioSettings != null && audioSettings.musicBar != null
            ? audioSettings.musicBar
            : FindChildComponent<FilledVolumeBar>("MusicSlider");
        sfxBar = audioSettings != null && audioSettings.sfxBar != null
            ? audioSettings.sfxBar
            : FindChildComponent<FilledVolumeBar>("SFXSlider");

        ResolveTemplateFont(titleText, mainMenuButton);

        backdropImage = GetComponent<Image>();
        PixelModalUIHelper.ConfigureFullScreenBackdrop(GetComponent<RectTransform>(), backdropImage, squareSprite, BackdropBaseColor);

        PixelModalUIHelper.ModalFrameRefs frameRefs = PixelModalUIHelper.CreateFramedModalCard(
            transform,
            "PauseModalCard",
            new Vector2(860f, 640f),
            CardBorderColor,
            CardFillColor,
            new Color(0.40f, 0.92f, 1f, 0.90f),
            new Color(1f, 0.84f, 0.34f, 0.92f),
            new Color(0.22f, 0.72f, 1f, 0.16f),
            squareSprite,
            diskSprite);
        modalCardRect = frameRefs.CardRect;
        modalCanvasGroup = frameRefs.CanvasGroup;
        cardAuraImage = frameRefs.AuraImage;

        BuildHeader(titleText);
        BuildRunStatsStrip();
        BuildAudioSection(musicLabel, sfxLabel);
        BuildActionButtons(mainMenuButton, legacyHintText);
    }

    private void Awake()
    {
        Initialize();
    }

    private void OnEnable()
    {
        Initialize();
        RefreshRunSummary();
        BindAudioPercentReadouts(true);
        UpdateHintForPlatform();

        openAnimElapsed = 0f;
        isAnimatingOpen = true;
        ApplyOpenAnimationProgress(0f);
    }

    private void OnDisable()
    {
        BindAudioPercentReadouts(false);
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
            if (earthAnimTimer >= 0.12f)
            {
                earthAnimTimer -= 0.12f;
                earthFrameIndex = (earthFrameIndex + 1) % earthFrames.Length;
                earthIconImage.sprite = earthFrames[earthFrameIndex];
            }
        }

        if (cardAuraImage != null && !isAnimatingOpen)
        {
            float pulse = 0.14f + 0.05f * Mathf.Sin(Time.unscaledTime * 2.1f);
            cardAuraImage.color = new Color(0.22f, 0.72f, 1f, pulse);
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
            "MissionBadge",
            modalCardRect,
            ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, new Color(0.38f, 0.80f, 1f, 0.72f), new Color(0.06f, 0.13f, 0.28f, 0.96f)),
            Color.white,
            new Vector2(0f, 268f),
            new Vector2(360f, 36f));
        pillBg.type = Image.Type.Sliced;
        pillBg.pixelsPerUnitMultiplier = 1.5f;
        pillBg.raycastTarget = false;

        if (earthFrames != null && earthFrames.Length > 0)
        {
            earthIconImage = PixelModalUIHelper.CreateImage("MissionEarthIcon", pillBg.rectTransform, earthFrames[0], Color.white, new Vector2(-132f, 0f), new Vector2(24f, 24f));
            earthIconImage.preserveAspect = true;
            earthIconImage.raycastTarget = false;
        }

        TMP_Text badgeText = PixelModalUIHelper.CreateText("MissionBadgeText", pillBg.rectTransform, "SAVE EARTH  -  PAUSED", 18, new Color(0.66f, 0.93f, 1f, 0.98f), new Vector2(14f, 0f), new Vector2(290f, 30f), uiFont, uiFontMaterial);
        badgeText.fontStyle = FontStyles.Bold;
        badgeText.characterSpacing = 1.5f;

        if (titleText != null)
        {
            RectTransform rt = titleText.rectTransform;
            rt.SetParent(modalCardRect, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 210f);
            rt.sizeDelta = new Vector2(740f, 76f);

            titleText.text = "PAUSED";
            titleText.enableAutoSizing = false;
            titleText.fontSize = 62f;
            titleText.fontStyle = FontStyles.Bold;
            titleText.characterSpacing = 6f;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = Color.white;
            titleText.enableVertexGradient = true;
            titleText.colorGradient = new VertexGradient(
                new Color(1f, 1f, 1f, 1f),
                new Color(1f, 1f, 1f, 1f),
                new Color(0.52f, 0.90f, 1f, 1f),
                new Color(0.52f, 0.90f, 1f, 1f));
            titleText.raycastTarget = false;
        }
    }

    private void BuildRunStatsStrip()
    {
        Image stripBg = PixelModalUIHelper.CreateImage(
            "RunStatsStrip",
            modalCardRect,
            ProceduralArtHelper.CreatePixelCardSprite(36, 18, 2, SubCardBorderColor, SubCardFillColor),
            Color.white,
            new Vector2(0f, 146f),
            new Vector2(760f, 44f));
        stripBg.type = Image.Type.Sliced;
        stripBg.pixelsPerUnitMultiplier = 1.5f;
        stripBg.raycastTarget = false;

        statsSummaryText = PixelModalUIHelper.CreateText("RunStatsText", stripBg.rectTransform, "STAGE 1/3  |  NORMAL  |  LV 1  |  0:00", 21, new Color(0.88f, 0.95f, 1f, 0.98f), Vector2.zero, new Vector2(736f, 36f), uiFont, uiFontMaterial);
        statsSummaryText.fontStyle = FontStyles.Bold;
        statsSummaryText.characterSpacing = 1f;
        statsSummaryText.textWrappingMode = TextWrappingModes.NoWrap;
        statsSummaryText.enableAutoSizing = true;
        statsSummaryText.fontSizeMin = 14f;
        statsSummaryText.fontSizeMax = 21f;
    }

    private void BuildAudioSection(TMP_Text musicLabel, TMP_Text sfxLabel)
    {
        Image audioBox = PixelModalUIHelper.CreateImage(
            "AudioSettingsCard",
            modalCardRect,
            ProceduralArtHelper.CreatePixelCardSprite(36, 24, 2, SubCardBorderColor, SubCardFillColor),
            Color.white,
            new Vector2(0f, 16f),
            new Vector2(760f, 174f));
        audioBox.type = Image.Type.Sliced;
        audioBox.pixelsPerUnitMultiplier = 1.5f;
        audioBox.raycastTarget = false;

        TMP_Text sectionHeader = PixelModalUIHelper.CreateText("AudioHeader", audioBox.rectTransform, "AUDIO SETTINGS", 21, new Color(1f, 0.86f, 0.42f, 0.98f), new Vector2(0f, 58f), new Vector2(400f, 30f), uiFont, uiFontMaterial);
        sectionHeader.fontStyle = FontStyles.Bold;
        sectionHeader.characterSpacing = 3f;

        StyleAudioRow(audioBox.rectTransform, musicLabel, musicBar, "MUSIC", 8f, new Color(0.25f, 0.90f, 0.65f, 1f), out musicPercentText);
        StyleAudioRow(audioBox.rectTransform, sfxLabel, sfxBar, "SFX", -48f, new Color(0.32f, 0.84f, 1f, 1f), out sfxPercentText);
    }

    private void StyleAudioRow(
        RectTransform parent,
        TMP_Text label,
        FilledVolumeBar bar,
        string labelText,
        float rowY,
        Color accentColor,
        out TMP_Text percentText)
    {
        if (label != null)
        {
            RectTransform lrt = label.rectTransform;
            lrt.SetParent(parent, false);
            lrt.anchorMin = new Vector2(0.5f, 0.5f);
            lrt.anchorMax = new Vector2(0.5f, 0.5f);
            lrt.anchoredPosition = new Vector2(-264f, rowY);
            lrt.sizeDelta = new Vector2(140f, 42f);

            label.text = labelText;
            label.enableAutoSizing = false;
            label.fontSize = 27f;
            label.fontStyle = FontStyles.Bold;
            label.color = new Color(0.90f, 0.96f, 1f, 1f);
            label.alignment = TextAlignmentOptions.MidlineRight;
            label.raycastTarget = false;
        }

        if (bar != null)
        {
            RectTransform brt = bar.GetComponent<RectTransform>();
            brt.SetParent(parent, false);
            brt.anchorMin = new Vector2(0.5f, 0.5f);
            brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = new Vector2(18f, rowY);
            brt.sizeDelta = new Vector2(390f, 32f);

            Image frame = PixelModalUIHelper.CreateImage(
                labelText + "BarFrame",
                brt,
                ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, new Color(0.45f, 0.82f, 1f, 0.78f), Color.clear),
                Color.white,
                Vector2.zero,
                new Vector2(398f, 40f));
            frame.type = Image.Type.Sliced;
            frame.pixelsPerUnitMultiplier = 2f;
            frame.raycastTarget = false;
            frame.transform.SetAsLastSibling();

            Image[] childImages = bar.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < childImages.Length; i++)
            {
                Image img = childImages[i];
                if (img != null && img != frame && img.type == Image.Type.Filled)
                {
                    img.color = accentColor;
                }
            }
        }

        percentText = PixelModalUIHelper.CreateText(labelText + "PercentText", parent, "100%", 24, accentColor, new Vector2(288f, rowY), new Vector2(110f, 40f), uiFont, uiFontMaterial);
        percentText.fontStyle = FontStyles.Bold;
        percentText.alignment = TextAlignmentOptions.MidlineLeft;
    }

    private void BuildActionButtons(Button mainMenuButton, TMP_Text legacyHintText)
    {
        if (mainMenuButton != null)
        {
            GameObject resumeObj = Instantiate(mainMenuButton.gameObject, modalCardRect);
            resumeObj.name = "ResumeButton";
            Button resumeButton = resumeObj.GetComponent<Button>();
            resumeButton.onClick = new Button.ButtonClickedEvent();
            resumeButton.onClick.AddListener(OnResumeClicked);
            PixelModalUIHelper.ConfigureActionButton(
                resumeButton,
                "RESUME",
                new Color(0.10f, 0.44f, 0.31f, 1f),
                new Color(0.36f, 1f, 0.72f, 1f),
                new Color(0.95f, 1f, 0.97f, 1f),
                new Vector2(0f, -124f),
                new Vector2(440f, 72f),
                34f);

            GameObject restartObj = Instantiate(mainMenuButton.gameObject, modalCardRect);
            restartObj.name = "RestartButton";
            Button restartButton = restartObj.GetComponent<Button>();
            restartButton.onClick = new Button.ButtonClickedEvent();
            restartButton.onClick.AddListener(OnRestartClicked);
            PixelModalUIHelper.ConfigureActionButton(
                restartButton,
                "RESTART",
                new Color(0.30f, 0.20f, 0.07f, 1f),
                new Color(1f, 0.80f, 0.30f, 1f),
                new Color(1f, 0.96f, 0.84f, 1f),
                new Vector2(-172f, -212f),
                new Vector2(324f, 62f),
                27f);

            mainMenuButton.transform.SetParent(modalCardRect, false);
            PixelModalUIHelper.ConfigureActionButton(
                mainMenuButton,
                "MAIN MENU",
                new Color(0.30f, 0.10f, 0.15f, 1f),
                new Color(1f, 0.46f, 0.54f, 1f),
                new Color(1f, 0.92f, 0.94f, 1f),
                new Vector2(172f, -212f),
                new Vector2(324f, 62f),
                27f);
        }

        if (legacyHintText != null)
        {
            RectTransform hrt = legacyHintText.rectTransform;
            hrt.SetParent(modalCardRect, false);
            hrt.anchorMin = new Vector2(0.5f, 0.5f);
            hrt.anchorMax = new Vector2(0.5f, 0.5f);
            hrt.anchoredPosition = new Vector2(0f, -278f);
            hrt.sizeDelta = new Vector2(700f, 34f);

            legacyHintText.enableAutoSizing = false;
            legacyHintText.fontSize = 19f;
            legacyHintText.color = new Color(0.62f, 0.76f, 0.92f, 0.90f);
            legacyHintText.alignment = TextAlignmentOptions.Center;
            legacyHintText.raycastTarget = false;
            footerHintText = legacyHintText;
            UpdateHintForPlatform();
        }
    }

    private void OnResumeClicked()
    {
        GameManager.Instance?.Pause();
    }

    private void OnRestartClicked()
    {
        GameManager.Instance?.Restart();
    }

    private void RefreshRunSummary()
    {
        if (statsSummaryText == null) return;

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        int totalStages = spawner != null ? spawner.TotalStages : 3;
        int currentStage = Mathf.Clamp(MapSelectionManager.SelectedMapIndex + 1, 1, totalStages);
        string difficulty = MapSelectionManager.SelectedDifficulty.ToString().ToUpper();
        string formattedTime = GameManager.Instance != null ? LeaderboardManager.FormatTime(GameManager.Instance.gameTime) : "0:00";

        int level = PlayerController.Instance != null ? PlayerController.Instance.currentLevel : 1;
        string hpText = PlayerController.Instance != null
            ? $"{PlayerController.Instance.playerHealth:0.#}/{PlayerController.Instance.playerMaxHealth:0.#}"
            : "-/-";

        statsSummaryText.text = $"STAGE {currentStage}/{totalStages}  |  {difficulty}  |  LV {level}  |  TIME {formattedTime}  |  HP {hpText}";
    }

    private void UpdateHintForPlatform()
    {
        if (footerHintText == null) return;
        footerHintText.text = Application.isMobilePlatform
            ? "TAP RESUME TO RETURN TO BATTLE"
            : "PRESS ESC OR P TO RESUME";
    }

    private void BindAudioPercentReadouts(bool subscribe)
    {
        if (musicBar != null)
        {
            musicBar.OnValueChanged -= HandleMusicChanged;
            if (subscribe)
            {
                musicBar.OnValueChanged += HandleMusicChanged;
                string param = audioSettings != null ? audioSettings.musicParamName : "MusicVol";
                HandleMusicChanged(PlayerPrefs.GetFloat(param, musicBar.Value));
            }
        }
        if (sfxBar != null)
        {
            sfxBar.OnValueChanged -= HandleSfxChanged;
            if (subscribe)
            {
                sfxBar.OnValueChanged += HandleSfxChanged;
                string param = audioSettings != null ? audioSettings.sfxParamName : "SFXVol";
                HandleSfxChanged(PlayerPrefs.GetFloat(param, sfxBar.Value));
            }
        }
    }

    private void HandleMusicChanged(float value)
    {
        if (musicPercentText != null)
        {
            musicPercentText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
        }
    }

    private void HandleSfxChanged(float value)
    {
        if (sfxPercentText != null)
        {
            sfxPercentText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
        }
    }

    private void ResolveTemplateFont(TMP_Text primaryText, Button fallbackButton)
    {
        if (primaryText != null && primaryText.font != null)
        {
            uiFont = primaryText.font;
            uiFontMaterial = primaryText.fontSharedMaterial;
            return;
        }
        if (fallbackButton != null)
        {
            TMP_Text btnText = fallbackButton.GetComponentInChildren<TMP_Text>(true);
            if (btnText != null && btnText.font != null)
            {
                uiFont = btnText.font;
                uiFontMaterial = btnText.fontSharedMaterial;
            }
        }
    }

    private TMP_Text FindChildText(string childName)
    {
        Transform t = transform.Find(childName);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    private T FindChildComponent<T>(string childName) where T : Component
    {
        Transform t = transform.Find(childName);
        return t != null ? t.GetComponent<T>() : null;
    }

    private Button FindMainMenuButton()
    {
        Transform t = transform.Find("Main Menu Button");
        if (t != null && t.TryGetComponent(out Button btn)) return btn;
        return GetComponentInChildren<Button>(true);
    }
}
