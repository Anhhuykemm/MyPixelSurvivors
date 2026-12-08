using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapSelectUI : MonoBehaviour
{
    [Header("Map Buttons (0: Meadow, 1: Desert, 2: Volcano)")]
    [SerializeField] private Button[] mapButtons;

    [Header("Difficulty Buttons (0: Easy, 1: Normal, 2: Hard)")]
    [SerializeField] private Button[] difficultyButtons;

    [Header("Info Text")]
    [SerializeField] private TMP_Text summaryText;

    private static readonly Color SelectedColor = new Color(0.45f, 0.95f, 0.45f, 1f);
    private static readonly Color NormalColor = Color.white;

    private static readonly string[] MapNames =
    {
        "Map 1: Green Meadow",
        "Map 2: Scorching Desert",
        "Map 3: Abyssal Volcano"
    };

    private static readonly string[] DifficultyNames =
    {
        "Easy (x0.65)",
        "Normal (x0.85)",
        "Hard (x1.25)"
    };

    private void OnEnable()
    {
        RefreshVisuals();
    }

    public void SelectMap(int index)
    {
        MapSelectionManager.SelectedMapIndex = index;
        RefreshVisuals();
    }

    public void SelectDifficulty(int index)
    {
        MapSelectionManager.SelectedDifficulty = (GameDifficulty)index;
        RefreshVisuals();
    }

    private void RefreshVisuals()
    {
        int diffIdx = (int)MapSelectionManager.SelectedDifficulty;

        UpdateButtonGroup(difficultyButtons, diffIdx);

        if (summaryText != null)
        {
            summaryText.text = $"Difficulty: {DifficultyNames[diffIdx]}  |  Stages: 1 -> 2 -> 3";
        }
    }

    private void UpdateButtonGroup(Button[] buttons, int selectedIndex)
    {
        if (buttons == null) return;

        if (MainMenuVisualsController.Instance != null)
        {
            MainMenuVisualsController.Instance.ApplyDifficultySelectionVisual(selectedIndex);
            return;
        }

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null && buttons[i].targetGraphic != null)
            {
                buttons[i].targetGraphic.color = (i == selectedIndex) ? SelectedColor : NormalColor;
            }
        }
    }
}
