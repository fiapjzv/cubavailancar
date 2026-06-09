using System;
using UnityEngine;

public partial class Asteroid
{
    private void ApplySize(GameLevels.ObstacleSize size)
    {
        var scaleMult = size switch
        {
            GameLevels.ObstacleSize.SMALL_1X1 => 1f,
            GameLevels.ObstacleSize.MEDIUM_2X2 => 2f,
            GameLevels.ObstacleSize.BIG_3X3 => 3f,
            _ => throw new ArgumentOutOfRangeException(nameof(size), size, null),
        };

        transform.localScale = Vector3.one * scaleMult;
    }
}
