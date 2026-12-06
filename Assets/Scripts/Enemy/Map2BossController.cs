using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Map2BossSkillType
{
    GravityPullVortex,
    PurpleEnergyOrb,
    SkyDiveSlam,
    ReverseControls
}

/// <summary>
/// Điều khiển bộ 4 kỹ năng cho Boss Map 2 (Gardevoir):
/// Skill 1: Hút người chơi + vòng tím gây sát thương;
/// Skill 2: Vận quả cầu năng lượng tím nhỏ -> to bắn vào người chơi;
/// Skill 3: Bay lên trời, bóng to lượn quanh người chơi rồi đáp xuống đầu gây sát thương;
/// Skill 4: Đảo ngược 4 hướng điều khiển của người chơi trong 3 giây.
/// </summary>
public class Map2BossController : MonoBehaviour, IBossController
{
    [Header("Skill Timing")]
    [SerializeField] private float initialSkillDelay = 3.2f;
    [SerializeField] private float globalSkillCooldown = 2.9f;

    [Header("Skill 1: Gravity Pull & Purple Vortex")]
    [SerializeField] private float pullWindup = 0.38f;
    [SerializeField] private float pullDuration = 2.6f;
    [SerializeField] private float pullStrength = 3.35f;
    [SerializeField] private float purpleVortexRadius = 3.35f;
    [SerializeField] private float pullDamageInterval = 0.42f;
    [SerializeField] private float pullDamageScale = 0.45f;

    [Header("Skill 2: Growing Purple Energy Orb")]
    [SerializeField] private GameObject purpleOrbPrefab;
    [SerializeField] private float orbChargeDuration = 1.15f;
    [SerializeField] private float orbStartScale = 0.25f;
    [SerializeField] private float orbEndScale = 1.65f;
    [SerializeField] private float orbSpeed = 7.6f;
    [SerializeField] private float orbDamageScale = 1.3f;

    [Header("Skill 3: Sky Leap & Overhead Dive")]
    [SerializeField] private float leapAscendDuration = 0.42f;
    [SerializeField] private float airborneTrackDuration = 2.0f;
    [SerializeField] private float diveImpactDelay = 0.28f;
    [SerializeField] private float diveDescendDuration = 0.24f;
    [SerializeField] private float flyHeight = 11.5f;
    [SerializeField] private float shadowCircleRadius = 0.95f;
    [SerializeField] private float shadowFollowSpeed = 5.6f;
    [SerializeField] private float slamRadius = 2.55f;
    [SerializeField] private float slamDamageScale = 1.45f;

    [Header("Skill 4: Reverse Controls")]
    [SerializeField] private float reverseWindup = 0.45f;
    [SerializeField] private float reverseControlsDuration = 3f;

    private const int StateGlide = 0;
    private const int StateIdle = 1;
    private const int StateCast = 2;
    private const int StateLeap = 3;
    private static readonly int AnimStateHash = Animator.StringToHash("State");

    private Enemy enemyComponent;
    private Rigidbody2D rb;
    private Animator animator;
    private Collider2D bossCollider;
    private SpriteRenderer groundShadowRenderer;

    private Vector3 baseLocalScale = Vector3.one;
    private Color baseSpriteColor = Color.white;
    private bool baseVisualCaptured;

    private bool isBossReady;
    private bool isCastingSkill;
    private float skillTimer;

    private readonly List<Map2BossSkillType> skillDeck = new List<Map2BossSkillType>();
    private Map2BossSkillType? lastCastSkill;

    private GameObject vortexRootObject;
    private Transform outerVortexTransform;
    private Transform innerVortexTransform;
    private GameObject activeChargeOrb;
    private GameObject activeDiveShadow;

    private static Sprite cachedRingSprite;
    private static Sprite cachedVortexFillSprite;
    private static Sprite cachedShadowEllipseSprite;
    private static Sprite cachedOrbFallbackSprite;

    private void Awake()
    {
        enemyComponent = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bossCollider = GetComponent<Collider2D>();
        CacheGroundShadowRenderer();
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
        if (bossCollider == null) bossCollider = GetComponent<Collider2D>();
        CacheGroundShadowRenderer();
        CaptureBaseVisualState();
        EnsureVortexVisual();

        isBossReady = true;
        isCastingSkill = false;
        skillTimer = initialSkillDelay;

        RestoreBossStateAfterSkill();
        RefillSkillDeck();
    }

