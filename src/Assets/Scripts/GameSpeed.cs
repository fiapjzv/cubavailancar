public interface IGameSpeed
{
    /// <summary>This should be used as a multiplier factor on each game object speed.</summary>
    float GlobalSpeed { get; }
}

public partial class GameSpeed : IGameSpeed
{
    private readonly IEvents _events;
    private readonly IGameLogger _logger;

    public GameSpeed(IEvents events, IGameLogger logger)
    {
        _events = events;
        _logger = logger;
    }

    public float GlobalSpeed { get; private set; } = GAME_START_SPEED;

    private const float GAME_START_SPEED = 1f;
}
