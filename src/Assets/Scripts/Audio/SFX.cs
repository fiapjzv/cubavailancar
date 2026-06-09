using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public partial class SFX : GameBehavior
{
    [SerializeField]
    private Rocket _rocket = null!;

    [SerializeField]
    private GameState _gameState = null!;

    [SerializeField]
    private AudioSource[] _audioSources = null!;
    private int _currAudioSourceIndex;

    protected override void Init()
    {
        Guard.NotNull(_rocket, Logger);
        Guard.NotNull(_gameState, Logger);
        LoadSoundEffectsClips();
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<AsteroidFlewByEvt>(evt =>
            _flybySFX.Play(_rocket, evt.Asteroid, AnyAudioSource())
        );

        yield return Events.Subscribe<RocketInPositionToStartEvt>(_gameOverSFX.RestartGame);
        yield return Events.Subscribe<GameOverEvt>(_ => _gameOverSFX.Play(AnyAudioSource()));
    }

    public static readonly float MAX_AUDIBLE_DISTANCE_SQUARED =
        GameGrid.WIDTH * GameGrid.WIDTH + GameGrid.HEIGHT * GameGrid.HEIGHT;

    private AudioSource AnyAudioSource()
    {
        _currAudioSourceIndex = (_currAudioSourceIndex + 1) % _audioSources.Length;
        return _audioSources[_currAudioSourceIndex];
    }
}
