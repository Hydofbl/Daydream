using UnityEngine;

// Saved as numbers in scenes and prefabs: add new items at the end only
public enum CollectibleItemTypes
{
    None,
    RedKeyCard,
    BlueKeyCard,
    GreenKeyCard,
    Bomb,
    CaptainsKeyCard,
    Sandwich,
}

public class UseItemInteraction : MonoBehaviour, IInteractables, IResettable
{
    public CollectibleItemTypes NeededItemType;
    public bool IsUsed;
    public BoxCollider2D CollisionCollider;
    public AudioClip UseSound;

    private Animator _animator;
    private bool _startUsed;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _startUsed = IsUsed;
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

    // Already open when the run starts (a flag the ship remembers): no sound, no animation
    public void OpenInstantly()
    {
        IsUsed = true;
        if (CollisionCollider != null) CollisionCollider.enabled = false;

        if (_animator == null || !_animator.isActiveAndEnabled) return;

        // The open pose is the end of the "...Opening" clip
        foreach (AnimationClip clip in _animator.runtimeAnimatorController.animationClips)
        {
            int state = Animator.StringToHash(clip.name);
            if (clip.name.Contains("Opening") && _animator.HasState(0, state))
            {
                _animator.Play(state, 0, 1f);
                return;
            }
        }
        _animator.SetTrigger("Use");
    }

    public void ResetForRun()
    {
        IsUsed = _startUsed;
        if (CollisionCollider != null) CollisionCollider.enabled = !_startUsed;

        // Back to the default (closed) state of the animator
        if (_animator == null || !_animator.isActiveAndEnabled) return;
        _animator.Rebind();
        _animator.Update(0f);
    }
}
