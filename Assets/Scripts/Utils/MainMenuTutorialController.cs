using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hộp thoại Hướng Dẫn Chơi hiển thị khi vào Main Menu (và có nút xem lại ở góc phải trên),
/// giải thích trực quan nút điều khiển (WASD, Space Dash, ESC/P) cùng mục tiêu sinh tồn trong Save Earth.
/// </summary>
public class MainMenuTutorialController : MonoBehaviour
{
    private static readonly Color BackdropColor = new Color(0.02f, 0.04f, 0.10f, 0.86f);
    private static readonly Color CardBorderColor = new Color(0.42f, 0.86f, 1f, 0.94f);
    private static readonly Color CardFillColor = new Color(0.05f, 0.09f, 0.21f, 0.98f);
    private static readonly Color SubBorderColor = new Color(0.28f, 0.56f, 0.86f, 0.65f);
    private static readonly Color SubFillColor = new Color(0.03f, 0.06f, 0.14f, 0.94f);
    private static readonly Color ItemFillColor = new Color(0.06f, 0.10f, 0.22f, 0.92f);

    private GameObject modalRootObj;
    private Image earthIconImage;
    private Sprite[] earthFrames;
    private TMP_FontAsset pixelFont;
    private TMP_FontAsset unicodeFont;
    private Sprite squareSprite;
    private Sprite diskSprite;

    private float earthAnimTimer;
    private int earthFrameIndex;
    private bool isInitialized;

    public bool IsOpen => modalRootObj != null && modalRootObj.activeSelf;

    public void Initialize(
        RectTransform canvasRoot,
        TMP_FontAsset pxFont,
        TMP_FontAsset uniFont,
        Sprite square,
        Sprite disk,
        Sprite[] earthSprites,
        bool openImmediately = true)
    {
        if (isInitialized || canvasRoot == null) return;
        isInitialized = true;

        pixelFont = pxFont;
        unicodeFont = uniFont != null ? uniFont : pxFont;
        squareSprite = square;
        diskSprite = disk;
        earthFrames = earthSprites;

        BuildCornerGuideButton(canvasRoot);
        BuildTutorialModal(canvasRoot);

        if (openImmediately)
        {
            Show();
        }
        else if (modalRootObj != null)
        {
            modalRootObj.SetActive(false);
        }
    }

    public void Show()
    {
        if (modalRootObj == null) return;
        modalRootObj.transform.SetAsLastSibling();
        modalRootObj.SetActive(true);
    }

    public void Hide()
    {
        if (modalRootObj != null)
        {
            modalRootObj.SetActive(false);
        }
    }

    private void Update()
    {
        if (!IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Hide();
            return;
        }

        if (earthIconImage != null && earthFrames != null && earthFrames.Length > 0)
        {
            earthAnimTimer += Time.unscaledDeltaTime;
            if (earthAnimTimer >= 0.14f)
            {
                earthAnimTimer -= 0.14f;
                earthFrameIndex = (earthFrameIndex + 1) % earthFrames.Length;
                earthIconImage.sprite = earthFrames[earthFrameIndex];
            }
        }
    }

    private void BuildCornerGuideButton(RectTransform canvasRoot)
    {
        GameObject btnObj = new GameObject("HowToPlayCornerButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(canvasRoot, false);

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-128f, -44f);
        rt.sizeDelta = new Vector2(210f, 48f);

        Image bg = btnObj.GetComponent<Image>();
        bg.sprite = ProceduralArtHelper.CreatePixelCardSprite(
            36,
            18,
            2,
            new Color(0.42f, 0.88f, 1f, 0.92f),
            new Color(0.07f, 0.19f, 0.36f, 0.95f),
            bevelTop: true);
        bg.type = Image.Type.Sliced;
        bg.pixelsPerUnitMultiplier = 1.5f;

        Button btn = btnObj.GetComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = new Color(0.92f, 0.96f, 1f, 1f);
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.75f, 0.82f, 0.92f, 1f);
        cb.fadeDuration = 0.08f;
        btn.colors = cb;
        btn.onClick.AddListener(Show);
        btnObj.AddComponent<PixelModalUIHelper.ButtonHoverScale>();

