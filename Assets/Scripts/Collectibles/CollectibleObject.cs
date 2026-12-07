using UnityEngine;

// A pickup in the world. Picking it up only hides it, so it can be dropped again
// and every new run puts it back where it was.
public class CollectibleObject : MonoBehaviour, IResettable
{
    public CollectibleItemTypes ItemType;

    public GameObject ItemPrefab;

    public AudioClip CollectSound;

    [Tooltip("Heavy items lower the jump (see PlayerMovement)")]
    public bool IsHeavy;

    private const float DropPickupDelay = 0.6f;

    private bool _saved;
    private Vector3 _startPosition;
    private bool _startActive;
    private string _startTag;
    private float _blockedUntil;

    // A dropped item lying under the player isn't picked up again at once
    public bool CanCollect => Time.time >= _blockedUntil;

    private void Awake()
    {
        SaveStartState();
    }

    private void SaveStartState()
    {
        if (_saved) return;
        _saved = true;
        _startPosition = transform.position;
        _startActive = gameObject.activeSelf;
        _startTag = gameObject.tag;
    }

    public void Collect()
    {
        AudioManager.PlaySfx(CollectSound);

        GameObject collectedItem = Instantiate(ItemPrefab);
        InventoryManager.Instance.AddInventory(ItemType, collectedItem, this);

        gameObject.SetActive(false);
    }

    public void DropAt(Vector3 position)
    {
        transform.position = position;
        gameObject.tag = _startTag;
        gameObject.SetActive(true);
        _blockedUntil = Time.time + DropPickupDelay;
    }

    public void ResetForRun()
    {
        // Never woke up (inactive since the scene loaded): already in its start state
        if (!_saved) return;

        transform.position = _startPosition;
        gameObject.tag = _startTag;
        gameObject.SetActive(_startActive);
        _blockedUntil = 0f;
    }
}
