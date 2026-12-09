using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tạo nền vũ trụ động, Trái Đất pixel xoay, dàn nhân vật đối đầu hai bên,
/// khung dock cho nút bấm và hiệu ứng chuyển động giúp Main Menu của Save Earth sinh động hơn.
/// </summary>
public class MainMenuVisualsController : MonoBehaviour
{
    public static MainMenuVisualsController Instance { get; private set; }

    [Header("Assets")]
    [SerializeField] private TMP_FontAsset pixelFont;
    [SerializeField] private Font unicodeSourceFont;
    [SerializeField] private Sprite[] heroWalkFrames;
    [SerializeField] private Sprite boss1Sprite;
    [SerializeField] private Sprite gardevoirSprite;
    [SerializeField] private Sprite blazikenSprite;

    [Header("Title References")]
    [SerializeField] private RectTransform titleSaveRect;
    [SerializeField] private RectTransform titleEarthRect;

    private struct StarEntry
    {
        public RectTransform rect;
        public Image image;
        public float baseAlpha;
        public float speed;
        public float phase;
    }

    private struct SparkEntry
    {
        public RectTransform rect;
        public Image image;
        public float speedY;
        public float driftX;
        public float phase;
    }

    private Sprite[] earthFrames;
    private Sprite squareSprite;
    private Sprite diskSprite;
    private Sprite ringSprite;
    private Sprite cardSprite;

    private Image earthImage;
    private RectTransform earthRect;
    private RectTransform earthRingOuter;
    private RectTransform earthRingInner;
    private Image heroImage;
    private RectTransform heroGroupRect;
    private RectTransform boss1Rect;
    private RectTransform boss2Rect;
    private RectTransform boss3Rect;

    private float earthTimer;
    private int earthIndex;
    private float heroTimer;
    private int heroIndex;

    private Vector2 saveBasePos;
    private Vector2 earthTitleBasePos;
    private bool hasCachedTitles;

    private readonly List<StarEntry> stars = new List<StarEntry>();
    private readonly List<SparkEntry> sparks = new List<SparkEntry>();

    private Canvas cachedMainCanvas;
    private Button startBtn;
    private Button continueBtn;
    private Button leaderboardBtn;
    private Button audioBtn;
    private Button aboutBtn;
    private Button quitBtn;
    private GameObject aboutPanel;
    private MainMenuModalStyler modalStyler;
    private MainMenuTutorialController tutorialController;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        Canvas mainCanvas = FindMainCanvas();
        if (mainCanvas == null) return;
        cachedMainCanvas = mainCanvas;

        TMP_FontAsset unicodeFont = RuntimeFontHelper.GetUnicodeTmpFont(unicodeSourceFont);
        RuntimeFontHelper.RegisterVietnameseFallback(pixelFont, unicodeSourceFont);

        squareSprite = ProceduralArtHelper.CreateSquareSprite();
        diskSprite = ProceduralArtHelper.CreateDiskSprite(48);
        ringSprite = ProceduralArtHelper.CreateRingSprite(64);
        cardSprite = ProceduralArtHelper.CreatePixelCardSprite(32, 32, 2);
        earthFrames = ProceduralArtHelper.CreatePixelEarthFrames(16, 40);

        if (titleSaveRect != null && titleEarthRect != null)
        {
            saveBasePos = titleSaveRect.anchoredPosition;
            earthTitleBasePos = titleEarthRect.anchoredPosition;
            hasCachedTitles = true;
        }

        BuildMenuShowcase(mainCanvas.GetComponent<RectTransform>());
        StyleMainMenuButtons(mainCanvas.GetComponent<RectTransform>());
        BuildAboutPanel(mainCanvas.GetComponent<RectTransform>(), unicodeFont);
        modalStyler = new MainMenuModalStyler(pixelFont, squareSprite, diskSprite);
        modalStyler.StyleAllModals(mainCanvas.transform);

