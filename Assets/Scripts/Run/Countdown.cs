using TMPro;
using UnityEngine;

// The ship explodes when a run lasts too long ("Time's Up").
// The time on screen appears only after the ship remembers that ending (a flag).
public class Countdown : MonoBehaviour
{
    [SerializeField] private float duration = 300f;
    [SerializeField] private EndingsScriptableObject timesUpEnding;
    [SerializeField] private AudioClip timesUpSound;

    [Header("HUD")]
    [SerializeField] private TMP_Text hudText;
    [Tooltip("The HUD shows the time only while this flag is set")]
    [SerializeField] private string hudFlag = "countdown_hud";
    [SerializeField] private Color hudColor = Color.white;
    [SerializeField] private Color hudLastMinuteColor = new Color(1f, 0.45f, 0.45f, 1f);

    [Header("Last minute")]
    [SerializeField] private AlarmLight alarmLight;
    [Tooltip("Alarm pulse period in the last minute (seconds)")]
    [SerializeField] private float lastMinutePeriod = 0.9f;

    private float _normalPeriod;

    public float Remaining => Run.Instance != null ? Mathf.Max(0f, duration - Run.Instance.Elapsed) : duration;

    private void Start()
    {
        if (alarmLight != null) _normalPeriod = alarmLight.Period;
    }

    private void Update()
    {
        Run run = Run.Instance;
        if (run == null) return;

        float remaining = Remaining;
        bool lastMinute = remaining <= 60f;

        if (alarmLight != null) alarmLight.Period = lastMinute ? lastMinutePeriod : _normalPeriod;

        if (hudText != null)
        {
            // Hidden behind an ending page
            bool endingShown = EndingManager.Instance != null && EndingManager.Instance.IsEndingActive;
            bool show = WorldFlags.Has(hudFlag) && !endingShown;
            hudText.gameObject.SetActive(show);
            if (show)
            {
                int seconds = Mathf.CeilToInt(remaining);
                hudText.text = $"{seconds / 60}:{seconds % 60:00}";
                hudText.color = lastMinute ? hudLastMinuteColor : hudColor;
            }
        }

        if (run.IsRunning && remaining <= 0f)
        {
            EndingManager.Instance.Trigger(timesUpEnding, timesUpSound);
        }
    }
}
