using UnityEngine;

public partial class SpaceAesthetics : GameBehavior
{
    private IGameSpeed _gameSpeed = null!;
    private Camera _cam = null!;

    protected override void Init()
    {
        _cam = Guard.NotNull(Camera.main, Logger);
        _gameSpeed = Service.Get<IGameSpeed>();

        InitStars();
        EnsureValid();
    }

    public void Update()
    {
        var time = Time.time;
        AdjustStarsSpeed();
        RotateSkybox(time);
    }
}
