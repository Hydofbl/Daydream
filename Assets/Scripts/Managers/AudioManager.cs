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

    // For gameplay code. Safe when there is no AudioManager
    // (a gameplay scene started directly in the editor) or no clip set.
    public static void PlaySfx(AudioClip clip)
    {
        if (instance != null && clip != null)
        {
            instance.effectsSource.PlayOneShot(clip);
        }
    }

    // Loops the clip. Does nothing if it is already playing, so scene reloads don't restart it.
    public void PlayMusic(AudioClip clip)
    {
        if (audioSource.clip == clip && audioSource.isPlaying)
            return;

        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.Play();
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
