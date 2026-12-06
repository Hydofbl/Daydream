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

    private float _musicVolume = 1f;
    private float _musicLevel = 1f;
    private float _musicTarget = 1f;

    private GameObject _lastSelected;
    private float _lastClickTime;

    //Makes AudioManager Object not destroyed on scene changes
    private void Awake()
    {
        // Keep the newest one: the menu buttons that come back with the main menu scene point at it.
        if (instance != null && instance != this)
        {
            Destroy(instance.gameObject);
        }
        instance = this;

        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.3f);
        _musicVolume = audioSource.volume;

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

    //For playing effects just once
    public void PlaySound(AudioClip clip)
    {
        effectsSource.PlayOneShot(clip);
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
        // A new scene always starts with full, unducked music and no pending stinger
        StopAllCoroutines();
        _musicTarget = 1f;

        if (audioSource.clip == clip && audioSource.isPlaying)
            return;

        _musicLevel = 1f;
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
    }

    // Lowers the music under dialog so the text sounds and SFX come through
    public static void SetMusicDucked(bool ducked)
    {
        if (instance != null)
        {
            instance._musicTarget = ducked ? instance.duckedLevel : 1f;
        }
    }

    // Fades the music out and plays the clip once on the music source.
    // The next scene's PlayMusic switches back to its loop.
    public static void PlayStinger(AudioClip clip, float delay = 0.8f)
    {
        if (instance != null && clip != null)
        {
            instance.StopAllCoroutines();
            instance.StartCoroutine(instance.StingerRoutine(clip, delay));
        }
    }

    private IEnumerator StingerRoutine(AudioClip clip, float delay)
    {
        _musicTarget = 0f;
        yield return new WaitForSecondsRealtime(delay);

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.loop = false;
        _musicLevel = _musicTarget = 1f;
        audioSource.volume = _musicVolume;
        audioSource.Play();
    }

    //Mute-Unmute continuous sounds or musics
    public void ToggleMusic()
    {
        audioSource.mute = !audioSource.mute;
    }

    //Mute-Unmute sounds of effects
    public void ToggleEffects()
    {
        effectsSource.mute = !effectsSource.mute;
    }

    #region UI Sounds
    // Every button in a loaded scene clicks, so menus need no per-button setup
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // An old instance is still alive for one frame after a newer one replaces it
        if (instance != this || uiClick == null)
            return;

        foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (button.gameObject.scene != scene || PlaysOwnSound(button))
                continue;

            button.onClick.AddListener(PlayClick);
        }
    }

    // The sound effects toggle plays its own sound before muting
    private static bool PlaysOwnSound(Button button)
    {
        for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
        {
            if (button.onClick.GetPersistentMethodName(i) == nameof(PlaySound))
                return true;
        }
        return false;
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
