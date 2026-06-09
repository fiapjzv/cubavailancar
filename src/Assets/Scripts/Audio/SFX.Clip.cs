using UnityEngine;

public abstract class SFXClip
{
    public AudioClip Clip { get; }
    public GameState GameState { get; }

    protected SFXClip(string path, GameState gameState)
    {
        GameState = gameState;
        Clip = Resources.Load<AudioClip>(path) ?? throw Guard.Panic($"Missing SFX clip at Resources/{path}");
    }
}

public partial class SFX
{
    private FlybySFX _flybySFX = null!;
    private GameOverSFX _gameOverSFX = null!;

    private void LoadSoundEffectsClips()
    {
        _flybySFX = new FlybySFX(SFX_FLYBY_PATH, _gameState);
        _gameOverSFX = new GameOverSFX(SFX_GAME_OVER_PATH, _gameState);
    }

    private const string SFX_RESOURCE_DIR = "Audio/SFX/";
    public const string SFX_FLYBY_PATH = SFX_RESOURCE_DIR + "flyby";
    public const string SFX_GAME_OVER_PATH = SFX_RESOURCE_DIR + "gameover";
}
