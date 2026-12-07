using System.Collections;
using TMPro;
using UnityEngine;

// A line with the main controls at the start of the game. Fades in, stays a while, fades out.
// Shows the keys of the device the player last used.
public class ControlsHint : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private float delay = 0.8f;
    [SerializeField] private float showTime = 7f;
    [SerializeField] private float fadeTime = 0.6f;

    private const string Keyboard =
        "<color=#ffd98a>A D</color>  MOVE      <color=#ffd98a>SPACE</color>  JUMP      " +
        "<color=#ffd98a>E</color>  INTERACT      <color=#ffd98a>Q</color>  DROP      <color=#ffd98a>ESC</color>  PAUSE";

    private const string Pad =
        "<color=#ffd98a>STICK</color>  MOVE      <color=#ffd98a>A</color>  JUMP      " +
        "<color=#ffd98a>X</color>  INTERACT      <color=#ffd98a>Y</color>  DROP      <color=#ffd98a>START</color>  PAUSE";

    private CanvasGroup _group;

    // Game time: the hint waits while the game is paused
    private IEnumerator Start()
    {
        _group = gameObject.AddComponent<CanvasGroup>();
        _group.alpha = 0f;
        _group.blocksRaycasts = false;

        yield return new WaitForSeconds(delay);
        yield return Fade(0f, 1f);
        yield return new WaitForSeconds(showTime);
        yield return Fade(1f, 0f);
        gameObject.SetActive(false);
    }

    private void Update()
    {
        bool gamepad = InputManager.Instance != null && InputManager.Instance.UsingGamepad;
        text.text = gamepad ? Pad : Keyboard;
    }

    private IEnumerator Fade(float from, float to)
    {
        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            _group.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        _group.alpha = to;
    }
}
