using System;
using System.Collections.Generic;

public partial class Bladder : GameBehavior
{
    public int CollisionCount { get; private set; }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(IncrCount);
    }

    public const int COLLISION_TO_GAME_OVER = 5;

    public float FillPercent()
    {
        return (float)CollisionCount / COLLISION_TO_GAME_OVER;
    }
}
