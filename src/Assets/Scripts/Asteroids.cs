using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public partial class Asteroids : GameBehavior
{
    [SerializeField]
    private GameObject _asteroidPrefab = null!;

    private IGameLevels _gameLevels = null!;
    private IObjectPool<Asteroid> _pool = null!;
    private IGameGrid _grid = null!;

    private readonly Asteroid[] _activeAsteroids = new Asteroid[POOL_SIZE];
    private int _activeCount;

    protected override void Init()
    {
        Guard.NotNull(_asteroidPrefab, Logger);
        _grid = Guard.NotNull(Service.Get<IGameGrid>(), Logger);
        _gameLevels = Guard.NotNull(GetComponent<IGameLevels>(), Logger);

        _pool = CreateObjectPool(POOL_SIZE);
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<AsteroidsCollidedEvt>(SwapTargetQuadrants);
        yield return Events.Subscribe<AsteroidsCollidedEvt>(ReverseRotation);
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(PutCollidedAsteroidBackToQueue);
    }

    public void Start()
    {
        var cam = Guard.NotNull(Camera.main, Logger);
        _deadZoneZ = CalculateZIndexForBehindCamera(cam);
    }

    public void Update()
    {
        var currentLvl = _gameLevels.CurrLevel;
        if (currentLvl is null)
        {
            Logger.Debug?.Log("Not started!");
            return;
        }

        var time = Time.time;
        var dt = Time.deltaTime;

        if (ShouldSpawnNewAsteroid(time, currentLvl.Design))
        {
            SpawnNewAsteroid(currentLvl);
        }

        AsteroidsLifetime(dt);
    }

    private const int POOL_SIZE = 10;
}
