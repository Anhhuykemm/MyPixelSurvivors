using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float damage = 1f;
    [SerializeField] private float lifeTime = 4f;

    private Vector2 direction = Vector2.right;

    /// <summary>
    /// Khởi tạo hướng bay, sát thương và tốc độ cho đạn của quái vật.
    /// </summary>
    public void Init(Vector2 shootDirection, float projectileDamage, float projectileSpeed = -1f)
    {
        direction = shootDirection.sqrMagnitude > 0.0001f ? shootDirection.normalized : Vector2.right;
        damage = projectileDamage;
        if (projectileSpeed > 0f)
        {
            speed = projectileSpeed;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * (speed * Time.deltaTime));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && PlayerController.Instance != null)
        {
            if (PlayerController.Instance.IsDashing)
            {
                return;
            }
            PlayerController.Instance.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
