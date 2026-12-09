using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Cutscene ngay tại chiến trường khi nhân vật ngã xuống:
/// đóng băng quái xung quanh trong khoảnh khắc bi tráng, diễn hoạt nhân vật gục ngã,
/// linh hồn ánh sáng tan biến và Trái Đất chìm vào bóng tối trước khi mở bảng Game Over.
/// Có hỗ trợ nhấn phím hoặc chạm/click để bỏ qua nhanh.
/// </summary>
public class DefeatCutsceneTransition : MonoBehaviour
{
    private const float TotalCutsceneDuration = 3.35f;
    private const float SkipUnlockDelay = 0.45f;

    private static DefeatCutsceneTransition activeInstance;

    private struct EmberSpark
    {
        public Transform Transform;
        public SpriteRenderer Renderer;
        public Vector3 Velocity;
        public Color BaseColor;
        public float Life;
        public float MaxLife;
        public float Drag;
    }

    private struct SoulMote
    {
        public Transform Transform;
        public SpriteRenderer Renderer;
        public Vector3 StartPos;
        public Color BaseColor;
        public float SpeedY;
        public float DriftAmp;
        public float Phase;
        public float SpawnDelay;
    }

    private Action onCompleteCallback;
    private GameObject worldRoot;
    private GameObject overlayCanvasObj;
    private bool skipRequested;
    private bool hasCompleted;
    private bool hasPlayedGameOverSfx;
    private float elapsed;

    private RectTransform topBar;
    private RectTransform bottomBar;
    private Image backdropVeil;
    private Image flashOverlay;
    private TMP_Text phaseTagText;
    private TMP_Text subtitleText;
    private CanvasGroup skipHintGroup;

    private readonly List<EmberSpark> sparks = new List<EmberSpark>();
    private readonly List<SoulMote> soulMotes = new List<SoulMote>();

    public static Coroutine Play(
        MonoBehaviour host,
        PlayerController player,
        Action<Transform> onSetCameraTarget,
        Action onComplete)
    {
        if (activeInstance != null)
        {
            return null;
        }
        if (host == null)
        {
            onComplete?.Invoke();
            return null;
        }

        GameObject runnerObj = new GameObject("DefeatCutsceneRunner");
        activeInstance = runnerObj.AddComponent<DefeatCutsceneTransition>();
        return activeInstance.StartCoroutine(activeInstance.RunCutsceneRoutine(player, onSetCameraTarget, onComplete));
    }

