using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Rigidbody2D rb;
    private Vector3 direction;

    [Header("Fallback Stats (Used if not spawned via MapDataSO)")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float damage;
    [SerializeField] private float health;
    [SerializeField] private int experienceToGive;
    [SerializeField] private float pushTime;

    private float pushCounter;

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
            if (PlayerController.Instance.transform.position.x > transform.position.x)
            {
                spriteRenderer.flipX = true;
            }
            else
            {
                spriteRenderer.flipX = false;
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

            // move towards the player
            direction = (PlayerController.Instance.transform.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, direction.y * moveSpeed);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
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
