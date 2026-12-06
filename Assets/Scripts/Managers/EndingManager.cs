using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndingManager : MonoBehaviour
{
    [SerializeField] private TMP_Text endingName;
    [SerializeField] private TMP_Text endingText;
    [SerializeField] private Image endingImage;

    [SerializeField] private GameObject endingPage;

    private static EndingManager _instance;
    public static EndingManager Instance { get => _instance; }

    private void Start()
    {
        if(_instance != null && _instance != this)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;
        }

        InputManager.Instance.OnPassButtonPressed += Instance_OnPassButtonPressed;
    }

    private void Instance_OnPassButtonPressed()
    {
        if(endingPage.activeSelf)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void SetEndingPage(EndingsScriptableObject ending)
    {
        endingName.text = ending.EndingName;
        endingText.text = ending.EndingText;
        endingImage.sprite = ending.EndingSprite;

        ending.IsGathered = true;

        // The ending's short music phrase, after its event sound (door, bomb...) has hit
        AudioManager.PlayStinger(ending.Stinger, ending.StingerDelay);
    }

    public void ActivateEnding()
    {
        // Stop the player so they can't walk into another ending behind the page
        InputManager.Instance.IsMovable = false;
        endingPage.SetActive(true);
    }
}
