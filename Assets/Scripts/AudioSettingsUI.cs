using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Music")]
    public Slider musicSlider;
    public string musicParamName = "MusicVol";

    [Header("SFX")]
    public Slider sfxSlider;
    public string sfxParamName = "SFXVol";

    private void OnEnable()
    {
        BindSlider(musicSlider, musicParamName);
        BindSlider(sfxSlider, sfxParamName);
    }

    private void BindSlider(Slider slider, string paramName)
    {
        if (slider == null) return;

        float savedValue = PlayerPrefs.GetFloat(paramName, 1f);
        slider.SetValueWithoutNotify(savedValue);

        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(val =>
        {
            if (AudioController.Instance != null)
            {
                AudioController.Instance.ApplyVolume(paramName, val);
            }
            else
            {
                Debug.LogWarning("[AudioSettingsUI] Không tìm thấy AudioController.Instance trong Scene!");
            }

            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        });
    }
}