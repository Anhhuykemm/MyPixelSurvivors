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

    [Header("Hurt Feedback")]
    [SerializeField] private float hurtFlashDuration = 0.22f;
    [SerializeField] private Color hurtFlashColor = new Color(1f, 0.24f, 0.24f, 1f);
    [SerializeField] private float hurtBlinkFrequency = 26f;
    [SerializeField] private float hurtCameraShakeIntensity = 0.14f;
    [SerializeField] private float hurtCameraShakeDuration = 0.16f;

    [Header("Dash Ability (Space)")]
    [SerializeField] private float dashSpeed = 11f;
    [SerializeField] private float dashDuration = 0.22f;
    [SerializeField] private float dashCooldown = 4f;
    [SerializeField] private float dustSpawnInterval = 0.03f;
    [SerializeField] private Color dashDustColor = new Color(0.92f, 0.88f, 0.80f, 0.88f);

    public List<int> playerLevels;

    public bool IsDashing => isDashing;
    public bool IsCutsceneLocked { get; private set; }
    public Vector3 InitialSpawnPosition => initialSpawnPosition;

    private readonly List<Weapon> weaponCatalog = new List<Weapon>();
    private bool hasRestoredFromSave;
    private float baseMaxHealth;
    private float baseMoveSpeed;
    private Vector3 initialSpawnPosition;
    private Collider2D bodyCollider;
    private SpriteRenderer bodySpriteRenderer;
    private bool isDashing;
    private float dashTimer;
    private float dashCooldownTimer;
    private float dustSpawnTimer;
    private Vector3 dashDirection = Vector3.down;
    private int baseColliderExcludeLayers;
    private int enemiesLayerMask;
    private float speedDebuffMultiplier = 1f;
    private float speedDebuffTimer;
    private float reverseControlsTimer;
    private Vector2 externalPullVelocity;
    private float externalPullTimer;
    private float burnFlashTimer;
    private float hurtFlashTimer;
    private float hurtBlinkTimer;
    private static Sprite cachedDustSprite;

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
        if (bodyCollider != null){
            baseColliderExcludeLayers = bodyCollider.excludeLayers;
        }
        int enemiesLayer = LayerMask.NameToLayer("Enemies");
        enemiesLayerMask = enemiesLayer >= 0 ? (1 << enemiesLayer) : 0;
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
        SyncAnimatorFacingDirection();
        playerHealth = playerMaxHealth;
        UIController.Instance.UpdateHealthSlider();
        UIController.Instance.UpdateExperienceSlider();
        SyncDashCooldownUI(0f);
        AddWeapon(Random.Range(0, inactiveWeapons.Count));
    }

    // Update is called once per frame
    void Update()
    {
        if (IsCutsceneLocked){
            if (animator != null){
                animator.SetBool("moving", false);
                animator.SetFloat("moveX", 0f);
                animator.SetFloat("moveY", -1f);
            }
            return;
        }

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputY = Input.GetAxisRaw("Vertical");
        if (MobileTouchControls.Instance != null){
            Vector2 touchDir = MobileTouchControls.Instance.MoveDirection;
            if (touchDir.sqrMagnitude > 0.01f){
                inputX = touchDir.x;
                inputY = touchDir.y;
            }
        }
        if (reverseControlsTimer > 0f){
            inputX = -inputX;
            inputY = -inputY;
        }
        playerMoveDirection = new Vector3(inputX, inputY).normalized;

        if (isDashing){
            animator.SetBool("moving", true);
            animator.SetFloat("moveX", dashDirection.x);
            animator.SetFloat("moveY", dashDirection.y);
        } else if (playerMoveDirection == Vector3.zero){
            animator.SetBool("moving", false);
            SyncAnimatorFacingDirection();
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

        bool canControlDash = Time.timeScale > 0f && (GameManager.Instance == null || (GameManager.Instance.gameActive && !GameManager.Instance.IsCountingDown));
        if (dashCooldownTimer > 0f && Time.timeScale > 0f && (GameManager.Instance == null || !GameManager.Instance.IsCountingDown)){
            dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.deltaTime);
            SyncDashCooldownUI(dashCooldownTimer);
        }

        bool dashTriggered = Input.GetKeyDown(KeyCode.Space) || (MobileTouchControls.Instance != null && MobileTouchControls.Instance.ConsumeDashPressed());
        if (canControlDash && dashTriggered && !isDashing && dashCooldownTimer <= 0f){
            StartDash();
        }

        if (isDashing && Time.timeScale > 0f){
            dashTimer -= Time.deltaTime;
            dustSpawnTimer -= Time.deltaTime;
            if (dustSpawnTimer <= 0f){
                dustSpawnTimer = dustSpawnInterval;
                SpawnDashDustPuff();
            }
            if (dashTimer <= 0f){
                EndDash();
            }
        }

        if (Time.timeScale > 0f){
            if (speedDebuffTimer > 0f){
                speedDebuffTimer = Mathf.Max(0f, speedDebuffTimer - Time.deltaTime);
                if (speedDebuffTimer <= 0f){
                    speedDebuffMultiplier = 1f;
                    UIController.Instance?.UpdateSlowDebuffIndicator(false);
                }
            }
            if (reverseControlsTimer > 0f){
                reverseControlsTimer = Mathf.Max(0f, reverseControlsTimer - Time.deltaTime);
                if (reverseControlsTimer <= 0f){
                    UIController.Instance?.UpdateReverseDebuffIndicator(false);
                }
            }
            if (externalPullTimer > 0f){
                externalPullTimer = Mathf.Max(0f, externalPullTimer - Time.deltaTime);
                if (externalPullTimer <= 0f){
                    externalPullVelocity = Vector2.zero;
                }
            }
            if (burnFlashTimer > 0f){
                burnFlashTimer = Mathf.Max(0f, burnFlashTimer - Time.deltaTime);
            }
            if (hurtFlashTimer > 0f){
                hurtFlashTimer = Mathf.Max(0f, hurtFlashTimer - Time.deltaTime);
            }
            if (hurtBlinkTimer > 0f){
                hurtBlinkTimer = Mathf.Max(0f, hurtBlinkTimer - Time.deltaTime);
            }
            RefreshPlayerTint();
        }
    }

    void FixedUpdate(){
        if (IsCutsceneLocked){
            if (rb != null && rb.simulated){
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }
        if (isDashing){
            rb.linearVelocity = new Vector2(dashDirection.x * dashSpeed, dashDirection.y * dashSpeed);
            return;
        }
        float effectiveSpeed = moveSpeed * speedDebuffMultiplier;
        Vector2 pullVel = externalPullTimer > 0f ? externalPullVelocity : Vector2.zero;
        rb.linearVelocity = new Vector2(playerMoveDirection.x * effectiveSpeed, playerMoveDirection.y * effectiveSpeed) + pullVel;
    }

    private void StartDash(){
        dashDirection = playerMoveDirection.sqrMagnitude > 0.01f
            ? playerMoveDirection.normalized
            : (lastMoveDirection.sqrMagnitude > 0.01f ? lastMoveDirection.normalized : Vector3.down);
        lastMoveDirection = dashDirection;

        isDashing = true;
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
        dustSpawnTimer = 0f;

        if (bodyCollider != null && enemiesLayerMask != 0){
            bodyCollider.excludeLayers = baseColliderExcludeLayers | enemiesLayerMask;
        }
        if (bodySpriteRenderer != null){
            bodySpriteRenderer.color = new Color(0.85f, 0.96f, 1f, 0.8f);
        }

        SpawnDashDustPuff();
        SpawnDashDustPuff();
        SyncDashCooldownUI(dashCooldownTimer);
    }

    private void SyncDashCooldownUI(float remaining){
        if (UIController.Instance != null){
            UIController.Instance.UpdateDashCooldown(remaining, dashCooldown);
        }
        MobileTouchControls.Instance?.UpdateDashFill(remaining, dashCooldown);
    }

    private void EndDash(){
        isDashing = false;
        dashTimer = 0f;
        if (bodyCollider != null){
            bodyCollider.excludeLayers = baseColliderExcludeLayers;
        }
        RefreshPlayerTint();
    }

    private void RefreshPlayerTint(){
        if (bodySpriteRenderer == null) return;
        if (isDashing){
            bodySpriteRenderer.color = new Color(0.85f, 0.96f, 1f, 0.8f);
        } else if (hurtFlashTimer > 0f){
            float duration = Mathf.Max(0.05f, hurtFlashDuration);
            float flashWave = 0.5f + 0.5f * Mathf.Sin((duration - hurtFlashTimer) * hurtBlinkFrequency * Mathf.PI);
            bodySpriteRenderer.color = Color.Lerp(Color.white, hurtFlashColor, 0.55f + 0.45f * flashWave);
        } else if (burnFlashTimer > 0f){
            bodySpriteRenderer.color = new Color(1f, 0.45f, 0.25f, 1f);
        } else if (hurtBlinkTimer > 0f){
            float alpha = Mathf.Sin(hurtBlinkTimer * hurtBlinkFrequency) >= 0f ? 1f : 0.35f;
            bodySpriteRenderer.color = new Color(1f, 0.68f, 0.68f, alpha);
        } else if (reverseControlsTimer > 0f){
            bodySpriteRenderer.color = new Color(0.88f, 0.56f, 1f, 1f);
        } else if (speedDebuffTimer > 0f){
            bodySpriteRenderer.color = new Color(0.68f, 0.82f, 1f, 1f);
        } else {
            bodySpriteRenderer.color = Color.white;
        }
    }

    public void ApplyReverseControls(float duration){
        reverseControlsTimer = Mathf.Max(reverseControlsTimer, duration);
        UIController.Instance?.UpdateReverseDebuffIndicator(reverseControlsTimer > 0f);
        RefreshPlayerTint();
    }

    public void ApplyPullVelocity(Vector2 pullVelocity, float holdDuration = 0.1f){
        if (IsCutsceneLocked || isDashing) return;
        externalPullVelocity = pullVelocity;
        externalPullTimer = Mathf.Max(externalPullTimer, holdDuration);
    }

    public void ApplySpeedDebuff(float multiplier, float duration){
        speedDebuffMultiplier = Mathf.Clamp(multiplier, 0.2f, 1f);
        speedDebuffTimer = Mathf.Max(speedDebuffTimer, duration);
        UIController.Instance?.UpdateSlowDebuffIndicator(speedDebuffTimer > 0f);
        RefreshPlayerTint();
    }

    public void ClearStatusDebuffs(){
        speedDebuffMultiplier = 1f;
        speedDebuffTimer = 0f;
        reverseControlsTimer = 0f;
        externalPullTimer = 0f;
        externalPullVelocity = Vector2.zero;
        burnFlashTimer = 0f;
        hurtFlashTimer = 0f;
        hurtBlinkTimer = 0f;
        UIController.Instance?.UpdateSlowDebuffIndicator(false);
        UIController.Instance?.UpdateReverseDebuffIndicator(false);
        RefreshPlayerTint();
    }

    public void TakeBurnDamage(float burnDamage){
        if (IsCutsceneLocked || isDashing || !gameObject.activeSelf || (GameManager.Instance != null && GameManager.Instance.IsCountingDown)){
            return;
        }

        ApplyHealthDamage(burnDamage, true);
    }

    private void OnDisable(){
        if (isDashing){
            EndDash();
        }
        ClearStatusDebuffs();
    }

    private void SpawnDashDustPuff(){
        EnsureDustSprite();
        GameObject puffObj = new GameObject("DashDustPuff");
        Vector3 jitter = new Vector3(Random.Range(-0.16f, 0.16f), Random.Range(-0.08f, 0.12f), 0f);
        puffObj.transform.position = transform.position + jitter;

        SpriteRenderer sr = puffObj.AddComponent<SpriteRenderer>();
        sr.sprite = cachedDustSprite;
        sr.color = dashDustColor;
        if (bodySpriteRenderer != null){
            sr.sortingLayerID = bodySpriteRenderer.sortingLayerID;
            sr.sortingOrder = bodySpriteRenderer.sortingOrder - 1;
        }

        Vector2 drift = (Vector2)(-dashDirection * Random.Range(0.45f, 0.9f)) + new Vector2(Random.Range(-0.28f, 0.28f), Random.Range(0.12f, 0.45f));
        DashDustPuff puff = puffObj.AddComponent<DashDustPuff>();
        puff.Initialize(sr, dashDustColor, drift, Random.Range(0.38f, 0.54f), Random.Range(0.28f, 0.42f));
    }

    private static void EnsureDustSprite(){
        if (cachedDustSprite != null) return;

        const int size = 16;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Point
        };

        Color clear = new Color(0f, 0f, 0f, 0f);
        Color shadow = new Color(0.84f, 0.80f, 0.72f, 0.9f);
        Color mid = new Color(0.95f, 0.92f, 0.86f, 0.95f);
        Color bright = new Color(1f, 0.99f, 0.96f, 1f);

        Vector2 center = new Vector2(7.5f, 7.2f);
        for (int y = 0; y < size; y++){
            for (int x = 0; x < size; x++){
                float dx = (x - center.x) / 6.2f;
                float dy = (y - center.y) / 4.8f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                float dL = Vector2.Distance(new Vector2(x, y), new Vector2(4.5f, 7f)) / 4.2f;
                float dR = Vector2.Distance(new Vector2(x, y), new Vector2(10.5f, 6.8f)) / 4.2f;
                float dT = Vector2.Distance(new Vector2(x, y), new Vector2(7.5f, 9.5f)) / 4.2f;
                float minD = Mathf.Min(dist, Mathf.Min(dL, Mathf.Min(dR, dT)));

                if (minD > 1f){
                    tex.SetPixel(x, y, clear);
                } else if (y <= 5){
                    tex.SetPixel(x, y, shadow);
                } else if (y >= 9 && minD < 0.75f){
                    tex.SetPixel(x, y, bright);
                } else {
                    tex.SetPixel(x, y, mid);
                }
            }
        }
        tex.Apply();
        cachedDustSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private class DashDustPuff : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Color baseColor;
        private Vector2 velocity;
        private float startScale;
        private float duration;
        private float elapsed;

        public void Initialize(SpriteRenderer renderer, Color color, Vector2 initialVelocity, float scale, float life)
        {
            sr = renderer;
            baseColor = color;
            velocity = initialVelocity;
            startScale = scale;
            duration = Mathf.Max(0.08f, life);
            transform.localScale = new Vector3(startScale, startScale, 1f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            transform.position += (Vector3)(velocity * Time.deltaTime);
            velocity = Vector2.Lerp(velocity, Vector2.zero, Time.deltaTime * 4f);

            float scale = t < 0.35f
                ? Mathf.Lerp(startScale, startScale * 1.28f, t / 0.35f)
                : Mathf.Lerp(startScale * 1.28f, startScale * 0.45f, (t - 0.35f) / 0.65f);
            transform.localScale = new Vector3(scale, scale, 1f);

            if (sr != null)
            {
                Color c = baseColor;
                c.a *= 1f - (t * t);
                sr.color = c;
            }

            if (t >= 1f)
            {
                Destroy(gameObject);
            }
        }
    }

    public void TakeDamage(float damage){
        if (IsCutsceneLocked || isDashing || !gameObject.activeSelf || (GameManager.Instance != null && GameManager.Instance.IsCountingDown)){
            return;
        }
        if (!isImmune){
            isImmune = true;
            immunityTimer = immunityDuration;
            ApplyHealthDamage(damage, false);
        }
    }

    private void ApplyHealthDamage(float damage, bool isBurn){
        if (damage <= 0f) return;

        int actualDamage = Mathf.Max(1, Mathf.RoundToInt(damage));
        int currentIntHp = playerHealth > 0f ? Mathf.Max(1, Mathf.RoundToInt(playerHealth)) : 0;
        playerHealth = Mathf.Max(0, currentIntHp - actualDamage);

        if (isBurn){
            burnFlashTimer = 0.16f;
            AudioController.Instance?.PlayPlayerHurt(0.45f, 0.42f);
        } else {
            float flashDuration = Mathf.Max(0.05f, hurtFlashDuration);
            hurtFlashTimer = flashDuration;
            hurtBlinkTimer = Mathf.Max(flashDuration, immunityTimer);
            GameManager.Instance?.TriggerScreenShake(hurtCameraShakeIntensity, hurtCameraShakeDuration);
            AudioController.Instance?.PlayPlayerHurt(1f, 0.12f);
        }

        RefreshPlayerTint();
        UIController.Instance?.UpdateHealthSlider();
        UIController.Instance?.TriggerPlayerHurtFeedback(!isBurn);

        Vector3 popupOffset = new Vector3(Random.Range(-0.18f, 0.18f), 0.45f, 0f);
        DamageNumberController.Instance?.CreatePlayerDamageNumber(actualDamage, BodyCenter + popupOffset, isBurn);

        if (playerHealth <= 0f){
            gameObject.SetActive(false);
            GameManager.Instance?.GameOver();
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
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (IsCutsceneLocked
            || (GameManager.Instance != null && GameManager.Instance.IsTransitioningStage)
            || (spawner != null && spawner.StageCleared)){
            return;
        }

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

        playerMaxHealth = Mathf.Max(1, Mathf.RoundToInt(save.playerMaxHealth));
        playerHealth = Mathf.Clamp(Mathf.RoundToInt(save.playerHealth), 1, Mathf.RoundToInt(playerMaxHealth));
        moveSpeed = Mathf.Max(0.1f, save.moveSpeed);
        currentLevel = Mathf.Clamp(save.currentLevel, 1, Mathf.Max(1, playerLevels.Count));
        experience = Mathf.Max(0, save.experience);

        lastMoveDirection = new Vector3(save.lastDirX, save.lastDirY, 0f);
        if (lastMoveDirection == Vector3.zero){
            lastMoveDirection = new Vector3(0, -1);
        }
        SyncAnimatorFacingDirection();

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

        EndDash();
        ClearStatusDebuffs();
        dashCooldownTimer = 0f;
        UIController.Instance.UpdateHealthSlider();
        UIController.Instance.UpdateExperienceSlider();
        SyncDashCooldownUI(0f);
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
        Weapon chosen = inactiveWeapons[index];
        activeWeapons.Add(chosen);
        chosen.gameObject.SetActive(!IsCutsceneLocked);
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
        EndDash();
        ClearStatusDebuffs();
        dashCooldownTimer = 0f;
        playerMoveDirection = Vector3.zero;
        lastMoveDirection = new Vector3(0, -1);
        SyncAnimatorFacingDirection();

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
        SyncDashCooldownUI(0f);
    }

    public void BeginStageTransitionCutscene(){
        IsCutsceneLocked = true;
        if (isDashing){
            EndDash();
        }
        ClearStatusDebuffs();
        playerMoveDirection = Vector3.zero;
        if (rb != null){
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        if (bodyCollider != null){
            bodyCollider.enabled = false;
        }
        SetActiveWeaponsCutsceneHidden(true);
        if (animator != null){
            animator.SetBool("moving", false);
            animator.SetFloat("moveX", 0f);
            animator.SetFloat("moveY", -1f);
        }
    }

    public void PrepareSkyDescent(Vector3 groundPos, float startOffsetY){
        transform.position = groundPos + new Vector3(0f, startOffsetY, 0f);
        if (rb != null){
            rb.position = new Vector2(transform.position.x, transform.position.y);
            rb.linearVelocity = Vector2.zero;
        }
        if (IsCutsceneLocked){
            SetActiveWeaponsCutsceneHidden(true);
        }
    }

    public void SetCutsceneWorldPosition(Vector3 worldPos){
        transform.position = worldPos;
    }

    public void SetCutsceneVisualAlpha(float alpha, Color tint){
        if (bodySpriteRenderer == null) return;
        Color c = tint;
        c.a = Mathf.Clamp01(alpha);
        bodySpriteRenderer.color = c;
    }

    public void GetCutsceneVisualSnapshot(out Sprite sprite, out bool flipX, out Vector3 worldScale, out int sortingLayerId, out int sortingOrder){
        sprite = bodySpriteRenderer != null ? bodySpriteRenderer.sprite : null;
        flipX = bodySpriteRenderer != null && bodySpriteRenderer.flipX;
        worldScale = transform.lossyScale;
        sortingLayerId = bodySpriteRenderer != null ? bodySpriteRenderer.sortingLayerID : 0;
        sortingOrder = bodySpriteRenderer != null ? bodySpriteRenderer.sortingOrder : 5;
    }

    public void EndStageTransitionCutscene(float graceImmunitySeconds){
        IsCutsceneLocked = false;
        if (bodyCollider != null){
            bodyCollider.enabled = true;
        }
        if (rb != null){
            rb.position = new Vector2(transform.position.x, transform.position.y);
            rb.linearVelocity = Vector2.zero;
            rb.simulated = true;
        }
        SetActiveWeaponsCutsceneHidden(false);
        ClearStatusDebuffs();
        if (graceImmunitySeconds > 0f){
            isImmune = true;
            immunityTimer = Mathf.Max(immunityTimer, graceImmunitySeconds);
        }
    }

    private void SetActiveWeaponsCutsceneHidden(bool hidden){
        SetWeaponListObjectsActive(activeWeapons, !hidden);
        SetWeaponListObjectsActive(maxLevelWeapons, !hidden);
    }

    private static void SetWeaponListObjectsActive(List<Weapon> list, bool active){
        if (list == null) return;
        for (int i = 0; i < list.Count; i++){
            if (list[i] != null && list[i].gameObject.activeSelf != active){
                list[i].gameObject.SetActive(active);
            }
        }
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

    private void SyncAnimatorFacingDirection(){
        if (animator == null) return;
        Vector3 dir = lastMoveDirection.sqrMagnitude > 0.01f ? lastMoveDirection : Vector3.down;
        animator.SetFloat("moveX", dir.x);
        animator.SetFloat("moveY", dir.y);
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
