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

    [Header("Boss Defeat Flow")]
    [SerializeField] private float bossDefeatClearDelay = 1.05f;

    private readonly List<WaveRuntime> runtimeWaves = new List<WaveRuntime>();
    private bool hasRestoredFromSave;
    private Coroutine bossClearRoutine;

    public int TotalStages => availableMaps != null && availableMaps.Count > 0 ? availableMaps.Count : 1;
    public string CurrentStageName => currentMap != null && !string.IsNullOrEmpty(currentMap.mapName) ? currentMap.mapName : "Stage";
    public bool BossSpawned { get; private set; }
    public bool StageCleared { get; private set; }

    void Start()
    {
        if (hasRestoredFromSave || (GameManager.Instance != null && GameManager.Instance.IsResumingRun))
        {
            return;
        }

        int selectedIndex = MapSelectionManager.SelectedMapIndex;
        LoadStage(selectedIndex);
    }

    public void LoadStage(int stageIndex)
    {
        int clampedIndex = Mathf.Clamp(stageIndex, 0, Mathf.Max(0, TotalStages - 1));
        LoadMap(ResolveMapData(clampedIndex), clampedIndex);
    }

    public string GetStageName(int stageIndex)
    {
        MapDataSO map = ResolveMapData(stageIndex);
        return map != null && !string.IsNullOrEmpty(map.mapName) ? map.mapName : $"Stage {stageIndex + 1}";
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
        if (bossClearRoutine != null)
        {
            StopCoroutine(bossClearRoutine);
            bossClearRoutine = null;
        }

        currentMap = mapData;
        runtimeWaves.Clear();
        waveNumber = 0;
        BossSpawned = false;
        StageCleared = false;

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
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F7))
        {
            TestBoss2Now();
            return;
        }
        if (Input.GetKeyDown(KeyCode.F8))
        {
            TestBoss1Now();
            return;
        }
        if (Input.GetKeyDown(KeyCode.F9))
        {
            TestBoss3Now();
            return;
        }
