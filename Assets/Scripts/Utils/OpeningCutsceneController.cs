using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Điều khiển Opening Cutscene hoành tráng giới thiệu 3 Guardian & sự giáng thế của nhân vật chính
/// trước khi mở Main Menu (có nút Skip cho cả PC và điện thoại).
/// </summary>
public class OpeningCutsceneController : MonoBehaviour
{
    [Header("Next Scene")]
    [SerializeField] private string mainMenuSceneName = "Main Menu";

    [Header("Sprites & UI Assets")]
    [SerializeField] private TMP_FontAsset pixelFont;
    [SerializeField] private Font unicodeSourceFont;
    [SerializeField] private Sprite heroFrontSprite;
    [SerializeField] private Sprite[] heroWalkFrames;
    [SerializeField] private Sprite boss1Sprite;
    [SerializeField] private Sprite gardevoirSprite;
    [SerializeField] private Sprite blazikenSprite;
    [SerializeField] private Sprite volumeBarBgSprite;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip introMusicClip;
    [SerializeField] private AudioClip bossWarningClip;
    [SerializeField] private AudioClip bossRoarClip;
    [SerializeField] private AudioClip skyBeamClip;
    [SerializeField] private AudioClip explosionClip;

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
    private TMP_Text actBannerText;
    private GameObject titleGroup;
    private CanvasGroup titleCanvasGroup;

    private SpriteRenderer boss1Actor;
    private SpriteRenderer boss2Actor;
    private SpriteRenderer boss3Actor;
    private SpriteRenderer heroActor;
    private Transform beamTransform;
    private SpriteRenderer beamOuterSr;
    private SpriteRenderer beamCoreSr;
    private SpriteRenderer heroShadowSr;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private Sprite squareSprite;
    private Sprite diskSprite;
    private Sprite ringSprite;
    private Sprite beamSprite;

