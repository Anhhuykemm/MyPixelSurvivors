using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public float gameTime;
    public bool gameActive;

    public bool IsResumingRun { get; private set; }
    public bool IsCountingDown { get; private set; }

    private const float AutoSaveInterval = 5f;
    private RunSaveData pendingResumeData;
    private bool hasRecordedScore;
    private bool hasDied;
    private bool isRestarting;
    private float autoSaveTimer;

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
        if (IsResumingRun && pendingResumeData != null){
            RestoreSavedRun(pendingResumeData);
        } else {
            UIController.Instance.HideContinueCountdown();
            Time.timeScale = 1f;
            gameActive = true;
        }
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
    /// Lưu lại tiến trình đang chơi hiện tại (chỉ lưu khi người chơi còn sống).
    /// </summary>
    public void SaveRunProgress(){
        if (hasDied || isRestarting || PlayerController.Instance == null || !PlayerController.Instance.gameObject.activeSelf || PlayerController.Instance.playerHealth <= 0f){
            return;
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

        EnemySpawner spawner = FindFirstObjectByType<EnemySpawner>();
        if (spawner != null){
            spawner.CaptureSaveData(data);
        }

        RunSaveManager.SaveRun(data);
    }

    public void GameOver(){
        hasDied = true;
        gameActive = false;
        IsCountingDown = false;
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
        Time.timeScale = 1f;
        RunSaveManager.ClearSave();
        SceneManager.LoadScene("Game");
    }

    public void Pause(){
        if (IsCountingDown || hasDied) return;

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
        if (!hasDied && !isRestarting){
            SaveRunProgress();
        }
        Application.Quit();
    }

    public void GoToMainMenu(){
        if (!hasDied && !isRestarting){
            SaveRunProgress();
        }
        SceneManager.LoadScene("Main Menu");
        Time.timeScale = 1f;
    }

    private void OnApplicationPause(bool pauseStatus){
        if (pauseStatus && !hasDied && !isRestarting){
            SaveRunProgress();
        }
    }

    private void OnApplicationQuit(){
        if (!hasDied && !isRestarting){
            SaveRunProgress();
        }
    }
}
