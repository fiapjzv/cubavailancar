public partial class Rocket
{
    private void HandleGameplay()
    {
        if (_currMoveCmd is not null)
        {
            var (newPos, newRot, arrived) = MoveRocketTo(_currMoveCmd);

            if (arrived)
            {
                Logger.Debug?.Log($"Arrived at new quadrant {_currMoveCmd.TargetQuadrant}");
                _currMoveCmd = null;
            }
            (_stablePosition, _stableRot) = (newPos, newRot);
        }

        // NOTE: _collisionFlipRotation is not identity if we just collided with an asteroid
        var flippedStableRot = _stableRot * _collisionFlipRotation;
        var (unstablePos, unstableRot) = WobbleAround(_stablePosition, flippedStableRot);

        transform.SetPositionAndRotation(unstablePos, unstableRot);
    }

    private void GameplayParamsInit()
    {
        PopulateWobbleRandomOffsets();
    }

    private void StartGamePlay(RocketInPositionToStartEvt _)
    {
        _currState = State.GAMEPLAY;
    }
}
