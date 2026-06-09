using UnityEngine;

public partial class SpaceAesthetics
{
    private void EnsureValid()
    {
        Guard.Assert(() =>
            Mathf.Approximately(transform.position.z, HORIZON_LIMIT_Z)
                ? Result.Ok()
                : Result.Err(
                    $"To simplify math, code expects the {nameof(SpaceAesthetics)} to have z == {HORIZON_LIMIT_Z}"
                )
        );

        Guard.Assert(() =>
            Mathf.Approximately(_cam.fieldOfView, _skyboxCamera.fieldOfView)
                ? Result.Ok()
                : Result.Err("We expect the main camera and the skybox camera field of view to be the same.")
        );
    }

    public const float HORIZON_LIMIT_Z = 50;
}
