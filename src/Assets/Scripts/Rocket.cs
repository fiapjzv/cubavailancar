using System;
using System.Collections.Generic;
using UnityEngine;

public partial class Rocket : GameBehavior
{
    private IGameGrid _gameGrid = null!;

    [SerializeField]
    private Bladder _bladder = null!;

    [SerializeField]
    private Transform _tipPivot = null!;

    private State _currState = State.START_ANIMATION;
    private Quadrant _currQuadrant;

    protected override void Init()
    {
        _gameGrid = Service.Get<IGameGrid>();
        _currQuadrant = GameGrid.StartQuadrant;

        Guard.NotNull(_bladder, Logger);

        SetupThruster();
        SetupEngineGlow();
        SetupCutscene();
        SetupInvulnerabilityOnHit();

        SmoothNormalsForOutline();
        GameplayParamsInit();
        StartAnimationParamsInit();
        Logger.Debug?.Log($"Rocket starting @ {_currQuadrant}");
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<Controls.RailShooter.MoveRocketIntentionEvt>(SteerRocket);
        yield return Events.Subscribe<RocketInPositionToStartEvt>(StartGamePlay);
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(CollisionFlipAnimation);
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(UpdateWobble);
        yield return Events.Subscribe<SetThrusterStrengthEvt>(SetThrusterStrength);
        yield return Events.Subscribe<SetThrusterStrengthEvt>(SetEngineGlowStrength);
        yield return Events.Subscribe<RocketCollidedWithAsteroidEvt>(CollisionInvulnerable);
    }

    public void Update()
    {
        var dt = Time.deltaTime;
        var time = Time.time;

        switch (_currState)
        {
            case State.INTRO_CUTSCENE:
                CutsceneAnimation();
                AnimateThruster(dt);
                AnimateEngineGlow(time);
                break;
            case State.START_ANIMATION:
                HandleStartAnimation();
                AnimateThruster(dt);
                AnimateEngineGlow(time);
                break;
            case State.GAMEPLAY:
                HandleGameplay();
                AnimateThruster(dt);
                AnimateEngineGlow(time);
                break;
            case State.GAME_OVER_ANIMATION:
                HandleGameOver();
                break;
            default:
                throw Guard.Panic($"Unsupported rocket state {_currState}");
        }
    }
}