    private TMP_FontAsset unicodeFont;
    private bool isSkipping;
    private readonly List<Transform> stars = new List<Transform>();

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
        StartCoroutine(PlayCutsceneSequence());
    }

    private void Update()
    {
        if (!isSkipping && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            SkipToMainMenu();
        }

        for (int i = 0; i < stars.Count; i++)
        {
            if (stars[i] != null)
            {
                float s = 0.75f + 0.35f * Mathf.Sin(Time.time * (2.5f + (i % 5) * 0.7f) + i);
                stars[i].localScale = new Vector3(s, s, 1f);
            }
        }

        if (worldCam != null)
        {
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
    }

    public void SkipToMainMenu()
    {
        if (isSkipping) return;
        isSkipping = true;
        StopAllCoroutines();
        StartCoroutine(FadeAndLoadMainMenu(0.32f));
    }

    private IEnumerator FadeAndLoadMainMenu(float fadeDuration)
    {
        if (musicSource != null)
        {
            StartCoroutine(FadeAudioOut(musicSource, fadeDuration));
        }
        yield return FadeImage(fadeOverlay, fadeOverlay != null ? fadeOverlay.color.a : 0f, 1f, fadeDuration);
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private IEnumerator PlayCutsceneSequence()
    {
        if (musicSource != null && introMusicClip != null)
        {
            musicSource.clip = introMusicClip;
            musicSource.volume = 0.42f * Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVol", 1f));
            musicSource.loop = true;
            musicSource.Play();
        }

        yield return FadeImage(fadeOverlay, 1f, 0f, 0.55f);

        // ACT 1: Trái Đất thanh bình chuyển sang mây đen bão tố
        if (actBannerText != null) actBannerText.text = "HỒI I  -  BẦU TRỜI YÊN BÌNH";
        yield return AnimateLetterbox(0f, 118f, 0.55f);
        yield return TypewriterSubtitle("HÀNH TINH TRÁI ĐẤT TỪNG CHÌM TRONG HÒA BÌNH ÊM Ả...", 1.75f);
        yield return new WaitForSeconds(0.55f);

        // Chuyển sắc trời sang đỏ thẫm
        StartCoroutine(LerpImageColor(skyBackdrop, skyBackdrop.color, new Color(0.14f, 0.03f, 0.06f, 1f), 0.9f));
        StartCoroutine(LerpImageColor(horizonGlow, horizonGlow.color, new Color(0.75f, 0.14f, 0.18f, 0.55f), 0.9f));
        PlaySfx(bossWarningClip, 0.72f);

        // ACT 2: Ba Boss Trấn Thủ giáng lâm đe dọa Trái Đất
        if (actBannerText != null) actBannerText.text = "HỒI II  -  BA THỦ LĨNH HẮC ÁM GIÁNG LÂM";
        yield return TypewriterSubtitle("CHO ĐẾN KHI BA THỦ LĨNH BÓNG TỐI TRỖI DẬY XÂM CHIẾM TRÁI ĐẤT!", 1.7f);

        yield return RevealGuardian(boss1Actor, new Vector3(-3.35f, -0.35f, 0f), new Color(0.28f, 0.85f, 1f, 0.95f), 0.55f);
        yield return new WaitForSeconds(0.25f);

        yield return RevealGuardian(boss2Actor, new Vector3(3.35f, -0.35f, 0f), new Color(0.78f, 0.35f, 1f, 0.95f), 0.55f);
        yield return new WaitForSeconds(0.25f);

        PlaySfx(bossRoarClip, 0.95f);
        yield return RevealGuardian(boss3Actor, new Vector3(0f, 0.65f, 0f), new Color(1f, 0.48f, 0.14f, 0.95f), 0.7f);
        TriggerShake(0.28f, 0.45f);
        yield return new WaitForSeconds(0.75f);

        // ACT 3: Luồng ánh sáng từ trên trời chiếu xuống, nhân vật chính hạ cánh
        if (actBannerText != null) actBannerText.text = "HỒI III  -  ÁNH SÁNG HY VỌNG";
        StartCoroutine(TypewriterSubtitle("MỘT CHIẾN BINH ĐÁP XUỐNG TỪ LUỒNG ÁNH SÁNG ĐỂ BẢO VỆ TRÁI ĐẤT!", 1.9f));
        PlaySfx(skyBeamClip, 0.85f);

        yield return OpenSkyBeam(0.32f);
        if (heroActor != null)
        {
            heroActor.gameObject.SetActive(true);
            heroShadowSr.enabled = true;
            Vector3 startAir = new Vector3(0f, 7.5f, 0f);
            Vector3 landSpot = new Vector3(0f, -1.65f, 0f);
            float descDur = 0.92f;
            float elapsed = 0f;
            while (elapsed < descDur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / descDur);
                float ease = 1f - Mathf.Pow(1f - t, 2.3f);
                heroActor.transform.position = Vector3.Lerp(startAir, landSpot, ease);
                heroActor.color = new Color(1f, 0.97f, 0.85f, Mathf.Clamp01(t * 3f));
                yield return null;
            }
            heroActor.transform.position = landSpot;
            heroActor.color = Color.white;
            SpawnBurstRing(landSpot, new Color(1f, 0.92f, 0.52f, 0.95f), 0.7f, 4.4f, 0.42f);
            TriggerShake(0.2f, 0.35f);
        }

        yield return CloseSkyBeam(0.35f);
        yield return new WaitForSeconds(0.65f);

        // ACT 4: Anh hùng xung trận + Bùng nổ logo tựa game
        if (heroActor != null && heroWalkFrames != null && heroWalkFrames.Length > 0)
        {
            float chargeDur = 0.55f;
            float t = 0f;
            int idx = 0;
            Vector3 startPos = heroActor.transform.position;
            Vector3 targetPos = new Vector3(0f, -0.35f, 0f);
            while (t < chargeDur)
            {
                t += Time.deltaTime;
                heroActor.transform.position = Vector3.Lerp(startPos, targetPos, Mathf.Clamp01(t / chargeDur));
                if (Time.frameCount % 4 == 0)
                {
                    idx = (idx + 1) % heroWalkFrames.Length;
                    heroActor.sprite = heroWalkFrames[idx];
                }
                yield return null;
            }
        }

        PlaySfx(explosionClip, 0.9f);
        TriggerShake(0.35f, 0.5f);
        yield return FadeImage(flashOverlay, 0f, 0.95f, 0.16f);

        if (actBannerText != null) actBannerText.text = string.Empty;
        if (titleGroup != null) titleGroup.SetActive(true);
        if (titleCanvasGroup != null) titleCanvasGroup.alpha = 1f;
        if (subtitleText != null) subtitleText.text = string.Empty;

        yield return FadeImage(flashOverlay, 0.95f, 0f, 0.45f);
        yield return new WaitForSeconds(1.85f);

        yield return FadeAndLoadMainMenu(0.55f);
    }

    private IEnumerator RevealGuardian(SpriteRenderer sr, Vector3 finalPos, Color ringColor, float duration)
    {
        if (sr == null) yield break;

        sr.gameObject.SetActive(true);
        Vector3 startPos = finalPos + new Vector3(0f, 3.8f, 0f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - t, 2.2f);
            sr.transform.position = Vector3.Lerp(startPos, finalPos, ease);
            sr.color = Color.Lerp(new Color(0.05f, 0.05f, 0.08f, t), Color.white, Mathf.SmoothStep(0.3f, 1f, t));
            yield return null;
        }
        sr.transform.position = finalPos;
        sr.color = Color.white;
        SpawnBurstRing(finalPos + new Vector3(0f, 0.45f, 0f), ringColor, 0.6f, 3.2f, 0.36f);
        TriggerShake(0.14f, 0.22f);
    }

    private IEnumerator OpenSkyBeam(float duration)
    {
        if (beamTransform == null) yield break;
        beamTransform.gameObject.SetActive(true);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            SetBeamVisual(t);
            yield return null;
        }
        SetBeamVisual(1f);
    }

    private IEnumerator CloseSkyBeam(float duration)
    {
        if (beamTransform == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = 1f - Mathf.Clamp01(elapsed / duration);
            SetBeamVisual(t);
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
            beamOuterSr.color = new Color(1f, 0.93f, 0.56f, 0.45f * progress);
        }
        if (beamCoreSr != null)
        {
            beamCoreSr.transform.localScale = new Vector3(1.1f * Mathf.Lerp(0.1f, 1f, progress), 14f, 1f);
            beamCoreSr.color = new Color(1f, 1f, 0.94f, 0.78f * progress);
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

    private IEnumerator AnimateLetterbox(float fromHeight, float toHeight, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float h = Mathf.Lerp(fromHeight, toHeight, Mathf.SmoothStep(0f, 1f, elapsed / duration));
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

    private static IEnumerator FadeAudioOut(AudioSource source, float duration)
    {
        if (source == null) yield break;
        float start = source.volume;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(start, 0f, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        source.Stop();
    }

    private static IEnumerator LerpImageColor(Image img, Color from, Color to, float duration)
    {
        if (img == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            img.color = Color.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        img.color = to;
    }

    private static IEnumerator FadeImage(Image img, float from, float to, float duration)
    {
        if (img == null) yield break;
        Color c = img.color;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            img.color = c;
            yield return null;
        }
        c.a = to;
        img.color = c;
    }

    private void SpawnBurstRing(Vector3 pos, Color color, float startD, float endD, float life)
    {
        GameObject obj = new GameObject("CutsceneRing");
        obj.transform.position = pos;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = ringSprite;
        sr.sortingOrder = 15;
        sr.color = color;
        StartCoroutine(AnimateRing(obj, sr, color, startD, endD, life));
    }

    private static IEnumerator AnimateRing(GameObject obj, SpriteRenderer sr, Color color, float startD, float endD, float life)
    {
        float elapsed = 0f;
        while (elapsed < life)
        {
            if (obj == null) yield break;
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / life);
            float d = Mathf.Lerp(startD, endD, t);
            obj.transform.localScale = new Vector3(d, d, 1f);
            Color c = color;
            c.a *= 1f - t;
            sr.color = c;
            yield return null;
        }
        if (obj != null) Destroy(obj);
    }

    private void SetupAudioSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    private void BuildCutsceneStage()
    {
        // Background stars in world space behind characters
        for (int i = 0; i < 42; i++)
        {
            GameObject star = new GameObject($"WorldStar_{i}");
            star.transform.position = new Vector3(Random.Range(-10f, 10f), Random.Range(-5.2f, 5.2f), 2f);
            SpriteRenderer sr = star.AddComponent<SpriteRenderer>();
            sr.sprite = squareSprite;
            sr.sortingOrder = -5;
            sr.color = new Color(0.88f, 0.94f, 1f, Random.Range(0.25f, 0.75f));
            float sz = Random.Range(0.05f, 0.12f);
            star.transform.localScale = new Vector3(sz, sz, 1f);
            stars.Add(star.transform);
        }

        boss1Actor = CreateWorldActor("CutsceneBoss1", boss1Sprite, new Vector3(-3.35f, 3.5f, 0f), 2.15f, true, 3);
        boss2Actor = CreateWorldActor("CutsceneGardevoir", gardevoirSprite, new Vector3(3.35f, 3.5f, 0f), 2.15f, false, 3);
        boss3Actor = CreateWorldActor("CutsceneBlaziken", blazikenSprite, new Vector3(0f, 4.0f, 0f), 2.45f, false, 4);
        heroActor = CreateWorldActor("CutsceneHero", heroFrontSprite, new Vector3(0f, 7.5f, 0f), 2.0f, false, 6);

        boss1Actor.gameObject.SetActive(false);
        boss2Actor.gameObject.SetActive(false);
        boss3Actor.gameObject.SetActive(false);
        heroActor.gameObject.SetActive(false);

        GameObject shadowObj = new GameObject("HeroShadow");
        shadowObj.transform.position = new Vector3(0f, -1.8f, 0f);
        shadowObj.transform.localScale = new Vector3(1.8f, 0.75f, 1f);
        heroShadowSr = shadowObj.AddComponent<SpriteRenderer>();
        heroShadowSr.sprite = diskSprite;
        heroShadowSr.color = new Color(0f, 0f, 0f, 0.55f);
        heroShadowSr.sortingOrder = 2;
        heroShadowSr.enabled = false;

        // Sky Light Beam Rig
        GameObject beamObj = new GameObject("CutsceneSkyBeam");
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

        // UI Canvas (Behind cinema overlay + subtitle + Skip Button + Final Title Slam)
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject cObj = new GameObject("CutsceneCanvas");
            canvas = cObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = worldCam;
            canvas.planeDistance = 18f;
            CanvasScaler scaler = cObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            cObj.AddComponent<GraphicRaycaster>();
        }
        else if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = worldCam;
            canvas.planeDistance = 18f;
        }

        RectTransform root = canvas.GetComponent<RectTransform>();
        skyBackdrop = CreateUiImage("SkyBackdrop", root, new Color(0.055f, 0.08f, 0.16f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        skyBackdrop.raycastTarget = false;
        horizonGlow = CreateUiImage("HorizonGlow", root, new Color(0.18f, 0.36f, 0.62f, 0.3f), new Vector2(0f, 0f), new Vector2(1f, 0.48f), Vector2.zero, Vector2.zero);
        horizonGlow.raycastTarget = false;

        // Top & Bottom Cinema Bars in overlay Canvas so they stay cleanly in front
        GameObject overlayCanvasObj = new GameObject("CutsceneOverlayCanvas");
        Canvas overlayCanvas = overlayCanvasObj.AddComponent<Canvas>();
        overlayCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        overlayCanvas.sortingOrder = 200;
        CanvasScaler oScaler = overlayCanvasObj.AddComponent<CanvasScaler>();
        oScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        oScaler.referenceResolution = new Vector2(1920f, 1080f);
        oScaler.matchWidthOrHeight = 0.5f;
        overlayCanvasObj.AddComponent<GraphicRaycaster>();
        RectTransform oRoot = overlayCanvas.GetComponent<RectTransform>();

        topBar = CreateUiImage("TopCinemaBar", oRoot, Color.black, new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 0f)).rectTransform;
        topBar.pivot = new Vector2(0.5f, 1f);

        bottomBar = CreateUiImage("BottomCinemaBar", oRoot, Color.black, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 0f)).rectTransform;
        bottomBar.pivot = new Vector2(0.5f, 0f);

        subtitleText = CreateUiText("SubtitleText", oRoot, "", 34, new Color(1f, 0.96f, 0.85f, 1f), new Vector2(0f, -475f), new Vector2(1280f, 90f), useUnicode: true);
        subtitleText.fontStyle = FontStyles.Bold;
        subtitleText.enableAutoSizing = true;
        subtitleText.fontSizeMin = 22f;
        subtitleText.fontSizeMax = 34f;
        actBannerText = CreateUiText("ActBanner", oRoot, "", 28, new Color(1f, 0.78f, 0.38f, 0.95f), new Vector2(0f, 475f), new Vector2(1200f, 60f), useUnicode: true);
        actBannerText.fontStyle = FontStyles.Bold;
        actBannerText.text = "";

        // Epic Title Reveal Overlay
        titleGroup = new GameObject("TitleReveal");
        RectTransform titleRt = titleGroup.AddComponent<RectTransform>();
        titleRt.SetParent(oRoot, false);
        titleRt.anchorMin = Vector2.zero;
        titleRt.anchorMax = Vector2.one;
        titleRt.sizeDelta = Vector2.zero;
        titleCanvasGroup = titleGroup.AddComponent<CanvasGroup>();
        titleCanvasGroup.alpha = 0f;

        Image titleBg = CreateUiImage("TitleCurtain", titleRt, new Color(0.03f, 0.04f, 0.08f, 0.84f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        titleBg.raycastTarget = false;
        TMP_Text mainTitle = CreateUiText("MainTitle", titleRt, "SAVE EARTH", 116, new Color(1f, 0.84f, 0.28f, 1f), new Vector2(0f, 35f), new Vector2(1600f, 150f));
        mainTitle.fontStyle = FontStyles.Bold;
        TMP_Text tagLine = CreateUiText("TagLine", titleRt, "BẢO VỆ TRÁI ĐẤT QUA BA VÙNG ĐẤT HIỂM NGUY", 36, new Color(0.84f, 0.92f, 1f, 1f), new Vector2(0f, -70f), new Vector2(1400f, 70f), useUnicode: true);
        tagLine.fontStyle = FontStyles.Bold;
        titleGroup.SetActive(false);

        flashOverlay = CreateUiImage("WhiteFlash", oRoot, new Color(1f, 0.98f, 0.88f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        flashOverlay.raycastTarget = false;

        // Touch / Click Skip Button at bottom-right
        GameObject skipObj = new GameObject("SkipButton");
        RectTransform skipRt = skipObj.AddComponent<RectTransform>();
        skipRt.SetParent(oRoot, false);
        skipRt.anchorMin = new Vector2(1f, 0f);
        skipRt.anchorMax = new Vector2(1f, 0f);
        skipRt.pivot = new Vector2(1f, 0f);
        skipRt.anchoredPosition = new Vector2(-36f, 28f);
        skipRt.sizeDelta = new Vector2(230f, 58f);

        Image skipBg = skipObj.AddComponent<Image>();
        skipBg.sprite = volumeBarBgSprite;
        skipBg.type = volumeBarBgSprite != null ? Image.Type.Sliced : Image.Type.Simple;
        skipBg.color = new Color(0.95f, 0.95f, 1f, 0.92f);

        Button skipBtn = skipObj.AddComponent<Button>();
        skipBtn.targetGraphic = skipBg;
        skipBtn.onClick.AddListener(SkipToMainMenu);
        TMP_Text skipLabel = CreateUiText("SkipLabel", skipRt, "BỎ QUA >>", 28, Color.white, Vector2.zero, new Vector2(220f, 54f), useUnicode: true);
        skipLabel.fontStyle = FontStyles.Bold;

        fadeOverlay = CreateUiImage("BlackFade", oRoot, Color.black, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        fadeOverlay.raycastTarget = false;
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

    private TMP_Text CreateUiText(string name, Transform parent, string text, float fontSize, Color color, Vector2 pos, Vector2 size, bool useUnicode = false)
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
    }
}
