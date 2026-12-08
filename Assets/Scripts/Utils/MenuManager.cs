using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private GameObject mapSelectPanel;

    [Header("Continue Run UI")]
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text continueButtonText;

    private void OnEnable(){
        RefreshContinueButton();
    }

    private void Start(){
        RefreshContinueButton();
    }

    private void Update(){
        if (Input.GetKeyDown(KeyCode.Escape)){
            if (audioPanel != null && audioPanel.activeSelf){
                CloseAudioPanel();
            }
            if (leaderboardPanel != null && leaderboardPanel.activeSelf){
                CloseLeaderboardPanel();
            }
            if (mapSelectPanel != null && mapSelectPanel.activeSelf){
                CloseMapSelectPanel();
            }
        }
    }

    /// <summary>
    /// Cập nhật trạng thái nút Continue dựa trên dữ liệu tiến trình còn sống hay không.
    /// </summary>
    public void RefreshContinueButton(){
        if (continueButton == null) return;

        bool hasSave = RunSaveManager.TryLoad(out RunSaveData savedRun);
        continueButton.interactable = hasSave;

        if (continueButtonText != null){
            continueButtonText.text = hasSave
                ? $"Continue (Stage {savedRun.mapIndex + 1} - {LeaderboardManager.FormatTime(savedRun.gameTime)})"
                : "Continue";
            continueButtonText.color = hasSave
                ? Color.white
                : new Color(0.75f, 0.75f, 0.75f, 0.65f);
        }

        if (MainMenuVisualsController.Instance != null){
            MainMenuVisualsController.Instance.ApplyContinueButtonStyle(hasSave);
        } else if (continueButton.targetGraphic != null){
            continueButton.targetGraphic.color = hasSave
                ? new Color(0.55f, 1f, 0.6f, 1f)
                : new Color(0.55f, 0.55f, 0.55f, 0.5f);
        }
    }

    public void ContinueGame(){
        if (!RunSaveManager.TryLoad(out RunSaveData savedRun)){
            RefreshContinueButton();
            return;
        }

        MapSelectionManager.SelectedMapIndex = savedRun.mapIndex;
        MapSelectionManager.SelectedDifficulty = (GameDifficulty)savedRun.difficulty;
        RunSaveManager.RequestResume();
        SceneManager.LoadScene("Game");
    }

    public void NewGame(){
        if (RunSaveManager.TryLoad(out RunSaveData abandonedRun) && abandonedRun.gameTime > 0f){
            LeaderboardManager.RecordTime(abandonedRun.gameTime, (GameDifficulty)abandonedRun.difficulty);
        }
        MapSelectionManager.SelectedMapIndex = 0;
        RunSaveManager.ClearSave();
        LoadingController.RequestGameplayLoading("Game", 2.5f);
        SceneManager.LoadScene("Loading");
    }

    public void OpenMapSelectPanel(){
        if (mapSelectPanel != null){
            mapSelectPanel.SetActive(true);
        }
    }

    public void CloseMapSelectPanel(){
        if (mapSelectPanel != null){
            mapSelectPanel.SetActive(false);
        }
    }

    public void OpenAudioPanel(){
        if (audioPanel != null){
            audioPanel.SetActive(true);
        }
    }

    public void CloseAudioPanel(){
        if (audioPanel != null){
            audioPanel.SetActive(false);
        }
    }

    public void OpenLeaderboardPanel(){
        if (leaderboardPanel != null){
            leaderboardPanel.SetActive(true);
        }
    }

    public void CloseLeaderboardPanel(){
        if (leaderboardPanel != null){
            leaderboardPanel.SetActive(false);
        }
    }

    public void QuitGame(){
        Application.Quit();
    }
}
