using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDatabase", menuName = "PixelSurvivors/Data/Enemy Database")]
public class EnemyDatabaseSO : ScriptableObject
{
    public List<EnemyDefinition> enemies = new List<EnemyDefinition>();

    /// <summary>
    /// Tìm thông tin quái theo enemyId (không phân biệt hoa/thường).
    /// </summary>
    public EnemyDefinition GetEnemy(string enemyId)
    {
        if (string.IsNullOrWhiteSpace(enemyId)) return null;

        string targetId = enemyId.Trim();
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] != null &&
                !string.IsNullOrWhiteSpace(enemies[i].enemyId) &&
                string.Equals(enemies[i].enemyId.Trim(), targetId, StringComparison.OrdinalIgnoreCase))
            {
                return enemies[i];
            }
        }

        Debug.LogWarning($"[EnemyDatabaseSO] Không tìm thấy enemy với ID '{enemyId}' trong '{name}'.");
        return null;
    }
}

[Serializable]
public class EnemyDefinition
{
    [Header("Identity & Prefab")]
    public string enemyId;
    public string enemyName;
    public GameObject enemyPrefab;
    public GameObject destroyEffect;

    [Header("Base Stats")]
    public float baseHealth = 10f;
    public float baseMoveSpeed = 2f;
    public float baseDamage = 5f;
    public int baseExperience = 5;
    public float pushTime = 0.2f;
}
