using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "PixelSurvivors/Data/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    [Header("Weapon Info")]
    public string weaponId;
    public string weaponName;
    public Sprite weaponImage;
    [TextArea(2, 4)]
    public string basicDescription;

    [Header("Level Stats")]
    public List<WeaponStats> stats = new List<WeaponStats>();
}
