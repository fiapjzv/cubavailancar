using System.Collections;
using UnityEngine;

public partial class Rocket
{
    private Coroutine? _collisionFlipCoroutine;
    private Quaternion _collisionFlipRotation = Quaternion.identity;

    private void CollisionFlipAnimation(RocketCollidedWithAsteroidEvt evt)
    {
        // TODO: validate that the FLIP_DURATION is less than the invul
        if (_collisionFlipCoroutine is not null)
        {
            StopCoroutine(_collisionFlipCoroutine);
            Logger.Error?.Log("New collision detected during collision flip");
        }

        var flipAxis = RandomFlipAxis().normalized;
        _collisionFlipCoroutine = StartCoroutine(DamageFlipRoutine(flipAxis));
    }

    private IEnumerator DamageFlipRoutine(Vector3 flipAxis)
    {
        var elapsed = 0f;
        Events.Publish(new SetThrusterStrengthEvt(0.6f));

        while (elapsed < FLIP_DURATION)
        {
            elapsed += Time.deltaTime;
            var t = elapsed / FLIP_DURATION;

            var easeOut = 1f - Mathf.Pow(1f - t, 3f);
            var currentAngle = Mathf.Lerp(0f, FLIP_TARGET_ANGLE, easeOut);

            // Applying rotation on the Z axis for a barrel roll.
            // Change to (currentAngle, 0f, 0f) for a forward/backward tumble.
            _collisionFlipRotation = Quaternion.AngleAxis(currentAngle, flipAxis);

            yield return null;
        }

        _collisionFlipRotation = Quaternion.identity;
        _collisionFlipCoroutine = null;
        Events.Publish(new SetThrusterStrengthEvt(1f));
    }

    private static Vector3 RandomFlipAxis() =>
        new()
        {
            x = Random.value,
            y = Random.value,
            z = Random.value,
        };

    private const float FLIP_DURATION = 1.8f;
    private const float FLIP_TARGET_ANGLE = 360f;
}
