using UnityEngine;

public partial class CameraOperator
{
    private SimpleTransform? _currentTarget;
    private SimpleTransform? _pendingTarget;

    private Vector3 _posVelocity = Vector3.zero;
    private Vector3 _rotVelocity = Vector3.zero;
    private float _delayTimer;

    private void FollowRocket(Rocket.MoveStartEvt evt)
    {
        Logger.Debug?.Log($"Camera queued to look at {evt.To}");
        _pendingTarget = QuadrantIndex(evt.To.Row, evt.To.Col);
        _delayTimer = FOLLOW_DELAY;
    }

    public SimpleTransform QuadrantIndex(int row, int col)
    {
        var index = row * GameGrid.COLUMNS + col;
        return _quadrants[index];
    }

    private static readonly SimpleTransform[] _quadrants =
    {
        /*(0, 0)*/new(pos: new Vector3(2f, -2f, CAM_BASE_PLANE_Z), Quaternion.Euler(-5, -10, -5)),
        /*(0, 1)*/new(pos: new Vector3(0, -1f, CAM_BASE_PLANE_Z), Quaternion.Euler(-10, 0, 0)),
        /*(0, 2)*/new(pos: new Vector3(-2f, -2f, CAM_BASE_PLANE_Z), Quaternion.Euler(-5, 10, 5)),
        /*(1, 0)*/new(pos: new Vector3(2f, 2f, CAM_BASE_PLANE_Z), Quaternion.Euler(5, -10, 5)),
        /*(1, 1)*/new(pos: new Vector3(0, 0, CAM_BASE_PLANE_Z), Quaternion.Euler(0, 0, 0)),
        /*(1, 2)*/new(pos: new Vector3(-2f, 2f, CAM_BASE_PLANE_Z), Quaternion.Euler(5, 10, -5)),
    };

    private Result<Unit> FollowRocketAround()
    {
        if (_pendingTarget.HasValue)
        {
            _delayTimer -= Time.deltaTime;
            if (_delayTimer <= 0f)
            {
                _currentTarget = _pendingTarget;
                _pendingTarget = null;
            }
        }

        if (_currentTarget is null)
        {
            return Result.Ok();
        }

        var (pos, rot, arrived) = MoveCamTo(_cam.transform, _currentTarget.Value);

        if (arrived)
        {
            Logger.Debug?.Log($"Camera arrived at new transform {_currentTarget.Value}");
            _currentTarget = null;
        }

        _cam.transform.SetPositionAndRotation(pos, rot);
        return Result.Ok();
    }

    private (Vector3 pos, Quaternion rot, bool arrived) MoveCamTo(Transform curr, SimpleTransform target)
    {
        var newPos = Vector3.SmoothDamp(curr.position, target.Pos, ref _posVelocity, CAM_MOVE_TIME_IN_SECS);

        var currentEuler = curr.rotation.eulerAngles;
        var targetEuler = target.Rot.eulerAngles;

        var newRotX = Mathf.SmoothDampAngle(currentEuler.x, targetEuler.x, ref _rotVelocity.x, CAM_MOVE_TIME_IN_SECS);
        var newRotY = Mathf.SmoothDampAngle(currentEuler.y, targetEuler.y, ref _rotVelocity.y, CAM_MOVE_TIME_IN_SECS);
        var newRotZ = Mathf.SmoothDampAngle(currentEuler.z, targetEuler.z, ref _rotVelocity.z, CAM_MOVE_TIME_IN_SECS);

        var newRot = Quaternion.Euler(newRotX, newRotY, newRotZ);

        var posArrived = Vector3.Distance(newPos, target.Pos) < 0.01f;
        var rotArrived = Quaternion.Angle(newRot, target.Rot) < 0.5f;

        return (newPos, newRot, arrived: posArrived && rotArrived);
    }

    public const float CAM_BASE_PLANE_Z = -9f;
    private const float FOLLOW_DELAY = 0.3f;
    private const float CAM_MOVE_TIME_IN_SECS = Rocket.DODGE_TIME_IN_SECS * 2;
}
