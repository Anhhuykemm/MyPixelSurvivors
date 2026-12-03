using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Data (Recommended)")]
    [SerializeField] private WeaponDataSO weaponData;

    public int weaponLevel;

    [Header("Fallback Stats (Used if Weapon Data is null)")]
    public List<WeaponStats> stats;
    public Sprite weaponImage;
    public string basicDescription;

    public string WeaponDisplayName =>
        weaponData != null && !string.IsNullOrEmpty(weaponData.weaponName)
            ? weaponData.weaponName
            : name;

    protected virtual void Awake()
    {
        ApplyWeaponData();
    }

    /// <summary>
    /// Nạp dữ liệu từ WeaponDataSO nếu được gán trong Inspector.
    /// </summary>
    public void ApplyWeaponData()
    {
        if (weaponData == null) return;

        stats = weaponData.stats;
        weaponImage = weaponData.weaponImage;
        basicDescription = weaponData.basicDescription;
    }

    public void LevelUp()
    {
        if (weaponLevel < stats.Count - 1)
        {
            weaponLevel++;
            if (weaponLevel >= stats.Count - 1)
            {
                PlayerController.Instance.maxLevelWeapons.Add(this);
                PlayerController.Instance.activeWeapons.Remove(this);
            }
        }
    }
}

[System.Serializable]
public class WeaponStats
{
    public float cooldown;
    public float duration;
    public float damage;
    public float range;
    public float speed;
    public float amount;

    public string description;
}
