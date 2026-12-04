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
    [SerializeField] private List<MapDataSO> availableMaps = new List<MapDataSO>();
    [SerializeField] private MapEnvironmentController environmentController;

    [Header("Legacy Fallback Waves (Used if Current Map is null)")]
    public List<Wave> waves;
    public int waveNumber;

    [Header("Spawn Bounds")]
    public Transform minPos;
    public Transform maxPos;

    private readonly List<WaveRuntime> runtimeWaves = new List<WaveRuntime>();
    private bool hasRestoredFromSave;

    void Start()
    {
        if (hasRestoredFromSave || (GameManager.Instance != null && GameManager.Instance.IsResumingRun))
        {
            return;
        }

        int selectedIndex = MapSelectionManager.SelectedMapIndex;
        LoadMap(ResolveMapData(selectedIndex), selectedIndex);
    }

    private MapDataSO ResolveMapData(int mapIndex)
    {
        if (availableMaps != null && mapIndex >= 0 && mapIndex < availableMaps.Count && availableMaps[mapIndex] != null)
        {
            return availableMaps[mapIndex];
        }

        return currentMap;
    }

    /// <summary>
    /// Nạp cấu hình wave từ MapDataSO vào trạng thái runtime để không làm thay đổi asset gốc.
    /// </summary>
    public void LoadMap(MapDataSO mapData, int mapIndex = 0)
    {
        currentMap = mapData;
        runtimeWaves.Clear();
        waveNumber = 0;

        if (currentMap == null) return;

        if (environmentController != null)
        {
            environmentController.ApplyEnvironment(currentMap, mapIndex);
        }

        Debug.Log($"[EnemySpawner] Loaded Map '{currentMap.mapName}' (index={mapIndex}, difficulty={MapSelectionManager.SelectedDifficulty})");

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
        if (Time.timeScale <= 0f) return;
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

    private bool TryBuildScaledEnemy(string enemyId, out GameObject prefab, out EnemyRuntimeStats stats)
    {
        prefab = null;
        stats = default;

        if (currentMap == null || !currentMap.TryGetEnemySpawnData(enemyId, out prefab, out stats))
        {
            return false;
        }

        MapSelectionManager.GetDifficultyMultipliers(out float hpMult, out float dmgMult, out float spdMult, out float expMult);
        stats.health *= hpMult;
        stats.damage *= dmgMult;
        stats.moveSpeed *= spdMult;
        stats.experienceToGive = Mathf.Max(1, Mathf.RoundToInt(stats.experienceToGive * expMult));
        return true;
    }

    private void SpawnEnemyFromMap(WaveRuntime wave)
    {
        if (!TryBuildScaledEnemy(wave.config.enemyId, out GameObject prefab, out EnemyRuntimeStats stats))
        {
            return;
        }

        GameObject enemyObj = Instantiate(prefab, RandomSpawnPoint(), transform.rotation);
        if (enemyObj.TryGetComponent(out Enemy enemy))
        {
            enemy.SetEnemyId(wave.config.enemyId);
            enemy.Init(stats);
        }

        wave.spawnedEnemyCount++;
    }

    /// <summary>
    /// Lưu trạng thái wave hiện tại và danh sách quái đang tồn tại trên bản đồ.
    /// </summary>
    public void CaptureSaveData(RunSaveData data)
    {
        if (data == null) return;

        data.waveNumber = waveNumber;
        data.waves.Clear();
        for (int i = 0; i < runtimeWaves.Count; i++)
        {
            data.waves.Add(new WaveSaveData
            {
                spawnTimer = runtimeWaves[i].spawnTimer,
                currentSpawnInterval = runtimeWaves[i].currentSpawnInterval,
                spawnedEnemyCount = runtimeWaves[i].spawnedEnemyCount
            });
        }

        data.activeEnemies.Clear();
        Enemy[] active = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        for (int i = 0; i < active.Length; i++)
        {
            Enemy enemy = active[i];
            if (enemy != null && enemy.gameObject.activeInHierarchy && !string.IsNullOrEmpty(enemy.EnemyId) && enemy.CurrentHealth > 0f)
            {
                Vector3 pos = enemy.transform.position;
                data.activeEnemies.Add(new EnemySaveData
                {
                    enemyId = enemy.EnemyId,
                    posX = pos.x,
                    posY = pos.y,
                    health = enemy.CurrentHealth
                });
            }
        }
    }

    /// <summary>
    /// Khôi phục map, tiến độ các wave và quái vật từ dữ liệu đã lưu.
    /// </summary>
    public void RestoreFromSave(RunSaveData save)
    {
        if (save == null) return;

        hasRestoredFromSave = true;
        LoadMap(ResolveMapData(save.mapIndex), save.mapIndex);

        if (runtimeWaves.Count > 0 && save.waves != null)
        {
            waveNumber = Mathf.Clamp(save.waveNumber, 0, runtimeWaves.Count - 1);
            int count = Mathf.Min(runtimeWaves.Count, save.waves.Count);
            for (int i = 0; i < count; i++)
            {
                runtimeWaves[i].spawnTimer = Mathf.Max(0f, save.waves[i].spawnTimer);
                runtimeWaves[i].currentSpawnInterval = Mathf.Max(0.15f, save.waves[i].currentSpawnInterval);
                runtimeWaves[i].spawnedEnemyCount = Mathf.Max(0, save.waves[i].spawnedEnemyCount);
            }
        }

        if (save.activeEnemies == null) return;

        for (int i = 0; i < save.activeEnemies.Count; i++)
        {
            EnemySaveData enemyData = save.activeEnemies[i];
            if (!TryBuildScaledEnemy(enemyData.enemyId, out GameObject prefab, out EnemyRuntimeStats stats))
            {
                continue;
            }

            stats.health = Mathf.Max(0.1f, enemyData.health);
            GameObject enemyObj = Instantiate(prefab, new Vector3(enemyData.posX, enemyData.posY, 0f), transform.rotation);
            if (enemyObj.TryGetComponent(out Enemy enemy))
            {
                enemy.SetEnemyId(enemyData.enemyId);
                enemy.Init(stats);
            }
        }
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
