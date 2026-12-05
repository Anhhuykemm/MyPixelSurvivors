using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public float gameTime;
    public bool gameActive;

    public bool IsResumingRun { get; private set; }
    public bool IsCountingDown { get; private set; }
    public bool IsTransitioningStage { get; private set; }

    [Header("Boss Camera Zoom")]
    [SerializeField] private float bossZoomOutAmount = 2f;
    [SerializeField] private float bossZoomSpeed = 1.8f;

    private const float AutoSaveInterval = 5f;
    private RunSaveData pendingResumeData;
    private bool hasRecordedScore;
    private bool hasDied;
    private bool hasWon;
    private bool waitingForNextStage;
    private bool isRestarting;
    private float autoSaveTimer;
    private CinemachineCamera gameplayCinemachineCamera;
    private float baseOrthographicSize = 8f;
    private float targetOrthographicSize = 8f;
    private bool isBossZoomActive;

    void Awake(){
        if (Instance != null && Instance != this){
            Destroy(this);
        } else {
            Instance = this;
        }

        if (RunSaveManager.ConsumeResumeRequest(out RunSaveData resumeData)){
            pendingResumeData = resumeData;
            IsResumingRun = true;
        }
    }

    void Start(){
        InitializeCamera();
        UIController.Instance.HideStageClearPanel();
        UIController.Instance.ResetBossVisuals();

        if (IsResumingRun && pendingResumeData != null){
            RestoreSavedRun(pendingResumeData);
        } else {
            UIController.Instance.HideContinueCountdown();
            Time.timeScale = 1f;
            gameActive = true;
        }

        UpdateStageHud();
    }

    private void InitializeCamera(){
        gameplayCinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
        if (gameplayCinemachineCamera != null){
            baseOrthographicSize = gameplayCinemachineCamera.Lens.OrthographicSize;
        } else if (Camera.main != null){
            baseOrthographicSize = Camera.main.orthographicSize;
        }
        targetOrthographicSize = baseOrthographicSize;
        isBossZoomActive = false;
    }

    private float GetCurrentOrthographicSize(){
        if (gameplayCinemachineCamera != null){
            return gameplayCinemachineCamera.Lens.OrthographicSize;
        }
        if (Camera.main != null){
            return Camera.main.orthographicSize;
        }
        return baseOrthographicSize;
    }

    private void SetCameraOrthographicSize(float size){
        if (gameplayCinemachineCamera != null){
            var lens = gameplayCinemachineCamera.Lens;
            lens.OrthographicSize = size;
            gameplayCinemachineCamera.Lens = lens;
        } else if (Camera.main != null){
            Camera.main.orthographicSize = size;
        }
    }

    public void OnBossEncounterStarted(bool showWarning, bool immediateZoom = false){
        if (hasDied || hasWon) return;

        isBossZoomActive = true;
        targetOrthographicSize = baseOrthographicSize + bossZoomOutAmount;
        if (immediateZoom){
            SetCameraOrthographicSize(targetOrthographicSize);
        }
        UIController.Instance?.TriggerBossEncounterVisuals(showWarning);
        if (showWarning){
            AudioController.Instance?.PlayBossWarningMusic();
        } else {
            AudioController.Instance?.PlayBossMusic(immediateZoom);
        }
    }

    public void EndBossEncounter(bool immediateZoomReset = false, bool restoreNormalMusic = true){
        isBossZoomActive = false;
        targetOrthographicSize = baseOrthographicSize;
        if (immediateZoomReset){
            SetCameraOrthographicSize(baseOrthographicSize);
        }
        UIController.Instance?.ResetBossVisuals();
        PlayerController.Instance?.ClearStatusDebuffs();
        if (restoreNormalMusic){
            AudioController.Instance?.RestoreDefaultMusic(immediateZoomReset);
        } else {
            AudioController.Instance?.StopMusic(immediateZoomReset);
        }
    }

    private void UpdateBossCameraZoom(){
        if (gameplayCinemachineCamera == null && Camera.main == null) return;

        float currentSize = GetCurrentOrthographicSize();
        if (Mathf.Approximately(currentSize, targetOrthographicSize)) return;

        float deltaTime = isBossZoomActive ? Time.deltaTime : Time.unscaledDeltaTime;
        if (deltaTime <= 0f) return;

        float nextSize = Mathf.MoveTowards(currentSize, targetOrthographicSize, bossZoomSpeed * deltaTime);
        SetCameraOrthographicSize(nextSize);
    }

    private void UpdateStageHud(){
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        int totalStages = spawner != null ? spawner.TotalStages : 3;
        string stageName = spawner != null ? spawner.CurrentStageName : "Green Meadow";
        UIController.Instance.UpdateStageLabel(MapSelectionManager.SelectedMapIndex, totalStages, stageName);
    }

    private void RestoreSavedRun(RunSaveData save){
        gameTime = Mathf.Max(0f, save.gameTime);
        UIController.Instance.UpdateTimer(gameTime);

        if (PlayerController.Instance != null){
            PlayerController.Instance.RestoreFromSave(save);
        }

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null){
            spawner.RestoreFromSave(save);
        }

        bool openPendingLevelUp = save.hasPendingLevelUp;
        pendingResumeData = null;

        StartCoroutine(ContinueCountdownRoutine(openPendingLevelUp));
    }

    private IEnumerator ContinueCountdownRoutine(bool openPendingLevelUp){
        IsCountingDown = true;
        gameActive = false;
        Time.timeScale = 0f;

        yield return null;
        IsResumingRun = false;

        float remaining = 3f;
        int lastShownSecond = -1;

        while (remaining > 0f){
            int displaySecond = Mathf.Clamp(Mathf.CeilToInt(remaining), 1, 3);
            if (displaySecond != lastShownSecond){
                lastShownSecond = displaySecond;
                UIController.Instance.ShowContinueCountdown(displaySecond);
            }

            yield return null;
            remaining -= Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        }

        UIController.Instance.HideContinueCountdown();
        IsCountingDown = false;
        gameActive = true;

        if (openPendingLevelUp && PlayerController.Instance != null){
            PlayerController.Instance.OpenPendingLevelUp();
        } else {
            Time.timeScale = 1f;
        }
    }

    void Update(){
        UpdateBossCameraZoom();

        if (IsCountingDown) return;

        if (gameActive){
            gameTime += Time.deltaTime;
            UIController.Instance.UpdateTimer(gameTime);

            autoSaveTimer += Time.unscaledDeltaTime;
            if (autoSaveTimer >= AutoSaveInterval && !hasDied){
                autoSaveTimer = 0f;
                SaveRunProgress();
            }

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)){
                Pause();
            }
        }
    }

    /// <summary>
    /// Lưu lại tiến trình đang chơi hiện tại (chỉ lưu khi người chơi còn sống và chưa kết thúc hành trình).
    /// </summary>
    public void SaveRunProgress(){
        if (IsTransitioningStage || hasDied || hasWon || isRestarting || PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf || PlayerController.Instance.playerHealth <= 0f){
            return;
        }

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();

        if (waitingForNextStage){
            waitingForNextStage = false;
            EndBossEncounter(true);
            int nextStage = MapSelectionManager.SelectedMapIndex + 1;
            MapSelectionManager.SelectedMapIndex = nextStage;
            PlayerController.Instance.ResetForNewStage();
            if (spawner != null){
                spawner.LoadStage(nextStage);
            }
        }

        RunSaveData data = new RunSaveData
        {
            isAlive = true,
            mapIndex = MapSelectionManager.SelectedMapIndex,
            difficulty = (int)MapSelectionManager.SelectedDifficulty,
            gameTime = gameTime,
            hasPendingLevelUp = UIController.Instance != null && UIController.Instance.levelUpPanel != null && UIController.Instance.levelUpPanel.activeSelf
        };

        PlayerController.Instance.CaptureSaveData(data);

        if (spawner != null){
            spawner.CaptureSaveData(data);
        }

        RunSaveManager.SaveRun(data);
    }

    /// <summary>
    /// Xử lý khi hạ gục Boss màn hiện tại: tự bay lên sang màn kế tiếp bằng luồng ánh sáng hoặc hiện bảng Chiến thắng ở màn cuối.
    /// </summary>
    public void OnStageCleared(){
        if (hasDied || hasWon || waitingForNextStage || IsTransitioningStage) return;

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        int currentStage = MapSelectionManager.SelectedMapIndex;
        int totalStages = spawner != null ? spawner.TotalStages : 3;

        if (currentStage + 1 < totalStages){
            StartStageAscensionTransition(spawner, Mathf.Clamp(currentStage + 1, 0, totalStages - 1));
            return;
        }

        EndBossEncounter(false);
        gameActive = false;
        Time.timeScale = 0f;

        hasWon = true;
        RunSaveManager.ClearSave();
        if (!hasRecordedScore){
            hasRecordedScore = true;
            LeaderboardManager.RecordTime(gameTime, MapSelectionManager.SelectedDifficulty);
        }
        UIController.Instance.ShowVictoryPanel(totalStages, MapSelectionManager.SelectedDifficulty, gameTime);
    }

    private void StartStageAscensionTransition(EnemySpawner spawner, int nextStage){
        IsTransitioningStage = true;
        waitingForNextStage = false;
        gameActive = false;
        Time.timeScale = 1f;
        EndBossEncounter(false, false);

        PlayerController player = PlayerController.Instance;
        if (player == null){
            ApplyNextStageDuringBeamFlash(spawner, nextStage);
            IsTransitioningStage = false;
            gameActive = true;
            AudioController.Instance?.RestoreDefaultMusic(false);
            SaveRunProgress();
            return;
        }

        Vector3 ascendPos = player.transform.position;
        SkyBeamTransition.Play(
            this,
            player,
            ascendPos,
            () => ApplyNextStageDuringBeamFlash(spawner, nextStage),
            SetCameraTrackingTarget,
            () =>
            {
                IsTransitioningStage = false;
                Time.timeScale = 1f;
                gameActive = true;
                AudioController.Instance?.RestoreDefaultMusic(false);
                SaveRunProgress();
            });
    }

    private Vector3 ApplyNextStageDuringBeamFlash(EnemySpawner spawner, int nextStage){
        EndBossEncounter(true, false);
        MapSelectionManager.SelectedMapIndex = nextStage;
        UIController.Instance?.HideStageClearPanel();

        Vector3 landingPos = Vector3.zero;
        if (PlayerController.Instance != null){
            PlayerController.Instance.ResetForNewStage();
            landingPos = PlayerController.Instance.InitialSpawnPosition;
        }

        if (spawner == null){
            spawner = FindFirstObjectByType<EnemySpawner>();
        }
        if (spawner != null){
            spawner.LoadStage(nextStage);
        }

        UpdateStageHud();
        return landingPos;
    }

    private void SetCameraTrackingTarget(Transform target){
        if (gameplayCinemachineCamera != null && target != null){
            gameplayCinemachineCamera.Target.TrackingTarget = target;
            gameplayCinemachineCamera.ForceCameraPosition(
                new Vector3(target.position.x, target.position.y, gameplayCinemachineCamera.transform.position.z),
                gameplayCinemachineCamera.transform.rotation);
        }
    }

    /// <summary>
    /// Nút chính trên bảng Stage Clear / Victory (Next Stage hoặc Play Again).
    /// </summary>
    public void OnStageClearPrimaryAction(){
        if (hasWon){
            Restart();
            return;
        }

        if (waitingForNextStage){
            AdvanceToNextStage();
        }
    }

    /// <summary>
    /// Chuyển sang màn tiếp theo và reset toàn bộ nâng cấp của người chơi.
    /// </summary>
    public void AdvanceToNextStage(){
        waitingForNextStage = false;
        EndBossEncounter(true);
        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        int totalStages = spawner != null ? spawner.TotalStages : 3;
        int nextStage = Mathf.Clamp(MapSelectionManager.SelectedMapIndex + 1, 0, totalStages - 1);

        MapSelectionManager.SelectedMapIndex = nextStage;
        UIController.Instance.HideStageClearPanel();

        if (PlayerController.Instance != null){
            PlayerController.Instance.ResetForNewStage();
        }
        if (spawner != null){
            spawner.LoadStage(nextStage);
        }

        UpdateStageHud();
        Time.timeScale = 1f;
        gameActive = true;
        SaveRunProgress();
    }

    public void GameOver(){
        hasDied = true;
        gameActive = false;
        IsCountingDown = false;
        waitingForNextStage = false;
        EndBossEncounter(false, false);
        RunSaveManager.ClearSave();

        if (!hasRecordedScore){
            hasRecordedScore = true;
            LeaderboardManager.RecordTime(gameTime, MapSelectionManager.SelectedDifficulty);
        }
        StartCoroutine(ShowGameOverScreen());
    }

    IEnumerator ShowGameOverScreen(){
        yield return new WaitForSeconds(1.5f);
        UIController.Instance.gameOverPanel.SetActive(true);
        AudioController.Instance.PlaySound(AudioController.Instance.gameOver);
    }

    public void Restart(){
        isRestarting = true;
        EndBossEncounter(true);
        Time.timeScale = 1f;
        MapSelectionManager.SelectedMapIndex = 0;
        RunSaveManager.ClearSave();
        SceneManager.LoadScene("Game");
    }

    public void Pause(){
        if (IsCountingDown || hasDied || hasWon || waitingForNextStage || IsTransitioningStage) return;

        if (UIController.Instance.levelUpPanel.activeSelf == false){
            if (
                UIController.Instance.pausePanel.activeSelf == false && 
                UIController.Instance.gameOverPanel.activeSelf == false
                ){
                SaveRunProgress();
                UIController.Instance.pausePanel.SetActive(true);
                Time.timeScale = 0f;
                AudioController.Instance.PlaySound(AudioController.Instance.pause);
            } else {
                UIController.Instance.pausePanel.SetActive(false);
                Time.timeScale = 1f;
                AudioController.Instance.PlaySound(AudioController.Instance.unpause);
            }
        }
    }

    public void QuitGame(){
        if (!hasDied && !hasWon && !isRestarting){
            SaveRunProgress();
        }
        Application.Quit();
    }

    public void GoToMainMenu(){
        if (!hasDied && !hasWon && !isRestarting){
            SaveRunProgress();
        }
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1f;
    }

    private void OnApplicationPause(bool pauseStatus){
        if (pauseStatus && !hasDied && !hasWon && !isRestarting){
            SaveRunProgress();
        }
    }

    private void OnApplicationQuit(){
        if (!hasDied && !hasWon && !isRestarting){
            SaveRunProgress();
        }
    }
}
