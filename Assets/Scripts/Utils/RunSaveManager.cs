using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RunSaveData
{
    public bool isAlive;
    public int mapIndex;
    public int difficulty;
    public float gameTime;
    public bool hasPendingLevelUp;

    public float playerPosX;
    public float playerPosY;
    public float playerHealth;
    public float playerMaxHealth;
    public float moveSpeed;
    public int experience;
    public int currentLevel;
    public float lastDirX;
    public float lastDirY;
    public float immunityTimer;

    public List<WeaponSaveData> weapons = new List<WeaponSaveData>();

    public int waveNumber;
    public bool bossSpawned;
    public List<WaveSaveData> waves = new List<WaveSaveData>();
    public List<EnemySaveData> activeEnemies = new List<EnemySaveData>();
}

[Serializable]
public class WeaponSaveData
{
    public string weaponName;
    public bool isActive;
    public int weaponLevel;
}

[Serializable]
public class WaveSaveData
{
    public float spawnTimer;
    public float currentSpawnInterval;
    public int spawnedEnemyCount;
}

[Serializable]
public class EnemySaveData
{
    public string enemyId;
    public float posX;
    public float posY;
    public float health;
    public bool isBoss;
}

public static class RunSaveManager
{
    private const string SaveKey = "ActiveRunSave_V1";

    public static bool ShouldResumeSavedRun { get; private set; }

    /// <summary>
    /// Đánh dấu sẽ nạp tiến trình đã lưu khi Game scene mở lên.
    /// </summary>
    public static void RequestResume()
    {
        ShouldResumeSavedRun = true;
    }

    /// <summary>
    /// Lấy dữ liệu đã lưu nếu đang ở luồng Continue và xóa cờ chờ nạp.
    /// </summary>
    public static bool ConsumeResumeRequest(out RunSaveData data)
    {
        if (!ShouldResumeSavedRun)
        {
            data = null;
            return false;
        }

        ShouldResumeSavedRun = false;
        return TryLoad(out data);
    }

    /// <summary>
    /// Kiểm tra hiện có file tiến trình hợp lệ (người chơi chưa chết) hay không.
    /// </summary>
    public static bool HasValidSave()
    {
        return TryLoad(out _);
    }

    /// <summary>
    /// Lưu tiến trình trận đấu hiện tại xuống PlayerPrefs.
    /// </summary>
    public static void SaveRun(RunSaveData data)
    {
        if (data == null || !data.isAlive || data.playerHealth <= 0f)
        {
            ClearSave();
            return;
        }

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Đọc dữ liệu tiến trình đang lưu; trả về false nếu không có hoặc nhân vật đã chết.
    /// </summary>
    public static bool TryLoad(out RunSaveData data)
    {
        data = null;
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            return false;
        }

        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<RunSaveData>(json);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[RunSaveManager] Lỗi đọc save JSON: {ex.Message}");
            ClearSave();
            data = null;
            return false;
        }

        if (data == null || !data.isAlive || data.playerHealth <= 0f)
        {
            ClearSave();
            data = null;
            return false;
        }

        return true;
    }

    /// <summary>
    /// Xóa tiến trình đang lưu (gọi khi người chơi chết hoặc bắt đầu trận mới).
    /// </summary>
    public static void ClearSave()
    {
        ShouldResumeSavedRun = false;
        if (PlayerPrefs.HasKey(SaveKey))
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}
