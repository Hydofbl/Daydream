using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Makes carried weight readable, so a shorter jump doesn't look like a bug:
// a "HEAVY!" popup over the player (with the drop key the first few times), a thud,
// a weight badge on heavy inventory icons and a puff of dust when jumping with weight.
public class HeavyItemFeedback : MonoBehaviour, IResettable
{
    [SerializeField] private AudioClip heavySound;

    [Header("Popup")]
    [SerializeField] private Color popupColor = new Color(1f, 0.42f, 0.35f, 1f);
    [SerializeField] private Color keyColor = new Color(1f, 0.85f, 0.54f, 1f);
    [SerializeField] private float popupFontSize = 48f;
    [SerializeField] private float popupTime = 1.6f;
    [Tooltip("The drop key is shown with this many heavy pickups per game session")]
    [SerializeField] private int dropHintCount = 3;

    [Header("Dust")]
    [SerializeField] private Color dustColor = new Color(0.36f, 0.33f, 0.4f, 0.95f);

    private const float PixelsPerUnit = 32f;
    private static int _dropHintsShown;

    private Transform _player;
    private PlayerMovement _movement;
    private SpriteRenderer _playerSprite;
    private RectTransform _canvas;
    private TextMeshProUGUI _popup;
    private Coroutine _popupRoutine;
    private Sprite _pixel;
    private Sprite _weight;

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        _movement = _player.GetComponent<PlayerMovement>();
        _playerSprite = _player.GetComponent<SpriteRenderer>();
        _canvas = (RectTransform)InventoryManager.Instance.InventoryParent.GetComponentInParent<Canvas>().rootCanvas.transform;

        _pixel = MakeSprite(new[] { "w" });
        _weight = MakeSprite(new[]
        {
            "...ooo...",
            "..o...o..",
            "..o...o..",
            ".ooooooo.",
            ".owwwwwo.",
            "owwwwwwwo",
            "owwwwwwwo",
            "owwwwwwwo",
            "ooooooooo",
        });

        _popup = MakePopup();

        _movement.Jumped += OnJumped;
        InventoryManager.Instance.ItemAdded += OnItemAdded;
    }

    private void OnDestroy()
    {
        if (_movement != null) _movement.Jumped -= OnJumped;
        if (InventoryManager.Instance != null) InventoryManager.Instance.ItemAdded -= OnItemAdded;
    }

    public void ResetForRun()
    {
        if (_popupRoutine != null) StopCoroutine(_popupRoutine);
        if (_popup != null) _popup.gameObject.SetActive(false);
    }

    private void OnItemAdded(CollectibleObject source, GameObject icon)
    {
        if (source == null || !source.IsHeavy) return;

        AddBadge(icon);
        AudioManager.PlaySfx(heavySound);

        int heavy = InventoryManager.Instance.HeavyCount;
        string text = heavy >= 2 ? "VERY HEAVY!" : "HEAVY!";
        if (_dropHintsShown < dropHintCount)
        {
            _dropHintsShown++;
            bool gamepad = InputManager.Instance != null && InputManager.Instance.UsingGamepad;
            text += $"\n<size=70%><color=#{ColorUtility.ToHtmlStringRGB(keyColor)}>{(gamepad ? "Y" : "Q")}</color>  DROP</size>";
        }

        if (_popupRoutine != null) StopCoroutine(_popupRoutine);
        _popupRoutine = StartCoroutine(Popup(text));
    }

    // A small weight in the corner of the inventory icon
    private void AddBadge(GameObject icon)
    {
        var badge = new GameObject("WeightBadge", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)badge.transform;
        rect.SetParent(icon.transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(6f, -6f);
        rect.sizeDelta = new Vector2(28f, 28f);
        var image = badge.GetComponent<Image>();
        image.sprite = _weight;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private IEnumerator Popup(string text)
    {
        _popup.text = text;
        _popup.gameObject.SetActive(true);

        for (float t = 0f; t < popupTime; t += Time.deltaTime)
        {
            // Follows the player's head, rises a little and fades at the end
            Vector3 screen = Camera.main.WorldToScreenPoint(_player.position + Vector3.up * 1.1f);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas, screen, null, out Vector2 local);
            _popup.rectTransform.anchoredPosition = local + Vector2.up * (30f * t / popupTime);
            _popup.alpha = Mathf.Clamp01((popupTime - t) / 0.4f);
            yield return null;
        }

        _popup.gameObject.SetActive(false);
        _popupRoutine = null;
    }

    // Jumping with weight kicks up a little dust at the feet, more for more weight
    private void OnJumped(int heavy)
    {
        if (heavy <= 0) return;
        Vector3 feet = _player.position + Vector3.down * 0.75f;
        for (int i = 0; i < 2 + heavy * 2; i++)
        {
            StartCoroutine(Dust(feet, i % 2 == 0 ? -1f : 1f, i / 2));
        }
    }

    private IEnumerator Dust(Vector3 start, float side, int row)
    {
        var go = new GameObject("Dust");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _pixel;
        sr.color = dustColor;
        sr.sortingLayerID = _playerSprite.sortingLayerID;
        sr.sortingOrder = _playerSprite.sortingOrder + 1;
        go.transform.localScale = Vector3.one * (row == 0 ? 4f : 3f);

        Vector3 velocity = new Vector3(side * (1.6f + row * 0.9f), 0.6f + row * 0.4f, 0f);
        const float life = 0.35f;
        for (float t = 0f; t < life; t += Time.deltaTime)
        {
            Vector3 p = start + velocity * t;
            // Snap to the pixel grid like the rest of the art
            go.transform.position = new Vector3(Mathf.Round(p.x * PixelsPerUnit) / PixelsPerUnit, Mathf.Round(p.y * PixelsPerUnit) / PixelsPerUnit, 0f);
            sr.color = new Color(dustColor.r, dustColor.g, dustColor.b, dustColor.a * (1f - t / life));
            yield return null;
        }
        Destroy(go);
    }

    private TextMeshProUGUI MakePopup()
    {
        var go = new GameObject("HeavyPopup", typeof(RectTransform));
        go.transform.SetParent(_canvas, false);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.font = Resources.Load<TMP_FontAsset>("Fonts/alagard SDF");
        text.fontSize = popupFontSize;
        text.color = popupColor;
        text.alignment = TextAlignmentOptions.Bottom;
        text.raycastTarget = false;
        text.outlineWidth = 0.3f;
        text.outlineColor = new Color32(20, 16, 32, 255);
        text.rectTransform.sizeDelta = new Vector2(500f, 120f);
        text.rectTransform.pivot = new Vector2(0.5f, 0f);
        go.SetActive(false);
        return text;
    }

    // Tiny pixel sprites drawn in code: 'o' outline, 'w' fill
    private static Sprite MakeSprite(string[] rows)
    {
        int w = rows[0].Length, h = rows.Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                char c = rows[y][x];
                Color color = c == 'o' ? new Color32(24, 20, 36, 255) : c == 'w' ? new Color32(214, 214, 226, 255) : Color.clear;
                tex.SetPixel(x, h - 1 - y, color);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), PixelsPerUnit);
    }
}
