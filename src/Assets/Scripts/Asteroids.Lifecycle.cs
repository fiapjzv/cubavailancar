using UnityEngine;

public partial class Asteroids
{
    private float _deadZoneZ;

    // NOTE: if a collision happens after the camera, sometimes the asteroid goes back in positive z direction
    private const float OUTER_SPACE = GameGrid.ASTEROIDS_SPAWN_PLANE_Z + 5;

    private void AsteroidsLifetime(float dt)
    {
        // NOTE: Loops backwards to use Pop and swap algorithm
        for (var i = _activeCount - 1; i >= 0; i--)
        {
            var asteroid = _activeAsteroids[i];
            var z = asteroid.transform.position.z;
            if (z < _deadZoneZ)
            {
                ReleaseAsteroidBackToPool(asteroid, i);
                continue;
            }
            if (z > OUTER_SPACE)
            {
                Logger.Warn?.Log("Detected a asteroid in outer space! Bringing it back to the pool.");
                ReleaseAsteroidBackToPool(asteroid, i);
                continue;
            }

            UpdateAsteroidTransform(asteroid, dt);
            CheckPossiblePositionBasedEvents(asteroid);
        }
    }

    private static void UpdateAsteroidTransform(Asteroid asteroid, float dt)
    {
        asteroid.transform.Translate(asteroid.Velocity * dt, Space.World);
        asteroid.transform.Rotate(asteroid.Rotation * dt, Space.Self);
    }

    private void ReleaseAsteroidBackToPool(Asteroid asteroid, int i)
    {
        _pool.Release(asteroid);
        // NOTE: pop and swap works here because we are iterating backwards
        _activeAsteroids[i] = _activeAsteroids[_activeCount - 1];
        _activeCount--;
    }

    private void CheckPossiblePositionBasedEvents(Asteroid asteroid)
    {
        // NOTE: accel on asteroid after collision to avoid the asteroid to obstruct the camera
        if (!GameGrid.AfterCollisionZone(asteroid.transform.position))
        {
            return;
        }

        asteroid.Accelerate(1.1f);
        Events.Publish(new AsteroidFlewByEvt(asteroid));
    }

    private static float CalculateZIndexForBehindCamera(Camera cam)
    {
        // NOTE: behind the camera assuming that the camera is pointing into +z, from -z without any angle
        return cam.transform.position.z - 0.5f;
    }
}
