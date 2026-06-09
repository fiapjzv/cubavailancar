public partial class Rocket
{
    private MoveCommand _startAnimationMove = null!;

    private void HandleStartAnimation()
    {
        var (newPos, newRot, arrived) = MoveRocketTo(_startAnimationMove);
        (_stablePosition, _stableRot) = (newPos, newRot);
        var (unstablePos, unstableRot) = WobbleAround(_stablePosition, _stableRot);

        transform.SetPositionAndRotation(unstablePos, unstableRot);

        if (!arrived)
        {
            return;
        }

        Logger.Info?.Log(
            $"Rocket in position to start {transform.position} @ {transform.rotation.eulerAngles} "
                + $"=> {_currQuadrant} - {_stablePosition} x {_stableRot.eulerAngles}"
        );

        _stablePosition = _currQuadrant.Pos;
        _stableRot = _currQuadrant.Rot;

        Events.Publish(new RocketInPositionToStartEvt());
    }

    private void StartAnimationParamsInit()
    {
        _startAnimationMove = new MoveCommand(_stablePosition, _stableRot, _currQuadrant);
        _stablePosition = transform.transform.position;
        _stableRot = transform.rotation;
    }
}
