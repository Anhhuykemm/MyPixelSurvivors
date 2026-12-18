using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng cấp giao diện Game Over Panel theo phong cách cửa sổ pixel Pokémon GBA/DS:
/// màu sắc tiết chế, phông chữ lớn rõ ràng và hiển thị đầy đủ thông số tổng kết trận đấu.
/// </summary>
public class GameOverVisualsController : MonoBehaviour
{
    private const float OpenAnimDuration = 0.16f;

    private static readonly Color BackdropBaseColor = new Color(0.02f, 0.04f, 0.09f, 0.84f);

    private bool isInitialized;
    private Image backdropImage;
    private RectTransform modalCardRect;
    private CanvasGroup modalCanvasGroup;
    private Sprite squareSprite;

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

    public void Initialize()
    {
        if (isInitialized) return;
        isInitialized = true;

        squareSprite = ProceduralArtHelper.CreateSquareSprite();

        TMP_Text titleText = FindChildText("Title");
        ResolveTemplateFonts(titleText, FindButtonByNamePart("Restart"));

        backdropImage = GetComponent<Image>();
        PixelModalUIHelper.ConfigureFullScreenBackdrop(GetComponent<RectTransform>(), backdropImage, squareSprite, BackdropBaseColor);

        PixelModalUIHelper.ModalFrameRefs frameRefs = PixelModalUIHelper.CreatePokemonModalCard(
            transform,
            "GameOverModalCard",
            new Vector2(920f, 680f));
        modalCardRect = frameRefs.CardRect;
        modalCanvasGroup = frameRefs.CanvasGroup;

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
        if (titleText != null)
        {
            RectTransform rt = titleText.rectTransform;
            rt.SetParent(modalCardRect, false);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 260f);
            rt.sizeDelta = new Vector2(780f, 80f);

            titleText.text = "GAME OVER";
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

        TMP_Text subCaption = PixelModalUIHelper.CreateText(
            "DefeatSubtitle",
            modalCardRect,
            "Chiến binh bảo vệ Trái Đất đã ngã xuống giữa vòng vây hắc ám",
            23f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(0f, 198f),
            new Vector2(820f, 38f),
            unicodeFont != null ? unicodeFont : pixelFont,
            unicodeFont != null ? null : pixelFontMaterial);
        subCaption.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(subCaption);
    }

    private void BuildDebriefSection()
    {
        Image debriefBox = PixelModalUIHelper.CreateImage(
            "MissionDebriefCard",
            modalCardRect,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            new Vector2(0f, 18f),
            new Vector2(820f, 286f));
        debriefBox.type = Image.Type.Sliced;
        debriefBox.pixelsPerUnitMultiplier = 2.0f;
        debriefBox.raycastTarget = false;

        TMP_Text header = PixelModalUIHelper.CreateText("DebriefHeader", debriefBox.rectTransform, "MISSION DEBRIEF", 24f, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, 112f), new Vector2(440f, 34f), pixelFont, pixelFontMaterial);
        header.fontStyle = FontStyles.Bold;
        header.characterSpacing = 2.5f;
        PixelModalUIHelper.ApplyPixelShadow(header);

        Image divider = PixelModalUIHelper.CreateImage("DebriefDivider", debriefBox.rectTransform, squareSprite, new Color(0.56f, 0.68f, 0.80f, 0.36f), new Vector2(0f, 88f), new Vector2(756f, 2f));
        divider.raycastTarget = false;

        stageValueText = CreateStatTile(debriefBox.rectTransform, "StageTile", "STAGE REACHED", new Vector2(-194f, 28f), hasNote: false, out _);
        timeValueText = CreateStatTile(debriefBox.rectTransform, "TimeTile", "SURVIVAL TIME", new Vector2(194f, 28f), hasNote: true, out recordBadgeText);

