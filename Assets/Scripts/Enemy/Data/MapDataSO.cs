using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMapData", menuName = "PixelSurvivors/Data/Map Data")]
public class MapDataSO : ScriptableObject
{
    [Header("Map Info")]
    public string mapId;
    public string mapName;

    [Header("Environment Theme")]
    public Color cameraBackgroundColor = new Color(0.15f, 0.2f, 0.25f, 1f);

    [Header("Shared Enemy Database")]
    public EnemyDatabaseSO enemyDatabase;

    [Header("Global Map Multipliers")]
    [Min(0.1f)] public float healthMultiplier = 1f;
    [Min(0.1f)] public float damageMultiplier = 1f;
    [Min(0.1f)] public float speedMultiplier = 1f;
    [Min(0.1f)] public float expMultiplier = 1f;

    [Header("Waves")]
    public List<WaveConfig> waves = new List<WaveConfig>();

    [Header("Optional: Per-Enemy Overrides")]
    [Tooltip("Ghi đè hệ số nhân riêng cho 1 enemyId trên map này (nếu có).")]
    public List<EnemyMapOverride> enemyOverrides = new List<EnemyMapOverride>();

    /// <summary>
    /// Lấy prefab và chỉ số thực tế của quái theo enemyId trên map hiện tại.
    /// </summary>
    public bool TryGetEnemySpawnData(string enemyId, out GameObject prefab, out EnemyRuntimeStats stats)
    {
        prefab = null;
        stats = default;

        if (enemyDatabase == null)
        {
            Debug.LogWarning($"[MapDataSO] Map '{name}' chưa được gán EnemyDatabaseSO.");
            return false;
        }

        EnemyDefinition enemyDef = enemyDatabase.GetEnemy(enemyId);
        if (enemyDef == null || enemyDef.enemyPrefab == null) return false;

        float hpMult = healthMultiplier;
        float dmgMult = damageMultiplier;
        float spdMult = speedMultiplier;
        float expMult = expMultiplier;

        string targetId = enemyDef.enemyId.Trim();
        for (int i = 0; i < enemyOverrides.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(enemyOverrides[i].enemyId) &&
                string.Equals(enemyOverrides[i].enemyId.Trim(), targetId, StringComparison.OrdinalIgnoreCase))
            {
                hpMult = enemyOverrides[i].healthMultiplier;
                dmgMult = enemyOverrides[i].damageMultiplier;
                spdMult = enemyOverrides[i].speedMultiplier;
                expMult = enemyOverrides[i].expMultiplier;
                break;
            }
        }

        prefab = enemyDef.enemyPrefab;
        stats = new EnemyRuntimeStats
        {
            health = enemyDef.baseHealth * hpMult,
            damage = enemyDef.baseDamage * dmgMult,
            moveSpeed = enemyDef.baseMoveSpeed * spdMult,
            experienceToGive = Mathf.RoundToInt(enemyDef.baseExperience * expMult),
            pushTime = enemyDef.pushTime,
            destroyEffect = enemyDef.destroyEffect
        };
        return true;
    }
}

[Serializable]
public class WaveConfig
{
    [Tooltip("Nhập đúng enemyId đã khai báo trong EnemyDatabaseSO (vd: enemy_1, boss_1).")]
    public string enemyId;
    public float initialSpawnInterval = 1f;
    public int enemiesPerWave = 10;
}

[Serializable]
public class EnemyMapOverride
{
    public string enemyId;
    [Min(0.1f)] public float healthMultiplier = 1f;
    [Min(0.1f)] public float damageMultiplier = 1f;
    [Min(0.1f)] public float speedMultiplier = 1f;
    [Min(0.1f)] public float expMultiplier = 1f;
}

public struct EnemyRuntimeStats
{
    public float health;
    public float damage;
    public float moveSpeed;
    public int experienceToGive;
    public float pushTime;
    public GameObject destroyEffect;
}
