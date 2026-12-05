using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BossSkillType
{
    Teleport,
    RadialBarrage,
    InvulnerableShield,
    BlindPlayer
}

/// <summary>
/// Điều khiển bộ kỹ năng đặc biệt của Boss: Dịch chuyển, Bắn đạn tỏa, Vô hiệu hóa sát thương (vòng vàng) và Gây mù người chơi.
/// </summary>
public class BossController : MonoBehaviour, IBossController
{
    [Header("Skill Timing")]
    [SerializeField] private float initialSkillDelay = 4.5f;
    [SerializeField] private float globalSkillCooldown = 3.2f;

    [Header("Skill 1: Teleport")]
    [SerializeField] private float teleportWindup = 0.35f;
    [SerializeField] private float minTeleportDistance = 2.4f;
    [SerializeField] private float maxTeleportDistance = 3.6f;
    [SerializeField] private Color teleportTint = new Color(0.78f, 0.52f, 1f, 0.45f);

    [Header("Skill 2: Radial Bullet Spread")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float barrageWindup = 0.3f;
    [SerializeField] private int radialBulletCount = 12;
    [SerializeField] private float radialBulletSpeed = 4.8f;
    [SerializeField] private float radialBulletDamageScale = 0.7f;

    [Header("Skill 3: Invulnerable Golden Shield")]
    [SerializeField] private float shieldDuration = 3.5f;
    [SerializeField] private float shieldRingDiameter = 3.05f;
    [SerializeField] private Color shieldRingColor = new Color(1f, 0.84f, 0.12f, 0.94f);

    [Header("Skill 4: Player Blindness")]
    [SerializeField] private float blindWindup = 0.25f;
    [SerializeField] private float blindDuration = 3.0f;

    private Enemy enemyComponent;
    private Rigidbody2D rb;
    private EnemySpawner cachedSpawner;
    private Vector3 baseLocalScale = Vector3.one;
    private Color baseSpriteColor = Color.white;
    private bool baseTransformCaptured;

    private bool isBossReady;
    private bool isCastingSkill;
    private bool isShieldActive;
    private float skillTimer;
    private float shieldTimer;
    private float shieldHitFlashTimer;
    private int barrageCastCount;

    private readonly List<BossSkillType> skillDeck = new List<BossSkillType>();
    private BossSkillType? lastCastSkill;

    private Transform shieldRootTransform;
    private SpriteRenderer outerRingRenderer;
    private SpriteRenderer innerRingRenderer;

    private static Sprite cachedSolidRingSprite;
    private static Sprite cachedDashedRingSprite;

    private void Awake()
    {
        enemyComponent = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        CaptureBaseVisualState();
    }

    private void Start()
    {
        if (!isBossReady && enemyComponent != null && enemyComponent.IsBoss)
        {
            OnBossActivated(enemyComponent);
        }
    }

    public void OnBossActivated(Enemy owner)
    {
        enemyComponent = owner;
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        CaptureBaseVisualState();
        EnsureGoldenShieldVisual();

        isBossReady = true;
        isCastingSkill = false;
        isShieldActive = false;
        skillTimer = initialSkillDelay;
        shieldTimer = 0f;
        enemyComponent?.SetDamageImmune(false);
        if (enemyComponent != null) enemyComponent.IsMovementPaused = false;

        if (shieldRootTransform != null)
        {
            shieldRootTransform.gameObject.SetActive(false);
        }

        RefillSkillDeck();
    }

    private void CaptureBaseVisualState()
    {
        if (baseTransformCaptured) return;
        baseLocalScale = transform.localScale;
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            baseSpriteColor = enemyComponent.SpriteRenderer.color;
        }
        baseTransformCaptured = true;
    }

    private void Update()
    {
        if (!isBossReady || enemyComponent == null || enemyComponent.IsDead) return;
        if (Time.timeScale <= 0f) return;

        UpdateShieldState();

        if (isCastingSkill) return;
        if (PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf) return;

        skillTimer -= Time.deltaTime;
        if (skillTimer <= 0f)
        {
            BossSkillType nextSkill = DrawNextSkill();
            StartCoroutine(RunSkillRoutine(nextSkill));
        }
    }