        difficultyValueText = CreateStatTile(debriefBox.rectTransform, "DifficultyTile", "DIFFICULTY", new Vector2(-194f, -74f), hasNote: false, out _);
        levelValueText = CreateStatTile(debriefBox.rectTransform, "LevelTile", "HERO LEVEL", new Vector2(194f, -74f), hasNote: false, out _);
    }

    private TMP_Text CreateStatTile(RectTransform parent, string tileName, string caption, Vector2 pos, bool hasNote, out TMP_Text noteText)
    {
        Image tileBg = PixelModalUIHelper.CreateImage(
            tileName,
            parent,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            pos,
            new Vector2(372f, 92f));
        tileBg.type = Image.Type.Sliced;
        tileBg.pixelsPerUnitMultiplier = 2.5f;
        tileBg.raycastTarget = false;

        TMP_Text label = PixelModalUIHelper.CreateText("Label", tileBg.rectTransform, caption, 18f, PixelModalUIHelper.PaletteSoftSteel, new Vector2(0f, hasNote ? 23f : 18f), new Vector2(340f, 22f), pixelFont, pixelFontMaterial);
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 1f;
        PixelModalUIHelper.ApplyPixelShadow(label);

        TMP_Text value = PixelModalUIHelper.CreateText("Value", tileBg.rectTransform, "-", 26f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, hasNote ? -3f : -12f), new Vector2(340f, 30f), pixelFont, pixelFontMaterial);
        value.fontStyle = FontStyles.Bold;
        value.textWrappingMode = TextWrappingModes.NoWrap;
        value.enableAutoSizing = true;
        value.fontSizeMin = 17f;
        value.fontSizeMax = 26f;
        PixelModalUIHelper.ApplyPixelShadow(value);

        if (hasNote)
        {
            noteText = PixelModalUIHelper.CreateText("Note", tileBg.rectTransform, "", 15f, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, -27f), new Vector2(340f, 20f), pixelFont, pixelFontMaterial);
            noteText.fontStyle = FontStyles.Bold;
            PixelModalUIHelper.ApplyPixelShadow(noteText);
        }
        else
        {
            noteText = null;
        }
        return value;
    }

    private void BuildButtonsAndFooter()
    {
        Button restartButton = FindButtonByNamePart("Restart");
        Button mainMenuButton = FindButtonByNamePart("Main Menu");

        if (restartButton != null)
        {
            restartButton.transform.SetParent(modalCardRect, false);
            PixelModalUIHelper.ConfigurePokemonButton(
                restartButton,
                "TRY AGAIN",
                ProceduralArtHelper.PokemonButtonTone.Primary,
                PixelModalUIHelper.PaletteCreamWhite,
                new Vector2(-186f, -194f),
                new Vector2(348f, 76f),
                32f);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.transform.SetParent(modalCardRect, false);
            PixelModalUIHelper.ConfigurePokemonButton(
                mainMenuButton,
                "MAIN MENU",
                ProceduralArtHelper.PokemonButtonTone.MutedDanger,
                PixelModalUIHelper.PaletteCreamWhite,
                new Vector2(186f, -194f),
                new Vector2(348f, 76f),
                32f);
        }

        TMP_Text footerTip = PixelModalUIHelper.CreateText(
            "FooterEncourageText",
            modalCardRect,
            "Mỗi thất bại là một bước tiến — Hãy thử lại và giải cứu Trái Đất!",
            21f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(0f, -280f),
            new Vector2(820f, 36f),
            unicodeFont != null ? unicodeFont : pixelFont,
            unicodeFont != null ? null : pixelFontMaterial);
        PixelModalUIHelper.ApplyPixelShadow(footerTip);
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
                recordBadgeText.color = PixelModalUIHelper.PaletteGoldAccent;
            }
            else
            {
                float best = pendingBestTime;
                if (best <= 0f)
                {
                    var top = LeaderboardManager.GetTopTimes(MapSelectionManager.SelectedDifficulty);
                    if (top.Count > 0) best = top[0];
                }
                recordBadgeText.text = best > 0f ? $"BEST WIN: {LeaderboardManager.FormatTime(best)}" : "";
                recordBadgeText.color = PixelModalUIHelper.PaletteSoftSteel;
            }
        }

        if (difficultyValueText != null)
        {
            difficultyValueText.text = MapSelectionManager.SelectedDifficulty.ToString().ToUpper();
            difficultyValueText.color = PixelModalUIHelper.PaletteCreamWhite;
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
