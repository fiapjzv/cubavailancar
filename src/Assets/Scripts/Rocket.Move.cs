using UnityEngine;

public partial class Rocket
{
    /// <summary>Time to actually reach the new quadrant (not the full animation time).</summary>
    public const float DODGE_TIME_IN_SECS = 0.5f;

    // NOTE: the dodge animation follows an overreach silly curve, the position of the new quadrant is arrived
    //       actually in DODGE_TIME_IN_SECS
    public const float FULL_DODGE_ANIM_IN_SECS = 4 * DODGE_TIME_IN_SECS;

    private Vector3 _stablePosition;
    private Quaternion _stableRot;

    private MoveCommand? _currMoveCmd;

    [SerializeField]
    private AnimationCurve _dodgeAnimCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private void SteerRocket(Controls.RailShooter.MoveRocketIntentionEvt evt)
    {
        var result = _gameGrid.Move(_currQuadrant, evt);
        if (!result.IsOk(out var targetQuadrant, out var error))
        {
            // NOTE: logging only as warn to avoid polluting the logs
            Logger.Warn?.Log(error);
            return;
        }

        Logger.Debug?.Log($"Going to {targetQuadrant}");

        _currMoveCmd = new MoveCommand(_stablePosition, _stableRot, targetQuadrant);
        Events.Publish(new MoveStartEvt(_currQuadrant, targetQuadrant));
        _currQuadrant = targetQuadrant;
    }

    private (Vector3 pos, Quaternion rot, bool arrived) MoveRocketTo(MoveCommand moveCmd)
    {
        moveCmd.ElapsedTime += Time.deltaTime;
        var t = Mathf.Clamp01(moveCmd.ElapsedTime / FULL_DODGE_ANIM_IN_SECS);
        var curveT = _dodgeAnimCurve.Evaluate(t);

        // NOTE: Unclamped allows the curve to push values past the target for the overshoot effect.
        var newPos = Vector3.LerpUnclamped(moveCmd.StartPos, moveCmd.TargetPos, curveT);
        var newRot = Quaternion.LerpUnclamped(moveCmd.StartRot, moveCmd.TargetRot, curveT);

        var arrived = t >= 1f;

        Logger.Debug?.Log($"Moving to {moveCmd.TargetQuadrant} @ {transform}");
        return (newPos, newRot, arrived);
    }

    public class MoveCommand
    {
        public Quaternion StartRot { get; set; }
        public Vector3 StartPos { get; set; }
        public Quaternion TargetRot { get; set; }
        public Vector3 TargetPos { get; set; }

        public Quadrant TargetQuadrant { get; }

        public float ElapsedTime { get; set; }

        public MoveCommand(Vector3 stablePos, Quaternion stableRot, Quadrant target)
        {
            (StartPos, StartRot) = (stablePos, stableRot);
            (TargetPos, TargetRot) = target.Transform();

            TargetQuadrant = target;
            ElapsedTime = 0f;
        }

        public override string ToString()
        {
            return TargetQuadrant.ToString();
        }
    }
}
