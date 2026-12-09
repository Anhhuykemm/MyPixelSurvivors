using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng cấp đồng bộ giao diện 3 hộp thoại phụ trên Main Menu theo phong cách pixel Pokémon GBA/DS:
/// - Chọn độ khó (Map Select Panel)
/// - Âm thanh (Audio Panel)
/// - Bảng xếp hạng (Leaderboard Panel)
/// Tông màu tiết chế (xanh thép - kem - vàng nhạt/rêu), phông chữ lớn dễ đọc và có con trỏ ▶ chọn lựa.
/// </summary>
public class MainMenuModalStyler
{
    private static readonly Color BackdropColor = new Color(0.02f, 0.04f, 0.09f, 0.84f);
    private static readonly Color BarFillSage = new Color(0.38f, 0.72f, 0.52f, 1f);

    private readonly TMP_FontAsset pixelFont;
    private readonly Sprite squareSprite;

    private Button easyButton;
    private Button normalButton;
    private Button hardButton;
    private TMP_Text[] difficultyTags = new TMP_Text[3];

    public MainMenuModalStyler(TMP_FontAsset font, Sprite square, Sprite disk)
    {
        pixelFont = font;
        squareSprite = square;
    }

    public void StyleAllModals(Transform canvasRoot)
    {
        if (canvasRoot == null) return;
        StyleMapSelectModal(canvasRoot.Find("Map Select Panel"));
        StyleAudioModal(canvasRoot.Find("Audio Panel"));
        StyleLeaderboardModal(canvasRoot.Find("Leaderboard Panel"));
    }

    public void ApplyDifficultySelectionVisual(int selectedIndex)
    {
        Button[] btns = { easyButton, normalButton, hardButton };
        float[] xPositions = { -276f, 0f, 276f };
        string[] labels = { "EASY", "NORMAL", "HARD" };

        for (int i = 0; i < btns.Length; i++)
        {
            Button btn = btns[i];
            if (btn == null) continue;

            bool isSelected = i == selectedIndex;
            ConfigureStyledButton(
                btn,
                labels[i],
                isSelected ? ProceduralArtHelper.PokemonButtonTone.Highlight : ProceduralArtHelper.PokemonButtonTone.Standard,
                isSelected ? PixelModalUIHelper.PaletteCreamWhite : PixelModalUIHelper.PaletteSoftSteel,
                new Vector2(xPositions[i], 74f),
                new Vector2(252f, 78f),
                isSelected ? 30f : 27f,
                persistentCursor: isSelected);

            if (difficultyTags[i] != null)
            {
                difficultyTags[i].color = isSelected
                    ? PixelModalUIHelper.PaletteGoldAccent
                    : new Color(0.64f, 0.72f, 0.82f, 0.90f);
            }
        }
    }

