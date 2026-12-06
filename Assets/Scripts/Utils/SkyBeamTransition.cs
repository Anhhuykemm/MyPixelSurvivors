using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tạo hiệu ứng luồng ánh sáng từ trên trời chiếu xuống:
/// kéo người chơi bay lên sau khi hạ Boss và hạ cánh tiếp đất trên map kế tiếp.
/// </summary>
public class SkyBeamTransition : MonoBehaviour
{
    private const float BeamFlyHeight = 11.5f;

    private static Sprite cachedBeamSprite;
    private static Sprite cachedDiskSprite;
    private static Sprite cachedRingSprite;
    private static Sprite cachedMoteSprite;

    public static Coroutine Play(
        MonoBehaviour host,
        PlayerController player,
        Vector3 ascendGroundPos,
        Func<Vector3> onSwitchStageAndGetLandingPos,
        Action<Transform> onSetCameraTarget,
        Action onTransitionComplete)
    {
        if (host == null || player == null)
        {
            onTransitionComplete?.Invoke();
            return null;
        }

        GameObject runnerObj = new GameObject("SkyBeamTransitionRunner");
        SkyBeamTransition runner = runnerObj.AddComponent<SkyBeamTransition>();
        return runner.StartCoroutine(runner.RunTransitionRoutine(
            player,
            ascendGroundPos,
            onSwitchStageAndGetLandingPos,
            onSetCameraTarget,
            onTransitionComplete));
    }

    public static Coroutine PlayHeroArrival(
        MonoBehaviour host,
        PlayerController player,
        Vector3 landingGroundPos,
        Action<Transform> onSetCameraTarget,
        Action onArrivalComplete)
    {
        if (host == null || player == null)
        {
            onArrivalComplete?.Invoke();
            return null;
        }

        GameObject runnerObj = new GameObject("SkyBeamArrivalRunner");
        SkyBeamTransition runner = runnerObj.AddComponent<SkyBeamTransition>();
        return runner.StartCoroutine(runner.RunHeroArrivalRoutine(
            player,
            landingGroundPos,
            onSetCameraTarget,
            onArrivalComplete));
    }

    private IEnumerator RunHeroArrivalRoutine(
        PlayerController player,
        Vector3 landingGroundPos,
        Action<Transform> onSetCameraTarget,
        Action onArrivalComplete)
    {
        EnsureProceduralSprites();

        GameObject camAnchor = new GameObject("StageArrivalCamAnchor");
        camAnchor.transform.position = new Vector3(landingGroundPos.x, landingGroundPos.y, 0f);
        onSetCameraTarget?.Invoke(camAnchor.transform);

        player.BeginStageTransitionCutscene();
        ResolvePlayerSorting(player, out int playerLayerId, out int playerOrder);
        player.PrepareSkyDescent(landingGroundPos, BeamFlyHeight);
        player.SetCutsceneVisualAlpha(0f, new Color(1f, 0.97f, 0.78f, 1f));

        AudioController.Instance?.PlaySkyBeam();
        BeamRig descendBeam = CreateBeamRig(landingGroundPos, playerLayerId, playerOrder);
        SetBeamOpenProgress(descendBeam, 1f);

        Canvas entryFlashCanvas = CreateFlashOverlay(out Image entryFlashImage);
        if (entryFlashImage != null)
        {
            entryFlashImage.color = new Color(1f, 0.97f, 0.84f, 1f);
            yield return FadeFlash(entryFlashImage, 1f, 0f, 0.42f);
        }
        if (entryFlashCanvas != null) Destroy(entryFlashCanvas.gameObject);

        yield return RunDescendAndLandSequence(
            descendBeam,
            player,
            landingGroundPos,
            playerLayerId,
            playerOrder,
            descendDuration: 0.95f,
            camAnchor,
            onSetCameraTarget,
            graceImmunitySeconds: 1.0f);

        onArrivalComplete?.Invoke();
        Destroy(gameObject);
    }

