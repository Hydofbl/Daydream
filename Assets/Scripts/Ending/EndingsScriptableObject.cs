using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Ending Object", menuName = "Ending")]
public class EndingsScriptableObject : ScriptableObject
{
    [SerializeField]
    [TextArea]
    public string EndingName;

    [SerializeField]
    [TextArea]
    public string EndingText;

    public Sprite EndingSprite;

    [Tooltip("Short music phrase played when this ending is reached")]
    public AudioClip Stinger;
    [Tooltip("Seconds before the stinger, so the ending's own sound (door, alarm...) is heard first")]
    public float StingerDelay = 0.8f;

    [Tooltip("Shown on the showcase card until this ending is found: a nudge, not the answer")]
    public string Hint;

    [Header("What the ship remembers")]
    [Tooltip("World flags set when this ending is reached (e.g. hatch_open)")]
    public string[] Unlocks;
    [Tooltip("One line under the ending text that says what changed in the ship (ASCII only)")]
    public string ChangeText;

    // Saved in PlayerPrefs: a ScriptableObject field is not kept between game runs.
    public bool IsGathered
    {
        get => PlayerPrefs.GetInt("ending_" + name, 0) == 1;
        set { PlayerPrefs.SetInt("ending_" + name, value ? 1 : 0); PlayerPrefs.Save(); }
    }
}
