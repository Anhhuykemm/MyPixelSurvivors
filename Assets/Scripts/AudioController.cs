using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    [Header("Audio Mixer")]
    public AudioMixer mainMixer;
    public string musicParamName = "MusicVol";
    public string sfxParamName = "SFXVol";

    [Header("Music Source")]
    public AudioSource musicSource;

    [Header("SFX Sources")]
    public AudioSource pause;
    public AudioSource unpause;
    public AudioSource enemyDie;
    public AudioSource selectUpgrade;
    public AudioSource areaWeaponSpawn;
    public AudioSource areaWeaponDespawn;
    public AudioSource spinWeaponSpawn;
    public AudioSource spinWeaponDespawn;
    public AudioSource directionalWeaponSpawn;
    public AudioSource directionalWeaponHit;
    public AudioSource gameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        ApplyVolume(musicParamName, PlayerPrefs.GetFloat(musicParamName, 1f));
        ApplyVolume(sfxParamName, PlayerPrefs.GetFloat(sfxParamName, 1f));
    }

    public void ApplyVolume(string exposedParam, float sliderValue)
    {
        if (mainMixer == null)
        {
            Debug.LogWarning("[AudioController] Chưa gán Main Mixer trong Inspector!");
            return;
        }
        if (string.IsNullOrEmpty(exposedParam)) return;

        float clamped = Mathf.Clamp(sliderValue, 0.0001f, 1f);
        float dB = Mathf.Log10(clamped) * 20f;

        if (!mainMixer.SetFloat(exposedParam, dB))
        {
            Debug.LogWarning($"Không tìm thấy Exposed Parameter '{exposedParam}' trên Audio Mixer '{mainMixer.name}'.");
        }

        PlayerPrefs.SetFloat(exposedParam, clamped);
    }

    public void PlaySound(AudioSource sound)
    {
        if (sound == null) return;
        sound.Stop();
        sound.Play();
    }

    public void PlayModifiedSound(AudioSource sound)
    {
        if (sound == null) return;
        sound.pitch = Random.Range(0.7f, 1.3f);
        sound.Stop();
        sound.Play();
    }
}