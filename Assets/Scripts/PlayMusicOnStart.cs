using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayMusicOnStart : MonoBehaviour, IResettable
{
    [Header("Main Menu Music")]
    [SerializeField] private AudioClip _clip;

    // An ending stinger stops the loop: a new run asks for it again
    public void ResetForRun() => Start();

    //Makes Music Starts When Game is Launched
    void Start()
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic(_clip);
        }
    }
}
