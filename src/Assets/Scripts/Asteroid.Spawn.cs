using System;
using UnityEngine;
using Random = UnityEngine.Random;

public partial class Asteroid
{
    public void Setup(IGameGrid grid, GameLevels.LevelDesign level)
    {
        var (type, route, size) = level.ObstacleSpawn.RandomParams();
        var speed = level.Speed.Random();

        Logger.Debug?.Log($"Spawning new obstacle ({type}, {route}, {size}). Speed {speed}");
        ApplyType(type);
        ApplySize(size);
        LinSpeed = speed;

        // NOTE: must happen after ApplyType, Size and Speed
        ApplyRoute(grid, route);
        AestheticsMutations();
    }

    private void ApplyType(GameLevels.ObstacleType type)
    {
        switch (type)
        {
            case GameLevels.ObstacleType.ASTEROID:
                break;
            default:
                throw Guard.Panic("Unstable asteroid not implemented!");
        }
    }

    private void AestheticsMutations()
    {
        // NOTE: generating perceived shape variance
        transform.rotation = Random.rotation;

        var randomScale = Random.Range(0.8f, 1.2f);
        transform.localScale *= randomScale;
        UpdateRotation(RandomRotation());
    }

    private static Vector3 RandomRotation()
    {
        return new Vector3(
            x: Random.Range(MIN_ANG_SPEED, MAX_ANG_SPEED),
            y: Random.Range(MIN_ANG_SPEED, MAX_ANG_SPEED),
            z: Random.Range(MIN_ANG_SPEED, MAX_ANG_SPEED)
        );
    }
}
