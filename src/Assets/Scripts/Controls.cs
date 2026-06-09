using System;
using System.Collections.Generic;

public partial class Controls : GameBehavior
{
    private PlayerInputActions _input = null!;

    protected override void Init()
    {
        _input = new PlayerInputActions();
        BindRailShooterEvents(_input.RailShooter);
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<RocketInPositionToStartEvt>(_ =>
        {
            RailShooterControls(enable: true);
        });

        yield return Events.Subscribe<GameOverEvt>(_ =>
        {
            RailShooterControls(enable: false);
        });
    }
}
