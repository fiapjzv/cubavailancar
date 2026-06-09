public partial class Bladder
{
    private void IncrCount(RocketCollidedWithAsteroidEvt evt)
    {
        CollisionCount++;

        Logger.Info?.Log($"Asteroid collided with rocket: Count {CollisionCount}!");
        Events.Publish(new BlatterFilledEvt(CollisionCount, FillPercent()));

        if (CollisionCount < COLLISION_TO_GAME_OVER)
        {
            return;
        }
        Logger.Info?.Log("GAME OVER! Too many collisions!");
        Events.Publish(new GameOverEvt());
    }
}

public readonly struct BlatterFilledEvt
{
    public int CollisionCount { get; }
    public float FillPercent { get; }

    public BlatterFilledEvt(int collisionCount, float fillPercent)
    {
        CollisionCount = collisionCount;
        FillPercent = fillPercent;
    }
}
