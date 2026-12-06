using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionDetector : MonoBehaviour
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
        InteractionKeyObj.SetActive(false);
    }

    // Tint the E prompt when the thing in front of the player can't be used yet (e.g. no keycard)
    private void Update()
    {
        if (_promptRenderer == null || _interactablesInRange.Count == 0) return;
        _promptRenderer.color = _interactablesInRange[0].CanInteract() ? Color.white : LockedPromptColor;
    }

    private void OnDestroy()
    {
        InputManager.Instance.OnInteracting -= OnInteracting;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.TryGetComponent(out IInteractables interactable))
        {
            _interactablesInRange.Add(interactable);
            InteractionKeyObj.SetActive(true);
        }

        if(other.CompareTag("Collectible") && other.TryGetComponent(out CollectibleObject collectible))
        {
            other.tag = "Usable";

            // Collect it and destroy. Additionally, hover the collectibles around the player...
            // Destroy(other.gameObject);

            collectible.Collect();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.TryGetComponent(out IInteractables interactable) && _interactablesInRange.Contains(interactable))
        {
            _interactablesInRange.Remove(interactable);
            InteractionKeyObj.SetActive(false);
        }
    }

    private void OnInteracting()
    {
        if (_interactablesInRange.Count > 0)
        {
            var interactable = _interactablesInRange[0];

            if(interactable.CanInteract())
            {
                InteractionKeyObj.SetActive(false);

                // Must be checked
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
}