    private void StyleMapSelectModal(Transform panelTransform)
    {
        if (panelTransform == null) return;

        Transform dialogTf = PrepareModalFrame(
            panelTransform,
            new Vector2(920f, 560f),
            out TMP_FontAsset font,
            out Material fontMat);
        if (dialogTf == null) return;

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();

        Transform titleTf = dialogTf.Find("Map Select Title");
        if (titleTf != null && titleTf.TryGetComponent(out TMP_Text titleText))
        {
            StyleModalTitle(
                titleText,
                dialogRt,
                "SELECT DIFFICULTY",
                new Vector2(0f, 194f),
                new Vector2(820f, 76f),
                58f);
        }

        easyButton = FindButton(dialogTf, "Easy Button");
        normalButton = FindButton(dialogTf, "Normal Button");
        hardButton = FindButton(dialogTf, "Hard Button");

        string[] multTags = { "HP / DMG  x0.65", "STANDARD  x0.85", "EXTREME  x1.25" };
        float[] xPos = { -276f, 0f, 276f };
        for (int i = 0; i < 3; i++)
        {
            difficultyTags[i] = PixelModalUIHelper.CreateText(
                $"DifficultyHint_{i}",
                dialogRt,
                multTags[i],
                22f,
                new Color(0.64f, 0.72f, 0.82f, 0.90f),
                new Vector2(xPos[i], 14f),
                new Vector2(254f, 34f),
                font,
                fontMat);
            difficultyTags[i].fontStyle = FontStyles.Bold;
            PixelModalUIHelper.ApplyPixelShadow(difficultyTags[i]);
        }

        ApplyDifficultySelectionVisual((int)MapSelectionManager.SelectedDifficulty);

        Transform summaryTf = dialogTf.Find("Summary Text");
        if (summaryTf != null && summaryTf.TryGetComponent(out TMP_Text summaryText))
        {
            Image summaryBg = PixelModalUIHelper.CreateImage(
                "SummaryCard",
                dialogRt,
                PixelModalUIHelper.GetSubWindowSprite(),
                Color.white,
                new Vector2(0f, -58f),
                new Vector2(812f, 64f));
            summaryBg.type = Image.Type.Sliced;
            summaryBg.pixelsPerUnitMultiplier = 2.2f;
            summaryBg.raycastTarget = false;

            RectTransform srt = summaryText.rectTransform;
            srt.SetParent(summaryBg.rectTransform, false);
            srt.anchorMin = new Vector2(0.5f, 0.5f);
            srt.anchorMax = new Vector2(0.5f, 0.5f);
            srt.anchoredPosition = Vector2.zero;
            srt.sizeDelta = new Vector2(776f, 48f);

            summaryText.enableAutoSizing = true;
            summaryText.fontSizeMin = 18f;
            summaryText.fontSizeMax = 25f;
            summaryText.fontSize = 25f;
            summaryText.fontStyle = FontStyles.Bold;
            summaryText.color = PixelModalUIHelper.PaletteCreamWhite;
            summaryText.alignment = TextAlignmentOptions.Center;
            summaryText.textWrappingMode = TextWrappingModes.NoWrap;
            summaryText.raycastTarget = false;
            PixelModalUIHelper.ApplyPixelShadow(summaryText);
        }

        Button playBtn = FindButton(dialogTf, "Play Button");
        ConfigureStyledButton(
            playBtn,
            "PLAY",
            ProceduralArtHelper.PokemonButtonTone.Primary,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(-176f, -178f),
            new Vector2(316f, 76f),
            32f);

        Button backBtn = FindButton(dialogTf, "Back Button");
        ConfigureStyledButton(
            backBtn,
            "BACK",
            ProceduralArtHelper.PokemonButtonTone.MutedDanger,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(176f, -178f),
            new Vector2(316f, 76f),
            32f);
    }

