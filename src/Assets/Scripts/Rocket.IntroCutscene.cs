using UnityEngine;

public partial class Rocket
{
    private const float INTRO_ROTATION_SPEED = 20f; // Degrees per second

    private float _introCurrentAngle = 0f;
    private Vector3 _introBasePosition = Vector3.zero;
    private Quaternion _introBaseRotation = Quaternion.identity;

    private void SetupCutscene()
    {
        _introBasePosition = transform.position;
        _introBaseRotation = transform.rotation;
        _introCurrentAngle = 0f;
    }

    private void CutsceneAnimation()
    {
        // TODO: add more wobble
        var dt = Time.deltaTime;

        _introCurrentAngle += INTRO_ROTATION_SPEED * dt;
        var stableRot = _introBaseRotation * Quaternion.Euler(0f, _introCurrentAngle, 0f);
        var stablePos = _introBasePosition;

        var (unstablePos, unstableRot) = WobbleAround(stablePos, stableRot);

        transform.SetPositionAndRotation(unstablePos, unstableRot);
    }
}
