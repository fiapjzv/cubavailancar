using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public interface IGameLevels
{
    /// <summary>Null if the game does not started.</summary>
    GameLevels.Level? CurrLevel { get; }
}

public partial class GameLevels : GameBehavior, IGameLevels
{
    private int _levelIdx;
    private float _totalGameTimeInSecs;

    private LevelDesign[] _allLevels = null!;
    public Level? CurrLevel { get; private set; }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<RocketInPositionToStartEvt>(StartGamePlay);
    }

    private void StartGamePlay(RocketInPositionToStartEvt obj)
    {
        CurrLevel = new Level(_allLevels[0]);
        _totalGameTimeInSecs = 0f;

        Logger.Info?.Log($"Starting game with {_allLevels.Length} levels.");
        Logger.Info?.Log($"Game max Duration: {TimeSpan.FromSeconds(_allLevels.Sum(l => l.DurationInSecs)):g}");
    }

    protected override void Init()
    {
        _allLevels = Generate();
    }

    public void Update()
    {
        if (CurrLevel is null)
        {
            return;
        }

        var dt = Time.deltaTime;
        Tick(dt);
    }
}
