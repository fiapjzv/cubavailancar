using UnityEngine;

public partial class Asteroid
{
    private void ApplyRoute(IGameGrid grid, GameLevels.ObstacleRoute route)
    {
        var startQuadrant = grid.RandomQuadrant();
        transform.position = new Vector3(startQuadrant.Pos.x, startQuadrant.Pos.y, GameGrid.ASTEROIDS_SPAWN_PLANE_Z);

        switch (route)
        {
            case GameLevels.ObstacleRoute.LINEAR:
                ResolveLinearRoute(startQuadrant);
                break;
            case GameLevels.ObstacleRoute.DIAGONAL:
                ResolveDiagonalRoute(startQuadrant, grid);
                break;
            default:
                throw Guard.Panic($"Only linear route supported by now. Unsupported: {route}");
        }
    }

    private void ResolveLinearRoute(Quadrant startQuadrant)
    {
        TargetQuadrant = startQuadrant;
        Velocity = (TargetQuadrant.Pos - transform.position).normalized * LinSpeed;
    }

    private void ResolveDiagonalRoute(Quadrant startQuadrant, IGameGrid grid)
    {
        var targetQuadrant = grid.RandomQuadrant();
        var tryCount = 0;

        while (tryCount++ < 3)
        {
            if (!startQuadrant.InSameLane(targetQuadrant))
            {
                break;
            }
            targetQuadrant = grid.RandomQuadrant();
        }

        TargetQuadrant = targetQuadrant;
        Velocity = (TargetQuadrant.Pos - transform.position).normalized * LinSpeed;
    }
}
