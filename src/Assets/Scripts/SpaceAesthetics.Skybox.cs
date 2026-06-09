using UnityEngine;

public partial class SpaceAesthetics
{
    [SerializeField]
    private Camera _skyboxCamera = null!;

    private void RotateSkybox(float time)
    {
        var continuousRotation = Quaternion.AngleAxis(SKYBOX_ROTATION_SPEED * time, _skyboxRotationAxis.normalized);

        // NOTE: apply the inverse rotation to this camera to create the illusion of the sky spinning.
        _skyboxCamera.transform.rotation = Quaternion.Inverse(continuousRotation) * _cam.transform.rotation;
    }

    private static readonly Vector3 _skyboxRotationAxis = new(1f, 1f, 0.5f);
    private const float SKYBOX_ROTATION_SPEED = 2f;
}