    private void UpdateShieldState()
    {
        if (!isShieldActive) return;

        shieldTimer -= Time.deltaTime;
        if (shieldHitFlashTimer > 0f)
        {
            shieldHitFlashTimer = Mathf.Max(0f, shieldHitFlashTimer - Time.deltaTime);
        }

        if (shieldTimer <= 0f)
        {
            DeactivateShield();
            return;
        }

        if (shieldRootTransform != null)
        {
            float pulse = 1f + 0.035f * Mathf.Sin(Time.time * 6f);
            float flashBoost = shieldHitFlashTimer > 0f ? (shieldHitFlashTimer / 0.12f) * 0.08f : 0f;
            float scale = shieldRingDiameter * (pulse + flashBoost);
            shieldRootTransform.localScale = new Vector3(scale, scale, 1f);

            if (innerRingRenderer != null)
            {
                innerRingRenderer.transform.Rotate(0f, 0f, 80f * Time.deltaTime);
            }

            if (outerRingRenderer != null)
            {
                Color c = shieldRingColor;
                float flashAlpha = shieldHitFlashTimer > 0f ? 1f : Mathf.Lerp(0.8f, 0.96f, 0.5f + 0.5f * Mathf.Sin(Time.time * 5f));
                if (shieldHitFlashTimer > 0f)
                {
                    c = Color.Lerp(shieldRingColor, Color.white, 0.45f * (shieldHitFlashTimer / 0.12f));
                }
                c.a = flashAlpha;
                outerRingRenderer.color = c;
            }
        }
    }

    public void OnShieldBlockedHit()
    {
        if (!isShieldActive) return;
        shieldHitFlashTimer = 0.12f;
    }

