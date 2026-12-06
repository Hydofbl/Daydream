using UnityEngine;
using UnityEngine.Rendering.Universal;

// Slowly pulses a 2D light towards a red tint, like the ship's alarm lights.
[RequireComponent(typeof(Light2D))]
public class AlarmLight : MonoBehaviour
{
    public Color AlarmColor = new Color(1f, 0.68f, 0.68f, 1f);
    [Tooltip("Seconds for one full pulse")]
    public float Period = 2.4f;
    [Range(0f, 1f)] public float Strength = 1f;

    private Light2D _light;
    private Color _baseColor;

    private void Awake()
    {
        _light = GetComponent<Light2D>();
        _baseColor = _light.color;
    }

    private void Update()
    {
        // 0..1..0 wave, squared so the red flash is short and the normal light lasts longer
        float wave = 0.5f - 0.5f * Mathf.Cos(Time.time * 2f * Mathf.PI / Period);
        _light.color = Color.Lerp(_baseColor, AlarmColor, wave * wave * Strength);
    }

    private void OnDisable()
    {
        if (_light != null) _light.color = _baseColor;
    }
}
