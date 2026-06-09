using UnityEngine;

public partial class Rocket
{
    [SerializeField]
    private Renderer _engineHeatQuad = null!;

    private Material _engineGlowMaterial = null!;
    private Vector3 _engineGlowOriginalScale;
    private float _engineGlowStrength = 1f;

    private void SetupEngineGlow()
    {
        Guard.NotNull(_engineHeatQuad, Logger);

        _engineGlowMaterial = _engineHeatQuad.material;
        _engineGlowOriginalScale = _engineHeatQuad.transform.localScale;
    }

    private void AnimateEngineGlow(float time)
    {
        var rhythmicPulse = (Mathf.Sin(time * ENGINE_GLOW_RHYTHMIC_SPEED) + 1f) / 2f;
        var chaoticFlicker = Mathf.PerlinNoise(time * ENGINE_GLOW_CHAOTIC_SPEED, 0f);
        var pulse = Mathf.Lerp(rhythmicPulse, chaoticFlicker, ENGINE_GLOW_CHAOS_INFLUENCE);

        var currentColor = Color.Lerp(_engineGlowBaseColor, _engineGlowPulseColor, pulse);
        var currentIntensity = Mathf.Lerp(ENGINE_GLOW_MIN_INTENSITY, ENGINE_GLOW_MAX_INTENSITY, pulse);
        var finalColor = currentColor * currentIntensity;
        finalColor.a = ENGINE_GLOW_ALPHA;

        _engineGlowMaterial.SetColor(_engineGlowBaseColorPropId, finalColor);

        var regularSize = _engineGlowOriginalScale + Vector3.one * (pulse * ENGINE_GLOW_SCALE_PULSE_AMOUNT);
        _engineHeatQuad.transform.localScale = regularSize * _engineGlowStrength;
    }

    private void SetEngineGlowStrength(SetThrusterStrengthEvt evt)
    {
        _engineGlowStrength = evt.Strength;
    }

    private const float ENGINE_GLOW_ALPHA = 0.4f;
    private const float ENGINE_GLOW_MIN_INTENSITY = 5f;
    private const float ENGINE_GLOW_MAX_INTENSITY = 10f;
    private const float ENGINE_GLOW_SCALE_PULSE_AMOUNT = 5f;

    // NOTE: 0 = pure sine wave, 1 = pure noise
    private const float ENGINE_GLOW_CHAOS_INFLUENCE = 0.8f;
    private const float ENGINE_GLOW_RHYTHMIC_SPEED = 5f;
    private const float ENGINE_GLOW_CHAOTIC_SPEED = 25f;

    private static readonly int _engineGlowBaseColorPropId = Graphics.ShaderPropId(ShaderProp.BASE_COLOR);

    private static readonly Color _engineGlowBaseColor = Graphics.FromRGBString("#C76A3A");
    private static readonly Color _engineGlowPulseColor = Graphics.FromRGBString("#6b1819");
}