    private void RefillSkillDeck()
    {
        skillDeck.Clear();
        skillDeck.Add(BossSkillType.RadialBarrage);
        skillDeck.Add(BossSkillType.Teleport);
        skillDeck.Add(BossSkillType.InvulnerableShield);
        skillDeck.Add(BossSkillType.BlindPlayer);

        for (int i = skillDeck.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            BossSkillType temp = skillDeck[i];
            skillDeck[i] = skillDeck[swapIndex];
            skillDeck[swapIndex] = temp;
        }

        // Avoid repeating the previous skill immediately across reshuffles.
        if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value)
        {
            int swapIndex = Random.Range(1, skillDeck.Count);
            BossSkillType temp = skillDeck[0];
            skillDeck[0] = skillDeck[swapIndex];
            skillDeck[swapIndex] = temp;
        }
    }

    private BossSkillType DrawNextSkill()
    {
        if (skillDeck.Count == 0)
        {
            RefillSkillDeck();
        }

        int chosenIndex = 0;
        if (isShieldActive && skillDeck[0] == BossSkillType.InvulnerableShield)
        {
            if (skillDeck.Count == 1)
            {
                skillDeck.Clear();
                RefillSkillDeck();
            }

            for (int i = 0; i < skillDeck.Count; i++)
            {
                if (skillDeck[i] != BossSkillType.InvulnerableShield)
                {
                    chosenIndex = i;
                    break;
                }
            }
        }

        BossSkillType chosen = skillDeck[chosenIndex];
        skillDeck.RemoveAt(chosenIndex);
        lastCastSkill = chosen;
        return chosen;
    }

    private IEnumerator RunSkillRoutine(BossSkillType skill)
    {
        isCastingSkill = true;

        switch (skill)
        {
            case BossSkillType.Teleport:
                yield return ExecuteTeleportRoutine();
                break;
            case BossSkillType.RadialBarrage:
                yield return ExecuteRadialBarrageRoutine();
                break;
            case BossSkillType.InvulnerableShield:
                yield return ExecuteShieldRoutine();
                break;
            case BossSkillType.BlindPlayer:
                yield return ExecuteBlindRoutine();
                break;
        }

        RestoreBossVisualState();
        if (enemyComponent != null)
        {
            enemyComponent.IsMovementPaused = false;
        }
        skillTimer = globalSkillCooldown;
        isCastingSkill = false;
    }

    private IEnumerator ExecuteTeleportRoutine()
    {
        if (enemyComponent == null) yield break;

        enemyComponent.IsMovementPaused = true;
        SetBossTint(teleportTint);
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(0.72f, 0.4f, 1f, 0.9f), 0.7f, 2.4f, teleportWindup);

        yield return new WaitForSeconds(teleportWindup);
        if (!IsBossOperational()) yield break;

        Vector3 destination = FindSafeTeleportPosition();
        transform.position = destination;
        if (rb != null)
        {
            rb.position = destination;
            rb.linearVelocity = Vector2.zero;
        }
        enemyComponent.ClearPushBack();

        SetBossTint(baseSpriteColor);
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.85f, 0.3f, 0.95f), 2.5f, 0.8f, 0.25f);

        float popElapsed = 0f;
        const float popDuration = 0.18f;
        while (popElapsed < popDuration)
        {
            if (!IsBossOperational()) yield break;
            popElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(popElapsed / popDuration);
            float scaleMult = Mathf.Lerp(0.72f, 1f, t);
            transform.localScale = baseLocalScale * scaleMult;
            yield return null;
        }
        transform.localScale = baseLocalScale;
    }

    private IEnumerator ExecuteRadialBarrageRoutine()
    {
        if (enemyComponent == null) yield break;

        enemyComponent.IsMovementPaused = true;
        SetBossTint(new Color(1f, 0.55f, 0.45f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.35f, 0.28f, 0.9f), 1.8f, 0.6f, barrageWindup);

        yield return new WaitForSeconds(barrageWindup);
        if (!IsBossOperational()) yield break;

        FireRadialProjectiles();
    }

    private IEnumerator ExecuteShieldRoutine()
    {
        if (enemyComponent == null) yield break;

        enemyComponent.IsMovementPaused = true;
        SetBossTint(new Color(1f, 0.92f, 0.55f, 1f));
        yield return new WaitForSeconds(0.22f);
        if (!IsBossOperational()) yield break;

        ActivateShield();
        SpawnRingBurst(enemyComponent.BodyCenter, shieldRingColor, 1.0f, 3.2f, 0.32f);
    }

    private IEnumerator ExecuteBlindRoutine()
    {
        if (enemyComponent == null) yield break;

        enemyComponent.IsMovementPaused = true;
        SetBossTint(new Color(0.55f, 0.35f, 0.9f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(0.42f, 0.2f, 0.8f, 0.9f), 0.8f, 3.0f, blindWindup);

        yield return new WaitForSeconds(blindWindup);
        if (!IsBossOperational()) yield break;

        UIController.Instance?.TriggerPlayerBlindness(blindDuration);
    }

    private void FireRadialProjectiles()
    {
        if (projectilePrefab == null || enemyComponent == null) return;

        int count = Mathf.Max(4, radialBulletCount);
        float stepDeg = 360f / count;
        float baseAngle = (barrageCastCount % 2) * (stepDeg * 0.5f);
        barrageCastCount++;

        Vector3 origin = enemyComponent.BodyCenter;
        float bulletDamage = Mathf.Max(0.5f, enemyComponent.CombatDamage * radialBulletDamageScale);

        for (int i = 0; i < count; i++)
        {
            float rad = (baseAngle + i * stepDeg) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            GameObject projObj = Instantiate(projectilePrefab, origin, Quaternion.identity);
            if (projObj.TryGetComponent(out EnemyProjectile proj))
            {
                proj.Init(dir, bulletDamage, radialBulletSpeed);
            }
        }
    }

    private Vector3 FindSafeTeleportPosition()
    {
        if (PlayerController.Instance == null) return transform.position;

        Vector3 playerBodyPos = PlayerController.Instance.BodyCenter;
        Vector3 bodyOffset = enemyComponent != null ? enemyComponent.BodyCenter - transform.position : Vector3.zero;
        if (cachedSpawner == null)
        {
            cachedSpawner = FindFirstObjectByType<EnemySpawner>();
        }

        bool hasArenaBounds = cachedSpawner != null && cachedSpawner.minPos != null && cachedSpawner.maxPos != null;
        Vector2 boundsMin = Vector2.zero;
        Vector2 boundsMax = Vector2.zero;
        if (hasArenaBounds)
        {
            Vector3 minP = cachedSpawner.minPos.position;
            Vector3 maxP = cachedSpawner.maxPos.position;
            boundsMin = new Vector2(Mathf.Min(minP.x, maxP.x) + 1.2f, Mathf.Min(minP.y, maxP.y) + 1.2f);
            boundsMax = new Vector2(Mathf.Max(minP.x, maxP.x) - 1.2f, Mathf.Max(minP.y, maxP.y) - 1.2f);
        }

        int boundariesMask = LayerMask.GetMask("Boundaries");

        for (int attempt = 0; attempt < 20; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float dist = Random.Range(minTeleportDistance, maxTeleportDistance);
            Vector3 candidateBodyPos = playerBodyPos + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * dist;
            Vector3 candidateRootPos = candidateBodyPos - bodyOffset;

            if (hasArenaBounds)
            {
                candidateRootPos.x = Mathf.Clamp(candidateRootPos.x, boundsMin.x, boundsMax.x);
                candidateRootPos.y = Mathf.Clamp(candidateRootPos.y, boundsMin.y, boundsMax.y);
                candidateBodyPos = candidateRootPos + bodyOffset;
            }

            if (Vector2.Distance(candidateBodyPos, playerBodyPos) < minTeleportDistance * 0.95f)
            {
                continue;
            }
            if (Vector2.Distance(candidateRootPos, transform.position) < 1.2f)
            {
                continue;
            }
            if (boundariesMask != 0 && Physics2D.OverlapCircle(candidateBodyPos, 1.1f, boundariesMask) != null)
            {
                continue;
            }

            return candidateRootPos;
        }

        Vector3 fallbackDir = (enemyComponent != null ? enemyComponent.BodyCenter : transform.position) - playerBodyPos;
        if (fallbackDir.sqrMagnitude < 0.01f) fallbackDir = Vector3.right;
        Vector3 fallback = (playerBodyPos - fallbackDir.normalized * minTeleportDistance) - bodyOffset;
        if (hasArenaBounds)
        {
            fallback.x = Mathf.Clamp(fallback.x, boundsMin.x, boundsMax.x);
            fallback.y = Mathf.Clamp(fallback.y, boundsMin.y, boundsMax.y);
        }
        return fallback;
    }

    private void ActivateShield()
    {
        EnsureGoldenShieldVisual();
        isShieldActive = true;
        shieldTimer = shieldDuration;
        shieldHitFlashTimer = 0f;
        enemyComponent?.SetDamageImmune(true);

        if (shieldRootTransform != null)
        {
            shieldRootTransform.localScale = new Vector3(shieldRingDiameter, shieldRingDiameter, 1f);
            shieldRootTransform.gameObject.SetActive(true);
        }
    }

    private void DeactivateShield()
    {
        isShieldActive = false;
        shieldTimer = 0f;
        enemyComponent?.SetDamageImmune(false);

        if (shieldRootTransform != null)
        {
            shieldRootTransform.gameObject.SetActive(false);
        }
    }

    private void EnsureGoldenShieldVisual()
    {
        if (shieldRootTransform != null) return;

        EnsureProceduralSprites();

        GameObject root = new GameObject("GoldenShieldRing");
        shieldRootTransform = root.transform;
        shieldRootTransform.SetParent(transform, false);

        Collider2D col = GetComponent<Collider2D>();
        Vector3 localCenter = col != null ? (Vector3)col.offset : Vector3.zero;
        shieldRootTransform.localPosition = localCenter;
        shieldRootTransform.localScale = new Vector3(shieldRingDiameter, shieldRingDiameter, 1f);

        int sortingLayerId = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingLayerID
            : 0;
        int baseOrder = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingOrder
            : 0;

        GameObject outerObj = new GameObject("OuterGoldenRing");
        outerObj.transform.SetParent(shieldRootTransform, false);
        outerRingRenderer = outerObj.AddComponent<SpriteRenderer>();
        outerRingRenderer.sprite = cachedSolidRingSprite;
        outerRingRenderer.color = shieldRingColor;
        outerRingRenderer.sortingLayerID = sortingLayerId;
        outerRingRenderer.sortingOrder = baseOrder + 2;

        GameObject innerObj = new GameObject("InnerGoldenAura");
        innerObj.transform.SetParent(shieldRootTransform, false);
        innerObj.transform.localScale = new Vector3(0.86f, 0.86f, 1f);
        innerRingRenderer = innerObj.AddComponent<SpriteRenderer>();
        innerRingRenderer.sprite = cachedDashedRingSprite;
        innerRingRenderer.color = new Color(1f, 0.95f, 0.55f, 0.55f);
        innerRingRenderer.sortingLayerID = sortingLayerId;
        innerRingRenderer.sortingOrder = baseOrder + 1;

        shieldRootTransform.gameObject.SetActive(false);
    }

    private void SpawnRingBurst(Vector3 worldPos, Color color, float startDiameter, float endDiameter, float duration)
    {
        EnsureProceduralSprites();
        GameObject burstObj = new GameObject("BossSkillBurst");
        burstObj.transform.position = worldPos;
        SpriteRenderer sr = burstObj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedSolidRingSprite;
        sr.color = color;
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            sr.sortingLayerID = enemyComponent.SpriteRenderer.sortingLayerID;
            sr.sortingOrder = enemyComponent.SpriteRenderer.sortingOrder + 3;
        }
        BossRingBurst burst = burstObj.AddComponent<BossRingBurst>();
        burst.Initialize(sr, color, startDiameter, endDiameter, duration);
    }

    private void SetBossTint(Color color)
    {
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            enemyComponent.SpriteRenderer.color = color;
        }
    }

    private void RestoreBossVisualState()
    {
        SetBossTint(baseSpriteColor);
        transform.localScale = baseLocalScale;
    }

    private bool IsBossOperational()
    {
        return this != null && gameObject != null && gameObject.activeInHierarchy && enemyComponent != null && !enemyComponent.IsDead;
    }

    private void OnDisable()
    {
        DeactivateShield();
        RestoreBossVisualState();
        if (enemyComponent != null)
        {
            enemyComponent.IsMovementPaused = false;
        }
    }

    private static void EnsureProceduralSprites()
    {
        if (cachedSolidRingSprite == null)
        {
            cachedSolidRingSprite = CreateRingSprite(false);
        }
        if (cachedDashedRingSprite == null)
        {
            cachedDashedRingSprite = CreateRingSprite(true);
        }
    }

    private static Sprite CreateRingSprite(bool dashed)
    {
        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        float half = (size - 1) * 0.5f;
        Vector2 center = new Vector2(half, half);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 delta = new Vector2(x, y) - center;
                float r = delta.magnitude / half;

                float ringCore = Mathf.Exp(-Mathf.Pow((r - 0.88f) / 0.055f, 2f));
                float softHalo = Mathf.Exp(-Mathf.Pow((r - 0.86f) / 0.14f, 2f)) * 0.35f;
                float alpha = Mathf.Clamp01(ringCore + softHalo);

                if (dashed)
                {
                    float angle = Mathf.Atan2(delta.y, delta.x);
                    float wave = Mathf.Sin(angle * 8f);
                    float dashMask = Mathf.SmoothStep(-0.15f, 0.25f, wave);
                    alpha *= dashMask;
                }

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private class BossRingBurst : MonoBehaviour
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
            transform.localScale = new Vector3(startDiameter, startDiameter, 1f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float diameter = Mathf.Lerp(startDiameter, endDiameter, t);
            transform.localScale = new Vector3(diameter, diameter, 1f);

            if (sr != null)
            {
                Color c = baseColor;
                c.a *= 1f - t;
                sr.color = c;
            }

            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }
}
