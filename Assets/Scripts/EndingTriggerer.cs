using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndingTriggerer : MonoBehaviour
{
    public EndingsScriptableObject Ending;
    public AudioClip Sound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            AudioManager.PlaySfx(Sound);
            EndingManager.Instance.SetEndingPage(Ending);
            EndingManager.Instance.ActivateEnding();
        }
    }
}
