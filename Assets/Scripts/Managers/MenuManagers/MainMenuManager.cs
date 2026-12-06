using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuUI;
    [SerializeField] private GameObject _optionsUI;
    [Tooltip("Selected when the options open, for keyboard and gamepad")]
    [SerializeField] private GameObject _optionsFirstSelected;
    [SerializeField] private GameObject _creditsUI;
    [SerializeField] private GameObject _creditsFirstSelected;
    [Tooltip("Selected again when the credits close")]
    [SerializeField] private GameObject _creditsButton;
    [Tooltip("Hidden in the browser build, where a game cannot close itself")]
    [SerializeField] private GameObject _exitButton;

    private void Start()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer) _exitButton.SetActive(false);
    }

    //Starts New Game
    public void StartNewGame()
    {
        SceneFader.Load(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void GoToEndings()
    {
        SceneFader.Load("EndingsShowcaseScene");
    }

    //Opens Options Menu
    public void OpenOptions()
    {
        _optionsUI.SetActive(true);
        // Hide the menu so keyboard/gamepad navigation stays inside the options
        _mainMenuUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_optionsFirstSelected);
    }

    public void OpenCredits()
    {
        _creditsUI.SetActive(true);
        _mainMenuUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_creditsFirstSelected);
    }

    // The credits' back button, Escape and the gamepad's back button (CloseOnBack) land here
    public void CloseCredits()
    {
        _mainMenuUI.SetActive(true);
        _creditsUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_creditsButton);
    }

    //Closes Game
    public void ExitGame()
    {
        Application.Quit();
    }
}
