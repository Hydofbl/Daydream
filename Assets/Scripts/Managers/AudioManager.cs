using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private const string VolumeKey = "masterVolume";
    private const string MusicVolumeKey = "musicVolume";
    private const string SfxVolumeKey = "sfxVolume";
    private const string MusicMutedKey = "musicMuted";
    private const string SfxMutedKey = "sfxMuted";

    [Header("Independent Sources")]
    [SerializeField] private AudioSource audioSource, effectsSource;

    [Header("Music Ducking")]
    [Tooltip("Music level while a dialog is open (1 = full)")]
    [SerializeField] private float duckedLevel = 0.4f;
    [Tooltip("How fast the music level moves, per second (3 = a full fade in about 0.3 s)")]
    [SerializeField] private float fadeSpeed = 3f;

    [Header("UI Sounds")]
    [SerializeField] private AudioClip uiClick;
    [SerializeField] private AudioClip uiMove;
    [SerializeField] private float uiMoveVolume = 0.8f;

    private const float EffectsFadeTime = 0.15f;

    private float _musicVolume = 1f;
    private float _sfxVolume = 1f;
    private float _musicLevel = 1f;
    private float _musicTarget = 1f;

    // Dialog and pause duck separately, so resuming inside a dialog keeps the music down
    private bool _dialogDucked;
    private bool _pauseDucked;
    private float DuckTarget => _dialogDucked || _pauseDucked ? duckedLevel : 1f;

    // A new loop waits here until the old one has faded out
    private AudioClip _nextClip;

    private bool _stingerPlaying;
    private AudioClip _queuedMusic;

    private GameObject _lastSelected;
    private float _lastClickTime;

    //Makes AudioManager Object not destroyed on scene changes
    private void Awake()
    {
        // Keep the newest one: the menu buttons that come back with the main menu scene point at it.
        if (instance != null && instance != this)
        {
            // Carry the loop over, so coming back to the menu doesn't restart its music
            AudioSource old = instance.audioSource;
            if (old.isPlaying && old.loop)
            {
                audioSource.clip = old.clip;
                audioSource.loop = true;
                audioSource.Play();
                audioSource.timeSamples = old.timeSamples;
                // Keep its level too: paused or in a dialog it is ducked, and must not jump to full
                _musicLevel = instance._musicLevel;
                audioSource.volume = old.volume;
                old.Stop();
            }
            Destroy(instance.gameObject);
        }
        instance = this;

        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.3f);
        _musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        _sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, 1f);
        effectsSource.volume = _sfxVolume;
        audioSource.mute = PlayerPrefs.GetInt(MusicMutedKey, 0) == 1;
        effectsSource.mute = PlayerPrefs.GetInt(SfxMutedKey, 0) == 1;

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (_nextClip != null && _musicLevel <= 0f)
        {
            StartLoop(_nextClip);
            _nextClip = null;
            _musicTarget = DuckTarget;
        }

        _musicLevel = Mathf.MoveTowards(_musicLevel, _musicTarget, fadeSpeed * Time.unscaledDeltaTime);
        audioSource.volume = _musicVolume * _musicLevel;

        UpdateSelectionSound();
    }

    //For Changing Volume
    public void ChangeMasterVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    public float MusicVolume => _musicVolume;
    public float SfxVolume => _sfxVolume;
    public bool MusicMuted => audioSource.mute;
    public bool SfxMuted => effectsSource.mute;

    // Update applies it to the music source, on top of ducking and fades
    public void SetMusicVolume(float value)
    {
        _musicVolume = value;
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
    }

    public void SetSfxVolume(float value)
    {
        _sfxVolume = value;
        effectsSource.volume = value;
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
    }

    // For gameplay code. Safe when there is no AudioManager
    // (a gameplay scene started directly in the editor) or no clip set.
    public static void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (instance != null && clip != null)
        {
            instance.effectsSource.PlayOneShot(clip, volume);
        }
    }

    // Loops the clip. Does nothing if it is already playing, so scene reloads don't restart it.
    public void PlayMusic(AudioClip clip)
    {
        // An ending stinger plays to the end first; this loop then fades in after it
        if (_stingerPlaying)
        {
            _queuedMusic = clip;
            return;
        }

        // A new scene always starts with full, unducked music
        _dialogDucked = _pauseDucked = false;

        if (audioSource.clip == clip && audioSource.isPlaying)
        {
            _nextClip = null;
            _musicTarget = 1f;
            return;
        }

        // Another loop is playing: fade it out, Update starts this one and fades it in
        _nextClip = clip;
        _musicTarget = audioSource.isPlaying ? 0f : 1f;
        if (!audioSource.isPlaying) _musicLevel = 0f;
    }

    private void StartLoop(AudioClip clip)
    {
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    // Lowers the music under dialog so the text sounds and SFX come through
    public static void SetMusicDucked(bool ducked)
    {
        if (instance != null)
        {
            instance._dialogDucked = ducked;
            instance.ApplyDuck();
        }
    }

    // Lowers the music while the pause menu is open
    public static void SetMusicPaused(bool paused)
    {
        if (instance != null)
        {
            instance._pauseDucked = paused;
            instance.ApplyDuck();
        }
    }

    // A loop switch or an ending stinger owns the level until it is done
    private void ApplyDuck()
    {
        if (_nextClip == null && !_stingerPlaying)
        {
            _musicTarget = DuckTarget;
        }
    }

    // Fades the music out and, after the delay, plays the clip once on the music source.
    // The delay lets the ending's event sound (door, bomb, alarm...) be heard first.
    public static void PlayStinger(AudioClip clip, float delay)
    {
        if (instance != null && clip != null)
        {
            instance.StopAllCoroutines();
            instance.StartCoroutine(instance.StingerRoutine(clip, delay));
        }
    }

    private IEnumerator StingerRoutine(AudioClip clip, float delay)
    {
        _stingerPlaying = true;
        _queuedMusic = null;
        _nextClip = null;
        _musicTarget = 0f;
        yield return new WaitForSecondsRealtime(delay);

        // Clear the stage: a long event sound (alarm, teleport) fades out quickly under the stinger
        for (float t = 0f; t < EffectsFadeTime; t += Time.unscaledDeltaTime)
        {
            effectsSource.volume = _sfxVolume * (1f - t / EffectsFadeTime);
            yield return null;
        }
        effectsSource.Stop();
        effectsSource.volume = _sfxVolume;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = false;
        _musicLevel = _musicTarget = 1f;
        audioSource.volume = _musicVolume;
        audioSource.Play();

        yield return new WaitWhile(() => audioSource.isPlaying);
        _stingerPlaying = false;

        // The next scene asked for music while the stinger played: fade it in now
        if (_queuedMusic != null)
        {
            _musicLevel = 0f;
            StartLoop(_queuedMusic);
            _queuedMusic = null;
        }
    }

    //Mute-Unmute continuous sounds or musics
    public void ToggleMusic()
    {
        audioSource.mute = !audioSource.mute;
        PlayerPrefs.SetInt(MusicMutedKey, audioSource.mute ? 1 : 0);
    }

    //Mute-Unmute sounds of effects
    public void ToggleEffects()
    {
        effectsSource.mute = !effectsSource.mute;
        PlayerPrefs.SetInt(SfxMutedKey, effectsSource.mute ? 1 : 0);
    }

    #region UI Sounds
    // Every button in a loaded scene clicks, so menus need no per-button setup
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // An old instance is still alive for one frame after a newer one replaces it
        if (instance != this || uiClick == null)
            return;

        // Added after the scene's own calls, so the SFX toggle clicks only when it turns sound back on
        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (button.gameObject.scene == scene)
            {
                button.onClick.AddListener(PlayClick);
            }
        }
    }

    private void PlayClick()
    {
        _lastClickTime = Time.unscaledTime;
        effectsSource.PlayOneShot(uiClick);
    }

    // A tick when keyboard or gamepad moves the selection to another control
    private void UpdateSelectionSound()
    {
        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (selected == _lastSelected)
            return;

        bool moved = _lastSelected != null && selected != null;
        bool mouse = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool afterClick = Time.unscaledTime - _lastClickTime < 0.15f;
        _lastSelected = selected;

        if (moved && !mouse && !afterClick && uiMove != null)
        {
            effectsSource.PlayOneShot(uiMove, uiMoveVolume);
        }
    }
    #endregion
}
