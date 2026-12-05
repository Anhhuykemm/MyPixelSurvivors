using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;

    [SerializeField] private float moveSpeed;
    public Vector3 playerMoveDirection;
    public Vector3 lastMoveDirection;
    public float playerMaxHealth;
    public float playerHealth;

    public int experience;
    public int currentLevel;
    public int maxLevel;

    [SerializeField] private List<Weapon> inactiveWeapons;
    public List<Weapon> activeWeapons;
    [SerializeField] private List<Weapon> upgradeableWeapons;
    public List<Weapon> maxLevelWeapons;

    private bool isImmune;
    [SerializeField] private float immunityDuration;
    [SerializeField] private float immunityTimer;

    public List<int> playerLevels;

    private readonly List<Weapon> weaponCatalog = new List<Weapon>();
    private bool hasRestoredFromSave;
    private float baseMaxHealth;
    private float baseMoveSpeed;
    private Vector3 initialSpawnPosition;
    private Collider2D bodyCollider;
    private SpriteRenderer bodySpriteRenderer;

    /// <summary>
    /// Tâm phần thân của người chơi để đạn quái vật nhắm trúng thân thay vì chân.
    /// </summary>
    public Vector3 BodyCenter
    {
        get
        {
            if (bodyCollider != null && bodyCollider.enabled) return bodyCollider.bounds.center;
            if (bodySpriteRenderer != null && bodySpriteRenderer.enabled) return bodySpriteRenderer.bounds.center;
            return transform.position;
        }
    }
    
    void Awake(){
        if (Instance != null && Instance != this){
            Destroy(this);
        } else {
            Instance = this;
        }
        bodyCollider = GetComponent<Collider2D>();
        bodySpriteRenderer = GetComponent<SpriteRenderer>();
        baseMaxHealth = playerMaxHealth;
        baseMoveSpeed = moveSpeed;
        initialSpawnPosition = transform.position;
        EnsureWeaponCatalog();
    }

    private void EnsureWeaponCatalog(){
        if (weaponCatalog.Count > 0) return;

        AddWeaponsToCatalog(inactiveWeapons);
        AddWeaponsToCatalog(activeWeapons);
        AddWeaponsToCatalog(maxLevelWeapons);
    }

    private void AddWeaponsToCatalog(List<Weapon> source){
        if (source == null) return;

        for (int i = 0; i < source.Count; i++){
            Weapon weapon = source[i];
            if (weapon != null && !weaponCatalog.Contains(weapon)){
                weaponCatalog.Add(weapon);
            }
        }
    }

    private void InitializePlayerLevels(){
        for (int i = playerLevels.Count; i < maxLevel; i++){
            playerLevels.Add(Mathf.CeilToInt(playerLevels[playerLevels.Count - 1] * 1.1f + 15));
        }
    }

    void Start(){
        InitializePlayerLevels();
        if (hasRestoredFromSave || (GameManager.Instance != null && GameManager.Instance.IsResumingRun)){
            return;
        }

        lastMoveDirection = new Vector3(0, -1);
        playerHealth = playerMaxHealth;
        UIController.Instance.UpdateHealthSlider();
        UIController.Instance.UpdateExperienceSlider();
        AddWeapon(Random.Range(0, inactiveWeapons.Count));
    }

    // Update is called once per frame
    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        playerMoveDirection = new Vector3(inputX, inputY).normalized;

        if (playerMoveDirection == Vector3.zero){
            animator.SetBool("moving", false);
        } else if (Time.timeScale != 0) {
            animator.SetBool("moving", true);
            animator.SetFloat("moveX", inputX);
            animator.SetFloat("moveY", inputY);
            lastMoveDirection = playerMoveDirection;
        }

        if (immunityTimer > 0){
            immunityTimer -= Time.deltaTime;
        } else {
            isImmune = false;
        }
    }

    void FixedUpdate(){
        rb.linearVelocity = new Vector3(playerMoveDirection.x * moveSpeed, playerMoveDirection.y * moveSpeed);
    }

    public void TakeDamage(float damage){
        if (GameManager.Instance != null && GameManager.Instance.IsCountingDown){
            return;
        }
        if (!isImmune){
            isImmune = true;
            immunityTimer = immunityDuration;
            playerHealth -= damage;
            UIController.Instance.UpdateHealthSlider();
            if (playerHealth <= 0){
                gameObject.SetActive(false);
                GameManager.Instance.GameOver();
            }
        }
    }

    public void GetExperience(int experienceToGet){
        experience += experienceToGet;
        UIController.Instance.UpdateExperienceSlider();
        if (experience >= playerLevels[currentLevel - 1]){
            LevelUp();
        }
    }

    public void LevelUp(){
        experience -= playerLevels[currentLevel - 1];
        currentLevel++;
        UIController.Instance.UpdateExperienceSlider();

        OpenPendingLevelUp();
    }

    /// <summary>
    /// Chuẩn bị danh sách vũ khí có thể nâng cấp và mở bảng Level Up.
    /// </summary>
    public void OpenPendingLevelUp(){
        upgradeableWeapons.Clear();

        if (activeWeapons.Count > 0){
            upgradeableWeapons.AddRange(activeWeapons);
        }
        if (inactiveWeapons.Count > 0){
            upgradeableWeapons.AddRange(inactiveWeapons);
        }
        for (int i = 0; i < UIController.Instance.levelUpButtons.Length; i++){
            if (upgradeableWeapons.ElementAtOrDefault(i) != null){
                UIController.Instance.levelUpButtons[i].ActivateButton(upgradeableWeapons[i]);
                UIController.Instance.levelUpButtons[i].gameObject.SetActive(true);
            } else {
                UIController.Instance.levelUpButtons[i].gameObject.SetActive(false);
            }
        }

        UIController.Instance.LevelUpPanelOpen();
    }

    /// <summary>
    /// Lưu vị trí, chỉ số và trạng thái toàn bộ vũ khí của người chơi.
    /// </summary>
    public void CaptureSaveData(RunSaveData data){
        if (data == null) return;

        EnsureWeaponCatalog();

        Vector3 pos = transform.position;
        data.playerPosX = pos.x;
        data.playerPosY = pos.y;
        data.playerHealth = playerHealth;
        data.playerMaxHealth = playerMaxHealth;
        data.moveSpeed = moveSpeed;
        data.experience = experience;
        data.currentLevel = currentLevel;
        data.lastDirX = lastMoveDirection.x;
        data.lastDirY = lastMoveDirection.y;
        data.immunityTimer = immunityTimer;

        data.weapons.Clear();
        for (int i = 0; i < weaponCatalog.Count; i++){
            Weapon w = weaponCatalog[i];
            if (w == null) continue;

            data.weapons.Add(new WeaponSaveData
            {
                weaponName = w.name,
                isActive = w.gameObject.activeSelf,
                weaponLevel = w.weaponLevel
            });
        }
    }

    /// <summary>
    /// Khôi phục vị trí, chỉ số, vũ khí và đồng bộ Camera từ tiến trình đã lưu.
    /// </summary>
    public void RestoreFromSave(RunSaveData save){
        if (save == null) return;

        hasRestoredFromSave = true;
        InitializePlayerLevels();
        EnsureWeaponCatalog();

        Vector3 newPos = new Vector3(save.playerPosX, save.playerPosY, transform.position.z);
        transform.position = newPos;
        if (rb != null){
            rb.position = new Vector2(newPos.x, newPos.y);
            rb.linearVelocity = Vector2.zero;
        }

        SnapCamerasToPosition(newPos);

        playerMaxHealth = Mathf.Max(1f, save.playerMaxHealth);
        playerHealth = Mathf.Clamp(save.playerHealth, 1f, playerMaxHealth);
        moveSpeed = Mathf.Max(0.1f, save.moveSpeed);
        currentLevel = Mathf.Clamp(save.currentLevel, 1, Mathf.Max(1, playerLevels.Count));
        experience = Mathf.Max(0, save.experience);

        lastMoveDirection = new Vector3(save.lastDirX, save.lastDirY, 0f);
        if (lastMoveDirection == Vector3.zero){
            lastMoveDirection = new Vector3(0, -1);
        }

        immunityTimer = Mathf.Max(0f, save.immunityTimer);
        isImmune = immunityTimer > 0f;

        inactiveWeapons.Clear();
        activeWeapons.Clear();
        maxLevelWeapons.Clear();
        upgradeableWeapons.Clear();

        for (int i = 0; i < weaponCatalog.Count; i++){
            Weapon weapon = weaponCatalog[i];
            if (weapon == null) continue;

            weapon.ApplyWeaponData();
            WeaponSaveData savedWeapon = FindSavedWeapon(save.weapons, weapon.name);

            if (savedWeapon != null && savedWeapon.isActive){
                int maxIdx = weapon.stats != null && weapon.stats.Count > 0 ? weapon.stats.Count - 1 : 0;
                weapon.weaponLevel = Mathf.Clamp(savedWeapon.weaponLevel, 0, maxIdx);
                weapon.gameObject.SetActive(true);

                if (weapon.weaponLevel >= maxIdx && maxIdx > 0){
                    maxLevelWeapons.Add(weapon);
                } else {
                    activeWeapons.Add(weapon);
                }
            } else {
                weapon.weaponLevel = 0;
                weapon.gameObject.SetActive(false);
                inactiveWeapons.Add(weapon);
            }
        }

        UIController.Instance.UpdateHealthSlider();
        UIController.Instance.UpdateExperienceSlider();
    }

    private static WeaponSaveData FindSavedWeapon(List<WeaponSaveData> savedList, string weaponName){
        if (savedList == null) return null;

        for (int i = 0; i < savedList.Count; i++){
            if (savedList[i] != null && string.Equals(savedList[i].weaponName, weaponName, System.StringComparison.OrdinalIgnoreCase)){
                return savedList[i];
            }
        }
        return null;
    }

    private void AddWeapon(int index){
        activeWeapons.Add(inactiveWeapons[index]);
        inactiveWeapons[index].gameObject.SetActive(true);
        inactiveWeapons.RemoveAt(index);
    }

    public void ActivateWeapon(Weapon weapon){
        weapon.gameObject.SetActive(true);
        activeWeapons.Add(weapon);
        inactiveWeapons.Remove(weapon);
    }

    /// <summary>
    /// Reset toàn bộ nâng cấp (máu, tốc độ, kinh nghiệm, level và tất cả vũ khí) khi bước sang màn mới.
    /// </summary>
    public void ResetForNewStage(){
        InitializePlayerLevels();
        EnsureWeaponCatalog();

        transform.position = initialSpawnPosition;
        if (rb != null){
            rb.position = new Vector2(initialSpawnPosition.x, initialSpawnPosition.y);
            rb.linearVelocity = Vector2.zero;
        }
        SnapCamerasToPosition(initialSpawnPosition);

        playerMaxHealth = baseMaxHealth;
        playerHealth = baseMaxHealth;
        moveSpeed = baseMoveSpeed;
        currentLevel = 1;
        experience = 0;
        immunityTimer = 0f;
        isImmune = false;
        playerMoveDirection = Vector3.zero;
        lastMoveDirection = new Vector3(0, -1);

        inactiveWeapons.Clear();
        activeWeapons.Clear();
        maxLevelWeapons.Clear();
        upgradeableWeapons.Clear();

        for (int i = 0; i < weaponCatalog.Count; i++){
            Weapon weapon = weaponCatalog[i];
            if (weapon == null) continue;

            weapon.ApplyWeaponData();
            weapon.ResetWeaponState();
            weapon.gameObject.SetActive(false);
            inactiveWeapons.Add(weapon);
        }

        if (inactiveWeapons.Count > 0){
            AddWeapon(Random.Range(0, inactiveWeapons.Count));
        }

        UIController.Instance.UpdateHealthSlider();
        UIController.Instance.UpdateExperienceSlider();
    }

    private void SnapCamerasToPosition(Vector3 targetPos){
        Camera mainCam = Camera.main;
        if (mainCam != null){
            mainCam.transform.position = new Vector3(targetPos.x, targetPos.y, mainCam.transform.position.z);
        }

        CinemachineCamera cmCam = FindFirstObjectByType<CinemachineCamera>();
        if (cmCam != null){
            Vector3 cmPos = new Vector3(targetPos.x, targetPos.y, cmCam.transform.position.z);
            cmCam.ForceCameraPosition(cmPos, cmCam.transform.rotation);
        }
    }

    public void IncreaseMaxHealth(int value){
        playerMaxHealth += value;
        playerHealth = playerMaxHealth;
        UIController.Instance.UpdateHealthSlider();

        UIController.Instance.LevelUpPanelClose();
        AudioController.Instance.PlaySound(AudioController.Instance.selectUpgrade);
    }

    public void IncreaseMovementSpeed(float multiplier){
        moveSpeed *= multiplier;

        UIController.Instance.LevelUpPanelClose();
        AudioController.Instance.PlaySound(AudioController.Instance.selectUpgrade);
    }
}
