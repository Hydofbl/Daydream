using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public GameObject InventoryParent;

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
        }
    }

    public void AddInventory(CollectibleItemTypes type, GameObject item)
    {
        item.transform.SetParent(InventoryParent.transform, false);
        PlayerInventoryDict.Add(type, item);
    }
}