#endif

        if (Time.timeScale <= 0f || StageCleared || BossSpawned) return;
        if (GameManager.Instance != null && GameManager.Instance.IsTransitioningStage) return;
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

    private bool IsBossWave(int index)
    {
        if (index < 0 || index >= runtimeWaves.Count) return false;

        string id = runtimeWaves[index].config != null ? runtimeWaves[index].config.enemyId : string.Empty;
        bool hasBossId = !string.IsNullOrEmpty(id) && id.IndexOf("boss", System.StringComparison.OrdinalIgnoreCase) >= 0;
        return hasBossId || index == runtimeWaves.Count - 1;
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
            if (IsBossWave(waveNumber))
            {
                if (!BossSpawned)
                {
                    BossSpawned = true;
                    GameManager.Instance?.OnBossEncounterStarted(true);
                }
                return;
            }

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

        bool spawnAsBoss = IsBossWave(waveNumber);
        GameObject enemyObj = Instantiate(prefab, RandomSpawnPoint(), transform.rotation);
        if (enemyObj.TryGetComponent(out Enemy enemy))
        {
            enemy.SetEnemyId(wave.config.enemyId);
            enemy.SetIsBoss(spawnAsBoss);
            enemy.Init(stats);
        }

        wave.spawnedEnemyCount++;
    }

    /// <summary>
    /// Được gọi khi Boss bị tiêu diệt; kiểm tra nếu hết Boss thì báo GameManager qua màn.
    /// </summary>
    public void NotifyBossDefeated(Enemy defeatedBoss)
    {
        if (StageCleared) return;

        Enemy[] active = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        for (int i = 0; i < active.Length; i++)
        {
            Enemy enemy = active[i];
            if (enemy != null && enemy != defeatedBoss && !enemy.IsDead && enemy.IsBoss && enemy.CurrentHealth > 0f)
            {
                return;
            }
        }

        StageCleared = true;
        GameManager.Instance?.TriggerImpactPulse(-1.05f, 0.55f);
        ClearAllActiveEnemiesAndProjectiles();
        GameManager.Instance?.EndBossEncounter(false, false);

        if (GameManager.Instance != null)
        {
            if (bossClearRoutine != null)
            {
                StopCoroutine(bossClearRoutine);
            }
            bossClearRoutine = StartCoroutine(DelayedStageClearRoutine());
        }
    }

    private System.Collections.IEnumerator DelayedStageClearRoutine()
    {
        float delay = Mathf.Max(0f, bossDefeatClearDelay);
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        bossClearRoutine = null;
        if (this == null || !gameObject.activeInHierarchy) yield break;
        GameManager.Instance?.OnStageCleared();
    }

    /// <summary>
    /// Dọn sạch toàn bộ quái và đạn quái còn sót trên sân khi qua màn.
    /// </summary>
    public void ClearAllActiveEnemiesAndProjectiles()
    {
        Enemy[] activeEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        for (int i = 0; i < activeEnemies.Length; i++)
        {
            if (activeEnemies[i] != null)
            {
                Destroy(activeEnemies[i].gameObject);
            }
        }

        EnemyProjectile[] projectiles = FindObjectsByType<EnemyProjectile>(FindObjectsSortMode.None);
        for (int i = 0; i < projectiles.Length; i++)
        {
            if (projectiles[i] != null)
            {
                Destroy(projectiles[i].gameObject);
            }
        }
    }

    /// <summary>
    /// Lưu trạng thái wave hiện tại và danh sách quái đang tồn tại trên bản đồ.
    /// </summary>
    public void CaptureSaveData(RunSaveData data)
    {
        if (data == null) return;

        data.waveNumber = waveNumber;
        data.bossSpawned = BossSpawned;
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
            if (enemy != null && enemy.gameObject.activeInHierarchy && !enemy.IsDead && !string.IsNullOrEmpty(enemy.EnemyId) && enemy.CurrentHealth > 0f)
            {
                Vector3 pos = enemy.transform.position;
                data.activeEnemies.Add(new EnemySaveData
                {
                    enemyId = enemy.EnemyId,
                    posX = pos.x,
                    posY = pos.y,
                    health = enemy.CurrentHealth,
                    isBoss = enemy.IsBoss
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
        LoadStage(save.mapIndex);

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

        bool restoredAnyBoss = false;
        if (save.activeEnemies != null)
        {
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
                    bool bossFlag = enemyData.isBoss || (!string.IsNullOrEmpty(enemyData.enemyId) && enemyData.enemyId.IndexOf("boss", System.StringComparison.OrdinalIgnoreCase) >= 0);
                    enemy.SetEnemyId(enemyData.enemyId);
                    enemy.SetIsBoss(bossFlag);
                    enemy.Init(stats);
                    if (bossFlag) restoredAnyBoss = true;
                }
            }
        }

        BossSpawned = save.bossSpawned && restoredAnyBoss;
        if (BossSpawned)
        {
            GameManager.Instance?.OnBossEncounterStarted(false, true);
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

#if UNITY_EDITOR
    /// <summary>
    /// Phím tắt test nhanh Boss 1 (Stage 1) để xem luồng chuyển sang Map 2 trong Unity Editor.
    /// </summary>
    [ContextMenu("Test Boss 1 Ngay (F8)")]
    public void TestBoss1Now()
    {
        JumpToEditorBossTest(0, "Boss 1");
    }

    /// <summary>
    /// Phím tắt test nhanh Boss 2 (Gardevoir - Stage 2) trong Unity Editor.
    /// </summary>
    [ContextMenu("Test Boss 2 Ngay (F7)")]
    public void TestBoss2Now()
    {
        JumpToEditorBossTest(1, "Boss 2 (Gardevoir)");
    }

    /// <summary>
    /// Phím tắt test nhanh Boss 3 ngay trong Unity Editor (không ảnh hưởng bản build).
    /// </summary>
    [ContextMenu("Test Boss 3 Ngay (F9)")]
    public void TestBoss3Now()
    {
        JumpToEditorBossTest(2, "Boss 3 (Blaziken)");
    }

    private void JumpToEditorBossTest(int requestedStage, string bossLabel)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[EnemySpawner] Hãy bấm Play (▶) trước rồi mới chạy Test Boss.");
            return;
        }
        if (GameManager.Instance != null && GameManager.Instance.IsTransitioningStage)
        {
            return;
        }

        int targetStage = Mathf.Clamp(requestedStage, 0, Mathf.Max(0, TotalStages - 1));
        ClearAllActiveEnemiesAndProjectiles();
        GameManager.Instance?.EndBossEncounter(true, true);

        MapSelectionManager.SelectedMapIndex = targetStage;
        LoadStage(targetStage);

        if (runtimeWaves.Count > 0)
        {
            waveNumber = runtimeWaves.Count - 1;
            runtimeWaves[waveNumber].spawnTimer = runtimeWaves[waveNumber].currentSpawnInterval;
        }

        UIController.Instance?.UpdateStageLabel(targetStage, TotalStages, CurrentStageName);
        Debug.Log($"[EnemySpawner] Editor Test: Đã chuyển sang Stage {targetStage + 1} ({CurrentStageName}) và gọi {bossLabel}.");
    }
#endif
}
