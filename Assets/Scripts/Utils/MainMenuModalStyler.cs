using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng cấp đồng bộ giao diện 3 hộp thoại phụ trên Main Menu:
/// - Chọn độ khó (Map Select Panel)
/// - Âm thanh (Audio Panel)
/// - Bảng xếp hạng (Leaderboard Panel)
/// Gỡ Animator cũ làm lệch kích thước chữ/nút và đồng bộ hóa khung thẻ pixel-art Save Earth.
/// </summary>
public class MainMenuModalStyler
{
    private static readonly Color BackdropColor = new Color(0.02f, 0.04f, 0.10f, 0.84f);
    private static readonly Color CardBorderColor = new Color(0.42f, 0.86f, 1f, 0.94f);
    private static readonly Color CardFillColor = new Color(0.05f, 0.09f, 0.21f, 0.97f);
    private static readonly Color SubBorderColor = new Color(0.28f, 0.56f, 0.86f, 0.62f);
    private static readonly Color SubFillColor = new Color(0.03f, 0.06f, 0.14f, 0.94f);

    private readonly TMP_FontAsset pixelFont;
    private readonly Sprite squareSprite;
    private readonly Sprite diskSprite;

    private Button easyButton;
    private Button normalButton;
    private Button hardButton;
    private TMP_Text[] difficultyTags = new TMP_Text[3];

    public MainMenuModalStyler(TMP_FontAsset font, Sprite square, Sprite disk)
    {
        pixelFont = font;
        squareSprite = square;
        diskSprite = disk;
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
        Color[] activeFills =
        {
            new Color(0.10f, 0.44f, 0.26f, 1f),
            new Color(0.08f, 0.34f, 0.54f, 1f),
            new Color(0.42f, 0.11f, 0.16f, 1f)
        };
        Color[] activeBorders =
        {
            new Color(0.38f, 1f, 0.72f, 1f),
            new Color(0.42f, 0.90f, 1f, 1f),
            new Color(1f, 0.46f, 0.52f, 1f)
        };
        Color[] activeTagColors =
        {
            new Color(0.55f, 1f, 0.78f, 1f),
            new Color(0.58f, 0.92f, 1f, 1f),
            new Color(1f, 0.64f, 0.58f, 1f)
        };

        Color inactiveFill = new Color(0.06f, 0.10f, 0.20f, 0.94f);
        Color inactiveBorder = new Color(0.30f, 0.44f, 0.64f, 0.72f);
        Color inactiveText = new Color(0.68f, 0.76f, 0.88f, 0.88f);

        float[] xPositions = { -254f, 0f, 254f };
        string[] labels = { "EASY", "NORMAL", "HARD" };

        for (int i = 0; i < btns.Length; i++)
        {
            Button btn = btns[i];
            if (btn == null) continue;

            bool isSelected = i == selectedIndex;
            ConfigureStyledButton(
                btn,
                labels[i],
                isSelected ? activeFills[i] : inactiveFill,
                isSelected ? activeBorders[i] : inactiveBorder,
                isSelected ? Color.white : inactiveText,
                new Vector2(xPositions[i], 72f),
                new Vector2(226f, 70f),
                isSelected ? 26f : 23f);

            if (difficultyTags[i] != null)
            {
                difficultyTags[i].color = isSelected
                    ? activeTagColors[i]
                    : new Color(0.55f, 0.64f, 0.78f, 0.70f);
            }
        }
    }

