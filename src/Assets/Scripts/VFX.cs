using System;
using System.Collections.Generic;
using UnityEngine;

public partial class VFX : GameBehavior
{
    private Camera _cam = null!;

    protected override void Init()
    {
        _cam = Guard.NotNull(Camera.main, Logger);
        SetupCardboardExplosion();
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(OnSpawnExplosion);
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(CardboardExplosion);
    }
}
