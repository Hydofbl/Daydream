using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Fades the screen to black, loads the scene and fades back in.
// Builds its own overlay on first use, so no scene needs any setup.
public class SceneFader : MonoBehaviour
{
    private const float FadeTime = 0.35f;

    private static SceneFader _instance;

    private Canvas _canvas;
    private Image _black;
    private bool _busy;

    public static void Load(string sceneName) => Get().Begin(() => SceneManager.LoadScene(sceneName));

    public static void Load(int buildIndex) => Get().Begin(() => SceneManager.LoadScene(buildIndex));

    // Fade to black, run the action (e.g. reset the run in the same scene), fade back in
    public static void FadeThrough(System.Action action) => Get().Begin(action);

    private static SceneFader Get()
    {
        if (_instance == null)
        {
            var go = new GameObject("SceneFader");
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<SceneFader>();

            _instance._canvas = go.AddComponent<Canvas>();
            _instance._canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _instance._canvas.sortingOrder = 1000;
            _instance._canvas.enabled = false;
            go.AddComponent<GraphicRaycaster>();

            var black = new GameObject("Black", typeof(RectTransform));
            black.transform.SetParent(go.transform, false);
            var rect = (RectTransform)black.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            _instance._black = black.AddComponent<Image>();
            _instance._black.color = Color.clear;
        }
        return _instance;
    }

    // A second request while fading (a double click, a held key) is ignored
    private void Begin(System.Action load)
    {
        if (!_busy)
        {
            StartCoroutine(Fade(load));
        }
    }

    private IEnumerator Fade(System.Action load)
    {
        _busy = true;
        _canvas.enabled = true;   // the black image also blocks mouse clicks while it is up

        // No more menu input on the way out
        EventSystem events = EventSystem.current;
        if (events != null) events.enabled = false;

        yield return SetAlpha(0f, 1f);

        // The pause menu may have stopped time
        Time.timeScale = 1f;
        load();
        yield return null;   // let the new scene run its Start first

        // Still here when the scene stayed (FadeThrough): give it its input back
        if (events != null) events.enabled = true;

        yield return SetAlpha(1f, 0f);
        _canvas.enabled = false;
        _busy = false;
    }

    // Real time, so it also runs while the game is paused
    private IEnumerator SetAlpha(float from, float to)
    {
        for (float t = 0f; t < FadeTime; t += Time.unscaledDeltaTime)
        {
            _black.color = new Color(0f, 0f, 0f, Mathf.Lerp(from, to, t / FadeTime));
            yield return null;
        }
        _black.color = new Color(0f, 0f, 0f, to);
    }
}
