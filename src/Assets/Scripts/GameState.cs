using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public partial class GameState : GameBehavior
{
    [SerializeField]
    private UIDocument _hudDocument = null!;
    private VisualElement _uiHud = null!;

    [SerializeField]
    private UIDocument _gameOverDocument = null!;
    private VisualElement _uiGameOver = null!;

    public Scene CurrScene { get; private set; } = Scene.IN_GAME;

    protected override void Init()
    {
        _uiHud = Guard.NotNull(_hudDocument, Logger).rootVisualElement;
        _uiGameOver = Guard.NotNull(_gameOverDocument, Logger).rootVisualElement;

        SetupFade();
    }

    protected override IEnumerable<IDisposable> SubscribeEvents()
    {
        yield return Events.Subscribe<RocketInPositionToStartEvt>(StartGame);
        yield return Events.Subscribe<GameOverEvt>(GameOver);
    }

    // TODO: replace Scene
    public enum Scene
    {
        MENU,
        PREFERENCES,
        STARTING_GAME,
        IN_GAME,
        GAME_OVER,
    }
}

public readonly struct SceneChangedEvt
{
    private GameState.Scene Scene { get; }

    public SceneChangedEvt(GameState.Scene scene)
    {
        Scene = scene;
    }
}
