using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public GameObject enemyPrefab;
        public float spawnTimer;
        public float spawnInterval;
        public int enemiesPerWave;
        public int spawnedEnemyCount;
    }

    private class WaveRuntime
    {
        public WaveConfig config;
        public float spawnTimer;
        public float currentSpawnInterval;
        public int spawnedEnemyCount;
    }

    [Header("Map Data (Recommended)")]
    [SerializeField] private MapDataSO currentMap;

    [Header("Legacy Fallback Waves (Used if Current Map is null)")]
    public List<Wave> waves;
    public int waveNumber;

    [Header("Spawn Bounds")]
    public Transform minPos;
    public Transform maxPos;

    private readonly List<WaveRuntime> runtimeWaves = new List<WaveRuntime>();

    void Start()
    {
        LoadMap(currentMap);
    }

    /// <summary>
    /// Nạp cấu hình wave từ MapDataSO vào trạng thái runtime để không làm thay đổi asset gốc.
    /// </summary>
    public void LoadMap(MapDataSO mapData)
    {
        currentMap = mapData;
        runtimeWaves.Clear();
        waveNumber = 0;

        if (currentMap == null) return;

        for (int i = 0; i < currentMap.waves.Count; i++)
        {
            WaveConfig cfg = currentMap.waves[i];
            runtimeWaves.Add(new WaveRuntime
            {
                config = cfg,
                spawnTimer = 0f,
                currentSpawnInterval = cfg.initialSpawnInterval,
                spawnedEnemyCount = 0
            });
        }
    }

    void Update()
    {
        if (PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf) return;

        if (currentMap != null && runtimeWaves.Count > 0)
        {
            UpdateMapWaves();
        }
        else if (waves != null && waves.Count > 0)
        {
            UpdateLegacyWaves();
        }
    }

    private void UpdateMapWaves()
    {
        WaveRuntime activeWave = runtimeWaves[waveNumber];
        activeWave.spawnTimer += Time.deltaTime;

        if (activeWave.spawnTimer >= activeWave.currentSpawnInterval)
        {
            activeWave.spawnTimer = 0f;
            SpawnEnemyFromMap(activeWave);
        }

        if (activeWave.spawnedEnemyCount >= activeWave.config.enemiesPerWave)
        {
            activeWave.spawnedEnemyCount = 0;
            if (activeWave.currentSpawnInterval > 0.15f)
            {
                activeWave.currentSpawnInterval *= 0.8f;
            }
            waveNumber++;
        }

        if (waveNumber >= runtimeWaves.Count)
        {
            waveNumber = 0;
        }
    }

    private void UpdateLegacyWaves()
    {
        waves[waveNumber].spawnTimer += Time.deltaTime;
        if (waves[waveNumber].spawnTimer >= waves[waveNumber].spawnInterval)
        {
            waves[waveNumber].spawnTimer = 0;
            SpawnEnemy();
        }
        if (waves[waveNumber].spawnedEnemyCount >= waves[waveNumber].enemiesPerWave)
        {
            waves[waveNumber].spawnedEnemyCount = 0;
            if (waves[waveNumber].spawnInterval > 0.15f)
            {
                waves[waveNumber].spawnInterval *= 0.8f;
            }
            waveNumber++;
        }
        if (waveNumber >= waves.Count)
        {
            waveNumber = 0;
        }
    }

    private void SpawnEnemyFromMap(WaveRuntime wave)
    {
        EnemyDataSO enemyData = wave.config.enemyData;
        if (enemyData == null || enemyData.enemyPrefab == null) return;

        GameObject enemyObj = Instantiate(enemyData.enemyPrefab, RandomSpawnPoint(), transform.rotation);
        if (enemyObj.TryGetComponent(out Enemy enemy))
        {
            enemy.Init(currentMap.GetRuntimeStats(enemyData));
        }

        wave.spawnedEnemyCount++;
    }

    private void SpawnEnemy()
    {
        Instantiate(waves[waveNumber].enemyPrefab, RandomSpawnPoint(), transform.rotation);
        waves[waveNumber].spawnedEnemyCount++;
    }

    private Vector2 RandomSpawnPoint()
    {
        Vector2 spawnPoint;
        if (Random.Range(0f, 1f) > 0.5f)
        {
            spawnPoint.x = Random.Range(minPos.position.x, maxPos.position.x);
            spawnPoint.y = Random.Range(0f, 1f) > 0.5f ? minPos.position.y : maxPos.position.y;
        }
        else
        {
            spawnPoint.y = Random.Range(minPos.position.y, maxPos.position.y);
            spawnPoint.x = Random.Range(0f, 1f) > 0.5f ? minPos.position.x : maxPos.position.x;
        }
        return spawnPoint;
    }
}
