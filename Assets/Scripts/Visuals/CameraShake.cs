using Cinemachine;
using UnityEngine;

// Cinemachine extension that shakes the camera. Call CameraShake.Shake(...) from anywhere.
// The offset is snapped to the 32 PPU pixel grid so the pixel art stays crisp.
public class CameraShake : CinemachineExtension
{
    private const float PixelsPerUnit = 32f;
    private const string EnabledKey = "screenShake";

    // Player setting in the options menu, saved between runs
    public static bool Enabled
    {
        get => PlayerPrefs.GetInt(EnabledKey, 1) == 1;
        set => PlayerPrefs.SetInt(EnabledKey, value ? 1 : 0);
    }

    private static CameraShake _instance;

    private float _amplitude;
    private float _duration;
    private float _timeLeft;

    private float CurrentAmplitude => _timeLeft > 0f ? _amplitude * (_timeLeft / _duration) : 0f;

    public static void Shake(float amplitude, float duration)
    {
        if (_instance == null || !Enabled || amplitude < _instance.CurrentAmplitude) return;

        _instance._amplitude = amplitude;
        _instance._duration = duration;
        _instance._timeLeft = duration;
    }

    protected override void Awake()
    {
        base.Awake();
        _instance = this;
    }

    protected override void OnDestroy()
    {
        if (_instance == this) _instance = null;
        base.OnDestroy();
    }

    private void Update()
    {
        if (_timeLeft > 0f) _timeLeft -= Time.deltaTime;
    }

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Finalize || _timeLeft <= 0f) return;

        Vector2 offset = Random.insideUnitCircle * CurrentAmplitude;
        offset.x = Mathf.Round(offset.x * PixelsPerUnit) / PixelsPerUnit;
        offset.y = Mathf.Round(offset.y * PixelsPerUnit) / PixelsPerUnit;
        state.PositionCorrection += (Vector3)offset;
    }
}