    private void CacheGroundShadowRenderer()
    {
        if (groundShadowRenderer != null) return;
        Transform shadowTr = transform.Find("shadow");
        if (shadowTr != null)
        {
            groundShadowRenderer = shadowTr.GetComponent<SpriteRenderer>();
        }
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

        RotateVortexVisuals();

        if (isCastingSkill) return;

        SetAnimatorState(StateGlide);
        if (PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf) return;

        skillTimer -= Time.deltaTime;
        if (skillTimer <= 0f)
        {
            Map2BossSkillType nextSkill = DrawNextSkill();
            StartCoroutine(RunSkillRoutine(nextSkill));
        }
    }

    private void RotateVortexVisuals()
    {
        if (vortexRootObject == null || !vortexRootObject.activeSelf) return;

        if (enemyComponent != null)
        {
            vortexRootObject.transform.position = enemyComponent.BodyCenter;
        }
        if (outerVortexTransform != null)
        {
            outerVortexTransform.Rotate(0f, 0f, 160f * Time.deltaTime);
        }
        if (innerVortexTransform != null)
        {
            innerVortexTransform.Rotate(0f, 0f, -120f * Time.deltaTime);
        }
    }

    private void RefillSkillDeck()
    {
        skillDeck.Clear();
        skillDeck.Add(Map2BossSkillType.GravityPullVortex);
        skillDeck.Add(Map2BossSkillType.PurpleEnergyOrb);
        skillDeck.Add(Map2BossSkillType.SkyDiveSlam);
        skillDeck.Add(Map2BossSkillType.ReverseControls);

        for (int i = skillDeck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Map2BossSkillType temp = skillDeck[i];
            skillDeck[i] = skillDeck[j];
            skillDeck[j] = temp;
        }

        if (lastCastSkill.HasValue && skillDeck.Count > 1 && skillDeck[0] == lastCastSkill.Value)
        {
            int swap = Random.Range(1, skillDeck.Count);
            Map2BossSkillType temp = skillDeck[0];
            skillDeck[0] = skillDeck[swap];
            skillDeck[swap] = temp;
        }
    }

    private Map2BossSkillType DrawNextSkill()
    {
        if (skillDeck.Count == 0)
        {
            RefillSkillDeck();
        }
        Map2BossSkillType chosen = skillDeck[0];
        skillDeck.RemoveAt(0);
        lastCastSkill = chosen;
        return chosen;
    }

    private IEnumerator RunSkillRoutine(Map2BossSkillType skill)
    {
        isCastingSkill = true;
        try
        {
            switch (skill)
            {
                case Map2BossSkillType.GravityPullVortex:
                    yield return ExecuteGravityPullRoutine();
                    break;
                case Map2BossSkillType.PurpleEnergyOrb:
                    yield return ExecutePurpleOrbRoutine();
                    break;
                case Map2BossSkillType.SkyDiveSlam:
                    yield return ExecuteSkyDiveRoutine();
                    break;
                case Map2BossSkillType.ReverseControls:
                    yield return ExecuteReverseControlsRoutine();
                    break;
            }
        }
        finally
        {
            if (this != null && gameObject.activeInHierarchy)
            {
                RestoreBossStateAfterSkill();
            }
            isCastingSkill = false;
            skillTimer = globalSkillCooldown;
        }
    }

