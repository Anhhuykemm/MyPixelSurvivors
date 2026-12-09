using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hộp thoại Hướng Dẫn Chơi hiển thị khi vào Main Menu (và nút xem lại ở góc phải trên),
/// thiết kế theo phong cách khung cửa sổ pixel Pokémon GBA/DS tiết chế màu và cỡ chữ lớn dễ đọc.
/// </summary>
public class MainMenuTutorialController : MonoBehaviour
{
    private static readonly Color BackdropColor = new Color(0.02f, 0.04f, 0.09f, 0.84f);

    private GameObject modalRootObj;
    private Sprite[] earthFrames;
    private TMP_FontAsset pixelFont;
    private TMP_FontAsset unicodeFont;
    private Sprite squareSprite;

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
        }
    }

    private void BuildCornerGuideButton(RectTransform canvasRoot)
    {
        GameObject btnObj = new GameObject("HowToPlayCornerButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        btnObj.transform.SetParent(canvasRoot, false);

        Button btn = btnObj.GetComponent<Button>();
        btn.onClick.AddListener(Show);
        PixelModalUIHelper.ConfigurePokemonButton(
            btn,
            "?  HƯỚNG DẪN",
            ProceduralArtHelper.PokemonButtonTone.Standard,
            PixelModalUIHelper.PaletteCreamWhite,
            Vector2.zero,
            new Vector2(232f, 52f),
            21f,
            unicodeFont,
            persistentCursor: false,
            enableCursor: false);

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-136f, -46f);
    }

    private void BuildTutorialModal(RectTransform canvasRoot)
    {
        modalRootObj = new GameObject("HowToPlayPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        modalRootObj.transform.SetParent(canvasRoot, false);

        RectTransform rootRt = modalRootObj.GetComponent<RectTransform>();
        Image backdrop = modalRootObj.GetComponent<Image>();
        PixelModalUIHelper.ConfigureFullScreenBackdrop(rootRt, backdrop, squareSprite, BackdropColor);

        PixelModalUIHelper.ModalFrameRefs frame = PixelModalUIHelper.CreatePokemonModalCard(
            modalRootObj.transform,
            "HowToPlayModalCard",
            new Vector2(1140f, 700f));

        PixelModalUIHelper.ModalPopInAnimator popIn = modalRootObj.AddComponent<PixelModalUIHelper.ModalPopInAnimator>();
        popIn.Configure(frame.CardRect, frame.CanvasGroup, backdrop, BackdropColor);

        BuildHeader(frame.CardRect);
        BuildControlsColumn(frame.CardRect);
        BuildObjectivesColumn(frame.CardRect);
        BuildFooterActions(frame.CardRect);
    }

    private void BuildHeader(RectTransform cardRt)
    {
        TMP_Text title = PixelModalUIHelper.CreateText(
            "TutorialTitle",
            cardRt,
            "HƯỚNG DẪN CHƠI",
            52f,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, 282f),
            new Vector2(860f, 68f),
            unicodeFont);
        title.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(title, new Vector2(3f, -3f));

        TMP_Text subIntro = PixelModalUIHelper.CreateText(
            "TutorialIntro",
            cardRt,
            "Điều khiển Chiến Binh né đòn, thu thập EXP nâng cấp vũ khí và hạ gục 3 Boss để bảo vệ Trái Đất!",
            22f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(0f, 224f),
            new Vector2(1020f, 38f),
            unicodeFont);
        PixelModalUIHelper.ApplyPixelShadow(subIntro);
    }

    private void BuildControlsColumn(RectTransform cardRt)
    {
        Image box = CreateSectionBox(cardRt, "ControlsSection", new Vector2(-268f, -12f), new Vector2(516f, 360f), "ĐIỀU KHIỂN");

        // 1. Cụm phím WASD
        BuildWasdCluster(box.rectTransform, new Vector2(-170f, 78f));
        TMP_Text wasdTitle = CreateLeftText(box.rectTransform, "WasdTitle", "Phím W A S D  /  Mũi tên", 21f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(68f, 98f), new Vector2(336f, 30f));
        wasdTitle.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(wasdTitle);
        CreateLeftText(
            box.rectTransform,
            "WasdDesc",
            "Di chuyển né quái & chọn góc bắn.\n(Điện thoại: dùng Joystick bên trái)",
            18f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(68f, 52f),
            new Vector2(336f, 52f));

        CreateRowDivider(box.rectTransform, 6f, 472f);

        // 2. Phím SPACE (Dash)
        CreateKeycap(box.rectTransform, "SPACE", new Vector2(-170f, -44f), new Vector2(118f, 44f), 19f, ProceduralArtHelper.PokemonButtonTone.Standard);
        TMP_Text dashTitle = CreateLeftText(box.rectTransform, "DashTitle", "Lướt nhanh (Dash)", 21f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(68f, -26f), new Vector2(336f, 28f));
        dashTitle.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(dashTitle);
        CreateLeftText(
            box.rectTransform,
            "DashDesc",
            "Lướt qua vòng vây và miễn nhiễm sát thương chớp mắt (hồi chiêu 4 giây).",
            18f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(68f, -64f),
            new Vector2(336f, 48f));

        CreateRowDivider(box.rectTransform, -100f, 472f);

        // 3. Phím ESC / P (Pause)
        CreateKeycap(box.rectTransform, "ESC / P", new Vector2(-170f, -138f), new Vector2(118f, 42f), 17f, ProceduralArtHelper.PokemonButtonTone.Standard);
        TMP_Text pauseTitle = CreateLeftText(box.rectTransform, "PauseTitle", "Tạm dừng trận đấu", 21f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(68f, -122f), new Vector2(336f, 28f));
        pauseTitle.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(pauseTitle);
        CreateLeftText(
            box.rectTransform,
            "PauseDesc",
            "Chỉnh âm lượng, chơi lại hoặc thoát về Menu chính (tự động lưu).",
            18f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(68f, -156f),
            new Vector2(336f, 42f));
    }

    private void BuildObjectivesColumn(RectTransform cardRt)
    {
        Image box = CreateSectionBox(cardRt, "ObjectivesSection", new Vector2(268f, -12f), new Vector2(516f, 360f), "NHIỆM VỤ & MẸO");

        BuildObjectiveRow(
            box.rectTransform,
            "1",
            "Vũ khí tự động tấn công",
            "Tự bắn theo chu kỳ, chỉ cần di chuyển thông minh.",
            94f);

        CreateRowDivider(box.rectTransform, 44f, 472f);

        BuildObjectiveRow(
            box.rectTransform,
            "2",
            "Diệt quái để tăng cấp (EXP)",
            "Tiêu diệt quái thường để nhận ngọc EXP mở & nâng cấp vũ khí.",
            8f);

        CreateRowDivider(box.rectTransform, -42f, 472f);

        BuildObjectiveRow(
            box.rectTransform,
            "3",
            "Hạ 3 Boss để chiến thắng",
            "Cuối mỗi màn có Boss. Thắng Màn 3 để cứu Trái Đất!",
            -78f);

        CreateRowDivider(box.rectTransform, -128f, 472f);

        BuildObjectiveRow(
            box.rectTransform,
            "4",
            "Cảnh giác vùng chiêu của Boss",
            "Dùng SPACE lướt khỏi vòng đỏ/tím (làm chậm, đảo phím).",
            -152f);
    }

    private void BuildFooterActions(RectTransform cardRt)
    {
        GameObject closeObj = new GameObject("ConfirmTutorialButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        closeObj.transform.SetParent(cardRt, false);

        Button closeBtn = closeObj.GetComponent<Button>();
        closeBtn.onClick.AddListener(Hide);
        PixelModalUIHelper.ConfigurePokemonButton(
            closeBtn,
            "ĐÃ HIỂU  -  ĐÓNG",
            ProceduralArtHelper.PokemonButtonTone.Primary,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, -244f),
            new Vector2(372f, 72f),
            28f,
            unicodeFont);

        TMP_Text hint = PixelModalUIHelper.CreateText(
            "TutorialFooterHint",
            cardRt,
            "Nhấn ESC để đóng nhanh   •   Bấm \"? HƯỚNG DẪN\" ở góc trên bên phải để xem lại",
            19f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(0f, -308f),
            new Vector2(1000f, 32f),
            unicodeFont);
        PixelModalUIHelper.ApplyPixelShadow(hint);
    }

    private void BuildWasdCluster(RectTransform parent, Vector2 centerOffset)
    {
        CreateKeycap(parent, "W", centerOffset + new Vector2(0f, 20f), new Vector2(36f, 34f), 18f, ProceduralArtHelper.PokemonButtonTone.Standard);
        CreateKeycap(parent, "A", centerOffset + new Vector2(-40f, -18f), new Vector2(36f, 34f), 18f, ProceduralArtHelper.PokemonButtonTone.Standard);
        CreateKeycap(parent, "S", centerOffset + new Vector2(0f, -18f), new Vector2(36f, 34f), 18f, ProceduralArtHelper.PokemonButtonTone.Standard);
        CreateKeycap(parent, "D", centerOffset + new Vector2(40f, -18f), new Vector2(36f, 34f), 18f, ProceduralArtHelper.PokemonButtonTone.Standard);
    }

    private void BuildObjectiveRow(RectTransform parent, string stepNum, string heading, string body, float posY)
    {
        CreateKeycap(parent, stepNum, new Vector2(-206f, posY), new Vector2(42f, 42f), 20f, ProceduralArtHelper.PokemonButtonTone.Highlight);

        TMP_Text hText = CreateLeftText(parent, "Heading_" + stepNum, heading, 20f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(32f, posY + 14f), new Vector2(404f, 26f));
        hText.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(hText);

        CreateLeftText(parent, "Body_" + stepNum, body, 17.5f, PixelModalUIHelper.PaletteSoftSteel, new Vector2(32f, posY - 14f), new Vector2(404f, 30f));
    }

    private Image CreateSectionBox(RectTransform parent, string objName, Vector2 pos, Vector2 size, string headerStr)
    {
        Image box = PixelModalUIHelper.CreateImage(
            objName,
            parent,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            pos,
            size);
        box.type = Image.Type.Sliced;
        box.pixelsPerUnitMultiplier = 1.6f;
        box.raycastTarget = false;

        TMP_Text header = PixelModalUIHelper.CreateText("SectionHeader", box.rectTransform, headerStr, 25f, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, size.y * 0.5f - 28f), new Vector2(size.x - 40f, 36f), unicodeFont);
        header.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(header);

        CreateRowDivider(box.rectTransform, size.y * 0.5f - 50f, size.x - 44f, 0.55f);
        return box;
    }

    private void CreateRowDivider(RectTransform parent, float posY, float width, float alpha = 0.28f)
    {
        Image line = PixelModalUIHelper.CreateImage(
            "Divider",
            parent,
            squareSprite,
            new Color(0.56f, 0.68f, 0.80f, alpha),
            new Vector2(0f, posY),
            new Vector2(width, 2f));
        line.raycastTarget = false;
    }

    private void CreateKeycap(RectTransform parent, string keyText, Vector2 pos, Vector2 size, float fontSize, ProceduralArtHelper.PokemonButtonTone tone)
    {
        Image keyImg = PixelModalUIHelper.CreateImage(
            "Keycap_" + keyText,
            parent,
            PixelModalUIHelper.GetButtonSprite(tone),
            Color.white,
            pos,
            size);
        keyImg.type = Image.Type.Sliced;
        keyImg.pixelsPerUnitMultiplier = 1.5f;
        keyImg.raycastTarget = false;

        TMP_FontAsset font = pixelFont != null ? pixelFont : unicodeFont;
        TMP_Text keyLabel = PixelModalUIHelper.CreateText("KeyText", keyImg.rectTransform, keyText, fontSize, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, 1f), size - new Vector2(6f, 4f), font, font != null ? font.material : null);
        keyLabel.fontStyle = FontStyles.Bold;
        keyLabel.textWrappingMode = TextWrappingModes.NoWrap;
        PixelModalUIHelper.ApplyPixelShadow(keyLabel);
    }

    private TMP_Text CreateLeftText(RectTransform parent, string objName, string content, float fontSize, Color color, Vector2 pos, Vector2 size)
    {
        TMP_Text t = PixelModalUIHelper.CreateText(objName, parent, content, fontSize, color, pos, size, unicodeFont);
        t.alignment = TextAlignmentOptions.MidlineLeft;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.enableAutoSizing = true;
        t.fontSizeMin = 14f;
        t.fontSizeMax = fontSize;
        return t;
    }
}
