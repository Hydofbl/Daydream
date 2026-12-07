using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour, IResettable
{
    public GameObject InventoryParent;

    [Header("Panel")]
    [Tooltip("Frame behind the icons. Hidden while the inventory is empty and sized to the icons.")]
    [SerializeField] private RectTransform inventoryPanel;
    [SerializeField] private float iconWidth = 50f;
    [SerializeField] private float iconSpacing = 15f;
    [SerializeField] private float panelPadding = 56f;

    [Header("Drop")]
    [SerializeField] private AudioClip dropSound;
    [Tooltip("Ground under the player, where dropped items land")]
    [SerializeField] private LayerMask groundLayer = 1 << 6;
    [Tooltip("Height of a dropped item's center above the ground")]
    [SerializeField] private float dropHeight = 0.2f;

    // A picked up item (its world pickup and its inventory icon)
    public event System.Action<CollectibleObject, GameObject> ItemAdded;

    public Dictionary<CollectibleItemTypes, GameObject> PlayerInventoryDict = new Dictionary<CollectibleItemTypes, GameObject>();

    // Pickup order and where each item came from, so it can be dropped back into the world
    private readonly List<(CollectibleItemTypes type, CollectibleObject source)> _items = new List<(CollectibleItemTypes, CollectibleObject)>();

    private Transform _player;

    private static InventoryManager _instance;
    public static InventoryManager Instance { get => _instance; }

    public int HeavyCount
    {
        get
        {
            int count = 0;
            foreach (var item in _items)
            {
                if (item.source != null && item.source.IsHeavy) count++;
            }
            return count;
        }
    }

    private void Awake()
    {
        if(_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }
        _instance = this;
    }

    private void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        InputManager.Instance.OnDropPressed += DropOne;

        RefreshPanel();
    }

    private void OnDestroy()
    {
        if (_instance == this) _instance = null;
        if (InputManager.Instance != null) InputManager.Instance.OnDropPressed -= DropOne;
    }

    public bool Has(CollectibleItemTypes type)
    {
        return PlayerInventoryDict.ContainsKey(type);
    }

    // Removes the item and its inventory icon. Does nothing if the player doesn't have it.
    public void Consume(CollectibleItemTypes type)
    {
        if (PlayerInventoryDict.TryGetValue(type, out GameObject item))
        {
            Destroy(item);
            PlayerInventoryDict.Remove(type);
            _items.RemoveAll(i => i.type == type);
            RefreshPanel();
        }
    }

    public void AddInventory(CollectibleItemTypes type, GameObject item, CollectibleObject source = null)
    {
        // The same item twice (should not happen): keep the first one
        if (PlayerInventoryDict.ContainsKey(type))
        {
            Destroy(item);
            return;
        }

        item.transform.SetParent(InventoryParent.transform, false);
        PlayerInventoryDict.Add(type, item);
        _items.Add((type, source));
        RefreshPanel();
        StartCoroutine(PopIn(item.transform));
        ItemAdded?.Invoke(source, item);
    }

    // Drop button: the last heavy item picked up, or else the last item.
    // It lands on the ground under the player and can be picked up again.
    public void DropOne()
    {
        int index = _items.FindLastIndex(i => i.source != null && i.source.IsHeavy);
        if (index < 0) index = _items.FindLastIndex(i => i.source != null);
        if (index < 0) return;

        var (type, source) = _items[index];
        Consume(type);

        Vector3 position = _player.position;
        RaycastHit2D hit = Physics2D.Raycast(_player.position, Vector2.down, 20f, groundLayer);
        if (hit.collider != null) position = (Vector3)hit.point + Vector3.up * dropHeight;
        source.DropAt(position);

        AudioManager.PlaySfx(dropSound);
    }

    public void ResetForRun()
    {
        foreach (GameObject icon in PlayerInventoryDict.Values)
        {
            if (icon != null) Destroy(icon);
        }
        PlayerInventoryDict.Clear();
        _items.Clear();
        RefreshPanel();
    }

    // New icons grow past full size and settle back, so a pickup is easy to notice
    private IEnumerator PopIn(Transform icon)
    {
        const float duration = 0.25f;
        Vector3 baseScale = icon.localScale;
        for (float t = 0f; t < duration && icon != null; t += Time.unscaledDeltaTime)
        {
            float k = t / duration;
            float scale = k < 0.6f ? Mathf.Lerp(0f, 1.25f, k / 0.6f) : Mathf.Lerp(1.25f, 1f, (k - 0.6f) / 0.4f);
            icon.localScale = baseScale * scale;
            yield return null;
        }
        if (icon != null) icon.localScale = baseScale;
    }

    private void RefreshPanel()
    {
        if (inventoryPanel == null) return;

        int count = PlayerInventoryDict.Count;
        inventoryPanel.gameObject.SetActive(count > 0);
        inventoryPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
            panelPadding + count * iconWidth + Mathf.Max(0, count - 1) * iconSpacing);
    }
}