    private void StyleMapSelectModal(Transform panelTransform)
    {
        if (panelTransform == null) return;

        Transform dialogTf = PrepareModalFrame(
            panelTransform,
            new Vector2(880f, 560f),
            new Color(0.22f, 0.72f, 1f, 0.16f),
            out TMP_FontAsset font,
            out Material fontMat);
        if (dialogTf == null) return;

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();
        BuildBadgePill(dialogRt, "SAVE EARTH  -  NEW MISSION", new Vector2(0f, 232f), new Vector2(360f, 34f), font, fontMat);

        Transform titleTf = dialogTf.Find("Map Select Title");
        if (titleTf != null && titleTf.TryGetComponent(out TMP_Text titleText))
        {
            StyleModalTitle(
                titleText,
                dialogRt,
                "SELECT DIFFICULTY",
                new Vector2(0f, 178f),
                new Vector2(760f, 68f),
                52f,
                new Color(0.52f, 0.90f, 1f, 1f));
        }

        easyButton = FindButton(dialogTf, "Easy Button");
        normalButton = FindButton(dialogTf, "Normal Button");
        hardButton = FindButton(dialogTf, "Hard Button");

        string[] multTags = { "HP / DMG  x0.65", "STANDARD  x0.85", "EXTREME  x1.25" };
        float[] xPos = { -254f, 0f, 254f };
        for (int i = 0; i < 3; i++)
        {
            difficultyTags[i] = PixelModalUIHelper.CreateText(
                $"DifficultyHint_{i}",
                dialogRt,
                multTags[i],
                16f,
                new Color(0.65f, 0.78f, 0.92f, 0.82f),
                new Vector2(xPos[i], 20f),
                new Vector2(226f, 26f),
                font,
                fontMat);
            difficultyTags[i].fontStyle = FontStyles.Bold;
        }

        ApplyDifficultySelectionVisual((int)MapSelectionManager.SelectedDifficulty);

        Transform summaryTf = dialogTf.Find("Summary Text");
        if (summaryTf != null && summaryTf.TryGetComponent(out TMP_Text summaryText))
        {
            Image summaryBg = PixelModalUIHelper.CreateImage(
                "SummaryCard",
                dialogRt,
                ProceduralArtHelper.CreatePixelCardSprite(36, 18, 2, SubBorderColor, SubFillColor),
                Color.white,
                new Vector2(0f, -46f),
                new Vector2(756f, 52f));
            summaryBg.type = Image.Type.Sliced;
            summaryBg.pixelsPerUnitMultiplier = 1.5f;
            summaryBg.raycastTarget = false;

            RectTransform srt = summaryText.rectTransform;
            srt.SetParent(summaryBg.rectTransform, false);
            srt.anchorMin = new Vector2(0.5f, 0.5f);
            srt.anchorMax = new Vector2(0.5f, 0.5f);
            srt.anchoredPosition = Vector2.zero;
            srt.sizeDelta = new Vector2(728f, 40f);

            summaryText.enableAutoSizing = true;
            summaryText.fontSizeMin = 14f;
            summaryText.fontSizeMax = 21f;
            summaryText.fontSize = 21f;
            summaryText.fontStyle = FontStyles.Bold;
            summaryText.color = new Color(0.88f, 0.95f, 1f, 0.98f);
            summaryText.alignment = TextAlignmentOptions.Center;
            summaryText.textWrappingMode = TextWrappingModes.NoWrap;
            summaryText.raycastTarget = false;
        }

        Button playBtn = FindButton(dialogTf, "Play Button");
        ConfigureStyledButton(
            playBtn,
            "PLAY",
            new Color(0.10f, 0.44f, 0.30f, 1f),
            new Color(0.36f, 1f, 0.72f, 1f),
            new Color(0.95f, 1f, 0.97f, 1f),
            new Vector2(-168f, -166f),
            new Vector2(304f, 70f),
            30f);

        Button backBtn = FindButton(dialogTf, "Back Button");
        ConfigureStyledButton(
            backBtn,
            "BACK",
            new Color(0.28f, 0.10f, 0.15f, 1f),
            new Color(1f, 0.46f, 0.54f, 1f),
            new Color(1f, 0.92f, 0.94f, 1f),
            new Vector2(168f, -166f),
            new Vector2(304f, 70f),
            30f);
    }

