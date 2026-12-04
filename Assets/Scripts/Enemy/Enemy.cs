using UnityEngine;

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

    public string EnemyId => enemyId;
    public float CurrentHealth => health;

    public void SetEnemyId(string id)
    {
        enemyId = id;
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

    /// <summary>
    /// Khởi tạo chỉ số thực tế của Enemy theo Map hiện tại.
    /// </summary>
    public void Init(EnemyRuntimeStats stats)
    {
        health = stats.health;
        damage = stats.damage;
        moveSpeed = Mathf.Abs(stats.moveSpeed);
        experienceToGive = stats.experienceToGive;
        pushTime = stats.pushTime;

        if (stats.destroyEffect != null)
        {
            destroyEffect = stats.destroyEffect;
        }
    }

    void FixedUpdate()
    {
        if (PlayerController.Instance != null && PlayerController.Instance.gameObject.activeSelf)
        {
            bool playerOnRight = PlayerController.Instance.transform.position.x > transform.position.x;
            spriteRenderer.flipX = invertFlipX ? !playerOnRight : playerOnRight;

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
            Vector3 toPlayer = PlayerController.Instance.transform.position - transform.position;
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

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        GameObject projObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
        if (projObj.TryGetComponent(out EnemyProjectile projectile))
        {
            projectile.Init(shootDirection, damage, projectileSpeed);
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
        health -= damage;
        DamageNumberController.Instance.CreateNumber(damage, transform.position);
        pushCounter = pushTime;
        if (health <= 0)
        {
            Destroy(gameObject);
            if (destroyEffect != null)
            {
                Instantiate(destroyEffect, transform.position, transform.rotation);
            }
            PlayerController.Instance.GetExperience(experienceToGive);
            AudioController.Instance.PlayModifiedSound(AudioController.Instance.enemyDie);
        }
    }
}
