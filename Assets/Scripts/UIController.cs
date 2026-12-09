using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController Instance;
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Slider playerExperienceSlider;
    [SerializeField] private TMP_Text experienceText;
    public GameObject gameOverPanel;
    public GameObject pausePanel;
    public GameObject levelUpPanel;
    [SerializeField] private TMP_Text timerText;

    [Header("Continue Countdown UI")]
    [SerializeField] private GameObject continueCountdownPanel;
    [SerializeField] private TMP_Text continueCountdownText;

    [Header("Stage Progression UI")]
    [SerializeField] private TMP_Text stageText;
    [SerializeField] private GameObject stageClearPanel;
    [SerializeField] private TMP_Text stageClearTitleText;
    [SerializeField] private TMP_Text stageClearInfoText;
    [SerializeField] private TMP_Text stageClearPrimaryButtonText;

    [Header("Boss Encounter UI")]
    [SerializeField] private UnityEngine.UI.Image bossRedOverlay;
    [SerializeField] private GameObject bossWarningPanel;
    [SerializeField] private TMP_Text bossWarningText;
    [SerializeField] private float bossWarningDuration = 5f;
    [SerializeField] private float bossPulseMinAlpha = 0.03f;
    [SerializeField] private float bossPulseMaxAlpha = 0.10f;
    [SerializeField] private float bossPulseSpeed = 2.8f;
    [SerializeField] private Color bossOverlayColor = new Color(0.92f, 0.18f, 0.18f, 1f);

    [Header("Boss Blindness UI")]
    [SerializeField] private UnityEngine.UI.Image bossBlindOverlay;
    [SerializeField] private TMP_Text bossBlindText;
    [SerializeField] private Color bossBlindColor = new Color(0f, 0f, 0f, 1f);

    [Header("Player Hurt UI")]
    [SerializeField] private Color playerHurtColor = new Color(0.92f, 0.08f, 0.12f, 1f);
    [SerializeField] private float playerHurtFlashDuration = 0.34f;
    [SerializeField] private float playerHurtMaxAlpha = 0.62f;

    [Header("Dash Cooldown UI")]
    [SerializeField] private RectTransform dashCooldownFill;
    [SerializeField] private UnityEngine.UI.Image dashCooldownFillImage;
    [SerializeField] private TMP_Text dashCooldownText;
    [SerializeField] private Color dashReadyColor = new Color(0.24f, 0.78f, 0.96f, 0.9f);
    [SerializeField] private Color dashRechargingColor = new Color(0.95f, 0.55f, 0.18f, 0.85f);
    [SerializeField] private TMP_Text playerSlowText;

    public LevelUpButton[] levelUpButtons;

    private bool bossCombatActive;
    private float bossEncounterElapsed;
    private float bossWarningRemaining;
    private float bossBlindRemaining;
    private float bossBlindTotalDuration = 2.6f;
    private Sprite cachedBlindVignetteSprite;
    private bool warningBaseColorsCached;
    private UnityEngine.UI.Image bossWarningBackground;
    private Color bossWarningBgBaseColor = new Color(0.45f, 0.05f, 0.05f, 0.84f);
    private Color bossWarningTextBaseColor = new Color(1f, 0.85f, 0.35f, 1f);
    private Color bossBlindTextBaseColor = new Color(0.85f, 0.68f, 1f, 1f);
    private bool slowDebuffActive;
    private bool reverseDebuffActive;
    private UnityEngine.UI.Image playerHurtOverlay;
    private Sprite cachedHurtVignetteSprite;
    private float playerHurtRemaining;
    private float playerHurtCurrentDuration = 0.34f;
    private float playerHurtCurrentMaxAlpha = 0.62f;
    private UnityEngine.UI.Image healthFillImage;
    private Color baseHealthFillColor = Color.white;
    private Color baseHealthTextColor = Color.white;
    private Vector3 baseHealthSliderScale = Vector3.one;
    private bool healthVisualsCached;

    void Awake(){
        if (Instance != null && Instance != this){
            Destroy(this);
        } else {
            Instance = this;
        }
        CacheWarningBaseColors();
        CacheHealthFeedbackVisuals();
        EnsurePauseMenuVisuals();
        EnsureGameOverVisuals();
    }

    private static T EnsureVisualsController<T>(GameObject target) where T : MonoBehaviour{
        if (target == null) return null;
        T visuals = target.GetComponent<T>();
        if (visuals == null){
            visuals = target.AddComponent<T>();
        }
        return visuals;
    }

    private void EnsurePauseMenuVisuals(){
        EnsureVisualsController<PauseMenuVisualsController>(pausePanel)?.Initialize();
    }

    private GameOverVisualsController EnsureGameOverVisuals(){
        GameOverVisualsController visuals = EnsureVisualsController<GameOverVisualsController>(gameOverPanel);
        visuals?.Initialize();
        return visuals;
    }

    /// <summary>
    /// Hiển thị màn hình Game Over mới kèm thống kê trận đấu.
    /// </summary>
    public void ShowGameOverScreen(bool isNewRecord = false, float bestTime = 0f){
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (stageClearPanel != null) stageClearPanel.SetActive(false);
        if (continueCountdownPanel != null) continueCountdownPanel.SetActive(false);
        Time.timeScale = 1f;

        if (gameOverPanel != null){
            GameOverVisualsController visuals = EnsureGameOverVisuals();
            visuals?.SetSummaryData(isNewRecord, bestTime);
            gameOverPanel.SetActive(true);
        }
    }

    public void UpdateHealthSlider(){
        int maxHp = Mathf.Max(1, Mathf.RoundToInt(PlayerController.Instance.playerMaxHealth));
        int currentHp = PlayerController.Instance.playerHealth > 0f
            ? Mathf.Clamp(Mathf.CeilToInt(PlayerController.Instance.playerHealth), 1, maxHp)
            : 0;
        playerHealthSlider.maxValue = maxHp;
        playerHealthSlider.value = currentHp;
        healthText.text = $"{currentHp} / {maxHp}";
    }

    public void UpdateExperienceSlider(){
        playerExperienceSlider.maxValue = PlayerController.Instance.playerLevels[PlayerController.Instance.currentLevel - 1];
        playerExperienceSlider.value = PlayerController.Instance.experience;
        experienceText.text = playerExperienceSlider.value + " / " + playerExperienceSlider.maxValue;
    }

    public void UpdateTimer(float timer){
        float min = Mathf.FloorToInt(timer / 60f);
        float sec = Mathf.FloorToInt(timer % 60f);

        timerText.text = min + ":" + sec.ToString("00");
    }

    public void UpdateDashCooldown(float remaining, float total){
        float progress = total > 0f ? Mathf.Clamp01(1f - (remaining / total)) : 1f;
        bool isReady = remaining <= 0.01f;

        if (dashCooldownFill != null){
            dashCooldownFill.localScale = new Vector3(progress, 1f, 1f);
        }
        if (dashCooldownFillImage != null){
            dashCooldownFillImage.color = isReady ? dashReadyColor : dashRechargingColor;
        }
        if (dashCooldownText != null){
            dashCooldownText.text = isReady ? "SPACE: DASH" : $"DASH: {remaining:0.0}s";
        }
    }

    public void UpdateSlowDebuffIndicator(bool active){
        slowDebuffActive = active;
        RefreshPlayerStatusIndicator();
    }

    public void UpdateReverseDebuffIndicator(bool active){
        reverseDebuffActive = active;
        RefreshPlayerStatusIndicator();
    }

    private void RefreshPlayerStatusIndicator(){
        if (playerSlowText == null) return;

        bool anyActive = slowDebuffActive || reverseDebuffActive;
        playerSlowText.gameObject.SetActive(anyActive);
        if (!anyActive) return;

        if (slowDebuffActive && reverseDebuffActive){
            playerSlowText.text = "SLOWED & REVERSED!";
            playerSlowText.color = new Color(0.88f, 0.48f, 1f, 1f);
        } else if (reverseDebuffActive){
            playerSlowText.text = "REVERSED!";
            playerSlowText.color = new Color(0.84f, 0.42f, 1f, 1f);
        } else {
            playerSlowText.text = "SLOWED!";
            playerSlowText.color = new Color(0.55f, 0.88f, 1f, 1f);
        }
    }

    public void LevelUpPanelOpen(){
        levelUpPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void LevelUpPanelClose(){
        levelUpPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    /// <summary>
    /// Hiển thị màn hình đếm ngược chuẩn bị khi tiếp tục trận đấu.
    /// </summary>
    public void ShowContinueCountdown(int secondsRemaining){
        if (continueCountdownPanel != null && !continueCountdownPanel.activeSelf){
            continueCountdownPanel.SetActive(true);
        }
        if (continueCountdownText != null){
            continueCountdownText.text = $"GET READY\n{secondsRemaining}";
        }
    }

    /// <summary>
    /// Ẩn màn hình đếm ngược chuẩn bị.
    /// </summary>
    public void HideContinueCountdown(){
        if (continueCountdownPanel != null){
            continueCountdownPanel.SetActive(false);
        }
    }

    /// <summary>
    /// Cập nhật tên màn hiện tại trên HUD.
    /// </summary>
    public void UpdateStageLabel(int stageIndex, int totalStages, string stageName){
        if (stageText != null){
            stageText.text = $"Stage {stageIndex + 1}/{totalStages} - {stageName}";
        }
    }

    /// <summary>
    /// Hiện bảng Stage Clear khi hạ xong Boss màn hiện tại (còn màn tiếp theo).
    /// </summary>
    public void ShowStageClearPanel(int clearedStageIndex, int totalStages, string nextStageName, float survivalTime){
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (stageClearPanel != null) stageClearPanel.SetActive(true);

        if (stageClearTitleText != null){
            stageClearTitleText.text = $"STAGE {clearedStageIndex + 1} CLEAR!";
        }
        if (stageClearInfoText != null){
            stageClearInfoText.text = $"Next: Stage {clearedStageIndex + 2}/{totalStages} - {nextStageName}\nAll upgrades reset on next stage\nTime: {LeaderboardManager.FormatTime(survivalTime)}";
        }
        if (stageClearPrimaryButtonText != null){
            stageClearPrimaryButtonText.text = "Next Stage";
        }
    }

    /// <summary>
    /// Hiện bảng Victory khi người chơi vượt qua toàn bộ các màn.
    /// </summary>
    public void ShowVictoryPanel(int totalStages, GameDifficulty difficulty, float totalTime){
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (stageClearPanel != null) stageClearPanel.SetActive(true);

        if (stageClearTitleText != null){
            stageClearTitleText.text = "VICTORY!";
        }
        if (stageClearInfoText != null){
            stageClearInfoText.text = $"All {totalStages} Stages Cleared!\nDifficulty: {difficulty}\nTotal Time: {LeaderboardManager.FormatTime(totalTime)}";
        }
        if (stageClearPrimaryButtonText != null){
            stageClearPrimaryButtonText.text = "Play Again";
        }
    }

    /// <summary>
    /// Ẩn bảng Stage Clear / Victory.
    /// </summary>
    public void HideStageClearPanel(){
        if (stageClearPanel != null){
            stageClearPanel.SetActive(false);
        }
    }

    public void TriggerBossEncounterVisuals(bool showWarning, string warningBanner = null){
        CacheWarningBaseColors();
        if (!bossCombatActive){
            bossCombatActive = true;
            bossEncounterElapsed = 0f;
        }

        if (showWarning && bossWarningPanel != null){
            bossWarningRemaining = bossWarningDuration;
            if (bossWarningText != null){
                bossWarningText.text = string.IsNullOrEmpty(warningBanner) ? "WARNING!\nBOSS INCOMING" : warningBanner;
            }
            ApplyWarningAlpha(0f);
            bossWarningPanel.SetActive(Time.timeScale > 0f);
        }
    }

    public void TriggerPlayerBlindness(float duration){
        CacheWarningBaseColors();
        EnsureBlindVignetteSprite();
        bossBlindTotalDuration = Mathf.Max(0.5f, duration);
        bossBlindRemaining = bossBlindTotalDuration;

        if (bossBlindOverlay != null){
            if (bossBlindOverlay.sprite == null && cachedBlindVignetteSprite != null){
                bossBlindOverlay.sprite = cachedBlindVignetteSprite;
                bossBlindOverlay.type = UnityEngine.UI.Image.Type.Simple;
                bossBlindOverlay.preserveAspect = false;
            }
            bossBlindOverlay.color = new Color(bossBlindColor.r, bossBlindColor.g, bossBlindColor.b, 0f);
            bossBlindOverlay.gameObject.SetActive(Time.timeScale > 0f);
        }
        if (bossBlindText != null){
            bossBlindText.text = "BLINDED!";
            Color c = bossBlindTextBaseColor;
            c.a = 0f;
            bossBlindText.color = c;
            bossBlindText.gameObject.SetActive(Time.timeScale > 0f);
        }
    }

    public void ResetBossVisuals(){
        bossCombatActive = false;
        bossEncounterElapsed = 0f;
        bossWarningRemaining = 0f;
        bossBlindRemaining = 0f;
        if (bossRedOverlay != null){
            bossRedOverlay.gameObject.SetActive(false);
        }
        if (bossWarningPanel != null){
            bossWarningPanel.SetActive(false);
        }
        if (bossBlindOverlay != null){
            bossBlindOverlay.gameObject.SetActive(false);
        }
        if (bossBlindText != null){
            bossBlindText.gameObject.SetActive(false);
        }
        if (playerSlowText != null){
            playerSlowText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Kích hoạt hiệu ứng chớp đỏ viền màn hình và thanh máu khi người chơi trúng đòn.
    /// </summary>
    public void TriggerPlayerHurtFeedback(bool heavyHit = true){
        CacheHealthFeedbackVisuals();
        EnsurePlayerHurtOverlay();

        playerHurtCurrentDuration = heavyHit ? Mathf.Max(0.15f, playerHurtFlashDuration) : Mathf.Max(0.12f, playerHurtFlashDuration * 0.65f);
        playerHurtCurrentMaxAlpha = heavyHit ? playerHurtMaxAlpha : playerHurtMaxAlpha * 0.5f;
        playerHurtRemaining = playerHurtCurrentDuration;

        if (Time.timeScale > 0f){
            ApplyPlayerHurtVisuals(1f);
        }
    }

    public void ResetPlayerHurtVisuals(){
        playerHurtRemaining = 0f;
        if (playerHurtOverlay != null){
            playerHurtOverlay.gameObject.SetActive(false);
        }
        RestoreHealthBarVisuals();
    }

    private void CacheHealthFeedbackVisuals(){
        if (healthVisualsCached) return;
        if (playerHealthSlider != null){
            baseHealthSliderScale = playerHealthSlider.transform.localScale;
            if (playerHealthSlider.fillRect != null){
                healthFillImage = playerHealthSlider.fillRect.GetComponent<UnityEngine.UI.Image>();
                if (healthFillImage != null){
                    baseHealthFillColor = healthFillImage.color;
                }
            }
        }
        if (healthText != null){
            baseHealthTextColor = healthText.color;
        }
        healthVisualsCached = true;
    }

    private void EnsurePlayerHurtOverlay(){
        if (playerHurtOverlay != null) return;

        Transform targetParent = bossRedOverlay != null ? bossRedOverlay.transform.parent : null;
        if (targetParent == null && playerHealthSlider != null){
            Canvas canvas = playerHealthSlider.GetComponentInParent<Canvas>();
            if (canvas != null){
                targetParent = canvas.transform;
            }
        }
        if (targetParent == null) return;

        if (cachedHurtVignetteSprite == null){
            cachedHurtVignetteSprite = CreateVignetteSprite(0.42f, 1.0f, 0f, 1f, 0.55f);
        }

        GameObject overlayObj = new GameObject("PlayerHurtOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
        overlayObj.transform.SetParent(targetParent, false);
        if (bossRedOverlay != null){
            overlayObj.transform.SetSiblingIndex(bossRedOverlay.transform.GetSiblingIndex() + 1);
        } else {
            overlayObj.transform.SetSiblingIndex(0);
        }

        RectTransform rt = overlayObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        playerHurtOverlay = overlayObj.GetComponent<UnityEngine.UI.Image>();
        playerHurtOverlay.sprite = cachedHurtVignetteSprite;
        playerHurtOverlay.type = UnityEngine.UI.Image.Type.Simple;
        playerHurtOverlay.preserveAspect = false;
        playerHurtOverlay.raycastTarget = false;
        playerHurtOverlay.color = new Color(playerHurtColor.r, playerHurtColor.g, playerHurtColor.b, 0f);
        overlayObj.SetActive(false);
    }

    private void ApplyPlayerHurtVisuals(float intensity){
        float clamped = Mathf.Clamp01(intensity);
        if (playerHurtOverlay != null){
            if (!playerHurtOverlay.gameObject.activeSelf){
                playerHurtOverlay.gameObject.SetActive(true);
            }
            playerHurtOverlay.color = new Color(playerHurtColor.r, playerHurtColor.g, playerHurtColor.b, playerHurtCurrentMaxAlpha * clamped);
        }
        if (healthVisualsCached){
            if (healthFillImage != null){
                healthFillImage.color = Color.Lerp(baseHealthFillColor, new Color(1f, 0.25f, 0.25f, 1f), clamped);
            }
            if (healthText != null){
                healthText.color = Color.Lerp(baseHealthTextColor, new Color(1f, 0.35f, 0.35f, 1f), clamped);
            }
            if (playerHealthSlider != null){
                playerHealthSlider.transform.localScale = baseHealthSliderScale * (1f + 0.08f * clamped);
            }
        }
    }

    private void RestoreHealthBarVisuals(){
        if (!healthVisualsCached) return;
        if (healthFillImage != null){
            healthFillImage.color = baseHealthFillColor;
        }
        if (healthText != null){
            healthText.color = baseHealthTextColor;
        }
        if (playerHealthSlider != null){
            playerHealthSlider.transform.localScale = baseHealthSliderScale;
        }
    }

    private void EnsureBlindVignetteSprite(){
        if (cachedBlindVignetteSprite != null) return;
        cachedBlindVignetteSprite = CreateVignetteSprite(0.04f, 0.14f, 0.68f, 1f, 0f);
    }

    private static Sprite CreateVignetteSprite(float innerStop, float outerStop, float innerAlpha, float outerAlpha, float boxBlend){
        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float maxRadius = size * 0.5f;

        for (int y = 0; y < size; y++){
            for (int x = 0; x < size; x++){
                float dx = Mathf.Abs(x - center.x) / maxRadius;
                float dy = Mathf.Abs(y - center.y) / maxRadius;
                float radialDist = Mathf.Sqrt(dx * dx + dy * dy);
                float boxDist = Mathf.Max(dx, dy);
                float dist = Mathf.Lerp(radialDist, boxDist, boxBlend);
                float t = Mathf.SmoothStep(innerStop, outerStop, dist);
                float alpha = Mathf.Lerp(innerAlpha, outerAlpha, t);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void CacheWarningBaseColors(){
        if (warningBaseColorsCached) return;
        if (bossWarningPanel != null){
            bossWarningBackground = bossWarningPanel.GetComponent<UnityEngine.UI.Image>();
            if (bossWarningBackground != null){
                bossWarningBgBaseColor = bossWarningBackground.color;
            }
        }
        if (bossWarningText != null){
            bossWarningTextBaseColor = bossWarningText.color;
        }
        if (bossBlindText != null){
            bossBlindTextBaseColor = bossBlindText.color;
        }
        warningBaseColorsCached = true;
    }

    private void ApplyWarningAlpha(float alphaMultiplier){
        float clamped = Mathf.Clamp01(alphaMultiplier);
        if (bossWarningBackground != null){
            Color c = bossWarningBgBaseColor;
            c.a *= clamped;
            bossWarningBackground.color = c;
        }
        if (bossWarningText != null){
            Color c = bossWarningTextBaseColor;
            c.a *= clamped;
            bossWarningText.color = c;
        }
    }

    void LateUpdate(){
        if (!bossCombatActive && bossBlindRemaining <= 0f && playerHurtRemaining <= 0f){
            return;
        }

        if (Time.timeScale <= 0f){
            if (bossRedOverlay != null && bossRedOverlay.gameObject.activeSelf){
                bossRedOverlay.gameObject.SetActive(false);
            }
            if (bossWarningPanel != null && bossWarningPanel.activeSelf){
                bossWarningPanel.SetActive(false);
            }
            if (bossBlindOverlay != null && bossBlindOverlay.gameObject.activeSelf){
                bossBlindOverlay.gameObject.SetActive(false);
            }
            if (bossBlindText != null && bossBlindText.gameObject.activeSelf){
                bossBlindText.gameObject.SetActive(false);
            }
            if (playerHurtOverlay != null && playerHurtOverlay.gameObject.activeSelf){
                playerHurtOverlay.gameObject.SetActive(false);
            }
            RestoreHealthBarVisuals();
            return;
        }

        if (playerHurtRemaining > 0f){
            playerHurtRemaining = Mathf.Max(0f, playerHurtRemaining - Time.deltaTime);
            if (playerHurtRemaining <= 0f){
                if (playerHurtOverlay != null && playerHurtOverlay.gameObject.activeSelf){
                    playerHurtOverlay.gameObject.SetActive(false);
                }
                RestoreHealthBarVisuals();
            } else {
                float normalized = playerHurtCurrentDuration > 0.001f ? Mathf.Clamp01(playerHurtRemaining / playerHurtCurrentDuration) : 0f;
                ApplyPlayerHurtVisuals(Mathf.Pow(normalized, 1.35f));
            }
        }

        if (bossBlindRemaining > 0f){
            bossBlindRemaining = Mathf.Max(0f, bossBlindRemaining - Time.deltaTime);
            if (bossBlindRemaining <= 0f){
                if (bossBlindOverlay != null) bossBlindOverlay.gameObject.SetActive(false);
                if (bossBlindText != null) bossBlindText.gameObject.SetActive(false);
            } else {
                float blindElapsed = Mathf.Max(0f, bossBlindTotalDuration - bossBlindRemaining);
                float fadeIn = Mathf.Clamp01(blindElapsed / 0.2f);
                float fadeOut = Mathf.Clamp01(bossBlindRemaining / 0.45f);
                float envelope = Mathf.Min(fadeIn, fadeOut);

                if (bossBlindOverlay != null){
                    if (!bossBlindOverlay.gameObject.activeSelf){
                        bossBlindOverlay.gameObject.SetActive(true);
                    }
                    bossBlindOverlay.color = new Color(bossBlindColor.r, bossBlindColor.g, bossBlindColor.b, envelope);
                }
                if (bossBlindText != null){
                    if (!bossBlindText.gameObject.activeSelf){
                        bossBlindText.gameObject.SetActive(true);
                    }
                    Color tc = bossBlindTextBaseColor;
                    tc.a *= envelope;
                    bossBlindText.color = tc;
                }
            }
        }

        if (!bossCombatActive){
            return;
        }

        bossEncounterElapsed += Time.deltaTime;

        if (bossRedOverlay != null){
            if (!bossRedOverlay.gameObject.activeSelf){
                bossRedOverlay.gameObject.SetActive(true);
            }
            float fadeIn = Mathf.Clamp01(bossEncounterElapsed / 0.6f);
            float wave = 0.5f - 0.5f * Mathf.Cos(bossEncounterElapsed * bossPulseSpeed);
            float alpha = Mathf.Lerp(bossPulseMinAlpha, bossPulseMaxAlpha, wave) * fadeIn;
            bossRedOverlay.color = new Color(bossOverlayColor.r, bossOverlayColor.g, bossOverlayColor.b, alpha);
        }

        if (bossWarningRemaining > 0f){
            bossWarningRemaining = Mathf.Max(0f, bossWarningRemaining - Time.deltaTime);
            if (bossWarningRemaining <= 0f){
                if (bossWarningPanel != null){
                    bossWarningPanel.SetActive(false);
                }
                AudioController.Instance?.PlayBossMusic(false);
            } else if (bossWarningPanel != null){
                if (!bossWarningPanel.activeSelf){
                    bossWarningPanel.SetActive(true);
                }
                float elapsed = Mathf.Max(0f, bossWarningDuration - bossWarningRemaining);
                float envIn = Mathf.Clamp01(elapsed / 0.35f);
                float envOut = Mathf.Clamp01(bossWarningRemaining / 0.5f);
                float pulse = 0.78f + 0.22f * Mathf.Sin(elapsed * 6.5f);
                ApplyWarningAlpha(Mathf.Min(envIn, envOut) * pulse);
            }
        } else if (bossWarningPanel != null && bossWarningPanel.activeSelf){
            bossWarningPanel.SetActive(false);
        }
    }
}
