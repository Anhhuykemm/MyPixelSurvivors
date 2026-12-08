using UnityEngine;

public interface IBossController
{
    void OnBossActivated(Enemy owner);
}

public class Enemy : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private bool invertFlipX;
    private Vector3 direction;

    [Header("Fallback Stats (Used if not spawned via MapDataSO)")]
    [SerializeField] private string enemyId;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float damage;
    [SerializeField] private float health;
    [SerializeField] private int experienceToGive;
    [SerializeField] private float pushTime;
    private bool isBoss;
    private bool isDead;
    private BossController bossController;
    private IBossController activeBossController;

    public string EnemyId => enemyId;
    public float CurrentHealth => health;
    public bool IsBoss => isBoss;
    public bool IsDead => isDead;
    public bool IsDamageImmune { get; private set; }
    public bool IsMovementPaused { get; set; }
    public bool IsCustomVelocityControlled { get; set; }
    public bool IsFlipLocked { get; set; }
    public bool InvertFlipX => invertFlipX;
    public float CombatDamage => damage;
    public Vector3 BodyCenter => GetBodyCenter();
    public SpriteRenderer SpriteRenderer => spriteRenderer;

    public void SetEnemyId(string id)
    {
        enemyId = id;
    }

    public void SetIsBoss(bool boss)
    {
        isBoss = boss;
        if (isBoss)
        {
            experienceToGive = 0;
            if (activeBossController == null) activeBossController = GetComponent<IBossController>();
            if (activeBossController == null)
            {
                bossController = gameObject.AddComponent<BossController>();
                activeBossController = bossController;
            }
            activeBossController.OnBossActivated(this);
        }
    }

    public void SetDamageImmune(bool immune)
    {
        IsDamageImmune = immune;
    }

    public void ClearPushBack()
    {
        pushCounter = 0f;
        moveSpeed = Mathf.Abs(moveSpeed);
    }

    private float pushCounter;

    [Header("Ranged Attack (Optional)")]
    [SerializeField] private bool isRanged;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float attackRange = 6.5f;
    [SerializeField] private float fireInterval = 2.2f;
    [SerializeField] private float projectileSpeed = 5f;
    [SerializeField] private Transform firePoint;

    private float fireTimer;

    [SerializeField] private GameObject destroyEffect;

    private Collider2D enemyCollider;

    private void Awake()
    {
        enemyCollider = GetComponent<Collider2D>();
        bossController = GetComponent<BossController>();
        activeBossController = GetComponent<IBossController>();
    }

    private Vector3 GetBodyCenter()
    {
        if (enemyCollider != null && enemyCollider.enabled) return enemyCollider.bounds.center;
        if (spriteRenderer != null && spriteRenderer.enabled) return spriteRenderer.bounds.center;
        return transform.position;
    }

    /// <summary>
    /// Khởi tạo chỉ số thực tế của Enemy theo Map hiện tại.
    /// </summary>
    public void Init(EnemyRuntimeStats stats)
    {
        health = stats.health;
        damage = stats.damage;
        moveSpeed = Mathf.Abs(stats.moveSpeed);
        experienceToGive = isBoss ? 0 : stats.experienceToGive;
        pushTime = stats.pushTime;

        if (stats.destroyEffect != null)
        {
            destroyEffect = stats.destroyEffect;
        }
    }

    void FixedUpdate()
    {
        if (IsCustomVelocityControlled)
        {
            return;
        }

        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
        {
            if (IsMovementPaused)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }

            if (!IsFlipLocked)
            {
                bool playerOnRight = PlayerController.Instance.transform.position.x > transform.position.x;
                spriteRenderer.flipX = invertFlipX ? !playerOnRight : playerOnRight;
            }

            if (pushCounter > 0)
            {
                pushCounter -= Time.fixedDeltaTime;
                if (moveSpeed > 0)
                {
                    moveSpeed = -moveSpeed;
                }
                if (pushCounter <= 0)
                {
                    moveSpeed = Mathf.Abs(moveSpeed);
                }
            }

            // move towards the player (or hold position and fire if ranged & in range)
            Vector3 targetPos = PlayerController.Instance.BodyCenter;
            Vector3 toPlayer = targetPos - GetBodyCenter();
            float distance = toPlayer.magnitude;
            direction = distance > 0.0001f ? toPlayer / distance : Vector3.zero;

            if (isRanged && pushCounter <= 0f && distance <= attackRange)
            {
                rb.linearVelocity = Vector2.zero;
                fireTimer -= Time.fixedDeltaTime;
                if (fireTimer <= 0f)
                {
                    fireTimer = fireInterval;
                    FireProjectile(direction);
                }
            }
            else
            {
                if (isRanged && fireTimer > 0f)
                {
                    fireTimer -= Time.fixedDeltaTime;
                }
                rb.linearVelocity = new Vector2(direction.x * moveSpeed, direction.y * moveSpeed);
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void FireProjectile(Vector3 shootDirection)
    {
        if (projectilePrefab == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : GetBodyCenter();
        Vector3 finalDir = shootDirection;
        if (PlayerController.Instance != null)
        {
            Vector3 aimOffset = PlayerController.Instance.BodyCenter - spawnPos;
            if (aimOffset.sqrMagnitude > 0.0001f)
            {
                finalDir = aimOffset.normalized;
            }
        }

        GameObject projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        if (projObj.TryGetComponent(out EnemyProjectile projectile))
        {
            projectile.Init(finalDir, damage, projectileSpeed);
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController.Instance.TakeDamage(damage);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;
        if (IsDamageImmune)
        {
            bossController?.OnShieldBlockedHit();
            return;
        }

        health -= damage;
        DamageNumberController.Instance.CreateNumber(damage, transform.position);
        pushCounter = pushTime;
        if (health <= 0)
        {
            isDead = true;
            Vector3 effectPos = isBoss ? GetBodyCenter() : transform.position;
            Destroy(gameObject);
            if (destroyEffect != null)
            {
                Instantiate(destroyEffect, effectPos, Quaternion.identity);
            }
            if (isBoss)
            {
                AudioController.Instance?.PlayBossExplosion();

                EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
                if (spawner != null)
                {
                    spawner.NotifyBossDefeated(this);
                }
            }
            else
            {
                if (experienceToGive > 0)
                {
                    PlayerController.Instance?.GetExperience(experienceToGive);
                }
                AudioController.Instance?.PlayModifiedSound(AudioController.Instance?.enemyDie);
            }
        }
    }
}
