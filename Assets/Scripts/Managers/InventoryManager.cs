using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject InventoryParent;

    [Header("Panel")]
    [Tooltip("Frame behind the icons. Hidden while the inventory is empty and sized to the icons.")]
    [SerializeField] private RectTransform inventoryPanel;
    [SerializeField] private float iconWidth = 50f;
    [SerializeField] private float iconSpacing = 15f;
    [SerializeField] private float panelPadding = 56f;

    public int size;

    public Dictionary<CollectibleItemTypes, GameObject> PlayerInventoryDict = new Dictionary<CollectibleItemTypes, GameObject>(); 

    private static InventoryManager _instance;
    public static InventoryManager Instance { get => _instance; }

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

        RefreshPanel();
    }

    private void Update()
    {
        size = PlayerInventoryDict.Count;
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
            RefreshPanel();
        }
    }

    public void AddInventory(CollectibleItemTypes type, GameObject item)
    {
        item.transform.SetParent(InventoryParent.transform, false);
        PlayerInventoryDict.Add(type, item);
        RefreshPanel();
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