    private IEnumerator ExecuteGravityPullRoutine()
    {
        if (!IsBossOperational()) yield break;

        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsFlipLocked = false;
        FaceTargetPlayer();
        SetAnimatorState(StateCast);
        SetBossTint(new Color(0.86f, 0.56f, 1f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(0.75f, 0.25f, 1f, 0.92f), purpleVortexRadius * 2.15f, 0.6f, pullWindup);

        yield return new WaitForSeconds(pullWindup);
        if (!IsBossOperational()) yield break;

        SetVortexActive(true);
        float elapsed = 0f;
        float rippleTimer = 0f;
        float damageTimer = 0f;

        while (elapsed < pullDuration)
        {
            if (!IsBossOperational()) yield break;
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            Vector3 bossCenter = enemyComponent.BodyCenter;
            FaceTargetPlayer();
            rippleTimer -= Time.deltaTime;
            if (rippleTimer <= 0f)
            {
                rippleTimer = 0.26f;
                SpawnRingBurst(bossCenter, new Color(0.72f, 0.2f, 1f, 0.85f), purpleVortexRadius * 2.1f, 0.5f, 0.28f);
            }

            PlayerController player = PlayerController.Instance;
            if (player != null && player.gameObject.activeSelf && !player.IsCutsceneLocked)
            {
                Vector3 toBoss = bossCenter - player.BodyCenter;
                float dist = toBoss.magnitude;
                if (dist > 0.45f)
                {
                    Vector2 pullDir = (Vector2)(toBoss / dist);
                    player.ApplyPullVelocity(pullDir * pullStrength, 0.1f);
                }

                damageTimer -= Time.deltaTime;
                if (dist <= purpleVortexRadius && damageTimer <= 0f)
                {
                    damageTimer = pullDamageInterval;
                    if (!player.IsDashing)
                    {
                        float dmg = Mathf.Max(0.5f, enemyComponent.CombatDamage * pullDamageScale);
                        player.TakeDamage(dmg);
                    }
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        SetVortexActive(false);
        yield return new WaitForSeconds(0.18f);
    }

    private IEnumerator ExecutePurpleOrbRoutine()
    {
        if (!IsBossOperational() || PlayerController.Instance == null) yield break;

        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsFlipLocked = false;
        FaceTargetPlayer();
        SetAnimatorState(StateCast);
        SetBossTint(new Color(0.92f, 0.68f, 1f, 1f));

        EnsureProceduralSprites();
        activeChargeOrb = new GameObject("GardevoirChargingOrb");
        SpriteRenderer orbSr = activeChargeOrb.AddComponent<SpriteRenderer>();
        orbSr.sprite = GetProjectileVisualSprite();
        orbSr.color = new Color(1f, 0.9f, 1f, 0.95f);
        if (enemyComponent.SpriteRenderer != null)
        {
            orbSr.sortingLayerID = enemyComponent.SpriteRenderer.sortingLayerID;
            orbSr.sortingOrder = enemyComponent.SpriteRenderer.sortingOrder + 4;
        }

        float elapsed = 0f;
        float gatherRingTimer = 0f;
        Vector3 finalDir = Vector3.right;

        while (elapsed < orbChargeDuration)
        {
            if (!IsBossOperational()) yield break;
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            PlayerController player = PlayerController.Instance;
            if (player != null && player.gameObject.activeSelf)
            {
                Vector3 aim = player.BodyCenter - enemyComponent.BodyCenter;
                if (aim.sqrMagnitude > 0.001f)
                {
                    finalDir = aim.normalized;
                    SetFacingRight(finalDir.x >= 0f);
                }
            }

            Vector3 orbPos = enemyComponent.BodyCenter + finalDir * 0.95f + new Vector3(0f, 0.25f, 0f);
            float t = Mathf.Clamp01(elapsed / orbChargeDuration);
            float scale = Mathf.Lerp(orbStartScale, orbEndScale, Mathf.SmoothStep(0f, 1f, t));
            if (activeChargeOrb != null)
            {
                activeChargeOrb.transform.position = orbPos;
                activeChargeOrb.transform.localScale = new Vector3(scale, scale, 1f);
                activeChargeOrb.transform.Rotate(0f, 0f, 220f * Time.deltaTime);
            }

            gatherRingTimer -= Time.deltaTime;
            if (gatherRingTimer <= 0f)
            {
                gatherRingTimer = 0.28f;
                SpawnRingBurst(orbPos, new Color(0.75f, 0.3f, 1f, 0.85f), 2.1f, 0.35f, 0.25f);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        Vector3 releasePos = activeChargeOrb != null
            ? activeChargeOrb.transform.position
            : enemyComponent.BodyCenter + finalDir * 0.95f;

        if (activeChargeOrb != null)
        {
            Destroy(activeChargeOrb);
            activeChargeOrb = null;
        }

        if (!IsBossOperational()) yield break;

        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
        {
            Vector3 finalAim = PlayerController.Instance.BodyCenter - releasePos;
            if (finalAim.sqrMagnitude > 0.001f)
            {
                finalDir = finalAim.normalized;
            }
        }

        SpawnRingBurst(releasePos, new Color(0.84f, 0.38f, 1f, 0.95f), 0.7f, 2.8f, 0.25f);
        LaunchPurpleOrb(releasePos, finalDir);

        yield return new WaitForSeconds(0.24f);
    }

    private void LaunchPurpleOrb(Vector3 spawnPos, Vector3 shootDir)
    {
        if (purpleOrbPrefab == null) return;

        GameObject orbObj = Instantiate(purpleOrbPrefab, spawnPos, Quaternion.identity);
        orbObj.transform.localScale = new Vector3(orbEndScale, orbEndScale, 1f);
        if (orbObj.TryGetComponent(out EnemyProjectile proj))
        {
            float dmg = Mathf.Max(0.5f, enemyComponent.CombatDamage * orbDamageScale);
            proj.Init(shootDir, dmg, orbSpeed);
        }
    }

    private IEnumerator ExecuteSkyDiveRoutine()
    {
        if (!IsBossOperational() || PlayerController.Instance == null) yield break;

        EnsureProceduralSprites();
        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsCustomVelocityControlled = true;
        enemyComponent.IsFlipLocked = true;
        enemyComponent.SetDamageImmune(true);
        if (bossCollider != null) bossCollider.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        SetAnimatorState(StateLeap);
        SetGroundShadowVisible(false);

        Vector3 liftStart = transform.position;
        Vector3 liftEnd = liftStart + new Vector3(0f, flyHeight, 0f);
        SpawnRingBurst(liftStart + new Vector3(0f, 0.4f, 0f), new Color(0.82f, 0.45f, 1f, 0.9f), 0.9f, 3.0f, 0.26f);

        // 1. Bay lên trời
        float elapsed = 0f;
        while (elapsed < leapAscendDuration)
        {
            if (!IsBossOperational()) yield break;
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / leapAscendDuration);
            float ease = Mathf.Pow(t, 1.8f);
            transform.position = Vector3.Lerp(liftStart, liftEnd, ease);
            SetBossTint(new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0.35f, 1f, t)));
            yield return null;
        }

        // 2. Tạo cái bóng to lượn xung quanh vị trí người chơi trong lúc Boss ở trên trời
        Vector3 shadowPos = PlayerController.Instance != null
            ? PlayerController.Instance.transform.position
            : liftStart;
        activeDiveShadow = CreateDiveShadowVisual(shadowPos, out SpriteRenderer shadowSr, out SpriteRenderer warningRingSr);

        float trackElapsed = 0f;
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float circleSpeed = 4.6f;

        while (trackElapsed < airborneTrackDuration)
        {
            if (!IsBossOperational()) yield break;
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            trackElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(trackElapsed / airborneTrackDuration);
            angle += circleSpeed * Time.deltaTime;

            if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
            {
                Vector3 playerGround = PlayerController.Instance.transform.position;
                float currentOrbitRadius = Mathf.Lerp(shadowCircleRadius, 0f, Mathf.SmoothStep(0.65f, 1f, t));
                Vector3 desired = playerGround + new Vector3(Mathf.Cos(angle) * currentOrbitRadius, Mathf.Sin(angle) * currentOrbitRadius * 0.65f, 0f);
                shadowPos = Vector3.MoveTowards(shadowPos, desired, shadowFollowSpeed * Time.deltaTime);
            }

            if (activeDiveShadow != null)
            {
                activeDiveShadow.transform.position = shadowPos;
                float pulse = 0.94f + 0.08f * Mathf.Sin(trackElapsed * 12f);
                activeDiveShadow.transform.localScale = new Vector3(pulse, pulse, 1f);
            }
            if (warningRingSr != null)
            {
                warningRingSr.color = Color.Lerp(
                    new Color(0.68f, 0.25f, 0.95f, 0.65f),
                    new Color(1f, 0.35f, 0.95f, 0.98f),
                    t);
            }

            yield return null;
        }

        // 3. Khóa nhẹ ngay trên đầu người chơi & cảnh báo trước khi rơi xuống
        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
        {
            shadowPos = Vector3.MoveTowards(shadowPos, PlayerController.Instance.transform.position, 1.8f);
        }
        if (activeDiveShadow != null)
        {
            activeDiveShadow.transform.position = shadowPos;
        }
        SpawnRingBurst(shadowPos + new Vector3(0f, 0.45f, 0f), new Color(0.95f, 0.32f, 1f, 0.95f), slamRadius * 2.2f, slamRadius * 0.8f, diveImpactDelay);
        yield return new WaitForSeconds(diveImpactDelay);
        if (!IsBossOperational()) yield break;

        // 4. Lao thẳng từ trên trời đáp xuống đầu vị trí bóng gây sát thương
        Vector3 diveStart = shadowPos + new Vector3(0f, flyHeight, 0f);
        transform.position = diveStart;
        FaceTargetPlayer();
        elapsed = 0f;
        while (elapsed < diveDescendDuration)
        {
            if (!IsBossOperational()) yield break;
            if (Time.timeScale <= 0f)
            {
                yield return null;
                continue;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / diveDescendDuration);
            float slamCurve = t * t;
            transform.position = Vector3.Lerp(diveStart, shadowPos, slamCurve);
            SetBossTint(new Color(1f, 0.88f, 1f, Mathf.Clamp01(t * 2.6f)));
            yield return null;
        }

        transform.position = shadowPos;
        if (activeDiveShadow != null)
        {
            Destroy(activeDiveShadow);
            activeDiveShadow = null;
        }
        SetGroundShadowVisible(true);
        SetBossTint(baseSpriteColor);

        Vector3 impactCenter = shadowPos + new Vector3(0f, 0.6f, 0f);
        GameManager.Instance?.TriggerScreenShake(0.26f, 0.30f);
        GameManager.Instance?.TriggerImpactPulse(-0.32f, 0.28f);
        SpawnRingBurst(impactCenter, new Color(0.76f, 0.22f, 1f, 0.95f), 0.8f, slamRadius * 2.35f, 0.3f);
        SpawnRingBurst(impactCenter, new Color(1f, 0.72f, 1f, 0.9f), 0.5f, slamRadius * 1.65f, 0.22f);

        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf && !PlayerController.Instance.IsDashing)
        {
            float hitDist = Vector2.Distance(PlayerController.Instance.BodyCenter, impactCenter);
            if (hitDist <= slamRadius)
            {
                float dmg = Mathf.Max(0.5f, enemyComponent.CombatDamage * slamDamageScale);
                PlayerController.Instance.TakeDamage(dmg);
            }
        }

        if (bossCollider != null) bossCollider.enabled = true;
        enemyComponent.SetDamageImmune(false);
        yield return new WaitForSeconds(0.28f);
    }

    private IEnumerator ExecuteReverseControlsRoutine()
    {
        if (!IsBossOperational()) yield break;

        enemyComponent.IsMovementPaused = true;
        enemyComponent.IsFlipLocked = false;
        FaceTargetPlayer();
        SetAnimatorState(StateCast);
        SetBossTint(new Color(1f, 0.45f, 0.92f, 1f));
        SpawnRingBurst(enemyComponent.BodyCenter, new Color(0.95f, 0.35f, 1f, 0.9f), 0.9f, 3.8f, reverseWindup);

        yield return new WaitForSeconds(reverseWindup);
        if (!IsBossOperational()) yield break;

        SpawnRingBurst(enemyComponent.BodyCenter, new Color(0.8f, 0.2f, 1f, 0.95f), 0.8f, 14f, 0.45f);
        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
        {
            PlayerController.Instance.ApplyReverseControls(reverseControlsDuration);
            SpawnRingBurst(PlayerController.Instance.BodyCenter, new Color(0.95f, 0.4f, 1f, 0.95f), 2.8f, 0.65f, 0.35f);
        }

        yield return new WaitForSeconds(0.28f);
    }

    private void FaceTargetPlayer()
    {
        if (PlayerController.Instance == null) return;
        float dx = PlayerController.Instance.transform.position.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.01f)
        {
            SetFacingRight(dx >= 0f);
        }
    }

    private void SetFacingRight(bool faceRight)
    {
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            enemyComponent.SpriteRenderer.flipX = enemyComponent.InvertFlipX ? !faceRight : faceRight;
        }
    }

