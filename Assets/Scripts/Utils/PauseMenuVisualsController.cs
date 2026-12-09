using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng cấp giao diện Pause Panel theo phong cách cửa sổ pixel Pokémon GBA/DS:
/// màu sắc tiết chế (xanh thép - kem - rêu), phông chữ lớn dễ đọc,
/// thanh âm lượng chỉnh bằng kéo/bấm và các nút pixel có con trỏ ▶.
/// </summary>
public class PauseMenuVisualsController : MonoBehaviour
{
    private const float OpenAnimDuration = 0.14f;

    private static readonly Color BackdropBaseColor = new Color(0.02f, 0.04f, 0.09f, 0.82f);
    private static readonly Color BarFillSage = new Color(0.38f, 0.72f, 0.52f, 1f);

    private bool isInitialized;
    private Image backdropImage;
    private RectTransform modalCardRect;
    private CanvasGroup modalCanvasGroup;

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

    public void Initialize()
    {
        if (isInitialized) return;
        isInitialized = true;

        squareSprite = ProceduralArtHelper.CreateSquareSprite();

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

        PixelModalUIHelper.ModalFrameRefs frameRefs = PixelModalUIHelper.CreatePokemonModalCard(
            transform,
            "PauseModalCard",
            new Vector2(880f, 640f));
        modalCardRect = frameRefs.CardRect;
        modalCanvasGroup = frameRefs.CanvasGroup;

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
        if (!isAnimatingOpen) return;

        openAnimElapsed += Time.unscaledDeltaTime;
        float progress = Mathf.Clamp01(openAnimElapsed / OpenAnimDuration);
        ApplyOpenAnimationProgress(progress);
        if (progress >= 1f)
        {
            isAnimatingOpen = false;
        }
    }

    private void ApplyOpenAnimationProgress(float progress)
    {
        float eased = Mathf.SmoothStep(0f, 1f, progress);

        if (modalCardRect != null)
        {
            float scale = Mathf.Lerp(0.94f, 1f, eased);
            modalCardRect.localScale = new Vector3(scale, scale, 1f);
        }
        if (modalCanvasGroup != null)
        {
            modalCanvasGroup.alpha = eased;
        }
        if (backdropImage != null)
        {
            backdropImage.color = new Color(BackdropBaseColor.r, BackdropBaseColor.g, BackdropBaseColor.b, BackdropBaseColor.a * eased);
        }
    }

    private void BuildHeader(TMP_Text titleText)
    {
        if (titleText == null) return;

        RectTransform rt = titleText.rectTransform;
        rt.SetParent(modalCardRect, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 242f);
        rt.sizeDelta = new Vector2(760f, 80f);

        titleText.text = "PAUSED";
        titleText.enableAutoSizing = false;
        titleText.fontSize = 68f;
        titleText.fontStyle = FontStyles.Bold;
        titleText.characterSpacing = 5f;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.enableVertexGradient = false;
        titleText.color = PixelModalUIHelper.PaletteCreamWhite;
        titleText.raycastTarget = false;
        PixelModalUIHelper.ApplyPixelShadow(titleText, new Vector2(3f, -3f));
    }

    private void BuildRunStatsStrip()
    {
        Image stripBg = PixelModalUIHelper.CreateImage(
            "RunStatsStrip",
            modalCardRect,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            new Vector2(0f, 166f),
            new Vector2(780f, 58f));
        stripBg.type = Image.Type.Sliced;
        stripBg.pixelsPerUnitMultiplier = 2.2f;
        stripBg.raycastTarget = false;

        statsSummaryText = PixelModalUIHelper.CreateText("RunStatsText", stripBg.rectTransform, "STAGE 1/3  |  NORMAL  |  LV 1  |  0:00", 24f, PixelModalUIHelper.PaletteCreamWhite, Vector2.zero, new Vector2(748f, 40f), uiFont, uiFontMaterial);
        statsSummaryText.fontStyle = FontStyles.Bold;
        statsSummaryText.characterSpacing = 1f;
        statsSummaryText.textWrappingMode = TextWrappingModes.NoWrap;
        statsSummaryText.enableAutoSizing = true;
        statsSummaryText.fontSizeMin = 16f;
        statsSummaryText.fontSizeMax = 24f;
        PixelModalUIHelper.ApplyPixelShadow(statsSummaryText);
    }

    private void BuildAudioSection(TMP_Text musicLabel, TMP_Text sfxLabel)
    {
        Image audioBox = PixelModalUIHelper.CreateImage(
            "AudioSettingsCard",
            modalCardRect,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            new Vector2(0f, 22f),
            new Vector2(780f, 192f));
        audioBox.type = Image.Type.Sliced;
        audioBox.pixelsPerUnitMultiplier = 1.6f;
        audioBox.raycastTarget = false;

        TMP_Text sectionHeader = PixelModalUIHelper.CreateText("AudioHeader", audioBox.rectTransform, "AUDIO SETTINGS", 24f, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, 64f), new Vector2(440f, 34f), uiFont, uiFontMaterial);
        sectionHeader.fontStyle = FontStyles.Bold;
        sectionHeader.characterSpacing = 2.5f;
        PixelModalUIHelper.ApplyPixelShadow(sectionHeader);