    private IEnumerator RunTransitionRoutine(
        PlayerController player,
        Vector3 ascendGroundPos,
        Func<Vector3> onSwitchStageAndGetLandingPos,
        Action<Transform> onSetCameraTarget,
        Action onTransitionComplete)
    {
        EnsureProceduralSprites();

        GameObject camAnchor = new GameObject("StageTransitionCamAnchor");
        camAnchor.transform.position = new Vector3(ascendGroundPos.x, ascendGroundPos.y, 0f);
        onSetCameraTarget?.Invoke(camAnchor.transform);

        player.BeginStageTransitionCutscene();
        ResolvePlayerSorting(player, out int playerLayerId, out int playerOrder);

        // 1. Luồng ánh sáng từ trên trời chiếu xuống vị trí người chơi
        AudioController.Instance?.PlaySkyBeam();
        BeamRig ascendBeam = CreateBeamRig(ascendGroundPos, playerLayerId, playerOrder);
        yield return AnimateBeamOpen(ascendBeam, 0.28f);

        // Hơi nâng nhẹ người chơi và tỏa sáng trước khi bay vút lên trời
        float moteTimer = 0f;
        float hoverDuration = 0.16f;
        float elapsed = 0f;
        while (elapsed < hoverDuration)
        {
            if (player == null) { Cleanup(camAnchor, ascendBeam, null, null); yield break; }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / hoverDuration);
            float ease = 1f - Mathf.Pow(1f - t, 2f);

            player.SetCutsceneWorldPosition(ascendGroundPos + new Vector3(0f, 0.42f * ease, 0f));
            Color glowTint = Color.Lerp(Color.white, new Color(1f, 0.96f, 0.72f, 1f), ease);
            player.SetCutsceneVisualAlpha(1f, glowTint);

            TickBeamPulse(ascendBeam, 1f, Time.time);
            SpawnMotesPeriodically(ascendGroundPos, playerLayerId, playerOrder, ref moteTimer, Time.deltaTime);
            yield return null;
        }

        // 2. Người chơi bay thẳng lên trời trong luồng sáng
        float ascendDuration = 0.82f;
        elapsed = 0f;
        Vector3 hoverStart = ascendGroundPos + new Vector3(0f, 0.42f, 0f);
        Vector3 skyExit = ascendGroundPos + new Vector3(0f, BeamFlyHeight, 0f);
        while (elapsed < ascendDuration)
        {
            if (player == null) { Cleanup(camAnchor, ascendBeam, null, null); yield break; }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / ascendDuration);
            float liftCurve = Mathf.Pow(t, 2.15f);

            player.SetCutsceneWorldPosition(Vector3.Lerp(hoverStart, skyExit, liftCurve));
            float fadeOut = t < 0.62f ? 1f : Mathf.InverseLerp(0.95f, 0.62f, t);
            player.SetCutsceneVisualAlpha(fadeOut, new Color(1f, 0.97f, 0.78f, 1f));

