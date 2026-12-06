using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class OptionsMenuManager : MonoBehaviour
{
    // An icon button that shows whether its setting is on or off
    [System.Serializable]
    private class ToggleIcon
    {
        public Button Button;
        public Sprite On, OnSelected, Off, OffSelected;

        public void Show(bool isOn)
        {
            Button.image.sprite = isOn ? On : Off;

            SpriteState state = Button.spriteState;
            state.highlightedSprite = state.selectedSprite = isOn ? OnSelected : OffSelected;
            state.pressedSprite = isOn ? Off : On;
            Button.spriteState = state;

            // The button only reads its sprite state on its next state change, so update the selected look now
            bool selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == Button.gameObject;
            Button.image.overrideSprite = selected ? state.selectedSprite : null;
        }
    }

    [Header("Set Slider")]
    [SerializeField] private Slider _soundSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    [Header("Toggles")]
    [SerializeField] private ToggleIcon _musicToggle;
    [SerializeField] private ToggleIcon _sfxToggle;
    [SerializeField] private ToggleIcon _fullscreenToggle;
    [SerializeField] private ToggleIcon _shakeToggle;

    [SerializeField] private GameObject _mainMenuUI;
    [SerializeField] private GameObject _optionsUI;
    [Tooltip("Selected again when the options close, for keyboard and gamepad")]
    [SerializeField] private GameObject _optionsButton;

    private void Start()
    {
        // Show the saved values, then listen for changes
        AudioManager audio = AudioManager.instance;
        if (audio == null) return;   // a gameplay scene started directly in the editor
        _soundSlider.SetValueWithoutNotify(AudioListener.volume);
        _musicSlider.SetValueWithoutNotify(audio.MusicVolume);
        _sfxSlider.SetValueWithoutNotify(audio.SfxVolume);

        _soundSlider.onValueChanged.AddListener(audio.ChangeMasterVolume);
        _musicSlider.onValueChanged.AddListener(audio.SetMusicVolume);
        _sfxSlider.onValueChanged.AddListener(audio.SetSfxVolume);
    }

    // Every time the options open: the window mode can also change with Alt+Enter
    private void OnEnable()
    {
        if (AudioManager.instance == null) return;

        _musicToggle.Show(!AudioManager.instance.MusicMuted);
        _sfxToggle.Show(!AudioManager.instance.SfxMuted);
        _fullscreenToggle.Show(Screen.fullScreen);
        _shakeToggle.Show(CameraShake.Enabled);
    }

    // Escape or the gamepad's back button closes the options
    private void Update()
    {
        bool back = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                    || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
        if (back) CloseOptions();
    }

    //Toggle Music
    public void ToggleMusic()
    {
        AudioManager.instance.ToggleMusic();
        _musicToggle.Show(!AudioManager.instance.MusicMuted);
    }

    //Toggle Effect
    public void ToggleEffects()
    {
        AudioManager.instance.ToggleEffects();
        _sfxToggle.Show(!AudioManager.instance.SfxMuted);
    }

    // Screen.fullScreen only changes on the next frame, so keep the new value here
    public void ToggleFullscreen()
    {
        bool fullscreen = !Screen.fullScreen;
#if UNITY_WEBGL
        Screen.fullScreen = fullscreen;
#else
        if (fullscreen)
        {
            Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
        }
        else
        {
            // The largest whole multiple of the 640x360 pixel art that fits with the title bar and taskbar,
            // so every art pixel stays the same size (1280x720 on a 1080p screen)
            int scale = Mathf.Max(1, (Display.main.systemHeight - 120) / 360);
            Screen.SetResolution(640 * scale, 360 * scale, FullScreenMode.Windowed);
        }
#endif
        _fullscreenToggle.Show(fullscreen);
    }

    public void ToggleScreenShake()
    {
        CameraShake.Enabled = !CameraShake.Enabled;
        _shakeToggle.Show(CameraShake.Enabled);
    }

    //Closes Options Menu
    public void CloseOptions()
    {
        PlayerPrefs.Save();
        _mainMenuUI.SetActive(true);
        _optionsUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_optionsButton);
    }
}
