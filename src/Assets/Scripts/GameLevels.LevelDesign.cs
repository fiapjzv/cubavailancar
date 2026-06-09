public partial class GameLevels
{
    public readonly struct LevelDesign
    {
        public int Number { get; }
        public float DurationInSecs { get; }

        public SpeedPolicy Speed { get; }

        public ObstacleSpawn ObstacleSpawn { get; }

        public PowerUpProbability[] PowerUps { get; }

        public LevelDesign(
            int number,
            float durationInSecs,
            SpeedPolicy speed,
            ObstacleSpawn obstacleSpawn,
            PowerUpProbability[] powerUps
        )
        {
            Number = number;
            DurationInSecs = durationInSecs;
            Speed = speed;
            ObstacleSpawn = obstacleSpawn;
            PowerUps = powerUps;
        }
    }

    public readonly struct SpeedPolicy
    {
        public float MinSpeed { get; }
        public float MaxSpeed { get; }

        public SpeedPolicy(float minSpeed, float maxSpeed)
        {
            MinSpeed = minSpeed;
            MaxSpeed = maxSpeed;
        }

        public float Random() => UnityEngine.Random.Range(MinSpeed, MaxSpeed);
    }
}
