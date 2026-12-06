using TMPro;
using UnityEngine;

// Shows the keyboard or the gamepad version of a button prompt, following the device the player last used.
// Works on a SpriteRenderer (sprites) or a TMP text (texts); leave the other pair empty.
public class DeviceSwap : MonoBehaviour
{
    [SerializeField] private Sprite keyboardSprite;
    [SerializeField] private Sprite gamepadSprite;
    [SerializeField] private string keyboardText;
    [SerializeField] private string gamepadText;

    private SpriteRenderer _renderer;
    private TMP_Text _text;
    private bool _gamepad;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        Show(UsingGamepad());
    }

    private void Update()
    {
        bool gamepad = UsingGamepad();
        if (gamepad != _gamepad) Show(gamepad);
    }

    private static bool UsingGamepad()
    {
        return InputManager.Instance != null && InputManager.Instance.UsingGamepad;
    }

    private void Show(bool gamepad)
    {
        _gamepad = gamepad;

        if (_renderer != null && keyboardSprite != null && gamepadSprite != null)
        {
            _renderer.sprite = gamepad ? gamepadSprite : keyboardSprite;
        }

        if (_text != null && !string.IsNullOrEmpty(keyboardText) && !string.IsNullOrEmpty(gamepadText))
        {
            _text.text = gamepad ? gamepadText : keyboardText;
        }
    }
}
