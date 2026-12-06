using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CollectibleItemTypes
{
    None,
    RedKeyCard,
    BlueKeyCard,
    GreenKeyCard,
    Bomb,
    CaptainsKeyCard,
}

public class UseItemInteraction : MonoBehaviour, IInteractables
{
    public CollectibleItemTypes NeededItemType;
    public bool IsUsed;
    public BoxCollider2D CollisionCollider;
    public AudioClip UseSound;

    private Animator _animator;

    private void Start()
    {
        _animator = GetComponent<Animator>();
    }

    public bool CanInteract()
    {
        // Check if it did not used or inventory contains the needed item type
        if (NeededItemType != CollectibleItemTypes.None)
            return !IsUsed && InventoryManager.Instance.Has(NeededItemType);
        else
            return !IsUsed;
    }

    public void Interact()
    {
        // Interact
        IsUsed = true;

        // Remove the item from the inventory
        InventoryManager.Instance.Consume(NeededItemType);

        AudioManager.PlaySfx(UseSound);
        CameraShake.Shake(0.05f, 0.15f);

        // User Trigger
        _animator.SetTrigger("Use");

        // Make door's and similar object's collision colliders disable
        if(CollisionCollider != null)
        {
            CollisionCollider.enabled = false;
        }
    }
}
