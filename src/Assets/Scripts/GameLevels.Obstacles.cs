using UnityEngine;

public partial class GameLevels
{
    public class ObstacleSpawn
    {
        public float SpawnRateInSecs { get; }
        public ObstacleType[] PossibleTypes { get; }
        public ObstacleRoute[] PossibleRoutes { get; }
        public ObstacleSize[] PossibleSizes { get; }

        public ObstacleSpawn(
            float spawnRateInSecs,
            ObstacleType[] possibleTypes,
            ObstacleRoute[] possibleRoutes,
            ObstacleSize[] possibleSizes
        )
        {
            SpawnRateInSecs = spawnRateInSecs;
            PossibleTypes = possibleTypes;
            PossibleRoutes = possibleRoutes;
            PossibleSizes = possibleSizes;
        }

        public (ObstacleType type, ObstacleRoute route, ObstacleSize size) RandomParams()
        {
            return (
                PossibleTypes[Random.Range(0, PossibleTypes.Length)],
                PossibleRoutes[Random.Range(0, PossibleRoutes.Length)],
                PossibleSizes[Random.Range(0, PossibleSizes.Length)]
            );
        }
    }

    public enum ObstacleType
    {
        ASTEROID,
        UNSTABLE_ASTEROID,
    }

    public enum ObstacleRoute
    {
        LINEAR,
        DIAGONAL,
        // CURVY,
        // NON_NATURAL,
    }

    public enum ObstacleSize
    {
        // ReSharper disable InconsistentNaming
        SMALL_1X1,
        MEDIUM_2X2,
        BIG_3X3,
        // ReSharper enable InconsistentNaming
    }
}
