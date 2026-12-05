using Unity.VisualScripting;
using UnityEngine;

public class AreaWeapon : Weapon
{
    [SerializeField] private GameObject prefab;
    private float spawnCounter;

    void Update()
    {
        if (Time.timeScale <= 0f) return;

        spawnCounter -= Time.deltaTime;
        if (spawnCounter <= 0){
            spawnCounter = stats[weaponLevel].cooldown;
            Instantiate(prefab, transform.position, transform.rotation, transform);
        }
    }

    public override void ResetWeaponState()
    {
        base.ResetWeaponState();
        spawnCounter = 0f;
    }
}
