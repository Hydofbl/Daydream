using System.Collections.Generic;
using UnityEngine;

public class InteractionDetector : MonoBehaviour, IResettable
{
    public GameObject InteractionKeyObj;
    public AudioClip LockedSound;
    public Color LockedPromptColor = new Color(1f, 0.45f, 0.45f, 0.75f);
    private SpriteRenderer _promptRenderer;
    private List<IInteractables> _interactablesInRange = new List<IInteractables>();

    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        InputManager.Instance.OnInteracting += OnInteracting;

        _promptRenderer = InteractionKeyObj.GetComponent<SpriteRenderer>();
    }

    // Show the E prompt while something is in range and the player is free to act (no dialog or ending page).
    // Tint it when the thing in front of the player can't be used yet (e.g. no keycard).
    private void Update()
    {
        bool show = _interactablesInRange.Count > 0 && InputManager.Instance.IsMovable;
        InteractionKeyObj.SetActive(show);

        if (show && _promptRenderer != null)
        {
            _promptRenderer.color = _interactablesInRange[0].CanInteract() ? Color.white : LockedPromptColor;
        }
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnInteracting -= OnInteracting;
    }

    // The player is back in bed: nothing from the last run is in reach
    public void ResetForRun() => _interactablesInRange.Clear();

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent(out IInteractables interactable))
        {
            _interactablesInRange.Add(interactable);
        }

        if(other.CompareTag("Collectible") && other.TryGetComponent(out CollectibleObject collectible) && collectible.CanCollect)
        {
            other.tag = "Usable";
            collectible.Collect();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.TryGetComponent(out IInteractables interactable))
        {
            _interactablesInRange.Remove(interactable);
        }
    }

    private void OnInteracting()
    {
        // E does nothing while a dialog or an ending page is open
        if (!InputManager.Instance.IsMovable || _interactablesInRange.Count == 0)
            return;

        var interactable = _interactablesInRange[0];
        if(interactable.CanInteract())
        {
            interactable.Interact();
            _rb.linearVelocity = Vector2.zero;

            if (!interactable.CanInteract())
            {
                _interactablesInRange.Remove(interactable);
            }
        }
        else
        {
            // e.g. a door without the needed keycard
            AudioManager.PlaySfx(LockedSound);
        }
    }
}
