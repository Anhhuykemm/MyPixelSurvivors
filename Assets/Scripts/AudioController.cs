using System.Collections;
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
    [SerializeField] private AudioClip bossWarningClip;
    [SerializeField] private AudioClip bossMusicClip;
    [SerializeField] private float musicFadeDuration = 0.4f;
    [SerializeField] private float bossWarningVolumeScale = 1.25f;
    [SerializeField] private float bossMusicVolumeScale = 1f;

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
    public AudioSource bossRoar;
    public AudioSource bossExplosion;
    public AudioSource skyBeam;

    [Header("Player Feedback")]
    [SerializeField] private AudioClip playerHurtClip;
    [SerializeField, Range(0.1f, 1.5f)] private float playerHurtVolume = 0.85f;

    private AudioClip defaultMusicClip;
    private float baseMusicVolume = 0.403f;
    private float baseSkyBeamVolume = 1f;
    private bool isBossWarningActive;
    private bool isBossMusicActive;
    private bool pausedWarningClip;
    private Coroutine musicTransitionRoutine;
    private Coroutine skyBeamFadeRoutine;
    private AudioSource playerHurtSource;
    private float lastPlayerHurtSoundTime = -10f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (musicSource != null)
        {
            defaultMusicClip = musicSource.clip;
            baseMusicVolume = musicSource.volume;
        }
        if (skyBeam != null)
        {
            baseSkyBeamVolume = skyBeam.volume;
        }
        InitializePlayerHurtSource();
    }

    private void InitializePlayerHurtSource()
    {
        AudioSource template = enemyDie != null ? enemyDie : directionalWeaponHit;
        AudioClip clip = playerHurtClip != null ? playerHurtClip : (template != null ? template.clip : null);
        if (clip == null) return;

        GameObject hurtAudioObj = new GameObject("PlayerHurtAudio");
        hurtAudioObj.transform.SetParent(transform, false);
        playerHurtSource = hurtAudioObj.AddComponent<AudioSource>();
        playerHurtSource.playOnAwake = false;
        playerHurtSource.loop = false;
        playerHurtSource.clip = clip;
        playerHurtSource.spatialBlend = 0f;
        if (template != null)
        {
            playerHurtSource.outputAudioMixerGroup = template.outputAudioMixerGroup;
        }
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

    public void PlayBossRoar()
    {
        PlaySound(bossRoar);
    }

    public void PlayPlayerHurt(float volumeScale = 1f, float minInterval = 0.12f)
    {
        if (playerHurtSource == null || playerHurtSource.clip == null) return;
        if (Time.unscaledTime - lastPlayerHurtSoundTime < minInterval) return;

        lastPlayerHurtSoundTime = Time.unscaledTime;
        playerHurtSource.pitch = Random.Range(0.76f, 0.90f);
        playerHurtSource.volume = Mathf.Clamp01(playerHurtVolume * volumeScale);
        playerHurtSource.Stop();
        playerHurtSource.Play();
    }

    public void PlayBossExplosion()
    {
        if (bossExplosion != null)
        {
            PlaySound(bossExplosion);
        }
        else
        {
            PlayModifiedSound(enemyDie);
        }
    }

    public void PlaySkyBeam()
    {
        if (skyBeam == null) return;
        if (skyBeamFadeRoutine != null)
        {
            StopCoroutine(skyBeamFadeRoutine);
            skyBeamFadeRoutine = null;
        }
        skyBeam.volume = baseSkyBeamVolume;
        skyBeam.Stop();
        skyBeam.Play();
    }

    public void StopSkyBeam(float fadeOutDuration = 0.6f)
    {
        if (skyBeam == null || !skyBeam.isPlaying) return;
        if (skyBeamFadeRoutine != null)
        {
            StopCoroutine(skyBeamFadeRoutine);
            skyBeamFadeRoutine = null;
        }

        if (fadeOutDuration <= 0.02f || !gameObject.activeInHierarchy)
        {
            skyBeam.Stop();
            skyBeam.volume = baseSkyBeamVolume;
            return;
        }

        skyBeamFadeRoutine = StartCoroutine(FadeOutSkyBeamRoutine(fadeOutDuration));
    }

    private IEnumerator FadeOutSkyBeamRoutine(float fadeDuration)
    {
        float startVol = skyBeam.volume;
        float elapsed = 0f;
        while (elapsed < fadeDuration && skyBeam != null && skyBeam.isPlaying)
        {
            elapsed += Time.unscaledDeltaTime;
            skyBeam.volume = Mathf.Lerp(startVol, 0f, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        if (skyBeam != null)
        {
            skyBeam.Stop();
            skyBeam.volume = baseSkyBeamVolume;
        }
        skyBeamFadeRoutine = null;
    }

    private void Update()
    {
        if (!isBossWarningActive || musicSource == null) return;

        if (Time.timeScale <= 0f)
        {
            if (musicSource.isPlaying)
            {
                musicSource.Pause();
                pausedWarningClip = true;
            }
        }
        else if (pausedWarningClip)
        {
            musicSource.UnPause();
            pausedWarningClip = false;
        }
    }

    public void PlayBossWarningMusic()
    {
        if (musicSource == null) return;
        if (bossWarningClip == null)
        {
            PlayBossMusic(false);
            return;
        }

        isBossWarningActive = true;
        isBossMusicActive = false;
        pausedWarningClip = false;
        float targetVolume = Mathf.Clamp01(baseMusicVolume * bossWarningVolumeScale);
        StartMusicTransition(bossWarningClip, targetVolume, false, true);
    }

    public void PlayBossMusic(bool immediate = false)
    {
        if (musicSource == null || bossMusicClip == null) return;
        isBossWarningActive = false;
        pausedWarningClip = false;
        if (isBossMusicActive && musicTransitionRoutine == null && musicSource.clip == bossMusicClip && musicSource.isPlaying) return;

        isBossMusicActive = true;
        float targetVolume = Mathf.Clamp01(baseMusicVolume * bossMusicVolumeScale);
        StartMusicTransition(bossMusicClip, targetVolume, immediate, true);
    }

    public void RestoreDefaultMusic(bool immediate = false)
    {
        if (musicSource == null) return;
        isBossWarningActive = false;
        isBossMusicActive = false;
        pausedWarningClip = false;
        if (defaultMusicClip == null) return;
        if (musicTransitionRoutine == null && musicSource.clip == defaultMusicClip && musicSource.isPlaying) return;

        StartMusicTransition(defaultMusicClip, baseMusicVolume, immediate, true);
    }

    public void StopMusic(bool immediate = false)
    {
        if (musicSource == null) return;
        isBossWarningActive = false;
        isBossMusicActive = false;
        pausedWarningClip = false;
        StartMusicTransition(null, 0f, immediate, false);
    }

    private void StartMusicTransition(AudioClip nextClip, float targetVolume, bool immediate, bool loopClip)
    {
        if (musicTransitionRoutine != null)
        {
            StopCoroutine(musicTransitionRoutine);
            musicTransitionRoutine = null;
        }

        musicSource.UnPause();

        if (immediate || musicFadeDuration <= 0.01f || !gameObject.activeInHierarchy)
        {
            musicSource.Stop();
            if (nextClip != null)
            {
                musicSource.clip = nextClip;
                musicSource.loop = loopClip;
                musicSource.time = 0f;
                musicSource.volume = targetVolume;
                musicSource.Play();
            }
            else
            {
                musicSource.volume = baseMusicVolume;
            }
            return;
        }

        musicTransitionRoutine = StartCoroutine(TransitionMusicRoutine(nextClip, targetVolume, loopClip));
    }

    private IEnumerator TransitionMusicRoutine(AudioClip nextClip, float targetVolume, bool loopClip)
    {
        float halfDuration = musicFadeDuration * 0.5f;
        float startVolume = musicSource.volume;

        if (musicSource.isPlaying && startVolume > 0.001f)
        {
            float elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, Mathf.Clamp01(elapsed / halfDuration));
                yield return null;
            }
        }

        musicSource.Stop();

        if (nextClip != null)
        {
            musicSource.clip = nextClip;
            musicSource.loop = loopClip;
            musicSource.time = 0f;
            musicSource.volume = 0f;
            musicSource.Play();

            float elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                musicSource.volume = Mathf.Lerp(0f, targetVolume, Mathf.Clamp01(elapsed / halfDuration));
                yield return null;
            }

            musicSource.volume = targetVolume;
        }
        else
        {
            musicSource.volume = baseMusicVolume;
        }

        musicTransitionRoutine = null;
    }

    public void PlayModifiedSound(AudioSource sound)
    {
        if (sound == null) return;
        sound.pitch = Random.Range(0.7f, 1.3f);
        sound.Stop();
        sound.Play();
    }
}