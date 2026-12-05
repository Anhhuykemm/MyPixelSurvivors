using UnityEngine;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Music (2-Layer Filled Image Bar)")]
    public FilledVolumeBar musicBar;
    public string musicParamName = "MusicVol";

    [Header("SFX (2-Layer Filled Image Bar)")]
    public FilledVolumeBar sfxBar;
    public string sfxParamName = "SFXVol";

    private void OnEnable()
    {
        if (musicBar != null)
        {
            musicBar.SetValueWithoutNotify(PlayerPrefs.GetFloat(musicParamName, 1f));
            musicBar.OnValueChanged -= HandleMusicChanged;
            musicBar.OnValueChanged += HandleMusicChanged;
        }

        if (sfxBar != null)
        {
            sfxBar.SetValueWithoutNotify(PlayerPrefs.GetFloat(sfxParamName, 1f));
            sfxBar.OnValueChanged -= HandleSfxChanged;
            sfxBar.OnValueChanged += HandleSfxChanged;
        }
    }

    private void OnDisable()
    {
        if (musicBar != null) musicBar.OnValueChanged -= HandleMusicChanged;
        if (sfxBar != null) sfxBar.OnValueChanged -= HandleSfxChanged;
    }

    private void HandleMusicChanged(float value)
    {
        ApplyParamVolume(musicParamName, value);
    }

    private void HandleSfxChanged(float value)
    {
        ApplyParamVolume(sfxParamName, value);
    }

    private static void ApplyParamVolume(string paramName, float value)
    {
        if (AudioController.Instance != null)
        {
            AudioController.Instance.ApplyVolume(paramName, value);
        }
        else
        {
            Debug.LogWarning("[AudioSettingsUI] Không tìm thấy AudioController.Instance trong Scene!");
        }
    }
}
