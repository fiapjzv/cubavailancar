using System;
using System.Collections.Generic;

public partial class GameLevels
{
    public class Level
    {
        public LevelDesign Design { get; }
        public float ElapsedTime { get; set; }

        private List<PowerUpSpawn> _powerUpSpawns;

        public Level(LevelDesign design)
        {
            Design = design;
            _powerUpSpawns = PowerUpProbability.Generate(design.PowerUps);
        }
    }

    private static LevelDesign[] Generate() =>
        new LevelDesign[]
        {
            new(
                number: 1,
                durationInSecs: 30,
                speed: new SpeedPolicy(minSpeed: 5, maxSpeed: 5),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 2.5f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR },
                    new[] { ObstacleSize.SMALL_1X1 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 2,
                durationInSecs: 30,
                speed: new SpeedPolicy(minSpeed: 5, maxSpeed: 8),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 2.0f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 3,
                durationInSecs: 30,
                speed: new SpeedPolicy(minSpeed: 7, maxSpeed: 12),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 1.8f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 4,
                durationInSecs: 75,
                speed: new SpeedPolicy(minSpeed: 9, maxSpeed: 14),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 1.5f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 5,
                durationInSecs: 90,
                speed: new SpeedPolicy(minSpeed: 11, maxSpeed: 18),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 1.2f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 6,
                durationInSecs: 120,
                speed: new SpeedPolicy(minSpeed: 13, maxSpeed: 22),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 1.0f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2, ObstacleSize.BIG_3X3 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 7,
                durationInSecs: 120,
                speed: new SpeedPolicy(minSpeed: 15, maxSpeed: 26),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 0.8f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2, ObstacleSize.BIG_3X3 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 8,
                durationInSecs: 100,
                speed: new SpeedPolicy(minSpeed: 17, maxSpeed: 32),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 0.6f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
            new(
                number: 9,
                durationInSecs: 100,
                speed: new SpeedPolicy(minSpeed: 19, maxSpeed: 50),
                obstacleSpawn: new ObstacleSpawn(
                    spawnRateInSecs: 0.4f,
                    new[] { ObstacleType.ASTEROID },
                    new[] { ObstacleRoute.LINEAR, ObstacleRoute.DIAGONAL },
                    new[] { ObstacleSize.SMALL_1X1, ObstacleSize.MEDIUM_2X2 }
                ),
                powerUps: Array.Empty<PowerUpProbability>()
            ),
        };
}
