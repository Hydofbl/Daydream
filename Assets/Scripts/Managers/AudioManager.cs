using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private const string VolumeKey = "masterVolume";

    [Header("Independent Sources")]
    [SerializeField] private AudioSource audioSource, effectsSource;

    //Makes AudioManager Object not destroyed on scene changes
    private void Awake()
    {
        // Keep the newest one: the menu buttons that come back with the main menu scene point at it.
        if (instance != null && instance != this)
        {
            Destroy(instance.gameObject);
        }
        instance = this;

        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.3f);

        DontDestroyOnLoad(gameObject);
    }

    //For Changing Volume
    public void ChangeMasterVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    //For playing effects just once
    public void PlaySound(AudioClip clip)
    {
        effectsSource.PlayOneShot(clip);
    }

    //For playing music for once
    public void PlayMusic(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    //Mute-Unmute continuous sounds or musics
    public void ToggleMusic()
    {
        audioSource.mute = !audioSource.mute;
    }

    //Mute-Unmute sounds of effects
    public void ToggleEffects()
    {
        effectsSource.mute = !effectsSource.mute;
    }
}
