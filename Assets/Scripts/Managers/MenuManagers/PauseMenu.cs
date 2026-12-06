using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Escape pauses the game: time stops, player and dialog input is ignored and the music ducks.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pauseUI;
    [SerializeField] private GameObject _optionsUI;
    [Tooltip("Selected when the pause menu opens, for keyboard and gamepad")]
    [SerializeField] private GameObject _firstSelected;
    [SerializeField] private GameObject _optionsFirstSelected;

    private bool _paused;

    private void Start()
    {
        InputManager.Instance.OnPausePressed += OnPausePressed;
    }

    private void OnDestroy()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnPausePressed -= OnPausePressed;
        }

        // Never leave time stopped for the next scene
        Time.timeScale = 1f;
    }

    private void OnPausePressed()
    {
        // In the options, Escape closes them first (OptionsMenuManager)
        if (_optionsUI.activeSelf) return;

        SetPaused(!_paused);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void OpenOptions()
    {
        _pauseUI.SetActive(false);
        _optionsUI.SetActive(true);
        EventSystem.current.SetSelectedGameObject(_optionsFirstSelected);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }

    private void SetPaused(bool paused)
    {
        _paused = paused;
        Time.timeScale = paused ? 0f : 1f;
        InputManager.Instance.IsPaused = paused;
        _pauseUI.SetActive(paused);

        // Stay ducked if the game was paused during a dialog
        bool dialogOpen = DialogManager.Instance != null && DialogManager.Instance.IsOpen;
        AudioManager.SetMusicDucked(paused || dialogOpen);

        EventSystem.current.SetSelectedGameObject(paused ? _firstSelected : null);
    }
}
