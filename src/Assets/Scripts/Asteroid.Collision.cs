using UnityEngine;

public partial class Asteroid
{
    private void OnTriggerEnter(Collider otherObjCollider)
    {
        if (otherObjCollider.TryGetComponent<Asteroid>(out var asteroidCollider))
        {
            HandleAsteroidCollision(asteroidCollider);
            return;
        }

        if (otherObjCollider.TryGetComponent<Rocket>(out var rocketCollider))
        {
            Logger.Info?.Log("Rocket collided with asteroid!");
            Events.Publish(new RocketCollidedWithAsteroidEvt(this, rocketCollider, otherObjCollider));
            return;
        }
    }

    private void HandleAsteroidCollision(Asteroid other)
    {
        Logger.Debug?.Log("Double Swap");
        // NOTE: Prevent the "Double Swap" trap
        if (gameObject.GetInstanceID() > other.gameObject.GetInstanceID())
        {
            return;
        }

        Events.Publish(new AsteroidsCollidedEvt(this, other));
    }
}