    private void SetAnimatorState(int stateValue)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetInteger(AnimStateHash, stateValue);
        }
    }

    private void SetBossTint(Color color)
    {
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            enemyComponent.SpriteRenderer.color = color;
        }
    }

    private void SetGroundShadowVisible(bool visible)
    {
        CacheGroundShadowRenderer();
        if (groundShadowRenderer != null)
        {
            groundShadowRenderer.enabled = visible;
        }
    }

    private void RestoreBossStateAfterSkill()
    {
        SetBossTint(baseSpriteColor);
        transform.localScale = baseLocalScale;
        SetAnimatorState(StateGlide);
        SetVortexActive(false);
        SetGroundShadowVisible(true);

        if (activeChargeOrb != null)
        {
            Destroy(activeChargeOrb);
            activeChargeOrb = null;
        }
        if (activeDiveShadow != null)
        {
            Destroy(activeDiveShadow);
            activeDiveShadow = null;
        }
        if (bossCollider != null)
        {
            bossCollider.enabled = true;
        }
        if (enemyComponent != null)
        {
            enemyComponent.SetDamageImmune(false);
            enemyComponent.IsCustomVelocityControlled = false;
            enemyComponent.IsMovementPaused = false;
            enemyComponent.IsFlipLocked = false;
        }
    }

    private void EnsureVortexVisual()
    {
        if (vortexRootObject != null) return;

        EnsureProceduralSprites();
        vortexRootObject = new GameObject("GardevoirPurpleVortex");
        vortexRootObject.transform.position = enemyComponent != null ? enemyComponent.BodyCenter : transform.position;

        int sortingLayerId = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingLayerID
            : 0;
        int sortingOrder = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingOrder - 1
            : 0;

        GameObject fillObj = new GameObject("InnerField");
        fillObj.transform.SetParent(vortexRootObject.transform, false);
        SpriteRenderer fillSr = fillObj.AddComponent<SpriteRenderer>();
        fillSr.sprite = cachedVortexFillSprite;
        fillSr.color = new Color(0.62f, 0.16f, 0.94f, 0.36f);
        fillSr.sortingLayerID = sortingLayerId;
        fillSr.sortingOrder = sortingOrder;
        fillObj.transform.localScale = new Vector3(purpleVortexRadius * 2f, purpleVortexRadius * 2f, 1f);
        innerVortexTransform = fillObj.transform;

        GameObject ringObj = new GameObject("OuterRing");
        ringObj.transform.SetParent(vortexRootObject.transform, false);
        SpriteRenderer ringSr = ringObj.AddComponent<SpriteRenderer>();
        ringSr.sprite = cachedRingSprite;
        ringSr.color = new Color(0.84f, 0.32f, 1f, 0.94f);
        ringSr.sortingLayerID = sortingLayerId;
        ringSr.sortingOrder = sortingOrder + 1;
        ringObj.transform.localScale = new Vector3(purpleVortexRadius * 2f, purpleVortexRadius * 2f, 1f);
        outerVortexTransform = ringObj.transform;

        vortexRootObject.SetActive(false);
    }

    private void SetVortexActive(bool active)
    {
        if (active) EnsureVortexVisual();
        if (vortexRootObject != null)
        {
            vortexRootObject.SetActive(active);
            if (active && enemyComponent != null)
            {
                vortexRootObject.transform.position = enemyComponent.BodyCenter;
            }
        }
    }

    private GameObject CreateDiveShadowVisual(Vector3 groundPos, out SpriteRenderer shadowSr, out SpriteRenderer warningRingSr)
    {
        GameObject root = new GameObject("GardevoirSkyShadow");
        root.transform.position = groundPos;

        int sortingLayerId = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingLayerID
            : 0;
        int sortingOrder = enemyComponent != null && enemyComponent.SpriteRenderer != null
            ? enemyComponent.SpriteRenderer.sortingOrder - 1
            : 0;

        GameObject darkObj = new GameObject("ShadowEllipse");
        darkObj.transform.SetParent(root.transform, false);
        shadowSr = darkObj.AddComponent<SpriteRenderer>();
        shadowSr.sprite = cachedShadowEllipseSprite;
        shadowSr.color = new Color(0.05f, 0.02f, 0.10f, 0.72f);
        shadowSr.sortingLayerID = sortingLayerId;
        shadowSr.sortingOrder = sortingOrder;
        darkObj.transform.localScale = new Vector3(3.4f, 1.55f, 1f);

        GameObject ringObj = new GameObject("ShadowDangerRing");
        ringObj.transform.SetParent(root.transform, false);
        warningRingSr = ringObj.AddComponent<SpriteRenderer>();
        warningRingSr.sprite = cachedRingSprite;
        warningRingSr.color = new Color(0.75f, 0.25f, 1f, 0.75f);
        warningRingSr.sortingLayerID = sortingLayerId;
        warningRingSr.sortingOrder = sortingOrder + 1;
        ringObj.transform.localScale = new Vector3(slamRadius * 2f, slamRadius * 1.15f, 1f);

        return root;
    }

    private Sprite GetProjectileVisualSprite()
    {
        if (purpleOrbPrefab != null && purpleOrbPrefab.TryGetComponent(out SpriteRenderer sr) && sr.sprite != null)
        {
            return sr.sprite;
        }
        return cachedOrbFallbackSprite;
    }

    private void SpawnRingBurst(Vector3 worldPos, Color color, float startDiameter, float endDiameter, float duration)
    {
        EnsureProceduralSprites();
        GameObject burstObj = new GameObject("GardevoirPsychicBurst");
        burstObj.transform.position = worldPos;
        SpriteRenderer sr = burstObj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedRingSprite;
        sr.color = color;
        if (enemyComponent != null && enemyComponent.SpriteRenderer != null)
        {
            sr.sortingLayerID = enemyComponent.SpriteRenderer.sortingLayerID;
            sr.sortingOrder = enemyComponent.SpriteRenderer.sortingOrder + 3;
        }
        PsychicRingBurst burst = burstObj.AddComponent<PsychicRingBurst>();
        burst.Initialize(sr, color, startDiameter, endDiameter, duration);
    }

    private bool IsBossOperational()
    {
        return this != null && gameObject != null && gameObject.activeInHierarchy && enemyComponent != null && !enemyComponent.IsDead;
    }

    private void OnDisable()
    {
        RestoreBossStateAfterSkill();
        if (vortexRootObject != null)
        {
            Destroy(vortexRootObject);
            vortexRootObject = null;
        }
    }

    private static void EnsureProceduralSprites()
    {
        if (cachedRingSprite == null) cachedRingSprite = CreateRingSprite(false);
        if (cachedVortexFillSprite == null) cachedVortexFillSprite = CreateRingSprite(true);
        if (cachedShadowEllipseSprite == null) cachedShadowEllipseSprite = CreateShadowDiskSprite();
        if (cachedOrbFallbackSprite == null) cachedOrbFallbackSprite = CreateShadowDiskSprite();
    }

    private static Sprite CreateRingSprite(bool swirlFill)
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
                if (swirlFill)
                {
                    float inside = r <= 0.94f ? Mathf.Lerp(0.16f, 0.42f, Mathf.SmoothStep(0.1f, 0.9f, r)) : 0f;
                    float angle = Mathf.Atan2(delta.y, delta.x) + r * 3.5f;
                    float spiral = 0.65f + 0.35f * Mathf.Sin(angle * 8f);
                    alpha = inside * spiral;
                }
                else
                {
                    float ringCore = Mathf.Exp(-Mathf.Pow((r - 0.93f) / 0.045f, 2f));
                    alpha = Mathf.Clamp01(ringCore);
                }

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite CreateShadowDiskSprite()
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
                float a = r <= 1f ? Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.55f, 1f, r)) : 0f;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private class PsychicRingBurst : MonoBehaviour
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

            if (t >= 1f) Destroy(gameObject);
        }
    }
}
