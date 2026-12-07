using UnityEngine;

// A 1.0 trigger with one fixed ending. New triggers use EndingTrigger and its rule table.
public class EndingTriggerer : MonoBehaviour
{
    public EndingsScriptableObject Ending;
    public AudioClip Sound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            EndingManager.Instance.Trigger(Ending, Sound);
        }
    }
}
