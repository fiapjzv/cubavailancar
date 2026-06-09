using UnityEngine;

public partial class Asteroids
{
    private void PutCollidedAsteroidBackToQueue(RocketCollidedWithAsteroidEvt evt)
    {
        for (var i = _activeCount - 1; i >= 0; i--)
        {
            if (_activeAsteroids[i] != evt.Asteroid)
            {
                continue;
            }

            ReleaseAsteroidBackToPool(evt.Asteroid, i);
            return;
        }
        Logger.Error?.Log($"Could not find asteroid {evt.Asteroid} on active array");
    }

    private void SwapTargetQuadrants(AsteroidsCollidedEvt asteroidsCollided)
    {
        var (a, b) = asteroidsCollided;
        Logger.Debug?.Log($"Swapping target quadrants for {a} and {b}");

        if (a.TargetQuadrant.Equals(b.TargetQuadrant))
        {
            a.TargetQuadrant = _grid.RandomQuadrant();
            b.TargetQuadrant = _grid.RandomQuadrant();
        }
        else
        {
            (a.TargetQuadrant, b.TargetQuadrant) = (b.TargetQuadrant, a.TargetQuadrant);
        }

        a.RecalculateVelocity(a.LinSpeed * (1 + COLLISION_SPEED_CHANGE));
        b.RecalculateVelocity(b.LinSpeed * (1 - COLLISION_SPEED_CHANGE));
    }

    private void ReverseRotation(AsteroidsCollidedEvt asteroidsCollided)
    {
        var (a, b) = asteroidsCollided;
        Logger.Debug?.Log($"Flipping asteroid rotation for {a} and {b}");

        var newRotA = -ROTATION_SPEED_CHANGE * a.Rotation;
        var newRotB = -ROTATION_SPEED_CHANGE * b.Rotation;

        newRotA = Vector3.ClampMagnitude(newRotA, MAX_ROTATION_SPEED);
        newRotB = Vector3.ClampMagnitude(newRotB, MAX_ROTATION_SPEED);

        a.UpdateRotation(newRotA);
        b.UpdateRotation(newRotB);
    }

    private const float COLLISION_SPEED_CHANGE = 0.1f;
    private const float ROTATION_SPEED_CHANGE = 5f;
    private const float MAX_ROTATION_SPEED = 360f;
}
