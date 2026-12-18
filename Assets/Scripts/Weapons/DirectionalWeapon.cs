using UnityEngine;

public class DirectionalWeapon : Weapon
{
    public const int MaxProjectileCount = 4;

    [SerializeField] private GameObject prefab;
    [SerializeField] private int maxProjectileCount = MaxProjectileCount;
    [SerializeField] private float bonusDamagePerOverflowProjectile = 1f;
    private float spawnCounter;

    /// <summary>
    /// Giới hạn số quả cầu tối đa mỗi lần phóng là 4 quả cầu.
    /// </summary>
    public int GetEffectiveProjectileCount()
    {
        if (stats == null || weaponLevel < 0 || weaponLevel >= stats.Count) return 0;
        int cap = Mathf.Max(1, maxProjectileCount);
        return Mathf.Clamp(Mathf.RoundToInt(stats[weaponLevel].amount), 0, cap);
    }

    /// <summary>
    /// Lấy sát thương của cấp hiện tại, cộng thêm sát thương quy đổi nếu dữ liệu cấp có lượng cầu vượt giới hạn.
    /// </summary>
    public float GetEffectiveDamage()
    {
        if (stats == null || weaponLevel < 0 || weaponLevel >= stats.Count) return 0f;
        WeaponStats current = stats[weaponLevel];
        int cap = Mathf.Max(1, maxProjectileCount);
        int overflow = Mathf.Max(0, Mathf.RoundToInt(current.amount) - cap);
        return current.damage + overflow * Mathf.Max(0f, bonusDamagePerOverflowProjectile);
    }

    void Update()
    {
        if (Time.timeScale <= 0f) return;

        spawnCounter -= Time.deltaTime;
        if (spawnCounter <= 0f)
        {
            if (stats == null || weaponLevel < 0 || weaponLevel >= stats.Count) return;
            spawnCounter = stats[weaponLevel].cooldown;
            int spawnCount = GetEffectiveProjectileCount();
            for (int i = 0; i < spawnCount; i++)
            {
                Instantiate(prefab, transform.position, transform.rotation, transform);
            }
        }
    }

    public override void ResetWeaponState()
    {
        base.ResetWeaponState();
        spawnCounter = 0f;
    }
}
