using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Cutscene kết thúc game khi hoàn thành toàn bộ màn chơi:
/// tái hiện chiến thắng bảo vệ Trái Đất với nhạc chủ đề Save Earth Victory
/// và phần After Credits vinh danh tác giả Đặng Quang Huy cùng giáo viên hướng dẫn Nguyễn Minh Đức.
/// </summary>
public class EndingCutsceneController : MonoBehaviour
{
    public static int PendingTotalStages { get; private set; } = 3;
    public static GameDifficulty PendingDifficulty { get; private set; } = GameDifficulty.Normal;
    public static float PendingSurvivalTime { get; private set; } = 0f;

    public static void SetPendingVictoryData(int totalStages, GameDifficulty difficulty, float survivalTime)
    {
        PendingTotalStages = Mathf.Max(1, totalStages);
        PendingDifficulty = difficulty;
        PendingSurvivalTime = Mathf.Max(0f, survivalTime);
    }

    [Header("Sprites & UI Assets")]
    [SerializeField] private TMP_FontAsset pixelFont;
    [SerializeField] private Font unicodeSourceFont;
    [SerializeField] private Sprite heroFrontSprite;
    [SerializeField] private Sprite[] heroWalkFrames;
    [SerializeField] private Sprite boss1Sprite;
    [SerializeField] private Sprite gardevoirSprite;
    [SerializeField] private Sprite blazikenSprite;
    [SerializeField] private Sprite buttonFrameSprite;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip victoryAnthemClip;
    [SerializeField] private AudioClip skyBeamClip;
    [SerializeField] private AudioClip fireworkClip;

    private TMP_FontAsset unicodeFont;
    private Camera worldCam;
    private Vector3 camBasePos = new Vector3(0f, 0f, -10f);
    private float shakeIntensity;
    private float shakeTimer;

    private Image skyBackdrop;
    private Image horizonGlow;
    private Image flashOverlay;
    private Image fadeOverlay;
    private RectTransform topBar;
    private RectTransform bottomBar;
    private TMP_Text subtitleText;
    private TMP_Text phaseTagText;

    private GameObject victoryBannerGroup;
    private CanvasGroup victoryBannerCanvasGroup;
    private GameObject creditsGroup;
    private CanvasGroup creditsCanvasGroup;
    private RectTransform creditsScrollRect;
    private GameObject actionPanel;
    private GameObject skipButtonObj;

    private SpriteRenderer earthActor;
    private SpriteRenderer earthAuraActor;
    private SpriteRenderer heroActor;
    private SpriteRenderer heroShadowSr;
    private SpriteRenderer boss1Ghost;
    private SpriteRenderer boss2Ghost;
    private SpriteRenderer boss3Ghost;
    private Transform beamTransform;
    private SpriteRenderer beamOuterSr;
    private SpriteRenderer beamCoreSr;

    private Sprite[] earthSpinFrames;
    private Sprite squareSprite;
    private Sprite diskSprite;
    private Sprite ringSprite;
    private Sprite beamSprite;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private float earthAnimTimer;
    private int earthFrameIndex;
    private bool heroRunningJoyfully;
    private float heroRunTimer;
    private int heroRunIndex;
    private bool skippedToEnding;
    private bool isTransitioningOut;
    private Coroutine mainSequenceRoutine;

    private readonly List<Transform> stars = new List<Transform>();

    private static readonly Color[] FireworkColors =
    {
        new Color(1f, 0.86f, 0.28f, 1f),
        new Color(0.32f, 0.92f, 1f, 1f),
        new Color(0.45f, 1f, 0.58f, 1f),
        new Color(1f, 0.52f, 0.78f, 1f)
    };

    private void Start()
    {
        Time.timeScale = 1f;
        worldCam = Camera.main;
        if (worldCam != null)
        {
            camBasePos = worldCam.transform.position;
        }

        unicodeFont = RuntimeFontHelper.GetUnicodeTmpFont(unicodeSourceFont);
        RuntimeFontHelper.RegisterVietnameseFallback(pixelFont, unicodeSourceFont);

        BuildProceduralSprites();
        SetupAudioSources();
        BuildCutsceneStage();
        mainSequenceRoutine = StartCoroutine(PlayEndingSequence());
    }

    private void Update()
    {
        if (!skippedToEnding && !isTransitioningOut
            && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            SkipToAfterCredits();
        }

        AnimateStars();
        AnimateSpinningEarth();
        AnimateHeroIdleOrRun();
        UpdateCameraShake();
    }

    public void SkipToAfterCredits()
    {
        if (skippedToEnding || isTransitioningOut) return;
        skippedToEnding = true;

        if (mainSequenceRoutine != null)
        {
            StopCoroutine(mainSequenceRoutine);
            mainSequenceRoutine = null;
        }

        StartCoroutine(JumpToCreditsShowcaseRoutine());
    }

    public void OnPlayAgainPressed()
    {
        if (isTransitioningOut) return;
        isTransitioningOut = true;
        MapSelectionManager.SelectedMapIndex = 0;
        RunSaveManager.ClearSave();
        StartCoroutine(FadeAndLoadScene("Game", 0.45f));
    }