        TMP_Text label = PixelModalUIHelper.CreateText(
            "Label",
            rt,
            "?  HƯỚNG DẪN",
            19f,
            new Color(0.90f, 0.97f, 1f, 1f),
            Vector2.zero,
            new Vector2(190f, 38f),
            unicodeFont);
        label.fontStyle = FontStyles.Bold;
    }

    private void BuildTutorialModal(RectTransform canvasRoot)
    {
        modalRootObj = new GameObject("HowToPlayPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        modalRootObj.transform.SetParent(canvasRoot, false);

        RectTransform rootRt = modalRootObj.GetComponent<RectTransform>();
        Image backdrop = modalRootObj.GetComponent<Image>();
        PixelModalUIHelper.ConfigureFullScreenBackdrop(rootRt, backdrop, squareSprite, BackdropColor);

        PixelModalUIHelper.ModalFrameRefs frame = PixelModalUIHelper.CreateFramedModalCard(
            modalRootObj.transform,
            "HowToPlayModalCard",
            new Vector2(1080f, 670f),
            CardBorderColor,
            CardFillColor,
            new Color(0.40f, 0.92f, 1f, 0.90f),
            new Color(1f, 0.84f, 0.34f, 0.92f),
            new Color(0.22f, 0.72f, 1f, 0.18f),
            squareSprite,
            diskSprite);

        PixelModalUIHelper.ModalPopInAnimator popIn = modalRootObj.AddComponent<PixelModalUIHelper.ModalPopInAnimator>();
        popIn.Configure(frame.CardRect, frame.CanvasGroup, backdrop, BackdropColor, frame.AuraImage);

        BuildHeader(frame.CardRect);
        BuildControlsColumn(frame.CardRect);
        BuildObjectivesColumn(frame.CardRect);
        BuildFooterActions(frame.CardRect);
    }

    private void BuildHeader(RectTransform cardRt)
    {
        Image badge = PixelModalUIHelper.CreateImage(
            "TutorialBadge",
            cardRt,
            ProceduralArtHelper.CreatePixelCardSprite(36, 16, 2, new Color(0.38f, 0.80f, 1f, 0.76f), new Color(0.06f, 0.13f, 0.28f, 0.96f)),
            Color.white,
            new Vector2(0f, 286f),
            new Vector2(440f, 36f));
        badge.type = Image.Type.Sliced;
        badge.pixelsPerUnitMultiplier = 1.5f;
        badge.raycastTarget = false;

        if (earthFrames != null && earthFrames.Length > 0)
        {
            earthIconImage = PixelModalUIHelper.CreateImage("EarthBadgeIcon", badge.rectTransform, earthFrames[0], Color.white, new Vector2(-176f, 0f), new Vector2(24f, 24f));
            earthIconImage.preserveAspect = true;
            earthIconImage.raycastTarget = false;
        }

        TMP_Text badgeText = PixelModalUIHelper.CreateText(
            "BadgeLabel",
            badge.rectTransform,
            "SAVE EARTH  •  CẨM NANG TÂN THỦ",
            17f,
            new Color(0.68f, 0.94f, 1f, 0.98f),
            new Vector2(14f, 0f),
            new Vector2(360f, 28f),
            unicodeFont);
        badgeText.fontStyle = FontStyles.Bold;

        TMP_Text title = PixelModalUIHelper.CreateText(
            "TutorialTitle",
            cardRt,
            "HƯỚNG DẪN CHƠI",
            44f,
            Color.white,
            new Vector2(0f, 232f),
            new Vector2(820f, 58f),
            unicodeFont);
        title.fontStyle = FontStyles.Bold;
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(
            Color.white,
            Color.white,
            new Color(0.48f, 0.92f, 1f, 1f),
            new Color(1f, 0.86f, 0.36f, 1f));

        TMP_Text subIntro = PixelModalUIHelper.CreateText(
            "TutorialIntro",
            cardRt,
            "Nhập vai Chiến Binh bảo vệ Trái Đất: né đòn khéo léo, thu thập EXP nâng cấp vũ khí và hạ gục 3 Boss!",
            20f,
            new Color(0.84f, 0.93f, 1f, 0.96f),
            new Vector2(0f, 182f),
            new Vector2(960f, 32f),
            unicodeFont);
        subIntro.fontStyle = FontStyles.Normal;
    }

    private void BuildControlsColumn(RectTransform cardRt)
    {
        Image box = CreateSectionBox(cardRt, "ControlsSection", new Vector2(-248f, -10f), new Vector2(476f, 322f), "ĐIỀU KHIỂN CƠ BẢN", new Color(0.45f, 0.90f, 1f, 1f));

        // 1. Cụm phím WASD trực quan
        RectTransform wasdRow = CreateRowCard(box.rectTransform, "WasdRow", new Vector2(0f, 64f), new Vector2(440f, 108f), new Color(0.36f, 0.86f, 1f, 0.55f));
        BuildWasdCluster(wasdRow, new Vector2(-148f, 4f));
        TMP_Text wasdTitle = CreateLeftText(wasdRow, "WasdTitle", "Phím W A S D  (hoặc Mũi tên)", 19f, new Color(0.48f, 0.92f, 1f, 1f), new Vector2(58f, 30f), new Vector2(280f, 26f));
        wasdTitle.fontStyle = FontStyles.Bold;
        CreateLeftText(
            wasdRow,
            "WasdDesc",
            "Di chuyển nhân vật né quái, chọn góc để vũ khí tấn công trúng và tránh chiêu của Boss.\n(Điện thoại: dùng Joystick bên trái)",
            15.5f,
            new Color(0.88f, 0.94f, 1f, 0.95f),
            new Vector2(58f, -14f),
            new Vector2(280f, 62f));

        // 2. Phím SPACE (Dash)
        RectTransform spaceRow = CreateRowCard(box.rectTransform, "DashRow", new Vector2(0f, -34f), new Vector2(440f, 74f), new Color(0.36f, 0.98f, 0.68f, 0.55f));
        CreateKeycap(spaceRow, "SPACE", new Vector2(-148f, 0f), new Vector2(114f, 40f), 17f, new Color(0.09f, 0.36f, 0.24f, 1f), new Color(0.38f, 1f, 0.72f, 1f));
        TMP_Text dashTitle = CreateLeftText(spaceRow, "DashTitle", "Lướt nhanh (Dash)", 18.5f, new Color(0.46f, 1f, 0.74f, 1f), new Vector2(58f, 18f), new Vector2(280f, 24f));
        dashTitle.fontStyle = FontStyles.Bold;
        CreateLeftText(
            spaceRow,
            "DashDesc",
            "Lướt xuyên qua vòng vây và miễn nhiễm sát thương trong chớp mắt (hồi chiêu 4 giây).",
            15f,
            new Color(0.88f, 0.96f, 0.92f, 0.95f),
            new Vector2(58f, -12f),
            new Vector2(280f, 38f));

        // 3. Phím ESC / P (Pause)
        RectTransform pauseRow = CreateRowCard(box.rectTransform, "PauseRow", new Vector2(0f, -114f), new Vector2(440f, 66f), new Color(0.72f, 0.56f, 1f, 0.52f));
        CreateKeycap(pauseRow, "ESC / P", new Vector2(-148f, 0f), new Vector2(114f, 38f), 15f, new Color(0.18f, 0.12f, 0.34f, 1f), new Color(0.76f, 0.58f, 1f, 1f));
        TMP_Text pauseTitle = CreateLeftText(pauseRow, "PauseTitle", "Tạm dừng trận đấu", 18.5f, new Color(0.84f, 0.72f, 1f, 1f), new Vector2(58f, 15f), new Vector2(280f, 24f));
        pauseTitle.fontStyle = FontStyles.Bold;
        CreateLeftText(
            pauseRow,
            "PauseDesc",
            "Mở bảng Pause để chỉnh âm lượng, chơi lại hoặc thoát ra Main Menu (tự động lưu).",
            15f,
            new Color(0.90f, 0.90f, 1f, 0.94f),
            new Vector2(58f, -12f),
            new Vector2(280f, 34f));
    }

    private void BuildObjectivesColumn(RectTransform cardRt)
    {
        Image box = CreateSectionBox(cardRt, "ObjectivesSection", new Vector2(248f, -10f), new Vector2(476f, 322f), "NHIỆM VỤ & MẸO SINH TỒN", new Color(1f, 0.84f, 0.36f, 1f));

        BuildObjectiveRow(
            box.rectTransform,
            "1",
            "Vũ khí tự động tấn công",
            "Vũ khí tự bắn theo chu kỳ — bạn không cần bấm phím đánh, hãy tập trung di chuyển thông minh.",
            new Vector2(0f, 78f),
            new Color(0.45f, 0.90f, 1f, 1f));

        BuildObjectiveRow(
            box.rectTransform,
            "2",
            "Diệt quái để tăng cấp (EXP)",
            "Tiêu diệt quái thường để nhận kinh nghiệm mở khóa & nâng cấp vũ khí. Hạ Boss không cộng EXP.",
            new Vector2(0f, 12f),
            new Color(0.46f, 1f, 0.72f, 1f));

        BuildObjectiveRow(
            box.rectTransform,
            "3",
            "Hạ 3 Boss để qua màn & chiến thắng",
            "Cuối mỗi màn sẽ xuất hiện Boss trấn thủ. Hạ Boss để lên màn mới; thắng Màn 3 để giải cứu Trái Đất!",
            new Vector2(0f, -54f),
            new Color(1f, 0.84f, 0.36f, 1f));

        BuildObjectiveRow(
            box.rectTransform,
            "4",
            "Cảnh giác vùng chiêu của Boss",
            "Tránh vòng báo nguy hiểm màu đỏ/tím (gây làm chậm, đảo phím WASD hoặc thiêu đốt) bằng SPACE!",
            new Vector2(0f, -120f),
            new Color(1f, 0.48f, 0.54f, 1f));
    }

    private void BuildFooterActions(RectTransform cardRt)
    {
        GameObject closeObj = new GameObject("ConfirmTutorialButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        closeObj.transform.SetParent(cardRt, false);

        Button closeBtn = closeObj.GetComponent<Button>();
        closeBtn.onClick.AddListener(Hide);
        PixelModalUIHelper.ConfigureActionButton(
            closeBtn,
            "ĐÃ HIỂU  -  ĐÓNG",
            new Color(0.10f, 0.44f, 0.30f, 1f),
            new Color(0.36f, 1f, 0.72f, 1f),
            new Color(0.95f, 1f, 0.98f, 1f),
            new Vector2(0f, -220f),
            new Vector2(360f, 66f),
            24f,
            unicodeFont);

        TMP_Text btnLabel = closeObj.GetComponentInChildren<TMP_Text>(true);
        if (btnLabel != null)
        {
            btnLabel.characterSpacing = 1f;
        }

        TMP_Text hint = PixelModalUIHelper.CreateText(
            "TutorialFooterHint",
            cardRt,
            "Nhấn ESC để đóng nhanh  •  Bấm nút \"? HƯỚNG DẪN\" ở góc trên bên phải để xem lại bất cứ lúc nào",
            16.5f,
            new Color(0.65f, 0.78f, 0.92f, 0.90f),
            new Vector2(0f, -278f),
            new Vector2(940f, 28f),
            unicodeFont);
        hint.fontStyle = FontStyles.Normal;
    }

    private void BuildWasdCluster(RectTransform parent, Vector2 centerOffset)
    {
        Color keyFill = new Color(0.08f, 0.22f, 0.40f, 1f);
        Color keyBorder = new Color(0.45f, 0.88f, 1f, 1f);
        CreateKeycap(parent, "W", centerOffset + new Vector2(0f, 18f), new Vector2(34f, 32f), 16f, keyFill, keyBorder);
        CreateKeycap(parent, "A", centerOffset + new Vector2(-38f, -18f), new Vector2(34f, 32f), 16f, keyFill, keyBorder);
        CreateKeycap(parent, "S", centerOffset + new Vector2(0f, -18f), new Vector2(34f, 32f), 16f, keyFill, keyBorder);
        CreateKeycap(parent, "D", centerOffset + new Vector2(38f, -18f), new Vector2(34f, 32f), 16f, keyFill, keyBorder);
    }

    private void BuildObjectiveRow(RectTransform parent, string stepNum, string heading, string body, Vector2 pos, Color accentColor)
    {
        RectTransform row = CreateRowCard(parent, "Objective_" + stepNum, pos, new Vector2(440f, 60f), new Color(accentColor.r, accentColor.g, accentColor.b, 0.48f));
        Color numFill = Color.Lerp(SubFillColor, accentColor, 0.22f);
        numFill.a = 1f;
        CreateKeycap(row, stepNum, new Vector2(-188f, 0f), new Vector2(38f, 38f), 18f, numFill, accentColor);

        TMP_Text hText = CreateLeftText(row, "Heading", heading, 17f, accentColor, new Vector2(24f, 16f), new Vector2(364f, 22f));
        hText.fontStyle = FontStyles.Bold;
        CreateLeftText(row, "Body", body, 14.5f, new Color(0.88f, 0.94f, 1f, 0.95f), new Vector2(24f, -11f), new Vector2(364f, 34f));
    }

    private Image CreateSectionBox(RectTransform parent, string objName, Vector2 pos, Vector2 size, string headerStr, Color headerColor)
    {
        Image box = PixelModalUIHelper.CreateImage(
            objName,
            parent,
            ProceduralArtHelper.CreatePixelCardSprite(36, 24, 2, SubBorderColor, SubFillColor),
            Color.white,
            pos,
            size);
        box.type = Image.Type.Sliced;
        box.pixelsPerUnitMultiplier = 1.5f;
        box.raycastTarget = false;

        TMP_Text header = PixelModalUIHelper.CreateText("SectionHeader", box.rectTransform, headerStr, 20f, headerColor, new Vector2(0f, size.y * 0.5f - 24f), new Vector2(size.x - 32f, 30f), unicodeFont);
        header.fontStyle = FontStyles.Bold;
        return box;
    }

    private static RectTransform CreateRowCard(RectTransform parent, string objName, Vector2 pos, Vector2 size, Color borderColor)
    {
        Image rowImg = PixelModalUIHelper.CreateImage(
            objName,
            parent,
            ProceduralArtHelper.CreatePixelCardSprite(32, 16, 2, borderColor, ItemFillColor),
            Color.white,
            pos,
            size);
        rowImg.type = Image.Type.Sliced;
        rowImg.pixelsPerUnitMultiplier = 1.5f;
        rowImg.raycastTarget = false;
        return rowImg.rectTransform;
    }

    private void CreateKeycap(RectTransform parent, string keyText, Vector2 pos, Vector2 size, float fontSize, Color fillColor, Color borderColor)
    {
        Image keyImg = PixelModalUIHelper.CreateImage(
            "Keycap_" + keyText,
            parent,
            ProceduralArtHelper.CreatePixelCardSprite(28, 16, 2, borderColor, fillColor, bevelTop: true),
            Color.white,
            pos,
            size);
        keyImg.type = Image.Type.Sliced;
        keyImg.pixelsPerUnitMultiplier = 1.6f;
        keyImg.raycastTarget = false;

        TMP_FontAsset font = pixelFont != null ? pixelFont : unicodeFont;
        TMP_Text keyLabel = PixelModalUIHelper.CreateText("KeyText", keyImg.rectTransform, keyText, fontSize, Color.white, Vector2.zero, size - new Vector2(6f, 4f), font, font != null ? font.material : null);
        keyLabel.fontStyle = FontStyles.Bold;
        keyLabel.textWrappingMode = TextWrappingModes.NoWrap;
    }

    private TMP_Text CreateLeftText(RectTransform parent, string objName, string content, float fontSize, Color color, Vector2 pos, Vector2 size)
    {
        TMP_Text t = PixelModalUIHelper.CreateText(objName, parent, content, fontSize, color, pos, size, unicodeFont);
        t.alignment = TextAlignmentOptions.MidlineLeft;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.enableAutoSizing = true;
        t.fontSizeMin = 11.5f;
        t.fontSizeMax = fontSize;
        return t;
    }
}
