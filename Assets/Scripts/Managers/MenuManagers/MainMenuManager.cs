using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject _mainMenuUI;
    [SerializeField] private GameObject _optionsUI;
    [Tooltip("Selected when the options open, for keyboard and gamepad")]
    [SerializeField] private GameObject _optionsFirstSelected;

    //Starts New Game
    public void StartNewGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void GoToEndings()
    {
        SceneManager.LoadScene("EndingsShowcaseScene");
    }

    //Opens Options Menu
    public void OpenOptions()
    {
        _optionsUI.SetActive(true);
        // Hide the menu so keyboard/gamepad navigation stays inside the options
        _mainMenuUI.SetActive(false);
        EventSystem.current.SetSelectedGameObject(_optionsFirstSelected);
    }

    //Closes Game
    public void ExitGame()
    {
        Application.Quit();
    }
}