    private void StyleAudioModal(Transform panelTransform)
    {
        if (panelTransform == null) return;

        Transform dialogTf = PrepareModalFrame(
            panelTransform,
            new Vector2(790f, 500f),
            new Color(0.22f, 0.72f, 1f, 0.16f),
            out TMP_FontAsset font,
            out Material fontMat);
        if (dialogTf == null) return;

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();
        BuildBadgePill(dialogRt, "SAVE EARTH  -  AUDIO", new Vector2(0f, 204f), new Vector2(320f, 34f), font, fontMat);

        Transform titleTf = dialogTf.Find("Audio Title");
        if (titleTf != null && titleTf.TryGetComponent(out TMP_Text titleText))
        {
            StyleModalTitle(
                titleText,
                dialogRt,
                "AUDIO SETTINGS",
                new Vector2(0f, 148f),
                new Vector2(680f, 66f),
                48f,
                new Color(0.52f, 0.90f, 1f, 1f));
        }

        Image audioBox = PixelModalUIHelper.CreateImage(
            "AudioSettingsCard",
            dialogRt,
            ProceduralArtHelper.CreatePixelCardSprite(36, 24, 2, SubBorderColor, SubFillColor),
            Color.white,
            new Vector2(0f, 8f),
            new Vector2(684f, 174f));
        audioBox.type = Image.Type.Sliced;
        audioBox.pixelsPerUnitMultiplier = 1.5f;
        audioBox.raycastTarget = false;

        FilledVolumeBar musicBar = FindBar(dialogTf, "Music Slider");
        FilledVolumeBar sfxBar = FindBar(dialogTf, "SFX Slider");
        TMP_Text musicLabel = FindText(dialogTf, "Music");
        TMP_Text sfxLabel = FindText(dialogTf, "SFX");

        TMP_Text musicPct = StyleAudioSliderRow(audioBox.rectTransform, musicLabel, musicBar, "MUSIC", 36f, new Color(0.25f, 0.90f, 0.65f, 1f), font, fontMat);
        TMP_Text sfxPct = StyleAudioSliderRow(audioBox.rectTransform, sfxLabel, sfxBar, "SFX", -36f, new Color(0.32f, 0.84f, 1f, 1f), font, fontMat);

        AudioSettingsUI settingsUi = panelTransform.GetComponent<AudioSettingsUI>();
        MenuAudioPercentBinder binder = panelTransform.GetComponent<MenuAudioPercentBinder>();
        if (binder == null) binder = panelTransform.gameObject.AddComponent<MenuAudioPercentBinder>();
        binder.Configure(settingsUi, musicBar, musicPct, sfxBar, sfxPct);

        Button closeBtn = FindButton(dialogTf, "Close Button");
        ConfigureStyledButton(
            closeBtn,
            "BACK",
            new Color(0.28f, 0.10f, 0.15f, 1f),
            new Color(1f, 0.46f, 0.54f, 1f),
            new Color(1f, 0.92f, 0.94f, 1f),
            new Vector2(0f, -158f),
            new Vector2(304f, 66f),
            28f);
    }

    private void StyleLeaderboardModal(Transform panelTransform)
    {
        if (panelTransform == null) return;

        Transform dialogTf = PrepareModalFrame(
            panelTransform,
            new Vector2(930f, 570f),
            new Color(0.28f, 0.72f, 1f, 0.16f),
            out TMP_FontAsset font,
            out Material fontMat);
        if (dialogTf == null) return;

        RectTransform dialogRt = dialogTf.GetComponent<RectTransform>();
        BuildBadgePill(dialogRt, "SAVE EARTH  -  HALL OF HEROES", new Vector2(0f, 236f), new Vector2(390f, 34f), font, fontMat);

        Transform titleTf = dialogTf.Find("Leaderboard Title");
        if (titleTf != null && titleTf.TryGetComponent(out TMP_Text titleText))
        {
            StyleModalTitle(
                titleText,
                dialogRt,
                "LEADERBOARD",
                new Vector2(0f, 182f),
                new Vector2(760f, 68f),
                50f,
                new Color(1f, 0.84f, 0.36f, 1f));
        }

        StyleLeaderboardColumn(dialogTf.Find("Easy Column"), new Vector2(-276f, -8f), "EASY", new Color(0.38f, 1f, 0.72f, 0.85f), new Color(0.45f, 0.96f, 0.68f, 1f));
        StyleLeaderboardColumn(dialogTf.Find("Normal Column"), new Vector2(0f, -8f), "NORMAL", new Color(0.40f, 0.88f, 1f, 0.85f), new Color(0.48f, 0.90f, 1f, 1f));
        StyleLeaderboardColumn(dialogTf.Find("Hard Column"), new Vector2(276f, -8f), "HARD", new Color(1f, 0.46f, 0.50f, 0.85f), new Color(1f, 0.56f, 0.52f, 1f));

        Button closeBtn = FindButton(dialogTf, "Close Button");
        ConfigureStyledButton(
            closeBtn,
            "BACK",
            new Color(0.28f, 0.10f, 0.15f, 1f),
            new Color(1f, 0.46f, 0.54f, 1f),
            new Color(1f, 0.92f, 0.94f, 1f),
            new Vector2(0f, -206f),
            new Vector2(304f, 64f),
            28f);
    }

