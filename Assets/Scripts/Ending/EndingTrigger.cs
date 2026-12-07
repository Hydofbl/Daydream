using UnityEngine;

// A place that ends the run, with a rule table instead of one fixed ending:
// the same warp pad gives a different ending with a bomb, a sandwich or empty hands.
public class EndingTrigger : MonoBehaviour, IInteractables
{
    public enum Activation
    {
        // The player walks or falls into the trigger collider
        OnTouch,
        // The player presses interact (E / X) next to it
        OnInteract,
    }

    public Activation ActivatedBy = Activation.OnTouch;

    [Tooltip("Read from the top; the first rule that matches gives the ending. Put the rule without conditions last.")]
    public EndingRule[] Rules;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ActivatedBy == Activation.OnTouch && other.CompareTag("Player"))
        {
            Fire();
        }
    }

    public bool CanInteract()
    {
        return ActivatedBy == Activation.OnInteract && EndingRule.Resolve(Rules) != null;
    }

    public void Interact()
    {
        Fire();
    }

    private void Fire()
    {
        EndingRule rule = EndingRule.Resolve(Rules);
        if (rule != null)
        {
            EndingManager.Instance.Trigger(rule.Ending, rule.Sound);
        }
    }
}
