using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Map3BossSkillType
{
    FireballVolley,
    ChargeCombo,
    BurnAura,
    IntimidatingRoar
}

/// <summary>
/// Bộ kỹ năng riêng cho Boss Map 3 (Blaziken): Bắn cầu lửa, Vận khí tăng tốc + Đấm liên hoàn, Hào quang thiêu đốt và Gầm làm chậm.
/// </summary>
public class Map3BossController : MonoBehaviour, IBossController
{
    private const int StateIdle = 0;
    private const int StateRun = 1;
    private const int StateCharge = 2;
    private const int StateFireBlast = 3;
    private const int StateUppercut = 4;

    [Header("Skill Timing")]
    [SerializeField] private float initialSkillDelay = 4.5f;
    [SerializeField] private float globalSkillCooldown = 2.8f;

    [Header("Skill 1: Fireball Volley")]
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private float fireballWindup = 0.35f;
    [SerializeField] private int fireballCount = 3;
    [SerializeField] private float fireballSpreadAngle = 18f;
    [SerializeField] private float fireballSpeed = 5.6f;
    [SerializeField] private float fireballDamageScale = 0.75f;

    [Header("Skill 2: Charge & Flurry Combo")]
    [SerializeField] private float chargeWindup = 0.6f;
    [SerializeField] private float rushSpeed = 16.5f;
    [SerializeField] private float maxRushDuration = 0.65f;
    [SerializeField] private float rushStopDistance = 2.4f;
    [SerializeField] private float dashAfterimageInterval = 0.03f;
    [SerializeField] private int comboPunchCount = 3;
    [SerializeField] private float comboPunchWindup = 0.24f;
    [SerializeField] private float comboPunchInterval = 0.24f;
    [SerializeField] private float comboPunchForwardOffset = 1.45f;
    [SerializeField] private float comboPunchRadius = 2.6f;
    [SerializeField] private float comboPunchDamageScale = 0.7f;

    [Header("Skill 3: Burning Halo Aura")]
    [SerializeField] private float burnAuraDuration = 5.0f;
    [SerializeField] private float burnAuraRadius = 3.8f;
    [SerializeField] private float burnTickInterval = 0.45f;
    [SerializeField] private float burnDamagePerTick = 0.5f;
    [SerializeField] private Color burnAuraColor = new Color(1f, 0.42f, 0.08f, 0.85f);

    [Header("Skill 4: Intimidating Roar (Slow)")]
    [SerializeField] private float roarWindup = 0.35f;
    [SerializeField] private float roarFollowThrough = 0.35f;
    [SerializeField] private float roarSlowMultiplier = 0.45f;
    [SerializeField] private float roarSlowDuration = 3.5f;

    private Enemy enemyComponent;
    private Rigidbody2D rb;
    private Animator animator;
    private Vector3 baseLocalScale = Vector3.one;
    private Color baseSpriteColor = Color.white;
    private bool baseVisualCaptured;

    private bool isBossReady;
    private bool isCastingSkill;
    private bool isBurnAuraActive;
    private float skillTimer;
    private float burnAuraTimer;
    private float burnTickTimer;

    private readonly List<Map3BossSkillType> skillDeck = new List<Map3BossSkillType>();
    private Map3BossSkillType? lastCastSkill;

    private Transform burnAuraRootTransform;
    private SpriteRenderer outerAuraRenderer;
    private SpriteRenderer innerAuraRenderer;

    private static Sprite cachedSolidRingSprite;
    private static Sprite cachedFlameRingSprite;

    private void Awake()
    {
        enemyComponent = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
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
        if (animator == null) animator = GetComponent<Animator>();
        CaptureBaseVisualState();
        EnsureBurnAuraVisual();

        isBossReady = true;
        isCastingSkill = false;
        isBurnAuraActive = false;
        skillTimer = initialSkillDelay;
        burnAuraTimer = 0f;
        burnTickTimer = 0f;

        if (enemyComponent != null)
        {
            enemyComponent.IsMovementPaused = false;
            enemyComponent.IsFlipLocked = false;
        }
        if (burnAuraRootTransform != null)
        {
            burnAuraRootTransform.gameObject.SetActive(false);
        }

        SetAnimatorState(StateRun);
        RefillSkillDeck();
    }