        Image divider = PixelModalUIHelper.CreateImage("AudioDivider", audioBox.rectTransform, squareSprite, new Color(0.56f, 0.68f, 0.80f, 0.36f), new Vector2(0f, 40f), new Vector2(724f, 2f));
        divider.raycastTarget = false;

        StyleAudioRow(audioBox.rectTransform, musicLabel, musicBar, "MUSIC", 4f, out musicPercentText);
        StyleAudioRow(audioBox.rectTransform, sfxLabel, sfxBar, "SFX", -52f, out sfxPercentText);
    }

    private void StyleAudioRow(
        RectTransform parent,
        TMP_Text label,
        FilledVolumeBar bar,
        string labelText,
        float rowY,
        out TMP_Text percentText)
    {
        if (label != null)
        {
            RectTransform lrt = label.rectTransform;
            lrt.SetParent(parent, false);
            lrt.anchorMin = new Vector2(0.5f, 0.5f);
            lrt.anchorMax = new Vector2(0.5f, 0.5f);
            lrt.anchoredPosition = new Vector2(-268f, rowY);
            lrt.sizeDelta = new Vector2(144f, 44f);

            label.text = labelText;
            label.enableAutoSizing = false;
            label.fontSize = 30f;
            label.fontStyle = FontStyles.Bold;
            label.color = PixelModalUIHelper.PaletteCreamWhite;
            label.alignment = TextAlignmentOptions.MidlineRight;
            label.raycastTarget = false;
            PixelModalUIHelper.ApplyPixelShadow(label);
        }

        if (bar != null)
        {
            RectTransform brt = bar.GetComponent<RectTransform>();
            brt.SetParent(parent, false);
            brt.anchorMin = new Vector2(0.5f, 0.5f);
            brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = new Vector2(18f, rowY);
            brt.sizeDelta = new Vector2(390f, 34f);

            Image frame = PixelModalUIHelper.CreateImage(
                labelText + "BarFrame",
                brt,
                ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, PixelModalUIHelper.PaletteSubRimLight, Color.clear),
                Color.white,
                Vector2.zero,
                new Vector2(398f, 42f));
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
                    img.color = BarFillSage;
                }
            }
        }

        percentText = PixelModalUIHelper.CreateText(labelText + "PercentText", parent, "100%", 28f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(292f, rowY), new Vector2(118f, 44f), uiFont, uiFontMaterial);
        percentText.fontStyle = FontStyles.Bold;
        percentText.alignment = TextAlignmentOptions.MidlineLeft;
        PixelModalUIHelper.ApplyPixelShadow(percentText);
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
            PixelModalUIHelper.ConfigurePokemonButton(
                resumeButton,
                "RESUME",
                ProceduralArtHelper.PokemonButtonTone.Primary,
                PixelModalUIHelper.PaletteCreamWhite,
                new Vector2(0f, -124f),
                new Vector2(460f, 76f),
                36f);

            GameObject restartObj = Instantiate(mainMenuButton.gameObject, modalCardRect);
            restartObj.name = "RestartButton";
            Button restartButton = restartObj.GetComponent<Button>();
            restartButton.onClick = new Button.ButtonClickedEvent();
            restartButton.onClick.AddListener(OnRestartClicked);
            PixelModalUIHelper.ConfigurePokemonButton(
                restartButton,
                "RESTART",
                ProceduralArtHelper.PokemonButtonTone.Standard,
                PixelModalUIHelper.PaletteCreamWhite,
                new Vector2(-178f, -218f),
                new Vector2(336f, 68f),
                30f);

            mainMenuButton.transform.SetParent(modalCardRect, false);
            PixelModalUIHelper.ConfigurePokemonButton(
                mainMenuButton,
                "MAIN MENU",
                ProceduralArtHelper.PokemonButtonTone.MutedDanger,
                PixelModalUIHelper.PaletteCreamWhite,
                new Vector2(178f, -218f),
                new Vector2(336f, 68f),
                30f);
        }

        if (legacyHintText != null)
        {
            RectTransform hrt = legacyHintText.rectTransform;
            hrt.SetParent(modalCardRect, false);
            hrt.anchorMin = new Vector2(0.5f, 0.5f);
            hrt.anchorMax = new Vector2(0.5f, 0.5f);
            hrt.anchoredPosition = new Vector2(0f, -284f);
            hrt.sizeDelta = new Vector2(720f, 36f);

            legacyHintText.enableAutoSizing = false;
            legacyHintText.fontSize = 21f;
            legacyHintText.color = PixelModalUIHelper.PaletteSoftSteel;
            legacyHintText.alignment = TextAlignmentOptions.Center;
            legacyHintText.raycastTarget = false;
            PixelModalUIHelper.ApplyPixelShadow(legacyHintText);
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
        string hpText = "-";
        if (PlayerController.Instance != null)
        {
            int maxHp = Mathf.Max(1, Mathf.RoundToInt(PlayerController.Instance.playerMaxHealth));
            int currentHp = PlayerController.Instance.playerHealth > 0f
                ? Mathf.Clamp(Mathf.CeilToInt(PlayerController.Instance.playerHealth), 1, maxHp)
                : 0;
            hpText = $"{currentHp}/{maxHp}";
        }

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