            TickBeamPulse(ascendBeam, 1.05f, Time.time);
            SpawnMotesPeriodically(ascendGroundPos, playerLayerId, playerOrder, ref moteTimer, Time.deltaTime);
            yield return null;
        }

        // 3. Chớp sáng chuyển sang Map kế tiếp
        Canvas flashCanvas = CreateFlashOverlay(out Image flashImage);
        yield return FadeFlash(flashImage, 0f, 0.94f, 0.22f);

        DestroyBeamRig(ascendBeam);
        ascendBeam = null;

        Vector3 landingGroundPos = onSwitchStageAndGetLandingPos != null
            ? onSwitchStageAndGetLandingPos()
            : Vector3.zero;

        camAnchor.transform.position = new Vector3(landingGroundPos.x, landingGroundPos.y, 0f);
        onSetCameraTarget?.Invoke(camAnchor.transform);

        if (player != null)
        {
            player.PrepareSkyDescent(landingGroundPos, BeamFlyHeight);
            player.SetCutsceneVisualAlpha(0f, new Color(1f, 0.97f, 0.78f, 1f));
        }

        BeamRig descendBeam = CreateBeamRig(landingGroundPos, playerLayerId, playerOrder);
        SetBeamOpenProgress(descendBeam, 1f);

        yield return new WaitForSeconds(0.08f);
        yield return FadeFlash(flashImage, 0.94f, 0f, 0.28f);
        if (flashCanvas != null) Destroy(flashCanvas.gameObject);

        // 4-5. Người chơi đáp từ luồng sáng trên trời xuống mặt đất của map mới
        yield return RunDescendAndLandSequence(
            descendBeam,
            player,
            landingGroundPos,
            playerLayerId,
            playerOrder,
            descendDuration: 0.78f,
            camAnchor,
            onSetCameraTarget,
            graceImmunitySeconds: 0.85f);

        onTransitionComplete?.Invoke();
        Destroy(gameObject);
    }

    private static void ResolvePlayerSorting(PlayerController player, out int layerId, out int order)
    {
        layerId = 0;
        order = 0;
        if (player != null && player.TryGetComponent(out SpriteRenderer playerSr))
        {
            layerId = playerSr.sortingLayerID;
            order = playerSr.sortingOrder;
        }
    }

    private IEnumerator RunDescendAndLandSequence(
        BeamRig descendBeam,
        PlayerController player,
        Vector3 landingGroundPos,
        int playerLayerId,
        int playerOrder,
        float descendDuration,
        GameObject camAnchor,
        Action<Transform> onSetCameraTarget,
        float graceImmunitySeconds)
    {
        float elapsed = 0f;
        float moteTimer = 0f;
        Vector3 skyEntry = landingGroundPos + new Vector3(0f, BeamFlyHeight, 0f);
        while (elapsed < descendDuration)
        {
            if (player == null) { Cleanup(camAnchor, null, descendBeam, null); yield break; }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / descendDuration);
            float landCurve = 1f - Mathf.Pow(1f - t, 2.35f);

            player.SetCutsceneWorldPosition(Vector3.Lerp(skyEntry, landingGroundPos, landCurve));
            float fadeIn = Mathf.Clamp01(t / 0.28f);
            Color tint = Color.Lerp(new Color(1f, 0.97f, 0.78f, 1f), Color.white, Mathf.SmoothStep(0.65f, 1f, t));
            player.SetCutsceneVisualAlpha(fadeIn, tint);

            TickBeamPulse(descendBeam, 1f, Time.time);
            SpawnMotesPeriodically(landingGroundPos, playerLayerId, playerOrder, ref moteTimer, Time.deltaTime);
            yield return null;
        }

        if (player != null)
        {
            player.SetCutsceneWorldPosition(landingGroundPos);
            player.SetCutsceneVisualAlpha(1f, Color.white);
        }

        SpawnLandingShockwave(landingGroundPos, playerLayerId, playerOrder);
        SpawnLandingBurstMotes(landingGroundPos, playerLayerId, playerOrder);
        GameManager.Instance?.TriggerImpactPulse(-0.68f, 0.42f);
        AudioController.Instance?.StopSkyBeam(0.65f);

        yield return AnimateBeamClose(descendBeam, 0.28f);
        DestroyBeamRig(descendBeam);

        if (player != null)
        {
            onSetCameraTarget?.Invoke(player.transform);
            player.EndStageTransitionCutscene(graceImmunitySeconds);
        }

        Destroy(camAnchor);
    }

    private static IEnumerator AnimateBeamOpen(BeamRig rig, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - t, 2.2f);
            SetBeamOpenProgress(rig, ease);
            yield return null;
        }
        SetBeamOpenProgress(rig, 1f);
    }

    private static IEnumerator AnimateBeamClose(BeamRig rig, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(t, 1.8f);
            SetBeamOpenProgress(rig, ease);
            yield return null;
        }
        SetBeamOpenProgress(rig, 0f);
    }

    private static void SetBeamOpenProgress(BeamRig rig, float progress)
    {
        if (rig == null || rig.Root == null) return;

        float widthScale = Mathf.Lerp(0.08f, 1f, progress);
        float alphaScale = Mathf.Clamp01(progress * 1.15f);

        ApplyColumnScaleAndAlpha(rig.OuterBack, rig.OuterWidth * widthScale, rig.ColumnHeight, rig.OuterColor, alphaScale);
        ApplyColumnScaleAndAlpha(rig.InnerCore, rig.CoreWidth * widthScale, rig.ColumnHeight, rig.CoreColor, alphaScale);
        ApplyColumnScaleAndAlpha(rig.FrontVeil, rig.VeilWidth * widthScale, rig.ColumnHeight, rig.VeilColor, alphaScale);

        if (rig.GroundHalo != null)
        {
            float haloScale = Mathf.Lerp(0.35f, 1f, progress);
            rig.GroundHalo.transform.localScale = new Vector3(3.1f * haloScale, 1.35f * haloScale, 1f);
            Color c = rig.HaloColor;
            c.a *= alphaScale;
            rig.GroundHalo.color = c;
        }
    }

    private static void TickBeamPulse(BeamRig rig, float intensityMultiplier, float timeValue)
    {
        if (rig == null || rig.Root == null) return;

        float pulse = 0.94f + 0.08f * Mathf.Sin(timeValue * 16f);
        ApplyColumnScaleAndAlpha(rig.OuterBack, rig.OuterWidth * pulse, rig.ColumnHeight, rig.OuterColor, intensityMultiplier);
        ApplyColumnScaleAndAlpha(rig.InnerCore, rig.CoreWidth * (0.97f + 0.06f * Mathf.Cos(timeValue * 22f)), rig.ColumnHeight, rig.CoreColor, intensityMultiplier);
        ApplyColumnScaleAndAlpha(rig.FrontVeil, rig.VeilWidth * pulse, rig.ColumnHeight, rig.VeilColor, intensityMultiplier);
    }

    private static void ApplyColumnScaleAndAlpha(SpriteRenderer sr, float worldWidth, float worldHeight, Color baseColor, float alphaMult)
    {
        if (sr == null) return;
        sr.transform.localScale = new Vector3(worldWidth, worldHeight * 0.25f, 1f);
        Color c = baseColor;
        c.a *= alphaMult;
        sr.color = c;
    }

    private static BeamRig CreateBeamRig(Vector3 groundPos, int sortingLayerId, int playerOrder)
    {
        GameObject root = new GameObject("SkyLightBeamRig");
        root.transform.position = groundPos;

        const float columnHeight = 30f;
        const float columnCenterY = 14.3f;

        SpriteRenderer halo = CreateSpriteChild(root.transform, "GroundHalo", new Vector3(0f, -0.08f, 0f), cachedDiskSprite, sortingLayerId, playerOrder - 2);
        SpriteRenderer outerBack = CreateSpriteChild(root.transform, "OuterGlowColumn", new Vector3(0f, columnCenterY, 0f), cachedBeamSprite, sortingLayerId, playerOrder - 1);
        SpriteRenderer innerCore = CreateSpriteChild(root.transform, "InnerCoreColumn", new Vector3(0f, columnCenterY, 0f), cachedBeamSprite, sortingLayerId, playerOrder - 1);
        innerCore.sortingOrder = playerOrder;
        SpriteRenderer frontVeil = CreateSpriteChild(root.transform, "FrontLightVeil", new Vector3(0f, columnCenterY, 0f), cachedBeamSprite, sortingLayerId, playerOrder + 2);

        BeamRig rig = new BeamRig
        {
            Root = root,
            GroundHalo = halo,
            OuterBack = outerBack,
            InnerCore = innerCore,
            FrontVeil = frontVeil,
            ColumnHeight = columnHeight,
            OuterWidth = 3.2f,
            CoreWidth = 1.25f,
            VeilWidth = 2.0f,
            HaloColor = new Color(1f, 0.94f, 0.62f, 0.72f),
            OuterColor = new Color(1f, 0.93f, 0.56f, 0.48f),
            CoreColor = new Color(1f, 1f, 0.94f, 0.76f),
            VeilColor = new Color(1f, 0.98f, 0.85f, 0.28f)
        };
        SetBeamOpenProgress(rig, 0f);
        return rig;
    }

    private static void DestroyBeamRig(BeamRig rig)
    {
        if (rig != null && rig.Root != null)
        {
            Destroy(rig.Root);
        }
    }

    private static SpriteRenderer CreateSpriteChild(Transform parent, string childName, Vector3 localPos, Sprite sprite, int sortingLayerId, int sortingOrder)
    {
        GameObject go = new GameObject(childName);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerID = sortingLayerId;
        sr.sortingOrder = sortingOrder;
        return sr;
    }

    private static void SpawnMotesPeriodically(Vector3 groundPos, int sortingLayerId, int playerOrder, ref float timer, float dt)
    {
        timer -= dt;
        if (timer > 0f) return;

        timer = 0.04f;
        SpawnLightMote(
            groundPos + new Vector3(UnityEngine.Random.Range(-1.05f, 1.05f), UnityEngine.Random.Range(-0.15f, 1.5f), 0f),
            new Vector2(UnityEngine.Random.Range(-0.22f, 0.22f), UnityEngine.Random.Range(5.8f, 9.6f)),
            UnityEngine.Random.Range(0.2f, 0.36f),
            UnityEngine.Random.Range(0.42f, 0.68f),
            sortingLayerId,
            playerOrder + 3);
    }

    private static void SpawnLandingBurstMotes(Vector3 groundPos, int sortingLayerId, int playerOrder)
    {
        for (int i = 0; i < 12; i++)
        {
            float angle = (i / 12f) * Mathf.PI * 2f + UnityEngine.Random.Range(-0.2f, 0.2f);
            Vector2 dir = new Vector2(Mathf.Cos(angle) * 2.2f, Mathf.Sin(angle) * 0.9f + 1.2f);
            SpawnLightMote(
                groundPos + new Vector3(0f, 0.05f, 0f),
                dir * UnityEngine.Random.Range(1.0f, 1.65f),
                UnityEngine.Random.Range(0.24f, 0.42f),
                UnityEngine.Random.Range(0.32f, 0.5f),
                sortingLayerId,
                playerOrder + 3);
        }
    }

    private static void SpawnLightMote(Vector3 worldPos, Vector2 velocity, float scale, float life, int sortingLayerId, int sortingOrder)
    {
        GameObject obj = new GameObject("SkyBeamMote");
        obj.transform.position = worldPos;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedMoteSprite;
        sr.sortingLayerID = sortingLayerId;
        sr.sortingOrder = sortingOrder;
        Color color = Color.Lerp(new Color(1f, 0.94f, 0.58f, 0.95f), Color.white, UnityEngine.Random.value);
        sr.color = color;

        BeamMoteDrift drift = obj.AddComponent<BeamMoteDrift>();
        drift.Initialize(sr, color, velocity, scale, life);
    }

    private static void SpawnLandingShockwave(Vector3 groundPos, int sortingLayerId, int playerOrder)
    {
        GameObject ringObj = new GameObject("LandingLightShockwave");
        ringObj.transform.position = groundPos + new Vector3(0f, -0.05f, 0f);
        SpriteRenderer sr = ringObj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedRingSprite;
        sr.sortingLayerID = sortingLayerId;
        sr.sortingOrder = playerOrder + 2;

        Color ringColor = new Color(1f, 0.96f, 0.68f, 0.95f);
        sr.color = ringColor;

        LandingShockwaveFade wave = ringObj.AddComponent<LandingShockwaveFade>();
        wave.Initialize(sr, ringColor, 0.8f, 4.5f, 0.42f);
    }

    private static Canvas CreateFlashOverlay(out Image flashImage)
    {
        GameObject canvasObj = new GameObject("StageTransitionFlashCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        GameObject imgObj = new GameObject("FlashCurtain");
        imgObj.transform.SetParent(canvasObj.transform, false);
        flashImage = imgObj.AddComponent<Image>();
        flashImage.raycastTarget = false;
        flashImage.color = new Color(1f, 0.98f, 0.9f, 0f);

        RectTransform rt = flashImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        return canvas;
    }

    private static IEnumerator FadeFlash(Image flashImage, float fromAlpha, float toAlpha, float duration)
    {
        if (flashImage == null) yield break;

        Color c = flashImage.color;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            c.a = Mathf.Lerp(fromAlpha, toAlpha, Mathf.SmoothStep(0f, 1f, t));
            flashImage.color = c;
            yield return null;
        }

        c.a = toAlpha;
        flashImage.color = c;
    }

    private void Cleanup(GameObject camAnchor, BeamRig a, BeamRig b, Canvas flash)
    {
        if (camAnchor != null) Destroy(camAnchor);
        DestroyBeamRig(a);
        DestroyBeamRig(b);
        if (flash != null) Destroy(flash.gameObject);
        Destroy(gameObject);
    }

    private static void EnsureProceduralSprites()
    {
        if (cachedBeamSprite == null) cachedBeamSprite = CreateBeamColumnSprite();
        if (cachedDiskSprite == null) cachedDiskSprite = CreateGroundDiskSprite();
        if (cachedRingSprite == null) cachedRingSprite = CreateShockwaveRingSprite();
        if (cachedMoteSprite == null) cachedMoteSprite = CreateSparkleMoteSprite();
    }

    private static Sprite CreateBeamColumnSprite()
    {
        const int w = 64;
        const int h = 128;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        for (int y = 0; y < h; y++)
        {
            float ny = y / (float)(h - 1);
            float bottomFade = Mathf.SmoothStep(0f, 0.055f, ny);
            float topFade = 1f - 0.12f * ny;
            float vAlpha = bottomFade * topFade;

            for (int x = 0; x < w; x++)
            {
                float nx = (x / (float)(w - 1)) * 2f - 1f;
                float edge = Mathf.Clamp01(1f - Mathf.Abs(nx));
                float hAlpha = Mathf.Pow(edge, 1.75f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, hAlpha * vAlpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
    }

    private static Sprite CreateGroundDiskSprite()
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float a = r <= 1f ? Mathf.Pow(1f - r, 1.5f) : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite CreateShockwaveRingSprite()
    {
        const int size = 96;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                float ring = Mathf.Exp(-Mathf.Pow((r - 0.88f) / 0.08f, 2f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(ring)));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite CreateSparkleMoteSprite()
    {
        const int size = 12;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Point
        };
        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - half) / half;
                float dy = Mathf.Abs(y - half) / half;
                float diamond = dx + dy;
                float a = diamond <= 1f ? 1f : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private class BeamRig
    {
        public GameObject Root;
        public SpriteRenderer GroundHalo;
        public SpriteRenderer OuterBack;
        public SpriteRenderer InnerCore;
        public SpriteRenderer FrontVeil;
        public float ColumnHeight;
        public float OuterWidth;
        public float CoreWidth;
        public float VeilWidth;
        public Color HaloColor;
        public Color OuterColor;
        public Color CoreColor;
        public Color VeilColor;
    }

    private class BeamMoteDrift : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color baseColor;
        private Vector2 velocity;
        private float startScale;
        private float duration;
        private float elapsed;

        public void Initialize(SpriteRenderer renderer, Color color, Vector2 vel, float scale, float life)
        {
            sr = renderer;
            baseColor = color;
            velocity = vel;
            startScale = scale;
            duration = Mathf.Max(0.05f, life);
            transform.localScale = new Vector3(startScale, startScale, 1f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            transform.position += (Vector3)(velocity * Time.deltaTime);

            float scale = Mathf.Lerp(startScale, startScale * 0.3f, t);
            transform.localScale = new Vector3(scale, scale * 1.35f, 1f);
            if (sr != null)
            {
                Color c = baseColor;
                c.a *= 1f - (t * t);
                sr.color = c;
            }

            if (t >= 1f) Destroy(gameObject);
        }
    }

    private class LandingShockwaveFade : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color baseColor;
        private float startDiameter;
        private float endDiameter;
        private float duration;
        private float elapsed;

        public void Initialize(SpriteRenderer renderer, Color color, float startSize, float endSize, float life)
        {
            sr = renderer;
            baseColor = color;
            startDiameter = startSize;
            endDiameter = endSize;
            duration = Mathf.Max(0.05f, life);
            transform.localScale = new Vector3(startDiameter, startDiameter * 0.45f, 1f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float ease = 1f - Mathf.Pow(1f - t, 2f);
            float d = Mathf.Lerp(startDiameter, endDiameter, ease);
            transform.localScale = new Vector3(d, d * 0.45f, 1f);
            if (sr != null)
            {
                Color c = baseColor;
                c.a *= 1f - t;
                sr.color = c;
            }

            if (t >= 1f) Destroy(gameObject);
        }
    }
}
