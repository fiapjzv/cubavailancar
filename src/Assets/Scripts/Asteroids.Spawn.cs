public partial class Asteroids
{
    private float _nextSpawnTime;

    private bool ShouldSpawnNewAsteroid(float time, GameLevels.LevelDesign level)
    {
        var itsTime = time >= _nextSpawnTime;

        if (!itsTime)
        {
            return false;
        }

        _nextSpawnTime = time + level.ObstacleSpawn.SpawnRateInSecs;

        var poolSizeOverflow = _activeCount >= POOL_SIZE;
        if (!poolSizeOverflow)
        {
            return true;
        }

        Logger.Error?.Log($"Pool size overflow on level {level.Number}!");
        return false;
    }

    private void SpawnNewAsteroid(GameLevels.Level level)
    {
        var asteroid = _pool.Get();
        asteroid.Setup(_grid, level.Design);

        _activeAsteroids[_activeCount] = asteroid;
        _activeCount++;
    }
}