    public void OnMainMenuPressed()
    {
        if (isTransitioningOut) return;
        isTransitioningOut = true;
        StartCoroutine(FadeAndLoadScene("Main Menu", 0.45f));
    }

    private IEnumerator FadeAndLoadScene(string sceneName, float duration)
    {
        if (musicSource != null)
        {
            StartCoroutine(FadeAudioOut(musicSource, duration));
        }
        yield return FadeImage(fadeOverlay, fadeOverlay != null ? fadeOverlay.color.a : 0f, 1f, duration);
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator PlayEndingSequence()
    {
        if (musicSource != null && victoryAnthemClip != null)
        {
            musicSource.clip = victoryAnthemClip;
            musicSource.volume = 0.72f * Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVol", 1f));
            musicSource.loop = true;
            musicSource.Play();
        }

        yield return FadeImage(fadeOverlay, 1f, 0f, 0.6f);
        yield return AnimateLetterbox(0f, 92f, 0.5f);

        // HỒI 1: Ánh bình minh trở lại — 3 bóng ma Thủ Lĩnh tan biến trước ánh sáng hòa bình
        if (phaseTagText != null) phaseTagText.text = "CHAPTER FINALE - DAWN OF PEACE";
        StartCoroutine(LerpImageColor(skyBackdrop, skyBackdrop.color, new Color(0.06f, 0.14f, 0.30f, 1f), 2.2f));
        StartCoroutine(LerpImageColor(horizonGlow, horizonGlow.color, new Color(0.28f, 0.72f, 0.96f, 0.48f), 2.2f));

        StartCoroutine(DissolveDefeatedGuardians());
        yield return TypewriterSubtitle("BÓNG TỐI ĐÃ TAN BIẾN — BA THỦ LĨNH KHÔNG THỂ CẢN BƯỚC BẠN!", 1.9f);
        yield return new WaitForSeconds(0.55f);

        // HỒI 2: Trái Đất hồi sinh trong luồng ánh sáng & Người Hùng giáng trần
        PlaySfx(skyBeamClip, 0.78f);
        yield return RevealSavedEarth();
        StartCoroutine(HeroVictoryEntrance());
        yield return TypewriterSubtitle("TRÁI ĐẤT ĐÃ ĐƯỢC GIẢI CỨU VÀ TRÀN NGẬP SỰ SỐNG MỚI!", 1.85f);

        // Bắn pháo hoa ăn mừng quanh Trái Đất
        StartCoroutine(FireworksRoutine(5, 0.38f));
        yield return new WaitForSeconds(0.95f);

        // HỒI 3: Bảng Vinh Danh Chiến Thắng Save Earth
        yield return FadeImage(flashOverlay, 0f, 0.65f, 0.18f);
        if (victoryBannerGroup != null) victoryBannerGroup.SetActive(true);
        StartCoroutine(FadeCanvasGroup(victoryBannerCanvasGroup, 0f, 1f, 0.5f));
        yield return FadeImage(flashOverlay, 0.65f, 0f, 0.55f);

        yield return new WaitForSeconds(3.2f);
        yield return FadeCanvasGroup(victoryBannerCanvasGroup, 1f, 0f, 0.55f);
        if (victoryBannerGroup != null) victoryBannerGroup.SetActive(false);

        // HỒI 4: AFTER CREDITS — Vinh danh Đặng Quang Huy & Nguyễn Minh Đức
        yield return PlayAfterCreditsSequence();
    }

    private IEnumerator JumpToCreditsShowcaseRoutine()
    {
        if (musicSource != null && victoryAnthemClip != null && !musicSource.isPlaying)
        {
            musicSource.clip = victoryAnthemClip;
            musicSource.volume = 0.72f * Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVol", 1f));
            musicSource.loop = true;
            musicSource.Play();
        }

        if (boss1Ghost != null) boss1Ghost.gameObject.SetActive(false);
        if (boss2Ghost != null) boss2Ghost.gameObject.SetActive(false);
        if (boss3Ghost != null) boss3Ghost.gameObject.SetActive(false);
        if (victoryBannerGroup != null) victoryBannerGroup.SetActive(false);
        if (beamTransform != null) beamTransform.gameObject.SetActive(false);
        if (subtitleText != null) subtitleText.text = string.Empty;

        if (skyBackdrop != null) skyBackdrop.color = new Color(0.05f, 0.11f, 0.25f, 1f);
        if (horizonGlow != null) horizonGlow.color = new Color(0.24f, 0.66f, 0.92f, 0.45f);

        ShowEarthImmediately();
        if (heroActor != null)
        {
            heroActor.gameObject.SetActive(true);
            heroActor.transform.position = new Vector3(-4.2f, -1.75f, 0f);
            heroActor.color = Color.white;
            heroRunningJoyfully = true;
        }
        if (heroShadowSr != null)
        {
            heroShadowSr.enabled = true;
            heroShadowSr.transform.position = new Vector3(-4.2f, -2.15f, 0f);
        }

        yield return AnimateLetterbox(topBar != null ? topBar.sizeDelta.y : 0f, 70f, 0.25f);
        yield return PlayAfterCreditsSequence(fastScroll: true);
    }

    private IEnumerator DissolveDefeatedGuardians()
    {
        SpriteRenderer[] ghosts = { boss1Ghost, boss2Ghost, boss3Ghost };
        for (int i = 0; i < ghosts.Length; i++)
        {
            if (ghosts[i] != null) ghosts[i].gameObject.SetActive(true);
        }

        float dur = 1.6f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / dur);
            float alpha = (1f - p) * 0.72f;
            for (int i = 0; i < ghosts.Length; i++)
            {
                SpriteRenderer sr = ghosts[i];
                if (sr == null) continue;
                sr.color = new Color(1f, 0.85f, 0.75f, alpha);
                sr.transform.position += Vector3.up * (Time.deltaTime * 0.65f);
                if (p > 0.85f) sr.gameObject.SetActive(false);
            }
            yield return null;
        }
    }

    private IEnumerator RevealSavedEarth()
    {
        if (earthActor == null) yield break;

        earthActor.gameObject.SetActive(true);
        if (earthAuraActor != null) earthAuraActor.gameObject.SetActive(true);

        Vector3 startScale = Vector3.one * 0.4f;
        Vector3 targetScale = Vector3.one * 4.4f;
        earthActor.transform.position = new Vector3(0f, 1.3f, 0f);

        float dur = 1.25f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / dur), 2.5f);
            earthActor.transform.localScale = Vector3.Lerp(startScale, targetScale, ease);
            earthActor.color = new Color(1f, 1f, 1f, ease);
            if (earthAuraActor != null)
            {
                earthAuraActor.transform.position = earthActor.transform.position;
                earthAuraActor.transform.localScale = Vector3.Lerp(startScale * 1.4f, Vector3.one * 6.4f, ease);
                earthAuraActor.color = new Color(0.32f, 0.88f, 1f, 0.38f * ease);
            }
            yield return null;
        }

        SpawnBurstRing(earthActor.transform.position, new Color(0.38f, 0.95f, 1f, 0.9f), 1.4f, 6.2f, 0.55f);
        TriggerShake(0.14f, 0.25f);
    }

    private void ShowEarthImmediately()
    {
        if (earthActor != null)
        {
            earthActor.gameObject.SetActive(true);
            earthActor.transform.position = new Vector3(0f, 1.85f, 0f);
            earthActor.transform.localScale = Vector3.one * 3.8f;
            earthActor.color = new Color(1f, 1f, 1f, 0.9f);
        }
        if (earthAuraActor != null)
        {
            earthAuraActor.gameObject.SetActive(true);
            earthAuraActor.transform.position = new Vector3(0f, 1.85f, 0f);
            earthAuraActor.transform.localScale = Vector3.one * 5.6f;
            earthAuraActor.color = new Color(0.32f, 0.88f, 1f, 0.34f);
        }
    }

    private IEnumerator HeroVictoryEntrance()
    {
        if (heroActor == null) yield break;

        yield return OpenSkyBeam(0.28f);

        heroActor.gameObject.SetActive(true);
        if (heroShadowSr != null) heroShadowSr.enabled = true;

        Vector3 air = new Vector3(0f, 6.2f, 0f);
        Vector3 ground = new Vector3(0f, -1.75f, 0f);
        float dur = 0.85f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / dur);
            float ease = 1f - Mathf.Pow(1f - p, 2.3f);
            heroActor.transform.position = Vector3.Lerp(air, ground, ease);
            heroActor.color = new Color(1f, 0.98f, 0.85f, Mathf.Clamp01(p * 3f));
            yield return null;
        }

        heroActor.transform.position = ground;
        heroActor.color = Color.white;
        SpawnBurstRing(ground, new Color(1f, 0.92f, 0.45f, 0.95f), 0.6f, 3.8f, 0.42f);

        yield return CloseSkyBeam(0.32f);
        heroRunningJoyfully = true;

        // Di chuyển nhẹ sang trái để nhường sân khấu trung tâm cho After Credits
        Vector3 sideSpot = new Vector3(-4.2f, -1.75f, 0f);
        float walkDur = 1.4f;
        t = 0f;
        while (t < walkDur)
        {
            t += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / walkDur));
            heroActor.transform.position = Vector3.Lerp(ground, sideSpot, p);
            if (heroShadowSr != null)
            {
                heroShadowSr.transform.position = new Vector3(heroActor.transform.position.x, -2.15f, 0f);
            }
            yield return null;
        }
    }

    private IEnumerator FireworksRoutine(int count, float interval)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = new Vector3(Random.Range(-5.2f, 5.2f), Random.Range(0.2f, 3.6f), 0f);
            Color col = FireworkColors[i % FireworkColors.Length];
            SpawnBurstRing(pos, col, 0.25f, 2.6f, 0.48f);
            PlaySfx(fireworkClip, 0.35f);
            yield return new WaitForSeconds(interval);
        }
    }

    private IEnumerator PlayAfterCreditsSequence(bool fastScroll = false)
    {
        skippedToEnding = true;
        if (phaseTagText != null) phaseTagText.text = "AFTER CREDITS - SAVE EARTH";
        if (subtitleText != null) subtitleText.text = string.Empty;
        if (skipButtonObj != null) skipButtonObj.SetActive(false);

        if (earthActor != null)
        {
            StartCoroutine(MoveWorldTransform(earthActor.transform, new Vector3(0f, 2.25f, 0f), 0.7f));
            StartCoroutine(ScaleWorldTransform(earthActor.transform, Vector3.one * 3.5f, 0.7f));
        }
        if (earthAuraActor != null)
        {
            StartCoroutine(MoveWorldTransform(earthAuraActor.transform, new Vector3(0f, 2.25f, 0f), 0.7f));
            StartCoroutine(ScaleWorldTransform(earthAuraActor.transform, Vector3.one * 5.2f, 0.7f));
        }

        if (creditsGroup != null) creditsGroup.SetActive(true);
        yield return FadeCanvasGroup(creditsCanvasGroup, 0f, 1f, 0.55f);

        // Cuộn bảng Credit lên vị trí trưng bày trung tâm rõ nét
        if (creditsScrollRect != null)
        {
            Vector2 startAnchored = fastScroll ? new Vector2(0f, -150f) : new Vector2(0f, -520f);
            Vector2 endAnchored = new Vector2(0f, 18f);
            float scrollDur = fastScroll ? 1.1f : 4.2f;
            float elapsed = 0f;
            while (elapsed < scrollDur)
            {
                elapsed += Time.deltaTime;
                float ease = 1f - Mathf.Pow(1f - Mathf.Clamp01(elapsed / scrollDur), 2f);
                creditsScrollRect.anchoredPosition = Vector2.Lerp(startAnchored, endAnchored, ease);
                yield return null;
            }
            creditsScrollRect.anchoredPosition = endAnchored;
        }

        // Bắn vài nhịp pháo hoa nhẹ ăn mừng và hiện nút Play Again / Main Menu
        StartCoroutine(FireworksRoutine(3, 0.65f));
        if (actionPanel != null) actionPanel.SetActive(true);
    }

    private void BuildCutsceneStage()
    {
        for (int i = 0; i < 46; i++)
        {
            GameObject star = new GameObject($"EndingStar_{i}");
            star.transform.position = new Vector3(Random.Range(-10f, 10f), Random.Range(-5.2f, 5.2f), 2f);
            SpriteRenderer sr = star.AddComponent<SpriteRenderer>();
            sr.sprite = squareSprite;
            sr.sortingOrder = -5;
            sr.color = new Color(0.92f, 0.96f, 1f, Random.Range(0.28f, 0.85f));
            float sz = Random.Range(0.05f, 0.12f);
            star.transform.localScale = new Vector3(sz, sz, 1f);
            stars.Add(star.transform);
        }

        boss1Ghost = CreateWorldActor("GhostBoss1", boss1Sprite, new Vector3(-3.1f, 1.3f, 0f), 1.75f, true, 2);
        boss2Ghost = CreateWorldActor("GhostBoss2", gardevoirSprite, new Vector3(3.1f, 1.3f, 0f), 1.75f, false, 2);
        boss3Ghost = CreateWorldActor("GhostBoss3", blazikenSprite, new Vector3(0f, 2.2f, 0f), 2.0f, false, 2);
        boss1Ghost.gameObject.SetActive(false);
        boss2Ghost.gameObject.SetActive(false);
        boss3Ghost.gameObject.SetActive(false);

        earthAuraActor = CreateWorldActor("EarthAura", diskSprite, new Vector3(0f, 1.3f, 0f), 4.8f, false, 3);
        earthAuraActor.color = new Color(0.32f, 0.88f, 1f, 0f);
        earthAuraActor.gameObject.SetActive(false);

        earthActor = CreateWorldActor("SavedPixelEarth", earthSpinFrames[0], new Vector3(0f, 1.3f, 0f), 4.4f, false, 4);
        earthActor.gameObject.SetActive(false);

        heroActor = CreateWorldActor("VictoryHero", heroFrontSprite, new Vector3(0f, 6.2f, 0f), 1.95f, false, 6);
        heroActor.gameObject.SetActive(false);

        GameObject shadowObj = new GameObject("HeroShadow");
        shadowObj.transform.position = new Vector3(0f, -2.15f, 0f);
        shadowObj.transform.localScale = new Vector3(1.75f, 0.72f, 1f);
        heroShadowSr = shadowObj.AddComponent<SpriteRenderer>();
        heroShadowSr.sprite = diskSprite;
        heroShadowSr.color = new Color(0f, 0f, 0f, 0.5f);
        heroShadowSr.sortingOrder = 2;
        heroShadowSr.enabled = false;

        // Sky Beam Rig
        GameObject beamObj = new GameObject("VictorySkyBeam");
        beamObj.transform.position = new Vector3(0f, 3.8f, 0f);
        beamTransform = beamObj.transform;
        GameObject outer = new GameObject("OuterBeam");
        outer.transform.SetParent(beamTransform, false);
        beamOuterSr = outer.AddComponent<SpriteRenderer>();
        beamOuterSr.sprite = beamSprite;
        beamOuterSr.sortingOrder = 5;
        GameObject core = new GameObject("CoreBeam");
        core.transform.SetParent(beamTransform, false);
        beamCoreSr = core.AddComponent<SpriteRenderer>();
        beamCoreSr.sprite = beamSprite;
        beamCoreSr.sortingOrder = 7;
        beamObj.SetActive(false);

        // Background Canvas (World camera behind sprites)
        Canvas bgCanvas = FindFirstObjectByType<Canvas>();
        if (bgCanvas == null)
        {
            GameObject cObj = new GameObject("EndingBgCanvas");
            bgCanvas = cObj.AddComponent<Canvas>();
            CanvasScaler scaler = cObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            cObj.AddComponent<GraphicRaycaster>();
        }
        bgCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        bgCanvas.worldCamera = worldCam;
        bgCanvas.planeDistance = 18f;

        RectTransform bgRoot = bgCanvas.GetComponent<RectTransform>();
        skyBackdrop = CreateUiImage("SkyBackdrop", bgRoot, new Color(0.11f, 0.04f, 0.09f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        skyBackdrop.raycastTarget = false;
        horizonGlow = CreateUiImage("HorizonGlow", bgRoot, new Color(0.62f, 0.22f, 0.16f, 0.35f), Vector2.zero, new Vector2(1f, 0.52f), Vector2.zero, Vector2.zero);
        horizonGlow.raycastTarget = false;

        // Overlay Canvas (Letterbox + Banner + After Credits + Buttons)
        GameObject overlayObj = new GameObject("EndingOverlayCanvas");
        Canvas overlayCanvas = overlayObj.AddComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        overlayCanvas.sortingOrder = 200;
        CanvasScaler oScaler = overlayObj.AddComponent<CanvasScaler>();
        oScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        oScaler.referenceResolution = new Vector2(1920f, 1080f);
        oScaler.matchWidthOrHeight = 0.5f;
        overlayObj.AddComponent<GraphicRaycaster>();
        RectTransform oRoot = overlayCanvas.GetComponent<RectTransform>();

        topBar = CreateUiImage("TopBar", oRoot, Color.black, new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero).rectTransform;
        topBar.pivot = new Vector2(0.5f, 1f);
        CreateUiImage("TopRim", topBar, PixelModalUIHelper.PaletteSubRimLight, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 3f)).raycastTarget = false;

        bottomBar = CreateUiImage("BottomBar", oRoot, Color.black, Vector2.zero, new Vector2(1f, 0f), Vector2.zero, Vector2.zero).rectTransform;
        bottomBar.pivot = new Vector2(0.5f, 0f);
        CreateUiImage("BottomRim", bottomBar, PixelModalUIHelper.PaletteSubRimLight, new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 3f)).raycastTarget = false;

        phaseTagText = CreateUiText("PhaseTag", oRoot, "", 28, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, 496f), new Vector2(1200f, 54f), useUnicode: false);
        phaseTagText.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(phaseTagText);

        subtitleText = CreateUiText("SubtitleText", oRoot, "", 38, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, -486f), new Vector2(1660f, 84f), useUnicode: true);
        subtitleText.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(subtitleText);

        BuildVictoryBannerPanel(oRoot);
        BuildAfterCreditsPanel(oRoot);
        BuildActionPanel(oRoot);

        // Nút Bỏ qua ở góc phải dưới theo phong cách nút Pokémon
        skipButtonObj = CreatePokemonActionButton(
            "SkipButton",
            oRoot,
            "BỎ QUA >>",
            ProceduralArtHelper.PokemonButtonTone.Standard,
            new Vector2(1f, 0f),
            new Vector2(-36f, 20f),
            new Vector2(224f, 54f),
            22f,
            useUnicode: true,
            enableCursor: false,
            SkipToAfterCredits);
        RectTransform skipRt = skipButtonObj.GetComponent<RectTransform>();
        skipRt.anchorMin = new Vector2(1f, 0f);
        skipRt.anchorMax = new Vector2(1f, 0f);
        skipRt.pivot = new Vector2(1f, 0f);
        skipRt.anchoredPosition = new Vector2(-36f, 20f);

        flashOverlay = CreateUiImage("WhiteFlash", oRoot, new Color(1f, 0.98f, 0.88f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        flashOverlay.raycastTarget = false;
        fadeOverlay = CreateUiImage("BlackFade", oRoot, Color.black, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fadeOverlay.raycastTarget = false;
    }

    private void BuildVictoryBannerPanel(RectTransform oRoot)
    {
        victoryBannerGroup = new GameObject("VictoryBannerGroup");
        RectTransform rt = victoryBannerGroup.AddComponent<RectTransform>();
        rt.SetParent(oRoot, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        victoryBannerCanvasGroup = victoryBannerGroup.AddComponent<CanvasGroup>();
        victoryBannerCanvasGroup.alpha = 0f;

        Image panelBg = CreateUiImage("BannerBg", rt, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(1300f, 456f));
        panelBg.sprite = PixelModalUIHelper.GetDefaultWindowSprite();
        panelBg.type = Image.Type.Sliced;
        panelBg.pixelsPerUnitMultiplier = 1.6f;
        panelBg.raycastTarget = false;

        RectTransform cardRt = panelBg.rectTransform;

        TMP_Text mainTitle = CreateUiText("VictoryGameTitle", cardRt, "SAVE EARTH", 94, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, 144f), new Vector2(1200f, 114f), useUnicode: false);
        mainTitle.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(mainTitle, new Vector2(4f, -4f));

        TMP_Text victoryVn = CreateUiText("VictorySubVn", cardRt, "CHIẾN THẮNG VĨ ĐẠI  —  TRÁI ĐẤT ĐÃ ĐƯỢC BẢO VỆ!", 38, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, 54f), new Vector2(1200f, 64f), useUnicode: true);
        victoryVn.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(victoryVn);

        Image statsBox = CreateUiImage("VictoryStatsBox", cardRt, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -34f), new Vector2(1140f, 76f));
        statsBox.sprite = PixelModalUIHelper.GetSubWindowSprite();
        statsBox.type = Image.Type.Sliced;
        statsBox.pixelsPerUnitMultiplier = 2.1f;
        statsBox.raycastTarget = false;

        string timeFormatted = LeaderboardManager.FormatTime(PendingSurvivalTime);
        string stats = $"ALL {PendingTotalStages} REALMS CLEARED   |   DIFFICULTY: {PendingDifficulty.ToString().ToUpper()}   |   TIME: {timeFormatted}";
        TMP_Text statsText = CreateUiText("VictoryStats", statsBox.rectTransform, stats, 30, PixelModalUIHelper.PaletteCreamWhite, Vector2.zero, new Vector2(1090f, 54f), useUnicode: false);
        statsText.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(statsText);

        TMP_Text heroLine = CreateUiText("HeroLineVn", cardRt, "Người hùng đã đánh bại toàn bộ thế lực hắc ám và mang lại bình minh cho nhân loại.", 27, PixelModalUIHelper.PaletteSoftSteel, new Vector2(0f, -128f), new Vector2(1180f, 52f), useUnicode: true);
        heroLine.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(heroLine);

        victoryBannerGroup.SetActive(false);
    }

    private void BuildAfterCreditsPanel(RectTransform oRoot)
    {
        creditsGroup = new GameObject("AfterCreditsGroup");
        RectTransform rt = creditsGroup.AddComponent<RectTransform>();
        rt.SetParent(oRoot, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        creditsCanvasGroup = creditsGroup.AddComponent<CanvasGroup>();
        creditsCanvasGroup.alpha = 0f;

        GameObject scrollObj = new GameObject("CreditsScrollContainer");
        creditsScrollRect = scrollObj.AddComponent<RectTransform>();
        creditsScrollRect.SetParent(rt, false);
        creditsScrollRect.anchorMin = new Vector2(0.5f, 0.5f);
        creditsScrollRect.anchorMax = new Vector2(0.5f, 0.5f);
        creditsScrollRect.sizeDelta = new Vector2(1120f, 640f);
        creditsScrollRect.anchoredPosition = new Vector2(0f, -520f);

        Image cardBg = CreateUiImage("CreditsCardBackdrop", creditsScrollRect, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(1060f, 596f));
        cardBg.sprite = PixelModalUIHelper.GetDefaultWindowSprite();
        cardBg.type = Image.Type.Sliced;
        cardBg.pixelsPerUnitMultiplier = 1.6f;
        cardBg.raycastTarget = false;

        RectTransform cardRt = cardBg.rectTransform;

        TMP_Text acHeader = CreateUiText("AfterCreditsHeader", cardRt, "AFTER CREDITS", 34, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, 232f), new Vector2(960f, 52f), useUnicode: false);
        acHeader.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(acHeader);

        TMP_Text gameBrand = CreateUiText("CreditGameTitle", cardRt, "SAVE EARTH", 76, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, 162f), new Vector2(960f, 92f), useUnicode: false);
        gameBrand.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(gameBrand, new Vector2(3f, -3f));

        Image creditBox = CreateUiImage("CreditsSubWindow", cardRt, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -6f), new Vector2(920f, 252f));
        creditBox.sprite = PixelModalUIHelper.GetSubWindowSprite();
        creditBox.type = Image.Type.Sliced;
        creditBox.pixelsPerUnitMultiplier = 1.9f;
        creditBox.raycastTarget = false;

        RectTransform subRt = creditBox.rectTransform;

        TMP_Text devRole = CreateUiText("DevRoleLabel", subRt, "NGƯỜI LÀM GAME  /  GAME DEVELOPER", 24, PixelModalUIHelper.PaletteSoftSteel, new Vector2(0f, 82f), new Vector2(860f, 38f), useUnicode: true);
        devRole.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(devRole);

        TMP_Text devName = CreateUiText("DevNameText", subRt, "ĐẶNG QUANG HUY", 50, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, 36f), new Vector2(880f, 68f), useUnicode: true);
        devName.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(devName, new Vector2(3f, -3f));

        Image divider = CreateUiImage("CreditsDivider", subRt, new Color(0.56f, 0.68f, 0.80f, 0.36f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -2f), new Vector2(820f, 2f));
        divider.raycastTarget = false;

        TMP_Text advRole = CreateUiText("AdvisorRoleLabel", subRt, "GIÁO VIÊN HƯỚNG DẪN  /  SUPERVISOR", 24, PixelModalUIHelper.PaletteSoftSteel, new Vector2(0f, -38f), new Vector2(860f, 38f), useUnicode: true);
        advRole.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(advRole);

        TMP_Text advisorName = CreateUiText("AdvisorNameText", subRt, "NGUYỄN MINH ĐỨC", 50, PixelModalUIHelper.PaletteGoldAccent, new Vector2(0f, -84f), new Vector2(880f, 68f), useUnicode: true);
        advisorName.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(advisorName, new Vector2(3f, -3f));

        TMP_Text thanksVn = CreateUiText("ThanksVn", cardRt, "Cảm ơn bạn đã chiến đấu và bảo vệ Trái Đất thành công!", 28, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, -178f), new Vector2(980f, 48f), useUnicode: true);
        thanksVn.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(thanksVn);

        TMP_Text thanksEn = CreateUiText("ThanksEn", cardRt, $"CLEAR TIME: {LeaderboardManager.FormatTime(PendingSurvivalTime)}   |   THANK YOU FOR PLAYING!", 25, PixelModalUIHelper.PaletteSoftSteel, new Vector2(0f, -226f), new Vector2(980f, 42f), useUnicode: false);
        thanksEn.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(thanksEn);

        creditsGroup.SetActive(false);
    }

    private void BuildActionPanel(RectTransform oRoot)
    {
        actionPanel = new GameObject("EndingActionPanel");
        RectTransform rt = actionPanel.AddComponent<RectTransform>();
        rt.SetParent(oRoot, false);
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 22f);
        rt.sizeDelta = new Vector2(760f, 96f);

        CreatePokemonActionButton("PlayAgainButton", rt, "PLAY AGAIN", ProceduralArtHelper.PokemonButtonTone.Primary, new Vector2(0.5f, 0.5f), new Vector2(-180f, 0f), new Vector2(316f, 74f), 30f, useUnicode: false, enableCursor: true, OnPlayAgainPressed);
        CreatePokemonActionButton("MainMenuButton", rt, "MAIN MENU", ProceduralArtHelper.PokemonButtonTone.Standard, new Vector2(0.5f, 0.5f), new Vector2(180f, 0f), new Vector2(316f, 74f), 30f, useUnicode: false, enableCursor: true, OnMainMenuPressed);

        actionPanel.SetActive(false);
    }

    private GameObject CreatePokemonActionButton(
        string name,
        Transform parent,
        string label,
        ProceduralArtHelper.PokemonButtonTone tone,
        Vector2 anchor,
        Vector2 pos,
        Vector2 size,
        float fontSize,
        bool useUnicode,
        bool enableCursor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        Button btn = obj.GetComponent<Button>();
        btn.onClick.AddListener(onClick);

        TMP_FontAsset font = useUnicode && unicodeFont != null ? unicodeFont : pixelFont;
        PixelModalUIHelper.ConfigurePokemonButton(
            btn,
            label,
            tone,
            PixelModalUIHelper.PaletteCreamWhite,
            pos,
            size,
            fontSize,
            font,
            persistentCursor: false,
            enableCursor: enableCursor);

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        return obj;
    }

    private void AnimateStars()
    {
        for (int i = 0; i < stars.Count; i++)
        {
            if (stars[i] != null)
            {
                float s = 0.75f + 0.35f * Mathf.Sin(Time.time * (2.2f + (i % 5) * 0.65f) + i);
                stars[i].localScale = new Vector3(s, s, 1f);
            }
        }
    }

    private void AnimateSpinningEarth()
    {
        if (earthActor == null || !earthActor.gameObject.activeSelf || earthSpinFrames == null || earthSpinFrames.Length == 0)
        {
            return;
        }
        earthAnimTimer += Time.deltaTime;
        if (earthAnimTimer >= 0.14f)
        {
            earthAnimTimer = 0f;
            earthFrameIndex = (earthFrameIndex + 1) % earthSpinFrames.Length;
            earthActor.sprite = earthSpinFrames[earthFrameIndex];
        }
    }

    private void AnimateHeroIdleOrRun()
    {
        if (!heroRunningJoyfully || heroActor == null || !heroActor.gameObject.activeSelf || heroWalkFrames == null || heroWalkFrames.Length == 0)
        {
            return;
        }
        heroRunTimer += Time.deltaTime;
        if (heroRunTimer >= 0.12f)
        {
            heroRunTimer = 0f;
            heroRunIndex = (heroRunIndex + 1) % heroWalkFrames.Length;
            heroActor.sprite = heroWalkFrames[heroRunIndex];
        }
    }

    private void UpdateCameraShake()
    {
        if (worldCam == null) return;
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            Vector2 jitter = Random.insideUnitCircle * shakeIntensity;
            worldCam.transform.position = camBasePos + new Vector3(jitter.x, jitter.y, 0f);
        }
        else
        {
            worldCam.transform.position = camBasePos;
        }
    }

    private IEnumerator OpenSkyBeam(float duration)
    {
        if (beamTransform == null) yield break;
        beamTransform.gameObject.SetActive(true);
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            SetBeamVisual(Mathf.Clamp01(t / duration));
            yield return null;
        }
        SetBeamVisual(1f);
    }

    private IEnumerator CloseSkyBeam(float duration)
    {
        if (beamTransform == null) yield break;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            SetBeamVisual(1f - Mathf.Clamp01(t / duration));
            yield return null;
        }
        SetBeamVisual(0f);
        beamTransform.gameObject.SetActive(false);
    }

    private void SetBeamVisual(float progress)
    {
        if (beamOuterSr != null)
        {
            beamOuterSr.transform.localScale = new Vector3(2.8f * Mathf.Lerp(0.1f, 1f, progress), 14f, 1f);
            beamOuterSr.color = new Color(1f, 0.94f, 0.56f, 0.45f * progress);
        }
        if (beamCoreSr != null)
        {
            beamCoreSr.transform.localScale = new Vector3(1.1f * Mathf.Lerp(0.1f, 1f, progress), 14f, 1f);
            beamCoreSr.color = new Color(1f, 1f, 0.95f, 0.78f * progress);
        }
    }

    private IEnumerator TypewriterSubtitle(string message, float totalRevealTime)
    {
        if (subtitleText == null) yield break;
        subtitleText.text = string.Empty;
        float delay = totalRevealTime / Mathf.Max(1, message.Length);
        for (int i = 1; i <= message.Length; i++)
        {
            subtitleText.text = message.Substring(0, i);
            yield return new WaitForSeconds(delay);
        }
    }

    private IEnumerator AnimateLetterbox(float fromH, float toH, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float h = Mathf.Lerp(fromH, toH, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / Mathf.Max(0.01f, duration))));
            if (topBar != null) topBar.sizeDelta = new Vector2(0f, h);
            if (bottomBar != null) bottomBar.sizeDelta = new Vector2(0f, h);
            yield return null;
        }
    }

    private void TriggerShake(float intensity, float duration)
    {
        shakeIntensity = Mathf.Max(shakeIntensity, intensity);
        shakeTimer = Mathf.Max(shakeTimer, duration);
    }

    private void PlaySfx(AudioClip clip, float vol)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, vol * Mathf.Clamp01(PlayerPrefs.GetFloat("SFXVol", 1f)));
        }
    }

    private void SetupAudioSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    private void SpawnBurstRing(Vector3 pos, Color color, float startD, float endD, float life)
    {
        GameObject obj = new GameObject("VictoryRing");
        obj.transform.position = pos;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = ringSprite;
        sr.sortingOrder = 15;
        sr.color = color;
        StartCoroutine(AnimateRing(obj, sr, color, startD, endD, life));
    }

    private static IEnumerator AnimateRing(GameObject obj, SpriteRenderer sr, Color color, float startD, float endD, float life)
    {
        float t = 0f;
        while (t < life)
        {
            if (obj == null) yield break;
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / life);
            float d = Mathf.Lerp(startD, endD, p);
            obj.transform.localScale = new Vector3(d, d, 1f);
            Color c = color;
            c.a *= 1f - p;
            sr.color = c;
            yield return null;
        }
        if (obj != null) Destroy(obj);
    }

    private static IEnumerator MoveWorldTransform(Transform tr, Vector3 targetPos, float duration)
    {
        if (tr == null) yield break;
        Vector3 start = tr.position;
        float t = 0f;
        while (t < duration && tr != null)
        {
            t += Time.deltaTime;
            tr.position = Vector3.Lerp(start, targetPos, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration)));
            yield return null;
        }
    }

    private static IEnumerator ScaleWorldTransform(Transform tr, Vector3 targetScale, float duration)
    {
        if (tr == null) yield break;
        Vector3 start = tr.localScale;
        float t = 0f;
        while (t < duration && tr != null)
        {
            t += Time.deltaTime;
            tr.localScale = Vector3.Lerp(start, targetScale, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / duration)));
            yield return null;
        }
    }

    private static IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        if (cg == null) yield break;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            yield return null;
        }
        cg.alpha = to;
    }

    private static IEnumerator FadeAudioOut(AudioSource source, float duration)
    {
        if (source == null) yield break;
        float start = source.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(start, 0f, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            yield return null;
        }
        source.Stop();
    }

    private static IEnumerator LerpImageColor(Image img, Color from, Color to, float duration)
    {
        if (img == null) yield break;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            img.color = Color.Lerp(from, to, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            yield return null;
        }
        img.color = to;
    }

    private static IEnumerator FadeImage(Image img, float from, float to, float duration)
    {
        if (img == null) yield break;
        Color c = img.color;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, Mathf.Clamp01(t / Mathf.Max(0.01f, duration)));
            img.color = c;
            yield return null;
        }
        c.a = to;
        img.color = c;
    }

    private SpriteRenderer CreateWorldActor(string name, Sprite sprite, Vector3 pos, float scale, bool flipX, int order)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = pos;
        obj.transform.localScale = new Vector3(scale, scale, 1f);
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.flipX = flipX;
        sr.sortingOrder = order;
        return sr;
    }

    private Image CreateUiImage(string name, Transform parent, Color color, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.AddComponent<Image>();
        img.color = color;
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
        if (useUnicode && unicodeFont != null)
        {
            tmp.font = unicodeFont;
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

    private void BuildProceduralSprites()
    {
        squareSprite = ProceduralArtHelper.CreateSquareSprite();
        diskSprite = ProceduralArtHelper.CreateDiskSprite(32);
        ringSprite = ProceduralArtHelper.CreateRingSprite(64);
        beamSprite = ProceduralArtHelper.CreateBeamSprite();
        earthSpinFrames = ProceduralArtHelper.CreatePixelEarthFrames(16, 40);
    }
}
