using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "PixelSurvivors/Data/Enemy Data")]
public class EnemyDataSO : ScriptableObject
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