    private void StyleLeaderboardColumn(Transform colTf, Vector2 pos, string heading, Color borderCol, Color headingCol)
    {
        if (colTf == null) return;

        RectTransform rt = colTf.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(256f, 256f);

        if (colTf.TryGetComponent(out Image bg))
        {
            bg.sprite = ProceduralArtHelper.CreatePixelCardSprite(36, 28, 2, borderCol, SubFillColor, bevelTop: true);
            bg.type = Image.Type.Sliced;
            bg.pixelsPerUnitMultiplier = 1.5f;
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
                t.fontSize = 26f;
                t.fontStyle = FontStyles.Bold;
                t.color = headingCol;
                t.rectTransform.anchoredPosition = new Vector2(0f, 94f);
                t.rectTransform.sizeDelta = new Vector2(232f, 38f);
            }
            else
            {
                t.enableAutoSizing = false;
                t.fontSize = 22f;
                t.lineSpacing = 12f;
                t.color = new Color(0.88f, 0.95f, 1f, 0.96f);
                t.rectTransform.anchoredPosition = new Vector2(0f, -22f);
                t.rectTransform.sizeDelta = new Vector2(232f, 184f);
            }
        }
    }

    private TMP_Text StyleAudioSliderRow(
        RectTransform boxRt,
        TMP_Text label,
        FilledVolumeBar bar,
        string labelStr,
        float rowY,
        Color accentColor,
        TMP_FontAsset font,
        Material fontMat)
    {
        if (label != null)
        {
            RectTransform lrt = label.rectTransform;
            lrt.SetParent(boxRt, false);
            lrt.anchorMin = new Vector2(0.5f, 0.5f);
            lrt.anchorMax = new Vector2(0.5f, 0.5f);
            lrt.anchoredPosition = new Vector2(-232f, rowY);
            lrt.sizeDelta = new Vector2(124f, 40f);
            label.text = labelStr;
            label.enableAutoSizing = false;
            label.fontSize = 26f;
            label.fontStyle = FontStyles.Bold;
            label.color = new Color(0.90f, 0.96f, 1f, 1f);
            label.alignment = TextAlignmentOptions.MidlineRight;
            label.raycastTarget = false;
        }

        if (bar != null)
        {
            RectTransform brt = bar.GetComponent<RectTransform>();
            brt.SetParent(boxRt, false);
            brt.anchorMin = new Vector2(0.5f, 0.5f);
            brt.anchorMax = new Vector2(0.5f, 0.5f);
            brt.anchoredPosition = new Vector2(20f, rowY);
            brt.sizeDelta = new Vector2(354f, 32f);

            Image frame = PixelModalUIHelper.CreateImage(
                labelStr + "BarFrame",
                brt,
                ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, new Color(0.45f, 0.82f, 1f, 0.78f), Color.clear),
                Color.white,
                Vector2.zero,
                new Vector2(362f, 40f));
            frame.type = Image.Type.Sliced;
            frame.pixelsPerUnitMultiplier = 2f;
            frame.raycastTarget = false;
            frame.transform.SetAsLastSibling();

            Image[] imgs = bar.GetComponentsInChildren<Image>(true);
            for (int i = 0; i < imgs.Length; i++)
            {
                if (imgs[i] != null && imgs[i] != frame && imgs[i].type == Image.Type.Filled)
                {
                    imgs[i].color = accentColor;
                }
            }
        }

        TMP_Text pct = PixelModalUIHelper.CreateText(labelStr + "PercentText", boxRt, "100%", 24f, accentColor, new Vector2(262f, rowY), new Vector2(104f, 40f), font, fontMat);
        pct.fontStyle = FontStyles.Bold;
        pct.alignment = TextAlignmentOptions.MidlineLeft;
        return pct;
    }

    private Transform PrepareModalFrame(
        Transform panelTransform,
        Vector2 cardSize,
        Color auraColor,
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
            cardImg.sprite = ProceduralArtHelper.CreatePixelCardSprite(40, 40, 3, CardBorderColor, CardFillColor, bevelTop: true);
            cardImg.type = Image.Type.Sliced;
            cardImg.color = Color.white;
            cardImg.raycastTarget = true;
        }

        CanvasGroup cg = dialogTf.GetComponent<CanvasGroup>();
        if (cg == null) cg = dialogTf.gameObject.AddComponent<CanvasGroup>();

        Image auraImg = PixelModalUIHelper.CreateImage(
            "ModalAuraGlow",
            panelTransform,
            diskSprite,
            auraColor,
            Vector2.zero,
            cardSize + new Vector2(160f, 140f));
        auraImg.raycastTarget = false;
        auraImg.transform.SetSiblingIndex(0);

        float halfW = cardSize.x * 0.5f - 14f;
        float halfH = cardSize.y * 0.5f - 14f;
        PixelModalUIHelper.CreateImage("TopTrimBar", dialogRt, squareSprite, new Color(0.40f, 0.92f, 1f, 0.90f), new Vector2(0f, halfH + 2f), new Vector2(cardSize.x - 48f, 4f)).raycastTarget = false;
        Color cornerGold = new Color(1f, 0.84f, 0.34f, 0.92f);
        PixelModalUIHelper.CreateImage("CornerTL", dialogRt, squareSprite, cornerGold, new Vector2(-halfW, halfH), new Vector2(10f, 10f)).raycastTarget = false;
        PixelModalUIHelper.CreateImage("CornerTR", dialogRt, squareSprite, cornerGold, new Vector2(halfW, halfH), new Vector2(10f, 10f)).raycastTarget = false;
        PixelModalUIHelper.CreateImage("CornerBL", dialogRt, squareSprite, cornerGold, new Vector2(-halfW, -halfH), new Vector2(10f, 10f)).raycastTarget = false;
        PixelModalUIHelper.CreateImage("CornerBR", dialogRt, squareSprite, cornerGold, new Vector2(halfW, -halfH), new Vector2(10f, 10f)).raycastTarget = false;

        PixelModalUIHelper.ModalPopInAnimator popIn = panelTransform.GetComponent<PixelModalUIHelper.ModalPopInAnimator>();
        if (popIn == null) popIn = panelTransform.gameObject.AddComponent<PixelModalUIHelper.ModalPopInAnimator>();
        popIn.Configure(dialogRt, cg, backdrop, BackdropColor, auraImg);

        return dialogTf;
    }

    private void BuildBadgePill(RectTransform parent, string text, Vector2 pos, Vector2 size, TMP_FontAsset font, Material fontMat)
    {
        Image pill = PixelModalUIHelper.CreateImage(
            "ModalBadgePill",
            parent,
            ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, new Color(0.38f, 0.80f, 1f, 0.72f), new Color(0.06f, 0.13f, 0.28f, 0.96f)),
            Color.white,
            pos,
            size);
        pill.type = Image.Type.Sliced;
        pill.pixelsPerUnitMultiplier = 1.5f;
        pill.raycastTarget = false;

        TMP_Text label = PixelModalUIHelper.CreateText("BadgeText", pill.rectTransform, text, 17f, new Color(0.66f, 0.93f, 1f, 0.98f), Vector2.zero, size - new Vector2(20f, 6f), font, fontMat);
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 1.5f;
    }

    private static void StyleModalTitle(TMP_Text titleText, RectTransform parent, string label, Vector2 pos, Vector2 size, float fontSize, Color bottomGradColor)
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
        titleText.characterSpacing = 4f;
        titleText.alignment = TextAlignmentOptions.Center;
        titleText.textWrappingMode = TextWrappingModes.NoWrap;
        titleText.color = Color.white;
        titleText.enableVertexGradient = true;
        titleText.colorGradient = new VertexGradient(Color.white, Color.white, bottomGradColor, bottomGradColor);
        titleText.raycastTarget = false;
    }

    private static void ConfigureStyledButton(Button btn, string label, Color fill, Color border, Color textColor, Vector2 pos, Vector2 size, float fontSize)
    {
        if (btn == null) return;
        PixelModalUIHelper.ConfigureActionButton(btn, label, fill, border, textColor, pos, size, fontSize);
        TMP_Text t = btn.GetComponentInChildren<TMP_Text>(true);
        if (t != null)
        {
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
            t.margin = new Vector4(12f, 4f, 12f, 4f);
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