    private void StyleAudioModal(Transform panelTransform)
    {
        if (panelTransform == null) return;

        Transform dialogTf = PrepareModalFrame(
            panelTransform,
            new Vector2(840f, 510f),
            out TMP_FontAsset font,
            out Material fontMat);
        if (dialogTf == null) return;

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();

        Transform titleTf = dialogTf.Find("Audio Title");
        if (titleTf != null && titleTf.TryGetComponent(out TMP_Text titleText))
        {
            StyleModalTitle(
                titleText,
                dialogRt,
                "AUDIO SETTINGS",
                new Vector2(0f, 174f),
                new Vector2(740f, 72f),
                54f);
        }

        Image audioBox = PixelModalUIHelper.CreateImage(
            "AudioSettingsCard",
            dialogRt,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            new Vector2(0f, 10f),
            new Vector2(736f, 192f));
        audioBox.type = Image.Type.Sliced;
        audioBox.pixelsPerUnitMultiplier = 1.6f;
        audioBox.raycastTarget = false;

        FilledVolumeBar musicBar = FindBar(dialogTf, "Music Slider");
        FilledVolumeBar sfxBar = FindBar(dialogTf, "SFX Slider");
        TMP_Text musicLabel = FindText(dialogTf, "Music");
        TMP_Text sfxLabel = FindText(dialogTf, "SFX");

        TMP_Text musicPct = StyleAudioSliderRow(audioBox.rectTransform, musicLabel, musicBar, "MUSIC", 42f, font, fontMat);
        TMP_Text sfxPct = StyleAudioSliderRow(audioBox.rectTransform, sfxLabel, sfxBar, "SFX", -42f, font, fontMat);

        AudioSettingsUI settingsUi = panelTransform.GetComponent<AudioSettingsUI>();
        MenuAudioPercentBinder binder = panelTransform.GetComponent<MenuAudioPercentBinder>();
        if (binder == null) binder = panelTransform.gameObject.AddComponent<MenuAudioPercentBinder>();
        binder.Configure(settingsUi, musicBar, musicPct, sfxBar, sfxPct);

        Button closeBtn = FindButton(dialogTf, "Close Button");
        ConfigureStyledButton(
            closeBtn,
            "BACK",
            ProceduralArtHelper.PokemonButtonTone.MutedDanger,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, -166f),
            new Vector2(316f, 72f),
            30f);
    }

    private void StyleLeaderboardModal(Transform panelTransform)
    {
        if (panelTransform == null) return;

        Transform dialogTf = PrepareModalFrame(
            panelTransform,
            new Vector2(980f, 590f),
            out _,
            out _);
        if (dialogTf == null) return;

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();

        Transform titleTf = dialogTf.Find("Leaderboard Title");
        if (titleTf != null && titleTf.TryGetComponent(out TMP_Text titleText))
        {
            StyleModalTitle(
                titleText,
                dialogRt,
                "LEADERBOARD",
                new Vector2(0f, 208f),
                new Vector2(820f, 76f),
                56f);
        }

        StyleLeaderboardColumn(dialogTf.Find("Easy Column"), new Vector2(-296f, -6f), "EASY");
        StyleLeaderboardColumn(dialogTf.Find("Normal Column"), new Vector2(0f, -6f), "NORMAL");
        StyleLeaderboardColumn(dialogTf.Find("Hard Column"), new Vector2(296f, -6f), "HARD");

        Button closeBtn = FindButton(dialogTf, "Close Button");
        ConfigureStyledButton(
            closeBtn,
            "BACK",
            ProceduralArtHelper.PokemonButtonTone.MutedDanger,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, -214f),
            new Vector2(316f, 70f),
            30f);
    }

    private void StyleLeaderboardColumn(Transform colTf, Vector2 pos, string heading)
    {
        if (colTf == null) return;

        RectTransform rt = colTf.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(280f, 290f);

        if (colTf.TryGetComponent(out Image bg))
        {
            bg.sprite = PixelModalUIHelper.GetSubWindowSprite();
            bg.type = Image.Type.Sliced;
            bg.pixelsPerUnitMultiplier = 1.6f;
            bg.color = Color.white;
        }

        TMP_Text[] texts = colTf.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            TMP_Text t = texts[i];
            if (t == null) continue;
            bool isTitle = t.gameObject.name.IndexOf("Title", System.StringComparison.OrdinalIgnoreCase) >= 0;
            t.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            if (isTitle)
            {
                t.text = heading;
                t.enableAutoSizing = false;
                t.fontSize = 28f;
                t.fontStyle = FontStyles.Bold;
                t.color = PixelModalUIHelper.PaletteGoldAccent;
                t.rectTransform.anchoredPosition = new Vector2(0f, 108f);
                t.rectTransform.sizeDelta = new Vector2(252f, 40f);
                PixelModalUIHelper.ApplyPixelShadow(t);
            }
            else
            {
                t.enableAutoSizing = false;
                t.fontSize = 25f;
                t.lineSpacing = 14f;
                t.color = PixelModalUIHelper.PaletteCreamWhite;
                t.rectTransform.anchoredPosition = new Vector2(0f, -22f);
                t.rectTransform.sizeDelta = new Vector2(252f, 206f);
                PixelModalUIHelper.ApplyPixelShadow(t);
            }
        }
    }

    private TMP_Text StyleAudioSliderRow(
        RectTransform boxRt,
        TMP_Text label,
        FilledVolumeBar bar,
        string labelStr,
        float rowY,
        TMP_FontAsset font,
        Material fontMat)
    {
        if (label != null)
        {
            RectTransform lrt = label.rectTransform;
            lrt.SetParent(boxRt, false);
            lrt.anchorMin = new Vector2(0.5f, 0.5f);
            lrt.anchorMax = new Vector2(0.5f, 0.5f);
            lrt.anchoredPosition = new Vector2(-244f, rowY);
            lrt.sizeDelta = new Vector2(144f, 44f);
            label.text = labelStr;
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
            brt.SetParent(boxRt, false);
            brt.anchorMin = new Vector2(0.5f, 0.5f);
            brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = new Vector2(20f, rowY);
            brt.sizeDelta = new Vector2(360f, 34f);

            Image frame = PixelModalUIHelper.CreateImage(
                labelStr + "BarFrame",
                brt,
                ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, PixelModalUIHelper.PaletteSubRimLight, Color.clear),
                Color.white,
                Vector2.zero,
                new Vector2(368f, 42f));
            frame.type = Image.Type.Sliced;
            frame.pixelsPerUnitMultiplier = 2f;
            frame.raycastTarget = false;
            frame.transform.SetAsLastSibling();

            Image[] imgs = bar.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < imgs.Length; i++)
            {
                if (imgs[i] != null && imgs[i] != frame && imgs[i].type == Image.Type.Filled)
                {
                    imgs[i].color = BarFillSage;
                }
            }
        }

        TMP_Text pct = PixelModalUIHelper.CreateText(labelStr + "PercentText", boxRt, "100%", 28f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(278f, rowY), new Vector2(114f, 44f), font, fontMat);
        pct.fontStyle = FontStyles.Bold;
        pct.alignment = TextAlignmentOptions.MidlineLeft;
        PixelModalUIHelper.ApplyPixelShadow(pct);
        return pct;
    }

    private Transform PrepareModalFrame(
        Transform panelTransform,
        Vector2 cardSize,
        out TMP_FontAsset resolvedFont,
        out Material resolvedMat)
    {
        resolvedFont = pixelFont;
        resolvedMat = pixelFont != null ? pixelFont.material : null;

        Image backdrop = panelTransform.GetComponent<Image>();
        PixelModalUIHelper.ConfigureFullScreenBackdrop(panelTransform.GetComponent<RectTransform>(), backdrop, squareSprite, BackdropColor);

        Transform dialogTf = panelTransform.Find("Dialog Box");
        if (dialogTf == null) return null;

        TMP_Text anyTmp = dialogTf.GetComponentInChildren<TMP_Text>(true);
        if (anyTmp != null && anyTmp.font != null)
        {
            resolvedFont = anyTmp.font;
            resolvedMat = anyTmp.fontSharedMaterial;
        }

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();
        dialogRt.anchorMin = new Vector2(0.5f, 0.5f);
        dialogRt.anchorMax = new Vector2(0.5f, 0.5f);
        dialogRt.anchoredPosition = Vector2.zero;
        dialogRt.sizeDelta = cardSize;
        dialogRt.localScale = Vector3.one;

        if (dialogTf.TryGetComponent(out Image cardImg))
        {
            cardImg.sprite = PixelModalUIHelper.GetDefaultWindowSprite();
            cardImg.type = Image.Type.Sliced;
            cardImg.pixelsPerUnitMultiplier = 1.6f;
            cardImg.color = Color.white;
            cardImg.raycastTarget = true;
        }

        CanvasGroup cg = dialogTf.GetComponent<CanvasGroup>();
        if (cg == null) cg = dialogTf.gameObject.AddComponent<CanvasGroup>();

        PixelModalUIHelper.ModalPopInAnimator popIn = panelTransform.GetComponent<PixelModalUIHelper.ModalPopInAnimator>();
        if (popIn == null) popIn = panelTransform.gameObject.AddComponent<PixelModalUIHelper.ModalPopInAnimator>();
        popIn.Configure(dialogRt, cg, backdrop, BackdropColor);

        return dialogTf;
    }

    private static void StyleModalTitle(TMP_Text titleText, RectTransform parent, string label, Vector2 pos, Vector2 size, float fontSize)
    {
        RectTransform rt = titleText.rectTransform;
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        titleText.text = label;
        titleText.enableAutoSizing = false;
        titleText.fontSize = fontSize;
        titleText.fontStyle = FontStyles.Bold;
        titleText.characterSpacing = 3f;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.textWrappingMode = TextWrappingModes.NoWrap;
        titleText.enableVertexGradient = false;
        titleText.color = PixelModalUIHelper.PaletteCreamWhite;
        titleText.raycastTarget = false;
        PixelModalUIHelper.ApplyPixelShadow(titleText, new Vector2(3f, -3f));
    }

    private static void ConfigureStyledButton(
        Button btn,
        string label,
        ProceduralArtHelper.PokemonButtonTone tone,
        Color textColor,
        Vector2 pos,
        Vector2 size,
        float fontSize,
        bool persistentCursor = false)
    {
        if (btn == null) return;
        PixelModalUIHelper.ConfigurePokemonButton(btn, label, tone, textColor, pos, size, fontSize, persistentCursor: persistentCursor);
        TMP_Text t = btn.GetComponentInChildren<TMP_Text>(true);
        if (t != null)
        {
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
        }
    }

    private static Button FindButton(Transform root, string childName)
    {
        Transform t = root.Find(childName);
        return t != null ? t.GetComponent<Button>() : null;
    }

    private static FilledVolumeBar FindBar(Transform root, string childName)
    {
        Transform t = root.Find(childName);
        return t != null ? t.GetComponent<FilledVolumeBar>() : null;
    }

    private static TMP_Text FindText(Transform root, string childName)
    {
        Transform t = root.Find(childName);
        return t != null ? t.GetComponent<TMP_Text>() : null;
    }

    private class MenuAudioPercentBinder : MonoBehaviour
    {
        private AudioSettingsUI settings;
        private FilledVolumeBar musicBar;
        private TMP_Text musicText;
        private FilledVolumeBar sfxBar;
        private TMP_Text sfxText;

        public void Configure(AudioSettingsUI audioSettings, FilledVolumeBar mBar, TMP_Text mText, FilledVolumeBar sBar, TMP_Text sText)
        {
            settings = audioSettings;
            musicBar = mBar;
            musicText = mText;
            sfxBar = sBar;
            sfxText = sText;
            SyncValues(true);
        }

        private void OnEnable()
        {
            SyncValues(true);
        }

        private void OnDisable()
        {
            SyncValues(false);
        }

        private void SyncValues(bool subscribe)
        {
            if (musicBar != null)
            {
                musicBar.OnValueChanged -= OnMusicChanged;
                if (subscribe)
                {
                    musicBar.OnValueChanged += OnMusicChanged;
                    string param = settings != null ? settings.musicParamName : "MusicVol";
                    OnMusicChanged(PlayerPrefs.GetFloat(param, musicBar.Value));
                }
            }
            if (sfxBar != null)
            {
                sfxBar.OnValueChanged -= OnSfxChanged;
                if (subscribe)
                {
                    sfxBar.OnValueChanged += OnSfxChanged;
                    string param = settings != null ? settings.sfxParamName : "SFXVol";
                    OnSfxChanged(PlayerPrefs.GetFloat(param, sfxBar.Value));
                }
            }
        }

        private void OnMusicChanged(float value)
        {
            if (musicText != null) musicText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
        }

        private void OnSfxChanged(float value)
        {
            if (sfxText != null) sfxText.text = $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
        }
    }
}
