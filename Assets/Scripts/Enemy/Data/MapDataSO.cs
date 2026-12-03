using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewMapData", menuName = "PixelSurvivors/Data/Map Data")]
public class MapDataSO : ScriptableObject
{
    [Header("Map Info")]
    public string mapId;
    public string mapName;

    [Header("Global Map Multipliers")]
    [Min(0.1f)] public float healthMultiplier = 1f;
    [Min(0.1f)] public float damageMultiplier = 1f;
    [Min(0.1f)] public float speedMultiplier = 1f;
    [Min(0.1f)] public float expMultiplier = 1f;

    [Header("Waves")]
    public List<WaveConfig> waves = new List<WaveConfig>();

    [Header("Optional: Per-Enemy Overrides")]
    [Tooltip("Ghi đè hệ số nhân riêng cho 1 loại quái trên map này (nếu có).")]
    public List<EnemyMapOverride> enemyOverrides = new List<EnemyMapOverride>();

    /// <summary>
    /// Tính toán chỉ số thực tế của quái trên map hiện tại.
    /// </summary>
    public EnemyRuntimeStats GetRuntimeStats(EnemyDataSO enemyData)
    {
        float hpMult = healthMultiplier;
        float dmgMult = damageMultiplier;
        float spdMult = speedMultiplier;
        float expMult = expMultiplier;

        for (int i = 0; i < enemyOverrides.Count; i++)
        {
            if (enemyOverrides[i].enemyData == enemyData)
            {
                hpMult = enemyOverrides[i].healthMultiplier;
                dmgMult = enemyOverrides[i].damageMultiplier;
                spdMult = enemyOverrides[i].speedMultiplier;
                expMult = enemyOverrides[i].expMultiplier;
                break;
            }
        }

        return new EnemyRuntimeStats
        {
            health = enemyData.baseHealth * hpMult,
            damage = enemyData.baseDamage * dmgMult,
            moveSpeed = enemyData.baseMoveSpeed * spdMult,
            experienceToGive = Mathf.RoundToInt(enemyData.baseExperience * expMult),
            pushTime = enemyData.pushTime,
            destroyEffect = enemyData.destroyEffect
        };
    }
}

[Serializable]
public class WaveConfig
{
    public EnemyDataSO enemyData;
    public float initialSpawnInterval = 1f;
    public int enemiesPerWave = 10;
}

[Serializable]
public class EnemyMapOverride
{
    public EnemyDataSO enemyData;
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