        tutorialController = GetComponent<MainMenuTutorialController>();
        if (tutorialController == null)
        {
            tutorialController = gameObject.AddComponent<MainMenuTutorialController>();
        }
        tutorialController.Initialize(
            mainCanvas.GetComponent<RectTransform>(),
            pixelFont,
            unicodeFont,
            squareSprite,
            diskSprite,
            earthFrames,
            openImmediately: true);
    }

    public void OpenTutorialPanel()
    {
        tutorialController?.Show();
    }

    public void OpenAboutPanel()
    {
        if (aboutPanel != null)
        {
            aboutPanel.transform.SetAsLastSibling();
            aboutPanel.SetActive(true);
        }
    }

    public void CloseAboutPanel()
    {
        if (aboutPanel != null && aboutPanel.activeSelf)
        {
            aboutPanel.SetActive(false);
        }
    }

    public void ApplyDifficultySelectionVisual(int selectedIndex)
    {
        modalStyler?.ApplyDifficultySelectionVisual(selectedIndex);
    }

    private void Update()
    {
        if (aboutPanel != null && aboutPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseAboutPanel();
        }
        float t = Time.unscaledTime;

        // 1. Trái Đất pixel xoay mượt & hai vòng hào quang năng lượng xoay quanh
        if (earthImage != null && earthFrames != null && earthFrames.Length > 0)
        {
            earthTimer += Time.unscaledDeltaTime;
            if (earthTimer >= 0.14f)
            {
                earthTimer = 0f;
                earthIndex = (earthIndex + 1) % earthFrames.Length;
                earthImage.sprite = earthFrames[earthIndex];
            }
        }
        if (earthRect != null)
        {
            earthRect.anchoredPosition = new Vector2(0f, 188f + Mathf.Sin(t * 1.15f) * 6f);
        }
        if (earthRingOuter != null)
        {
            earthRingOuter.localEulerAngles = new Vector3(0f, 0f, t * 14f);
        }
        if (earthRingInner != null)
        {
            earthRingInner.localEulerAngles = new Vector3(0f, 0f, -t * 22f);
        }

        // 2. Nhân vật chính chạy hào khí bên trái
        if (heroImage != null && heroWalkFrames != null && heroWalkFrames.Length > 0)
        {
            heroTimer += Time.unscaledDeltaTime;
            if (heroTimer >= 0.10f)
            {
                heroTimer = 0f;
                heroIndex = (heroIndex + 1) % heroWalkFrames.Length;
                heroImage.sprite = heroWalkFrames[heroIndex];
            }
        }
        if (heroGroupRect != null)
        {
            heroGroupRect.anchoredPosition = new Vector2(-655f, -72f + Mathf.Sin(t * 2.2f) * 8f);
        }

        // 3. Đội hình 3 Boss lơ lửng đe dọa bên phải
        if (boss1Rect != null) boss1Rect.anchoredPosition = new Vector2(-115f, -95f + Mathf.Sin(t * 1.8f + 0.6f) * 10f);
        if (boss2Rect != null) boss2Rect.anchoredPosition = new Vector2(115f, -75f + Mathf.Sin(t * 2.0f + 1.8f) * 11f);
        if (boss3Rect != null) boss3Rect.anchoredPosition = new Vector2(5f, 88f + Mathf.Sin(t * 1.6f + 2.9f) * 12f);

        // 4. Hiệu ứng nhấp nhô nhẹ cho chữ SAVE EARTH
        if (hasCachedTitles)
        {
            if (titleSaveRect != null)
            {
                titleSaveRect.anchoredPosition = saveBasePos + new Vector2(0f, Mathf.Sin(t * 1.4f) * 4f);
            }
            if (titleEarthRect != null)
            {
                titleEarthRect.anchoredPosition = earthTitleBasePos + new Vector2(0f, Mathf.Sin(t * 1.4f - 0.5f) * 4f);
            }
        }

        // 5. Sao nhấp nháy & tia sáng bay lên
        for (int i = 0; i < stars.Count; i++)
        {
            StarEntry st = stars[i];
            if (st.image == null) continue;
            float pulse = 0.55f + 0.45f * Mathf.Sin(t * st.speed + st.phase);
            Color c = st.image.color;
            c.a = st.baseAlpha * pulse;
            st.image.color = c;
        }

        for (int i = 0; i < sparks.Count; i++)
        {
            SparkEntry sp = sparks[i];
            if (sp.rect == null) continue;
            Vector2 p = sp.rect.anchoredPosition;
            p.y += sp.speedY * Time.unscaledDeltaTime;
            p.x += Mathf.Sin(t * 1.8f + sp.phase) * sp.driftX * Time.unscaledDeltaTime;
            if (p.y > 570f)
            {
                p.y = -570f;
                p.x = Random.Range(-920f, 920f);
            }
            sp.rect.anchoredPosition = p;
        }
    }

    private Canvas FindMainCanvas()
    {
        Canvas[] all = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].gameObject.name == "Canvas")
            {
                return all[i];
            }
        }
        return all.Length > 0 ? all[0] : null;
    }

    private void BuildMenuShowcase(RectTransform canvasRoot)
    {
        GameObject showcaseObj = new GameObject("MainMenuVisualShowcase");
        RectTransform root = showcaseObj.AddComponent<RectTransform>();
        root.SetParent(canvasRoot, false);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.sizeDelta = Vector2.zero;
        root.SetSiblingIndex(0);

        // Nền vũ trụ trầm đồng bộ tông xanh thép Pokémon
        CreateUiImage("CosmicBackdrop", root, null, new Color(0.04f, 0.06f, 0.12f, 0.86f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        // Ánh nền tiết chế phía đường chân trời và phía sau logo
        CreateUiImage("HorizonGlow", root, diskSprite, new Color(0.16f, 0.28f, 0.44f, 0.16f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -260f), new Vector2(1800f, 760f));
        CreateUiImage("CenterSolarGlow", root, diskSprite, new Color(0.45f, 0.42f, 0.30f, 0.09f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(920f, 520f));

        // 50 ngôi sao + 20 đốm sáng năng lượng bay lên
        CreateAtmosphereParticles(root);

        // Hành tinh Trái Đất pixel xoay phía sau Logo SAVE EARTH
        BuildEarthCenterpiece(root);

        // Khung hiển thị Hero (trái) và 3 Boss (phải)
        BuildHeroShowcase(root);
        BuildBossTrioShowcase(root);

        // Khung dock tối bo viền pixel đỡ 5 nút Menu cân đối ở giữa dưới
        BuildControlDockAndBadges(root);
    }

    private void CreateAtmosphereParticles(RectTransform root)
    {
        for (int i = 0; i < 52; i++)
        {
            float sz = Random.Range(3f, 8f);
            Vector2 pos = new Vector2(Random.Range(-940f, 940f), Random.Range(-510f, 510f));
            Image starImg = CreateUiImage($"Star_{i}", root, squareSprite, new Color(0.88f, 0.95f, 1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
            stars.Add(new StarEntry
            {
                rect = starImg.rectTransform,
                image = starImg,
                baseAlpha = Random.Range(0.28f, 0.9f),
                speed = Random.Range(1.5f, 4.2f),
                phase = Random.Range(0f, 6.28f)
            });
        }

        Color[] sparkPalette =
        {
            new Color(0.95f, 0.92f, 0.82f, 0.34f),
            new Color(0.72f, 0.82f, 0.94f, 0.30f),
            new Color(0.88f, 0.80f, 0.54f, 0.28f)
        };

        for (int i = 0; i < 22; i++)
        {
            float sz = Random.Range(6f, 12f);
            Vector2 pos = new Vector2(Random.Range(-920f, 920f), Random.Range(-540f, 540f));
            Image spImg = CreateUiImage($"Spark_{i}", root, diskSprite, sparkPalette[i % sparkPalette.Length], new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
            sparks.Add(new SparkEntry
            {
                rect = spImg.rectTransform,
                image = spImg,
                speedY = Random.Range(24f, 56f),
                driftX = Random.Range(10f, 24f),
                phase = Random.Range(0f, 6.28f)
            });
        }
    }

    private void BuildEarthCenterpiece(RectTransform root)
    {
        Image aura = CreateUiImage("EarthBackdropGlow", root, diskSprite, new Color(0.24f, 0.38f, 0.56f, 0.18f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 188f), new Vector2(540f, 540f));
        aura.raycastTarget = false;

        earthRingOuter = CreateUiImage("EarthOrbitOuter", root, ringSprite, new Color(0.56f, 0.68f, 0.82f, 0.16f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 188f), new Vector2(465f, 465f)).rectTransform;
        earthRingInner = CreateUiImage("EarthOrbitInner", root, ringSprite, new Color(0.84f, 0.76f, 0.48f, 0.14f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 188f), new Vector2(405f, 405f)).rectTransform;

        earthImage = CreateUiImage("PixelEarth", root, earthFrames[0], new Color(1f, 1f, 1f, 0.94f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 188f), new Vector2(335f, 335f));
        earthRect = earthImage.rectTransform;
    }

    private void BuildHeroShowcase(RectTransform root)
    {
        GameObject group = new GameObject("HeroShowcase");
        heroGroupRect = group.AddComponent<RectTransform>();
        heroGroupRect.SetParent(root, false);
        heroGroupRect.anchoredPosition = new Vector2(-655f, -72f);
        heroGroupRect.sizeDelta = new Vector2(360f, 360f);

        CreateUiImage("HeroShadow", heroGroupRect, diskSprite, new Color(0f, 0f, 0f, 0.50f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -108f), new Vector2(150f, 48f));

        Sprite initialHero = (heroWalkFrames != null && heroWalkFrames.Length > 0) ? heroWalkFrames[0] : squareSprite;
        heroImage = CreateUiImage("HeroSprite", heroGroupRect, initialHero, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(215f, 215f));
        heroImage.preserveAspect = true;

        TMP_Text heroBadge = CreateUiText("HeroLabel", heroGroupRect, "EARTH CHAMPION", 25, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, -162f), new Vector2(290f, 40f), useUnicode: false);
        heroBadge.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(heroBadge);
    }

    private void BuildBossTrioShowcase(RectTransform root)
    {
        GameObject group = new GameObject("BossShowcase");
        RectTransform br = group.AddComponent<RectTransform>();
        br.SetParent(root, false);
        br.anchoredPosition = new Vector2(655f, -52f);
        br.sizeDelta = new Vector2(440f, 420f);

        if (boss1Sprite != null)
        {
            boss1Rect = CreateBossCardSprite("Boss1Preview", br, boss1Sprite, new Color(0f, 0f, 0f, 0.36f), new Vector2(-115f, -95f), new Vector2(150f, 150f), flipX: false);
        }
        if (gardevoirSprite != null)
        {
            boss2Rect = CreateBossCardSprite("Boss2Preview", br, gardevoirSprite, new Color(0f, 0f, 0f, 0.36f), new Vector2(115f, -75f), new Vector2(165f, 165f), flipX: true);
        }
        if (blazikenSprite != null)
        {
            boss3Rect = CreateBossCardSprite("Boss3Preview", br, blazikenSprite, new Color(0f, 0f, 0f, 0.36f), new Vector2(5f, 88f), new Vector2(215f, 215f), flipX: true);
        }

        TMP_Text bossBadge = CreateUiText("BossLabel", br, "THREE GUARDIANS", 25, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, -198f), new Vector2(310f, 40f), useUnicode: false);
        bossBadge.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(bossBadge);
    }

    private RectTransform CreateBossCardSprite(string name, RectTransform parent, Sprite sprite, Color shadowColor, Vector2 pos, Vector2 size, bool flipX)
    {
        GameObject obj = new GameObject(name);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        CreateUiImage(name + "Shadow", rt, diskSprite, shadowColor, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -size.y * 0.42f), new Vector2(size.x * 0.7f, size.y * 0.22f));
        Image img = CreateUiImage(name + "Sprite", rt, sprite, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
        img.preserveAspect = true;
        if (flipX)
        {
            img.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
        }
        return rt;
    }

    private void BuildControlDockAndBadges(RectTransform root)
    {
        // Bảng phụ Pokémon dưới chữ SAVE EARTH
        Image tagBg = CreateUiImage("TaglinePill", root, PixelModalUIHelper.GetSubWindowSprite(), Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 18f), new Vector2(736f, 56f));
        tagBg.type = Image.Type.Sliced;
        tagBg.pixelsPerUnitMultiplier = 2.2f;

        TMP_Text tagText = CreateUiText("TaglineText", root, "DEFEND PLANET EARTH  -  SURVIVE ALL THREE REALMS", 24, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, 18f), new Vector2(704f, 40f), useUnicode: false);
        tagText.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(tagText);

        // Khung cửa sổ Pokémon GBA đỡ lưới nút 2x3 cân đối ở chính giữa màn hình chính
        Image dockBg = CreateUiImage(
            "MenuControlDock",
            root,
            PixelModalUIHelper.GetDefaultWindowSprite(),
            Color.white,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -210f),
            new Vector2(692f, 344f));
        dockBg.type = Image.Type.Sliced;
        dockBg.pixelsPerUnitMultiplier = 1.6f;
    }

    private void StyleMainMenuButtons(RectTransform canvasRoot)
    {
        if (canvasRoot == null) return;

        startBtn = FindCanvasButton(canvasRoot, "Start Button");
        continueBtn = FindCanvasButton(canvasRoot, "Continue Button");
        leaderboardBtn = FindCanvasButton(canvasRoot, "Leaderboard Button");
        audioBtn = FindCanvasButton(canvasRoot, "Audio Button");
        quitBtn = FindCanvasButton(canvasRoot, "Quit Game");

        if (aboutBtn == null)
        {
            Transform existingAbout = canvasRoot.Find("About Button");
            if (existingAbout != null)
            {
                aboutBtn = existingAbout.GetComponent<Button>();
            }
            else if (audioBtn != null)
            {
                GameObject aboutObj = Instantiate(audioBtn.gameObject, canvasRoot);
                aboutObj.name = "About Button";
                aboutObj.transform.SetSiblingIndex(audioBtn.transform.GetSiblingIndex() + 1);
                aboutBtn = aboutObj.GetComponent<Button>();
                aboutBtn.onClick = new Button.ButtonClickedEvent();
                aboutBtn.onClick.AddListener(OpenAboutPanel);
            }
        }

        // Bố cục lưới Pokémon 2 cột x 3 hàng:
        // Hàng 1: START GAME | CONTINUE
        // Hàng 2: LEADERBOARD | AUDIO
        // Hàng 3: ABOUT | QUIT GAME
        ApplyBeveledButtonLook(
            startBtn,
            "START GAME",
            ProceduralArtHelper.PokemonButtonTone.Primary,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(-160f, -114f),
            new Vector2(300f, 76f),
            28f,
            enableAutoSize: false);

        ApplyContinueButtonStyle(RunSaveManager.TryLoad(out _));

        ApplyBeveledButtonLook(
            leaderboardBtn,
            "LEADERBOARD",
            ProceduralArtHelper.PokemonButtonTone.Standard,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(-160f, -210f),
            new Vector2(300f, 76f),
            25f,
            enableAutoSize: false);

        ApplyBeveledButtonLook(
            audioBtn,
            "AUDIO",
            ProceduralArtHelper.PokemonButtonTone.Standard,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(160f, -210f),
            new Vector2(300f, 76f),
            28f,
            enableAutoSize: false);

        ApplyBeveledButtonLook(
            aboutBtn,
            "ABOUT",
            ProceduralArtHelper.PokemonButtonTone.Standard,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(-160f, -306f),
            new Vector2(300f, 76f),
            28f,
            enableAutoSize: false);

        ApplyBeveledButtonLook(
            quitBtn,
            "QUIT GAME",
            ProceduralArtHelper.PokemonButtonTone.MutedDanger,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(160f, -306f),
            new Vector2(300f, 76f),
            26f,
            enableAutoSize: false);
    }

    public void ApplyContinueButtonStyle(bool hasSave)
    {
        if (continueBtn == null && cachedMainCanvas != null)
        {
            continueBtn = FindCanvasButton(cachedMainCanvas.GetComponent<RectTransform>(), "Continue Button");
        }
        if (continueBtn == null) return;

        ProceduralArtHelper.PokemonButtonTone tone = hasSave
            ? ProceduralArtHelper.PokemonButtonTone.Primary
            : ProceduralArtHelper.PokemonButtonTone.Disabled;
        Color textColor = hasSave
            ? PixelModalUIHelper.PaletteCreamWhite
            : new Color(0.60f, 0.66f, 0.74f, 0.82f);

        ApplyBeveledButtonLook(
            continueBtn,
            null,
            tone,
            textColor,
            new Vector2(160f, -114f),
            new Vector2(300f, 76f),
            hasSave ? 22f : 27f,
            enableAutoSize: hasSave,
            minAutoSize: 16f,
            maxAutoSize: 23f);
    }

    private void BuildAboutPanel(RectTransform canvasRoot, TMP_FontAsset unicodeFont)
    {
        if (canvasRoot == null || aboutPanel != null) return;

        aboutPanel = new GameObject("About Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        aboutPanel.transform.SetParent(canvasRoot, false);
        RectTransform rootRt = aboutPanel.GetComponent<RectTransform>();
        Image backdrop = aboutPanel.GetComponent<Image>();
        Color backdropColor = new Color(0.02f, 0.04f, 0.09f, 0.84f);
        PixelModalUIHelper.ConfigureFullScreenBackdrop(rootRt, backdrop, squareSprite, backdropColor);

        // Nút nền tách riêng làm con đầu tiên để bấm ra ngoài mới đóng, không đóng nhầm khi bấm vào khung thẻ
        GameObject catcherObj = new GameObject("BackdropClickCatcher", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        catcherObj.transform.SetParent(rootRt, false);
        RectTransform catcherRt = catcherObj.GetComponent<RectTransform>();
        catcherRt.anchorMin = Vector2.zero;
        catcherRt.anchorMax = Vector2.one;
        catcherRt.sizeDelta = Vector2.zero;
        catcherObj.GetComponent<Image>().color = Color.clear;
        Button backdropBtn = catcherObj.GetComponent<Button>();
        backdropBtn.transition = Selectable.Transition.None;
        backdropBtn.onClick.AddListener(CloseAboutPanel);

        PixelModalUIHelper.ModalFrameRefs frame = PixelModalUIHelper.CreatePokemonModalCard(
            rootRt,
            "AboutDialog",
            new Vector2(740f, 430f));

        PixelModalUIHelper.ModalPopInAnimator popIn = aboutPanel.AddComponent<PixelModalUIHelper.ModalPopInAnimator>();
        popIn.Configure(frame.CardRect, frame.CanvasGroup, backdrop, backdropColor);

        TMP_FontAsset uFont = unicodeFont != null ? unicodeFont : RuntimeFontHelper.GetUnicodeTmpFont(unicodeSourceFont);

        TMP_Text title = PixelModalUIHelper.CreateText(
            "AboutTitle",
            frame.CardRect,
            "VỀ CHÚNG TÔI",
            52f,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, 146f),
            new Vector2(640f, 68f),
            uFont,
            uFont != null ? uFont.material : null);
        title.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(title, new Vector2(3f, -3f));

        Image infoBox = PixelModalUIHelper.CreateImage(
            "AboutInfoWindow",
            frame.CardRect,
            PixelModalUIHelper.GetSubWindowSprite(),
            Color.white,
            new Vector2(0f, 12f),
            new Vector2(636f, 176f));
        infoBox.type = Image.Type.Sliced;
        infoBox.pixelsPerUnitMultiplier = 1.6f;
        infoBox.raycastTarget = false;

        TMP_Text gameTitle = PixelModalUIHelper.CreateText(
            "AboutGameName",
            infoBox.rectTransform,
            "SAVE EARTH",
            32f,
            PixelModalUIHelper.PaletteGoldAccent,
            new Vector2(0f, 46f),
            new Vector2(580f, 44f),
            pixelFont,
            pixelFont != null ? pixelFont.material : null);
        gameTitle.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(gameTitle);

        TMP_Text devRole = PixelModalUIHelper.CreateText(
            "AboutDeveloper",
            infoBox.rectTransform,
            "Tác giả: Đặng Quang Huy",
            32f,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, -6f),
            new Vector2(590f, 46f),
            uFont,
            uFont != null ? uFont.material : null);
        devRole.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(devRole);

        TMP_Text genreNote = PixelModalUIHelper.CreateText(
            "AboutGenre",
            infoBox.rectTransform,
            "Game sinh tồn hành động pixel-art",
            22f,
            PixelModalUIHelper.PaletteSoftSteel,
            new Vector2(0f, -50f),
            new Vector2(580f, 34f),
            uFont,
            uFont != null ? uFont.material : null);

        GameObject closeObj = new GameObject("CloseButton", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        closeObj.transform.SetParent(frame.CardRect, false);
        Button closeBtn = closeObj.GetComponent<Button>();
        closeBtn.onClick.AddListener(CloseAboutPanel);
        PixelModalUIHelper.ConfigurePokemonButton(
            closeBtn,
            "ĐÓNG",
            ProceduralArtHelper.PokemonButtonTone.Primary,
            PixelModalUIHelper.PaletteCreamWhite,
            new Vector2(0f, -140f),
            new Vector2(280f, 68f),
            28f,
            uFont);

        aboutPanel.SetActive(false);
    }

    private static void ApplyBeveledButtonLook(
        Button btn,
        string overrideLabel,
        ProceduralArtHelper.PokemonButtonTone tone,
        Color textColor,
        Vector2 pos,
        Vector2 size,
        float fontSize,
        bool enableAutoSize,
        float minAutoSize = 14f,
        float maxAutoSize = 26f)
    {
        if (btn == null) return;

        PixelModalUIHelper.ConfigurePokemonButton(btn, overrideLabel, tone, textColor, pos, size, fontSize);

        TMP_Text label = btn.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.enableAutoSizing = enableAutoSize;
            label.fontSizeMin = minAutoSize;
            label.fontSizeMax = maxAutoSize;
            label.fontSize = fontSize;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Ellipsis;
        }
    }

    private static Button FindCanvasButton(RectTransform root, string objName)
    {
        Transform t = root.Find(objName);
        return t != null ? t.GetComponent<Button>() : null;
    }

    private Image CreateUiImage(string name, Transform parent, Sprite sprite, Color color, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        Image img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private TMP_Text CreateUiText(string name, Transform parent, string text, float fontSize, Color color, Vector2 pos, Vector2 size, bool useUnicode)
    {
        GameObject go = new GameObject(name);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (useUnicode)
        {
            TMP_FontAsset uFont = RuntimeFontHelper.GetUnicodeTmpFont(unicodeSourceFont);
            if (uFont != null) tmp.font = uFont;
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