    private void Update()
    {
        if (hasCompleted || elapsed < SkipUnlockDelay) return;

        bool keySkip = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape);
        bool pointerSkip = Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);
        if (keySkip || pointerSkip)
        {
            skipRequested = true;
        }
    }

    private void OnDestroy()
    {
        if (activeInstance == this)
        {
            activeInstance = null;
        }
        CleanupCutsceneObjects();
    }

    private IEnumerator RunCutsceneRoutine(
        PlayerController player,
        Action<Transform> onSetCameraTarget,
        Action onComplete)
    {
        onCompleteCallback = onComplete;

        Vector3 defeatPos = player != null ? player.transform.position : Vector3.zero;
        Sprite heroSprite = null;
        bool heroFlipX = false;
        Vector3 heroScale = Vector3.one;
        int heroLayerId = 0;
        int heroOrder = 10;
        if (player != null)
        {
            player.GetCutsceneVisualSnapshot(out heroSprite, out heroFlipX, out heroScale, out heroLayerId, out heroOrder);
        }

        FreezeActiveBattlefield();
        AudioController.Instance?.StopSkyBeam(0.25f);

        Sprite squareSprite = ProceduralArtHelper.CreateSquareSprite();
        Sprite diskSprite = ProceduralArtHelper.CreateDiskSprite(48);
        Sprite ringSprite = ProceduralArtHelper.CreateRingSprite(64);
        Sprite[] earthFrames = ProceduralArtHelper.CreatePixelEarthFrames(16, 40);

        worldRoot = new GameObject("DefeatCutsceneWorld");
        GameObject camAnchor = new GameObject("DefeatCutsceneCamAnchor");
        camAnchor.transform.SetParent(worldRoot.transform, false);
        camAnchor.transform.position = new Vector3(defeatPos.x, defeatPos.y, 0f);
        onSetCameraTarget?.Invoke(camAnchor.transform);

        BuildOverlayCanvas(squareSprite);

        // Diễn viên anh hùng tại vị trí gục ngã
        GameObject actorObj = new GameObject("DefeatHeroActor");
        actorObj.transform.SetParent(worldRoot.transform, false);
        actorObj.transform.position = defeatPos;
        actorObj.transform.localScale = heroScale;
        SpriteRenderer actorSr = actorObj.AddComponent<SpriteRenderer>();
        actorSr.sprite = heroSprite != null ? heroSprite : diskSprite;
        actorSr.flipX = heroFlipX;
        actorSr.sortingLayerID = heroLayerId;
        actorSr.sortingOrder = heroOrder + 5;

        GameObject shadowObj = new GameObject("DefeatHeroShadow");
        shadowObj.transform.SetParent(worldRoot.transform, false);
        shadowObj.transform.position = defeatPos + new Vector3(0f, -0.35f, 0f);
        shadowObj.transform.localScale = new Vector3(1.25f, 0.45f, 1f);
        SpriteRenderer shadowSr = shadowObj.AddComponent<SpriteRenderer>();
        shadowSr.sprite = diskSprite;
        shadowSr.color = new Color(0f, 0f, 0f, 0.55f);
        shadowSr.sortingLayerID = heroLayerId;
        shadowSr.sortingOrder = heroOrder + 2;

        // Vòng sóng bi tráng lúc ngã xuống
        GameObject ringObj = new GameObject("DefeatImpactRing");
        ringObj.transform.SetParent(worldRoot.transform, false);
        ringObj.transform.position = defeatPos;
        SpriteRenderer ringSr = ringObj.AddComponent<SpriteRenderer>();
        ringSr.sprite = ringSprite;
        ringSr.color = new Color(1f, 0.25f, 0.32f, 0.85f);
        ringSr.sortingLayerID = heroLayerId;
        ringSr.sortingOrder = heroOrder + 3;

        // Hologram Trái Đất mờ dần phía trên anh hùng
        GameObject earthObj = new GameObject("FallenEarthHologram");
        earthObj.transform.SetParent(worldRoot.transform, false);
        earthObj.transform.position = defeatPos + new Vector3(0f, 2.05f, 0f);
        earthObj.transform.localScale = new Vector3(2.15f, 2.15f, 1f);
        SpriteRenderer earthSr = earthObj.AddComponent<SpriteRenderer>();
        earthSr.sprite = earthFrames[0];
        earthSr.color = new Color(1f, 1f, 1f, 0f);
        earthSr.sortingLayerID = heroLayerId;
        earthSr.sortingOrder = heroOrder + 6;

        GameObject earthGlowObj = new GameObject("FallenEarthAura");
        earthGlowObj.transform.SetParent(earthObj.transform, false);
        earthGlowObj.transform.localPosition = Vector3.zero;
        earthGlowObj.transform.localScale = new Vector3(1.55f, 1.55f, 1f);
        SpriteRenderer earthGlowSr = earthGlowObj.AddComponent<SpriteRenderer>();
        earthGlowSr.sprite = diskSprite;
        earthGlowSr.color = new Color(0.32f, 0.78f, 1f, 0f);
        earthGlowSr.sortingLayerID = heroLayerId;
        earthGlowSr.sortingOrder = heroOrder + 4;

        SpawnImpactSparks(defeatPos + new Vector3(0f, 0.25f, 0f), squareSprite, heroLayerId, heroOrder + 7);
        SpawnSoulMotes(defeatPos + new Vector3(0f, 0.2f, 0f), diskSprite, heroLayerId, heroOrder + 8);

        GameManager.Instance?.TriggerImpactPulse(-1.55f, 3.2f);
        GameManager.Instance?.TriggerScreenShake(0.24f, 0.30f);

        Vector3 recoilDir = new Vector3(heroFlipX ? 1f : -1f, 0.22f, 0f).normalized;
        float collapseSign = heroFlipX ? 1f : -1f;
        float earthSpinTimer = 0f;
        int earthFrameIdx = 0;

        elapsed = 0f;
        while (elapsed < TotalCutsceneDuration && !skipRequested)
        {
            float dt = Time.unscaledDeltaTime;
            elapsed += dt;

            // 1. Màn hình tối dần & chớp đỏ lúc trúng đòn chí mạng
            if (flashOverlay != null)
            {
                float flashAlpha = elapsed < 0.42f ? Mathf.Lerp(0.48f, 0f, elapsed / 0.42f) : 0f;
                flashOverlay.color = new Color(0.95f, 0.12f, 0.18f, flashAlpha);
            }

            if (backdropVeil != null)
            {
                float baseVeil = Mathf.Lerp(0f, 0.52f, Mathf.Clamp01(elapsed / 0.65f));
                float finalDarken = elapsed > 2.65f ? Mathf.Lerp(0f, 0.34f, Mathf.Clamp01((elapsed - 2.65f) / 0.70f)) : 0f;
                backdropVeil.color = new Color(0.03f, 0.01f, 0.03f, Mathf.Clamp01(baseVeil + finalDarken));
            }

            // 2. Thanh viền điện ảnh (letterbox)
            float barIn = Mathf.Clamp01(elapsed / 0.35f);
            float barOut = elapsed > 3.00f ? 1f - Mathf.Clamp01((elapsed - 3.00f) / 0.35f) : 1f;
            float barEnv = Mathf.SmoothStep(0f, 1f, Mathf.Min(barIn, barOut));
            if (topBar != null) topBar.anchoredPosition = new Vector2(0f, Mathf.Lerp(96f, 0f, barEnv));
            if (bottomBar != null) bottomBar.anchoredPosition = new Vector2(0f, Mathf.Lerp(-114f, 0f, barEnv));

            if (skipHintGroup != null)
            {
                float hintAlpha = elapsed < SkipUnlockDelay
                    ? 0f
                    : Mathf.Clamp01((elapsed - SkipUnlockDelay) / 0.3f) * barOut;
                skipHintGroup.alpha = hintAlpha;
            }

            // 3. Phụ đề bi tráng theo nhịp
            if (subtitleText != null)
            {
                subtitleText.text = elapsed < 1.80f
                    ? "DÙ ĐÃ CHIẾN ĐẤU ĐẾN GIÂY PHÚT CUỐI CÙNG..."
                    : "ÁNH SÁNG HI VỌNG VẪN ĐỢI NGƯỜI ĐỨNG LÊN MỘT LẦN NỮA...";
            }

            // 4. Diễn hoạt anh hùng choáng -> gục xuống mặt đất
            if (elapsed < 0.50f)
            {
                float t1 = elapsed / 0.50f;
                float kick = Mathf.Sin(t1 * Mathf.PI * 0.5f) * 0.42f;
                Vector3 jitter = elapsed < 0.28f
                    ? new Vector3(UnityEngine.Random.Range(-0.07f, 0.07f), UnityEngine.Random.Range(-0.05f, 0.05f), 0f)
                    : Vector3.zero;
                actorObj.transform.position = defeatPos + recoilDir * kick + jitter;
                actorObj.transform.rotation = Quaternion.Euler(0f, 0f, collapseSign * Mathf.Lerp(0f, 16f, t1));
                actorSr.color = Color.Lerp(new Color(1f, 0.35f, 0.35f, 1f), Color.white, Mathf.PingPong(elapsed * 16f, 1f));
            }
            else
            {
                float t2 = Mathf.Clamp01((elapsed - 0.50f) / 0.85f);
                float easedFall = 1f - Mathf.Pow(1f - t2, 3f);
                Vector3 fallenPos = defeatPos + recoilDir * 0.42f + new Vector3(0f, -0.22f * easedFall, 0f);
                actorObj.transform.position = fallenPos;
                actorObj.transform.rotation = Quaternion.Euler(0f, 0f, collapseSign * Mathf.Lerp(16f, 86f, easedFall));
                actorSr.color = Color.Lerp(Color.white, new Color(0.56f, 0.36f, 0.42f, 0.92f), easedFall);
                shadowObj.transform.position = new Vector3(fallenPos.x, fallenPos.y - 0.20f, 0f);
                shadowObj.transform.localScale = Vector3.Lerp(new Vector3(1.25f, 0.45f, 1f), new Vector3(1.65f, 0.55f, 1f), easedFall);
            }

            // 5. Vòng chấn động mờ dần
            if (elapsed < 0.95f)
            {
                float rt = elapsed / 0.95f;
                float scale = Mathf.Lerp(0.6f, 4.6f, 1f - Mathf.Pow(1f - rt, 2f));
                ringObj.transform.localScale = new Vector3(scale, scale, 1f);
                ringSr.color = new Color(1f, 0.25f, 0.32f, (1f - rt) * 0.65f);
            }
            else if (ringObj.activeSelf)
            {
                ringObj.SetActive(false);
            }

            // 6. Hologram Trái Đất tắt dần + âm thanh Game Over ở cao trào
            earthSpinTimer += dt;
            if (earthSpinTimer >= 0.14f)
            {
                earthSpinTimer -= 0.14f;
                earthFrameIdx = (earthFrameIdx + 1) % earthFrames.Length;
                earthSr.sprite = earthFrames[earthFrameIdx];
            }

            if (elapsed >= 1.25f)
            {
                float eProgress = Mathf.Clamp01((elapsed - 1.25f) / 1.85f);
                float fadeIn = Mathf.Clamp01(eProgress / 0.22f);
                float fadeOut = elapsed > 2.80f ? 1f - Mathf.Clamp01((elapsed - 2.80f) / 0.45f) : 1f;
                float dimT = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((elapsed - 1.65f) / 1.05f));

                Color earthTint = Color.Lerp(new Color(0.75f, 0.95f, 1f, 1f), new Color(0.45f, 0.14f, 0.18f, 1f), dimT);
                earthTint.a = Mathf.Min(fadeIn, fadeOut) * 0.90f;
                earthSr.color = earthTint;

                Color auraTint = Color.Lerp(new Color(0.32f, 0.78f, 1f, 0.45f), new Color(0.85f, 0.16f, 0.24f, 0.22f), dimT);
                auraTint.a *= Mathf.Min(fadeIn, fadeOut);
                earthGlowSr.color = auraTint;
            }

            if (!hasPlayedGameOverSfx && elapsed >= 1.65f)
            {
                PlayGameOverAudioOnce();
            }

            UpdateSparks(dt);
            UpdateSoulMotes(elapsed);

            yield return null;
        }

        CompleteCutscene();
    }

    private void CompleteCutscene()
    {
        if (hasCompleted) return;
        hasCompleted = true;

        PlayGameOverAudioOnce();
        CleanupCutsceneObjects();
        onCompleteCallback?.Invoke();
        Destroy(gameObject);
    }

    private void PlayGameOverAudioOnce()
    {
        if (hasPlayedGameOverSfx) return;
        hasPlayedGameOverSfx = true;
        if (AudioController.Instance != null && AudioController.Instance.gameOver != null)
        {
            AudioController.Instance.PlaySound(AudioController.Instance.gameOver);
        }
    }

    private void CleanupCutsceneObjects()
    {
        sparks.Clear();
        soulMotes.Clear();
        if (worldRoot != null)
        {
            Destroy(worldRoot);
            worldRoot = null;
        }
        if (overlayCanvasObj != null)
        {
            Destroy(overlayCanvasObj);
            overlayCanvasObj = null;
        }
    }

    private static void FreezeActiveBattlefield()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            Enemy enemy = enemies[i];
            if (enemy == null) continue;
            enemy.IsMovementPaused = true;
            enemy.IsCustomVelocityControlled = true;
            if (enemy.TryGetComponent(out IBossController bossCtrl) && bossCtrl is MonoBehaviour bossMono)
            {
                bossMono.StopAllCoroutines();
                bossMono.enabled = false;
            }
            if (enemy.TryGetComponent(out Rigidbody2D rb))
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }
            if (enemy.TryGetComponent(out Collider2D col))
            {
                col.enabled = false;
            }
        }

        EnemyProjectile[] projectiles = FindObjectsByType<EnemyProjectile>(FindObjectsSortMode.None);
        for (int i = 0; i < projectiles.Length; i++)
        {
            EnemyProjectile proj = projectiles[i];
            if (proj == null) continue;
            if (proj.TryGetComponent(out Rigidbody2D prb))
            {
                prb.linearVelocity = Vector2.zero;
                prb.simulated = false;
            }
            proj.enabled = false;
        }
    }

    private void BuildOverlayCanvas(Sprite squareSprite)
    {
        TMP_FontAsset unicodeFont = RuntimeFontHelper.GetUnicodeTmpFont();

        overlayCanvasObj = new GameObject("DefeatCutsceneCanvas");
        Canvas canvas = overlayCanvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 400;

        CanvasScaler scaler = overlayCanvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        overlayCanvasObj.AddComponent<GraphicRaycaster>();

        RectTransform root = overlayCanvasObj.GetComponent<RectTransform>();

        backdropVeil = CreateOverlayImage("BackdropVeil", root, squareSprite, new Color(0.03f, 0.01f, 0.03f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        backdropVeil.raycastTarget = true;

        flashOverlay = CreateOverlayImage("CrimsonFlash", root, squareSprite, new Color(0.95f, 0.12f, 0.18f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        flashOverlay.raycastTarget = false;

        Image topBarImg = CreateOverlayImage("TopCinemaBar", root, squareSprite, new Color(0.02f, 0.03f, 0.06f, 0.96f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 96f), new Vector2(0f, 96f));
        topBar = topBarImg.rectTransform;
        topBar.pivot = new Vector2(0.5f, 1f);
        CreateOverlayImage("TopPixelTrim", topBar, squareSprite, PixelModalUIHelper.PaletteSubRimLight, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, 3f)).raycastTarget = false;

        phaseTagText = PixelModalUIHelper.CreateText("DefeatPhaseTag", topBar, "CHỈ HUY TRÁI ĐẤT ĐÃ GỤC NGÃ", 26f, PixelModalUIHelper.PaletteGoldAccent, Vector2.zero, new Vector2(960f, 44f), unicodeFont);
        phaseTagText.fontStyle = FontStyles.Bold;
        phaseTagText.characterSpacing = 2.5f;
        PixelModalUIHelper.ApplyPixelShadow(phaseTagText);

        Image bottomBarImg = CreateOverlayImage("BottomCinemaBar", root, squareSprite, new Color(0.02f, 0.03f, 0.06f, 0.96f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, -114f), new Vector2(0f, 114f));
        bottomBar = bottomBarImg.rectTransform;
        bottomBar.pivot = new Vector2(0.5f, 0f);
        CreateOverlayImage("BottomPixelTrim", bottomBar, squareSprite, PixelModalUIHelper.PaletteSubRimLight, new Vector2(0f, 1f), new Vector2(1f, 1f), Vector2.zero, new Vector2(0f, 3f)).raycastTarget = false;

        subtitleText = PixelModalUIHelper.CreateText("DefeatSubtitleText", bottomBar, "DÙ ĐÃ CHIẾN ĐẤU ĐẾN GIÂY PHÚT CUỐI CÙNG...", 34f, PixelModalUIHelper.PaletteCreamWhite, new Vector2(0f, 4f), new Vector2(1320f, 64f), unicodeFont);
        subtitleText.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(subtitleText);

        GameObject skipObj = new GameObject("SkipCutsceneHint", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        skipObj.transform.SetParent(bottomBar, false);
        RectTransform skipRt = skipObj.GetComponent<RectTransform>();
        skipRt.anchorMin = new Vector2(1f, 0.5f);
        skipRt.anchorMax = new Vector2(1f, 0.5f);
        skipRt.anchoredPosition = new Vector2(-134f, 0f);
        skipRt.sizeDelta = new Vector2(210f, 48f);

        Image skipPillBg = skipObj.GetComponent<Image>();
        skipPillBg.sprite = PixelModalUIHelper.GetSubWindowSprite();
        skipPillBg.type = Image.Type.Sliced;
        skipPillBg.pixelsPerUnitMultiplier = 2.1f;
        skipPillBg.color = Color.white;
        skipPillBg.raycastTarget = false;

        skipHintGroup = skipObj.GetComponent<CanvasGroup>();
        skipHintGroup.alpha = 0f;

        TMP_Text skipLabel = PixelModalUIHelper.CreateText("SkipText", skipRt, "BỎ QUA >>", 21f, PixelModalUIHelper.PaletteCreamWhite, Vector2.zero, new Vector2(180f, 34f), unicodeFont);
        skipLabel.fontStyle = FontStyles.Bold;
        PixelModalUIHelper.ApplyPixelShadow(skipLabel);
    }

    private static Image CreateOverlayImage(string name, Transform parent, Sprite sprite, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        return img;
    }

    private void SpawnImpactSparks(Vector3 origin, Sprite sprite, int sortingLayerId, int sortingOrder)
    {
        for (int i = 0; i < 16; i++)
        {
            float angle = (i / 16f) * Mathf.PI * 2f + UnityEngine.Random.Range(-0.2f, 0.2f);
            float speed = UnityEngine.Random.Range(2.4f, 5.6f);
            float size = UnityEngine.Random.Range(0.11f, 0.22f);

            GameObject go = new GameObject($"DefeatSpark_{i}");
            go.transform.SetParent(worldRoot.transform, false);
            go.transform.position = origin;
            go.transform.localScale = new Vector3(size, size, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = sortingLayerId;
            sr.sortingOrder = sortingOrder;

            Color col = i % 3 == 0 ? new Color(0.45f, 0.92f, 1f, 1f) : new Color(1f, 0.32f, 0.36f, 1f);
            sr.color = col;

            sparks.Add(new EmberSpark
            {
                Transform = go.transform,
                Renderer = sr,
                Velocity = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * speed,
                BaseColor = col,
                Life = 0f,
                MaxLife = UnityEngine.Random.Range(0.45f, 0.85f),
                Drag = 3.2f
            });
        }
    }

    private void SpawnSoulMotes(Vector3 origin, Sprite sprite, int sortingLayerId, int sortingOrder)
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 start = origin + new Vector3(UnityEngine.Random.Range(-0.45f, 0.45f), UnityEngine.Random.Range(-0.15f, 0.25f), 0f);
            float size = UnityEngine.Random.Range(0.16f, 0.28f);

            GameObject go = new GameObject($"SoulMote_{i}");
            go.transform.SetParent(worldRoot.transform, false);
            go.transform.position = start;
            go.transform.localScale = new Vector3(size, size, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerID = sortingLayerId;
            sr.sortingOrder = sortingOrder;

            Color col = i % 2 == 0 ? new Color(0.48f, 0.95f, 1f, 0f) : new Color(1f, 0.86f, 0.42f, 0f);
            sr.color = col;

            soulMotes.Add(new SoulMote
            {
                Transform = go.transform,
                Renderer = sr,
                StartPos = start,
                BaseColor = col,
                SpeedY = UnityEngine.Random.Range(0.85f, 1.45f),
                DriftAmp = UnityEngine.Random.Range(0.14f, 0.30f),
                Phase = UnityEngine.Random.Range(0f, 6.28f),
                SpawnDelay = 0.55f + i * 0.14f
            });
        }
    }

    private void UpdateSparks(float dt)
    {
        for (int i = 0; i < sparks.Count; i++)
        {
            EmberSpark s = sparks[i];
            if (s.Transform == null || s.Renderer == null) continue;
            s.Life += dt;
            float t = Mathf.Clamp01(s.Life / s.MaxLife);
            s.Velocity = Vector3.Lerp(s.Velocity, Vector3.zero, s.Drag * dt);
            s.Transform.position += s.Velocity * dt;
            Color c = s.BaseColor;
            c.a = 1f - t;
            s.Renderer.color = c;
            sparks[i] = s;
        }
    }

    private void UpdateSoulMotes(float totalTime)
    {
        for (int i = 0; i < soulMotes.Count; i++)
        {
            SoulMote m = soulMotes[i];
            if (m.Transform == null || m.Renderer == null) continue;
            float localTime = totalTime - m.SpawnDelay;
            if (localTime <= 0f) continue;

            float lifeNorm = Mathf.Clamp01(localTime / 1.85f);
            float alpha = Mathf.Sin(lifeNorm * Mathf.PI) * 0.88f;
            float xOffset = Mathf.Sin(localTime * 3.2f + m.Phase) * m.DriftAmp;
            m.Transform.position = m.StartPos + new Vector3(xOffset, m.SpeedY * localTime, 0f);

            Color c = m.BaseColor;
            c.a = alpha;
            m.Renderer.color = c;
        }
    }
}
