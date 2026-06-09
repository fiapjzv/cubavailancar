using System.Collections;
using UnityEngine;

public partial class Rocket
{
    private int _defaultLayer;
    private int _invulnerableLayer;

    private Renderer[] _rocketMeshRenderers = null!;

    private Coroutine? _invulnerabilityCoroutine;
    private WaitForSeconds _invulnerabilityRegularFrameWait = null!;
    private WaitForSeconds _invulnerabilityUrgentFrameWait = null!;

    private void SetupInvulnerabilityOnHit()
    {
        _defaultLayer = LayerMask.NameToLayer("Default");
        _invulnerableLayer = LayerMask.NameToLayer("Invulnerable");

        Guard.Assert(() =>
            _defaultLayer >= 0 && _invulnerableLayer >= 0 ? Result.Ok() : Result.Err("Could not find expected layers!")
        );

        _rocketMeshRenderers = GetComponentsInChildren<Renderer>();
        _invulnerabilityRegularFrameWait = new WaitForSeconds(COLLISION_INVULNERABLE_BLINK_INTERVAL);
        _invulnerabilityUrgentFrameWait = new WaitForSeconds(COLLISION_INVULNERABLE_FAST_BLINK_INTERVAL);
    }

    private void CollisionInvulnerable(RocketCollidedWithAsteroidEvt evt)
    {
        if (_invulnerabilityCoroutine is not null)
        {
            StopCoroutine(_invulnerabilityCoroutine);
        }

        _invulnerabilityCoroutine = StartCoroutine(TempTransparent());
    }

    private IEnumerator TempTransparent()
    {
        gameObject.layer = _invulnerableLayer;

        var elapsed = 0f;
        var isVisible = false;
        while (elapsed < INVULNERABILITY_DURATION)
        {
            elapsed += COLLISION_INVULNERABLE_BLINK_INTERVAL;
            isVisible = !isVisible;

            foreach (var r in _rocketMeshRenderers)
            {
                r.enabled = isVisible;
            }

            yield return elapsed >= INVULNERABILITY_FAST_BLINK_THRESHOLD
                ? _invulnerabilityRegularFrameWait
                : _invulnerabilityUrgentFrameWait;
        }

        gameObject.layer = _defaultLayer;
        _invulnerabilityCoroutine = null;

        foreach (var r in _rocketMeshRenderers)
        {
            r.enabled = true;
        }
    }

    private const float INVULNERABILITY_DURATION = FLIP_DURATION + 0.5f;
    private const float INVULNERABILITY_FAST_BLINK_THRESHOLD = INVULNERABILITY_DURATION * 0.5f;
    private const float COLLISION_INVULNERABLE_BLINK_INTERVAL = 0.1f;
    private const float COLLISION_INVULNERABLE_FAST_BLINK_INTERVAL = COLLISION_INVULNERABLE_BLINK_INTERVAL * 0.33f;
}
