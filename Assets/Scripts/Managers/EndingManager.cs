using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shows the ending page over the game. With a Run in the scene the page is an overlay:
// pass (or wait) and the screen fades straight back to bed, without loading a scene.
public class EndingManager : MonoBehaviour
{
    [SerializeField] private TMP_Text endingName;
    [SerializeField] private TMP_Text endingText;
    [SerializeField] private Image endingImage;

    [SerializeField] private GameObject endingPage;

    [Header("Overlay")]
    [Tooltip("Pass presses are ignored for this long, so a jump press doesn't skip the page")]
    [SerializeField] private float minShowTime = 0.6f;
    [Tooltip("The next run starts by itself after this many seconds (0: wait for the pass button)")]
    [SerializeField] private float autoContinueTime = 3f;
    [Tooltip("Added to the wait for every word of the ending text, so a long text can be read (0: flat wait)")]
    [SerializeField] private float autoContinuePerWord = 0.25f;
    [SerializeField] private Color changeTextColor = new Color(0.62f, 0.9f, 1f, 1f);

    private float _shownAt;
    private float _autoContinueAfter;
    private bool _continuing;

    private static EndingManager _instance;
    public static EndingManager Instance { get => _instance; }

    public bool IsEndingActive => endingPage.activeSelf;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        InputManager.Instance.OnPassButtonPressed += Instance_OnPassButtonPressed;
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
        if (InputManager.Instance != null) InputManager.Instance.OnPassButtonPressed -= Instance_OnPassButtonPressed;
    }

    private void Update()
    {
        // Game time, so the page waits while the game is paused
        if (IsEndingActive && autoContinueTime > 0f && Time.time - _shownAt >= _autoContinueAfter)
        {
            Continue();
        }
    }

    private void Instance_OnPassButtonPressed()
    {
        if (IsEndingActive && Time.time - _shownAt >= minShowTime)
        {
            Continue();
        }
    }

    // The one way to start an ending. Ignored while another ending is on screen or the run is over.
    public void Trigger(EndingsScriptableObject ending, AudioClip sound)
    {
        if (ending == null || IsEndingActive || _continuing) return;
        if (Run.Instance != null && !Run.Instance.IsRunning) return;

        AudioManager.PlaySfx(sound);
        SetEndingPage(ending);
        ActivateEnding();
    }

    public void SetEndingPage(EndingsScriptableObject ending)
    {
        endingName.text = ending.EndingName;
        endingText.text = ending.EndingText;
        endingImage.sprite = ending.EndingSprite;

        int words = string.IsNullOrEmpty(ending.EndingText) ? 0 : ending.EndingText.Split(' ').Length;
        _autoContinueAfter = autoContinueTime + words * autoContinuePerWord;

        ending.IsGathered = true;

        if (ending.Unlocks != null)
        {
            foreach (string flag in ending.Unlocks) WorldFlags.Set(flag);
        }

        // "What changed": the ship remembers this ending in the next runs
        if (!string.IsNullOrEmpty(ending.ChangeText))
        {
            endingText.text += $"\n<size=80%><color=#{ColorUtility.ToHtmlStringRGB(changeTextColor)}>{ending.ChangeText}</color></size>";
        }

        // The ending's short music phrase, after its event sound (door, bomb...) has hit
        AudioManager.PlayStinger(ending.Stinger, ending.StingerDelay);
    }

    public void ActivateEnding()
    {
        if (DialogManager.Instance != null) DialogManager.Instance.CloseDialog();
        if (Run.Instance != null) Run.Instance.End();

        // Stop the player so they can't walk into another ending behind the page
        InputManager.Instance.IsMovable = false;
        endingPage.SetActive(true);
        _shownAt = Time.time;
    }

    private void Continue()
    {
        if (_continuing) return;
        _continuing = true;

        if (Run.Instance == null)
        {
            // No run in this scene: the 1.0 flow, on to the next scene
            SceneFader.Load(SceneManager.GetActiveScene().buildIndex + 1);
            return;
        }

        SceneFader.FadeThrough(() =>
        {
            endingPage.SetActive(false);
            _continuing = false;
            Run.Instance.ResetRun();
        });
    }
}