    private void CaptureBaseVisualState()
    {
        if (baseVisualCaptured) return;
        baseLocalScale = transform.localScale;
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            baseSpriteColor = enemyComponent.SpriteRenderer.color;
        }
        baseVisualCaptured = true;
    }

    private void Update()
    {
        if (!isBossReady || enemyComponent == null || enemyComponent.IsDead) return;
        if (Time.timeScale <= 0f) return;

        UpdateBurnAuraState();

        if (isCastingSkill) return;
        SetAnimatorState(StateRun);

        if (PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf) return;

        skillTimer -= Time.deltaTime;
        if (skillTimer <= 0f)
        {
            Map3BossSkillType nextSkill = DrawNextSkill();
            StartCoroutine(RunSkillRoutine(nextSkill));
        }
    }

    private void UpdateBurnAuraState()
    {
        if (!isBurnAuraActive) return;

        burnAuraTimer -= Time.deltaTime;
        if (burnAuraTimer <= 0f)
        {
            DeactivateBurnAura();
            return;
        }

        if (burnAuraRootTransform != null)
        {
            float scaleFactor = Mathf.Max(0.1f, Mathf.Abs(transform.lossyScale.x));
            float targetDiameter = (burnAuraRadius * 2f) / scaleFactor;
            float pulse = 1f + 0.03f * Mathf.Sin(Time.time * 7f);
            float s = targetDiameter * pulse;
            burnAuraRootTransform.localScale = new Vector3(s, s, 1f);

            if (innerAuraRenderer != null)
            {
                innerAuraRenderer.transform.Rotate(0f, 0f, -95f * Time.deltaTime);
            }
            if (outerAuraRenderer != null)
            {
                Color c = burnAuraColor;
                c.a = Mathf.Lerp(0.68f, 0.92f, 0.5f + 0.5f * Mathf.Sin(Time.time * 8f));
                outerAuraRenderer.color = c;
            }
        }

        burnTickTimer -= Time.deltaTime;
        if (burnTickTimer <= 0f)
        {
            burnTickTimer = burnTickInterval;
            if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
            {
                float dist = Vector2.Distance(PlayerController.Instance.BodyCenter, enemyComponent.BodyCenter);
                if (dist <= burnAuraRadius)
                {
                    PlayerController.Instance.TakeBurnDamage(burnDamagePerTick);
                }
            }
        }
    }

    private void RefillSkillDeck()
    {
        skillDeck.Clear();
        skillDeck.Add(Map3BossSkillType.FireballVolley);
        skillDeck.Add(Map3BossSkillType.ChargeCombo);
        skillDeck.Add(Map3BossSkillType.BurnAura);
        skillDeck.Add(Map3BossSkillType.IntimidatingRoar);

        for (int i = skillDeck.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            Map3BossSkillType temp = skillDeck[i];
            skillDeck[i] = skillDeck[swapIndex];
            skillDeck[swapIndex] = temp;
        }

        if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value)
        {
            int swapIndex = Random.Range(1, skillDeck.Count);
            Map3BossSkillType temp = skillDeck[0];
            skillDeck[0] = skillDeck[swapIndex];
            skillDeck[swapIndex] = temp;
        }
    }

    private Map3BossSkillType DrawNextSkill()
    {
        if (skillDeck.Count == 0)
        {
            RefillSkillDeck();
        }

        int chosenIndex = 0;
        if (isBurnAuraActive && skillDeck[0] == Map3BossSkillType.BurnAura)
        {
            if (skillDeck.Count == 1)
            {
                skillDeck.Clear();
                RefillSkillDeck();
            }

            for (int i = 0; i < skillDeck.Count; i++)
            {
                if (skillDeck[i] != Map3BossSkillType.BurnAura)
                {
                    chosenIndex = i;
                    break;
                }
            }
        }

        Map3BossSkillType chosen = skillDeck[chosenIndex];
        skillDeck.RemoveAt(chosenIndex);
        lastCastSkill = chosen;
        return chosen;
    }

    private IEnumerator RunSkillRoutine(Map3BossSkillType skill)
    {
        isCastingSkill = true;

        switch (skill)
        {
            case Map3BossSkillType.FireballVolley:
                yield return ExecuteFireballRoutine();
                break;
            case Map3BossSkillType.ChargeCombo:
                yield return ExecuteChargeComboRoutine();
                break;
            case Map3BossSkillType.BurnAura:
                yield return ExecuteBurnAuraRoutine();
                break;
            case Map3BossSkillType.IntimidatingRoar:
                yield return ExecuteRoarRoutine();
                break;
        }

        RestoreBossVisualsAndLocks();
        skillTimer = globalSkillCooldown;
        isCastingSkill = false;
    }

    private IEnumerator ExecuteFireballRoutine()
    {
        if (!IsBossOperational()) yield break;

        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsFlipLocked = true;
        FaceTargetPlayer();
        SetAnimatorState(StateFireBlast);
        SetBossTint(new Color(1f, 0.72f, 0.48f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.45f, 0.1f, 0.9f), 2.2f, 0.7f, fireballWindup);

        yield return new WaitForSeconds(fireballWindup);
        if (!IsBossOperational()) yield break;

        FireFireballVolley();
        yield return new WaitForSeconds(0.22f);
    }

    private IEnumerator ExecuteChargeComboRoutine()
    {
        if (!IsBossOperational() || PlayerController.Instance == null) yield break;

        // 1. Vận khí (Charge-up)
        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsFlipLocked = false;
        SetAnimatorState(StateCharge);
        SetBossTint(new Color(1f, 0.76f, 0.32f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.55f, 0.12f, 0.95f), 3.0f, 0.8f, chargeWindup);

        yield return new WaitForSeconds(chargeWindup * 0.5f);
        if (!IsBossOperational() || PlayerController.Instance == null) yield break;
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.88f, 0.35f, 0.9f), 2.4f, 0.6f, chargeWindup * 0.5f);

        yield return new WaitForSeconds(chargeWindup * 0.5f);
        if (!IsBossOperational() || PlayerController.Instance == null) yield break;

        // 2. Dash cực nhanh lao thẳng đến người chơi kèm dư ảnh & vệt lửa
        enemyComponent.IsMovementPaused = false;
        enemyComponent.IsCustomVelocityControlled = true;
        SetAnimatorState(StateRun);
        SetBossTint(new Color(1f, 0.56f, 0.28f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.68f, 0.2f, 0.9f), 1.0f, 3.2f, 0.22f);
        float rushElapsed = 0f;
        float trailTimer = 0f;

        while (rushElapsed < maxRushDuration)
        {
            if (!IsBossOperational() || PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf)
            {
                enemyComponent.IsCustomVelocityControlled = false;
                yield break;
            }

            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            Vector3 toPlayer = PlayerController.Instance.BodyCenter - enemyComponent.BodyCenter;
            float dist = toPlayer.magnitude;
            if (dist <= rushStopDistance)
            {
                break;
            }

            Vector2 dir = dist > 0.001f ? (Vector2)(toPlayer / dist) : Vector2.right;
            SetFacingRight(dir.x >= 0f);
            if (rb != null)
            {
                rb.linearVelocity = dir * rushSpeed;
            }

            trailTimer -= Time.deltaTime;
            if (trailTimer <= 0f)
            {
                trailTimer = Mathf.Max(0.02f, dashAfterimageInterval);
                SpawnDashAfterimage();
                SpawnRingBurst(transform.position + new Vector3(0f, 0.45f, 0f), new Color(1f, 0.52f, 0.14f, 0.7f), 0.85f, 2.2f, 0.18f);
            }

            rushElapsed += Time.deltaTime;
            yield return null;
        }

        if (!IsBossOperational() || PlayerController.Instance == null)
        {
            if (enemyComponent != null) enemyComponent.IsCustomVelocityControlled = false;
            yield break;
        }

        // 3. Khóa vị trí & hướng để đấm liên hoàn tại vị trí đó (người chơi có thể nhấn Space để né)
        if (rb != null) rb.linearVelocity = Vector2.zero;
        enemyComponent.IsCustomVelocityControlled = false;
        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsFlipLocked = true;

        Vector3 lockedToPlayer = PlayerController.Instance.BodyCenter - enemyComponent.BodyCenter;
        Vector3 lockedDir = lockedToPlayer.sqrMagnitude > 0.001f ? lockedToPlayer.normalized : Vector3.right;
        SetFacingRight(lockedDir.x >= 0f);

        Vector3 punchZoneCenter = enemyComponent.BodyCenter + lockedDir * comboPunchForwardOffset;
        SetAnimatorState(StateUppercut);
        SetBossTint(new Color(1f, 0.85f, 0.7f, 1f));

        // Brief warning marker at the locked punch spot so player can react with Space
        SpawnRingBurst(punchZoneCenter, new Color(0.45f, 0.85f, 1f, 0.9f), comboPunchRadius * 1.9f, comboPunchRadius * 0.7f, comboPunchWindup);
        yield return new WaitForSeconds(comboPunchWindup);
        if (!IsBossOperational()) yield break;

        float punchDamage = Mathf.Max(0.5f, enemyComponent.CombatDamage * comboPunchDamageScale);
        for (int p = 0; p < comboPunchCount; p++)
        {
            if (!IsBossOperational()) yield break;

            SpawnRingBurst(punchZoneCenter, new Color(0.55f, 0.9f, 1f, 0.95f), 0.8f, comboPunchRadius * 2.0f, 0.22f);
            SpawnRingBurst(punchZoneCenter, new Color(1f, 0.52f, 0.12f, 0.85f), 0.5f, comboPunchRadius * 1.45f, 0.18f);

            if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf && !PlayerController.Instance.IsDashing)
            {
                float hitDist = Vector2.Distance(PlayerController.Instance.BodyCenter, punchZoneCenter);
                if (hitDist <= comboPunchRadius)
                {
                    PlayerController.Instance.TakeDamage(punchDamage);
                }
            }

            if (p < comboPunchCount - 1)
            {
                yield return new WaitForSeconds(comboPunchInterval);
            }
        }

        yield return new WaitForSeconds(0.18f);
    }

    private IEnumerator ExecuteBurnAuraRoutine()
    {
        if (!IsBossOperational()) yield break;

        enemyComponent.IsMovementPaused = true;
        SetAnimatorState(StateCharge);
        SetBossTint(new Color(1f, 0.58f, 0.25f, 1f));
        yield return new WaitForSeconds(0.25f);
        if (!IsBossOperational()) yield break;

        ActivateBurnAura();
        float scaleFactor = Mathf.Max(0.1f, Mathf.Abs(transform.lossyScale.x));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.42f, 0.1f, 0.95f), 1.0f, (burnAuraRadius * 2f) / scaleFactor, 0.35f);
    }

    private IEnumerator ExecuteRoarRoutine()
    {
        if (!IsBossOperational()) yield break;

        enemyComponent.IsMovementPaused = true;
        SetAnimatorState(StateCharge);
        SetBossTint(new Color(1f, 0.42f, 0.35f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.28f, 0.2f, 0.9f), 2.5f, 0.8f, roarWindup);

        yield return new WaitForSeconds(roarWindup);
        if (!IsBossOperational()) yield break;

        AudioController.Instance?.PlayBossRoar();
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.82f, 0.25f, 0.95f), 1.2f, 6.5f, 0.45f);
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(1f, 0.35f, 0.2f, 0.85f), 0.9f, 5.0f, 0.35f);

        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
        {
            PlayerController.Instance.ApplySpeedDebuff(roarSlowMultiplier, roarSlowDuration);
        }

        yield return new WaitForSeconds(roarFollowThrough);
    }

    private void FireFireballVolley()
    {
        if (fireballPrefab == null || enemyComponent == null || PlayerController.Instance == null) return;

        Vector3 origin = enemyComponent.BodyCenter;
        Vector3 toPlayer = PlayerController.Instance.BodyCenter - origin;
        float baseAngle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg;

        int count = Mathf.Max(1, fireballCount);
        float startOffset = count > 1 ? -fireballSpreadAngle * ((count - 1) * 0.5f) : 0f;
        float projectileDamage = Mathf.Max(0.5f, enemyComponent.CombatDamage * fireballDamageScale);

        for (int i = 0; i < count; i++)
        {
            float angleDeg = baseAngle + startOffset + i * fireballSpreadAngle;
            float rad = angleDeg * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject fbObj = Instantiate(fireballPrefab, origin, Quaternion.identity);
            if (fbObj.TryGetComponent(out EnemyProjectile proj))
            {
                proj.Init(dir, projectileDamage, fireballSpeed);
            }
        }
    }

    private void ActivateBurnAura()
    {
        EnsureBurnAuraVisual();
        isBurnAuraActive = true;
        burnAuraTimer = burnAuraDuration;
        burnTickTimer = 0.1f;

        if (burnAuraRootTransform != null)
        {
            float scaleFactor = Mathf.Max(0.1f, Mathf.Abs(transform.lossyScale.x));
            float diameter = (burnAuraRadius * 2f) / scaleFactor;
            burnAuraRootTransform.localScale = new Vector3(diameter, diameter, 1f);
            burnAuraRootTransform.gameObject.SetActive(true);
        }
    }

    private void DeactivateBurnAura()
    {
        isBurnAuraActive = false;
        burnAuraTimer = 0f;
        if (burnAuraRootTransform != null)
        {
            burnAuraRootTransform.gameObject.SetActive(false);
        }
    }

    private void EnsureBurnAuraVisual()
    {
        if (burnAuraRootTransform != null) return;

        EnsureProceduralSprites();

        GameObject root = new GameObject("BossBurnAura");
        burnAuraRootTransform = root.transform;
        burnAuraRootTransform.SetParent(transform, false);

        Collider2D col = GetComponent<Collider2D>();
        Vector3 localCenter = col != null ? (Vector3)col.offset : new Vector3(0f, 0.7f, 0f);
        burnAuraRootTransform.localPosition = localCenter;

        int sortingLayerId = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingLayerID
            : 0;
        int baseOrder = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingOrder
            : 0;

        GameObject outerObj = new GameObject("OuterBurnHalo");
        outerObj.transform.SetParent(burnAuraRootTransform, false);
        outerAuraRenderer = outerObj.AddComponent<SpriteRenderer>();
        outerAuraRenderer.sprite = cachedSolidRingSprite;
        outerAuraRenderer.color = burnAuraColor;
        outerAuraRenderer.sortingLayerID = sortingLayerId;
        outerAuraRenderer.sortingOrder = baseOrder - 1;

        GameObject innerObj = new GameObject("InnerFlameSwirl");
        innerObj.transform.SetParent(burnAuraRootTransform, false);
        innerObj.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
        innerAuraRenderer = innerObj.AddComponent<SpriteRenderer>();
        innerAuraRenderer.sprite = cachedFlameRingSprite;
        innerAuraRenderer.color = new Color(1f, 0.68f, 0.16f, 0.55f);
        innerAuraRenderer.sortingLayerID = sortingLayerId;
        innerAuraRenderer.sortingOrder = baseOrder - 1;

        burnAuraRootTransform.gameObject.SetActive(false);
    }

    private void FaceTargetPlayer()
    {
        if (PlayerController.Instance == null) return;
        SetFacingRight(PlayerController.Instance.transform.position.x > transform.position.x);
    }

    private void SetFacingRight(bool faceRight)
    {
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            enemyComponent.SpriteRenderer.flipX = enemyComponent.InvertFlipX ? !faceRight : faceRight;
        }
    }

    private void SetAnimatorState(int state)
    {
        if (animator != null)
        {
            animator.SetInteger("State", state);
        }
    }

    private void SetBossTint(Color color)
    {
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            enemyComponent.SpriteRenderer.color = color;
        }
    }

    private void RestoreBossVisualsAndLocks()
    {
        SetBossTint(baseSpriteColor);
        transform.localScale = baseLocalScale;
        SetAnimatorState(StateRun);
        if (enemyComponent != null)
        {
            enemyComponent.IsCustomVelocityControlled = false;
            enemyComponent.IsMovementPaused = false;
            enemyComponent.IsFlipLocked = false;
        }
    }

    private void SpawnDashAfterimage()
    {
        if (enemyComponent == null || enemyComponent.SpriteRenderer == null || enemyComponent.SpriteRenderer.sprite == null)
        {
            return;
        }

        SpriteRenderer bossSr = enemyComponent.SpriteRenderer;
        GameObject ghostObj = new GameObject("BlazikenDashGhost");
        ghostObj.transform.position = bossSr.transform.position;
        ghostObj.transform.localScale = bossSr.transform.lossyScale;

        SpriteRenderer ghostSr = ghostObj.AddComponent<SpriteRenderer>();
        ghostSr.sprite = bossSr.sprite;
        ghostSr.flipX = bossSr.flipX;
        ghostSr.sortingLayerID = bossSr.sortingLayerID;
        ghostSr.sortingOrder = bossSr.sortingOrder - 1;

        Color ghostColor = new Color(1f, 0.58f, 0.2f, 0.72f);
        ghostSr.color = ghostColor;

        DashAfterimageFade fade = ghostObj.AddComponent<DashAfterimageFade>();
        fade.Initialize(ghostSr, ghostColor, 0.18f);
    }

    private void SpawnRingBurst(Vector3 worldPos, Color color, float startDiameter, float endDiameter, float duration)
    {
        EnsureProceduralSprites();
        GameObject burstObj = new GameObject("BlazikenSkillBurst");
        burstObj.transform.position = worldPos;
        SpriteRenderer sr = burstObj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedSolidRingSprite;
        sr.color = color;
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            sr.sortingLayerID = enemyComponent.SpriteRenderer.sortingLayerID;
            sr.sortingOrder = enemyComponent.SpriteRenderer.sortingOrder + 3;
        }
        SkillRingBurst burst = burstObj.AddComponent<SkillRingBurst>();
        burst.Initialize(sr, color, startDiameter, endDiameter, duration);
    }

    private bool IsBossOperational()
    {
        return this != null && gameObject != null && gameObject.activeInHierarchy && enemyComponent != null && !enemyComponent.IsDead;
    }

    private void OnDisable()
    {
        DeactivateBurnAura();
        RestoreBossVisualsAndLocks();
    }

    private static void EnsureProceduralSprites()
    {
        if (cachedSolidRingSprite == null)
        {
            cachedSolidRingSprite = CreateAuraRingSprite(false);
        }
        if (cachedFlameRingSprite == null)
        {
            cachedFlameRingSprite = CreateAuraRingSprite(true);
        }
    }

    private static Sprite CreateAuraRingSprite(bool innerFill)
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

                float alpha;
                if (innerFill)
                {
                    float inside = r <= 0.94f ? Mathf.Lerp(0.14f, 0.36f, Mathf.SmoothStep(0.15f, 0.9f, r)) : 0f;
                    float angle = Mathf.Atan2(delta.y, delta.x);
                    float wave = 0.65f + 0.35f * Mathf.Sin(angle * 10f);
                    alpha = inside * wave;
                }
                else
                {
                    float ringCore = Mathf.Exp(-Mathf.Pow((r - 0.94f) / 0.045f, 2f));
                    float innerHeat = r < 0.94f ? 0.14f * Mathf.Clamp01(r) : 0f;
                    alpha = Mathf.Clamp01(ringCore + innerHeat);
                }

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private class SkillRingBurst : MonoBehaviour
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

    private class DashAfterimageFade : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color baseColor;
        private float duration;
        private float elapsed;

        public void Initialize(SpriteRenderer renderer, Color color, float life)
        {
            sr = renderer;
            baseColor = color;
            duration = Mathf.Max(0.04f, life);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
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
