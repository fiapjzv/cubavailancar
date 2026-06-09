using UnityEngine;

public readonly struct AsteroidsCollidedEvt
{
    public Asteroid Asteroid { get; }
    public Asteroid Other { get; }

    public AsteroidsCollidedEvt(Asteroid asteroid, Asteroid other)
    {
        Asteroid = asteroid;
        Other = other;
    }

    public void Deconstruct(out Asteroid asteroid, out Asteroid otherAsteroid)
    {
        asteroid = Asteroid;
        otherAsteroid = Other;
    }
}

public readonly struct RocketCollidedWithAsteroidEvt
{
    public Asteroid Asteroid { get; }
    public Rocket Rocket { get; }
    public Vector3 ContactPoint { get; }
    public Vector3 SurfaceNormal { get; }

    public RocketCollidedWithAsteroidEvt(Asteroid asteroid, Rocket rocket, Collider rocketCollider)
    {
        Asteroid = asteroid;
        Rocket = rocket;

        var asteroidPos = asteroid.transform.position;
        var direction = (rocketCollider.bounds.center - asteroidPos).normalized;

        if (rocketCollider.Raycast(new Ray(asteroidPos, direction), out var hit, 50f))
        {
            ContactPoint = hit.point;
            SurfaceNormal = hit.normal;
        }
        else
        {
            ContactPoint = rocketCollider.ClosestPoint(asteroidPos);
            SurfaceNormal = (asteroidPos - ContactPoint).normalized;
        }
    }
}

public readonly struct AsteroidFlewByEvt
{
    public Asteroid Asteroid { get; }

    public AsteroidFlewByEvt(Asteroid asteroid)
    {
        Asteroid = asteroid;
    }
}
