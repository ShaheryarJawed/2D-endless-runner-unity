using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Background Music")]
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameplayMusic;
    [SerializeField] private float musicVolume = 0.5f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip runningSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip screamSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private float sfxVolume = 0.7f;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource runningSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudioSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void SetupAudioSources()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.volume = sfxVolume;
        sfxSource.playOnAwake = false;

        runningSource = gameObject.AddComponent<AudioSource>();
        runningSource.loop = true;
        runningSource.volume = sfxVolume * 0.6f;
        runningSource.playOnAwake = false;
    }

    private void Start()
    {
    }

    public void RestartAudio()
    {
        StopAllAudio();
        PlayBackgroundMusic();
        PlayRunningSound();
    }

    private void StopAllAudio()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
        if (runningSource != null && runningSource.isPlaying)
        {
            runningSource.Stop();
        }
    }

    public void PlayMenuMusic()
    {
        if (menuMusic != null && musicSource != null)
        {
            if (musicSource.clip != menuMusic || !musicSource.isPlaying)
            {
                musicSource.clip = menuMusic;
                musicSource.Play();
            }
        }
    }

    public void PlayGameplayMusic()
    {
        if (gameplayMusic != null && musicSource != null)
        {
            if (musicSource.clip != gameplayMusic || !musicSource.isPlaying)
            {
                musicSource.clip = gameplayMusic;
                musicSource.Play();
            }
        }
    }

    public void PlayBackgroundMusic()
    {
        PlayGameplayMusic();
    }

    public void StopBackgroundMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlayRunningSound()
    {
        if (runningSound != null && runningSource != null)
        {
            if (!runningSource.isPlaying)
            {
                runningSource.clip = runningSound;
                runningSource.Play();
            }
        }
    }

    public void StopRunningSound()
    {
        if (runningSource != null && runningSource.isPlaying)
        {
            runningSource.Stop();
        }
    }

    public void PlayJumpSound()
    {
        if (jumpSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(jumpSound, sfxVolume);
        }
    }

    public void PlayCoinSound()
    {
        if (coinSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(coinSound, sfxVolume);
        }
    }

    public void PlayScreamSound()
    {
        if (screamSound != null && sfxSource != null)
        {
            StopRunningSound();
            StopBackgroundMusic();
            sfxSource.PlayOneShot(screamSound, sfxVolume * 1.2f);
        }
    }

    public void PlayGameOverSound()
    {
        if (gameOverSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(gameOverSound, sfxVolume);
        }
    }

    public void PlayButtonClickSound()
    {
        if (buttonClickSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(buttonClickSound, sfxVolume * 0.8f);
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
        if (runningSource != null)
        {
            runningSource.volume = sfxVolume * 0.6f;
        }
    }
}
