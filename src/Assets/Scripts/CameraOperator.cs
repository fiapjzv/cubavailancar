using System;
using System.Collections.Generic;
using UnityEngine;
using static CameraOperator.State;

public partial class CameraOperator : GameBehavior
{
    private Camera _cam = null!;
    private State _currState = GAMEPLAY;

    protected override void Init()
    {
        _cam = Guard.NotNull(Camera.main, Logger);
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<Rocket.MoveStartEvt>(FollowRocket);
    }

    private void Update()
    {
        var result = _currState switch
        {
            MAIN_MENU => UIStaticPos(),
            GAMEPLAY => FollowRocketAround(),
            CUTSCENE => PerformCutscene(),
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    public enum State
    {
        MAIN_MENU,
        GAMEPLAY,
        CUTSCENE,
    }
}
