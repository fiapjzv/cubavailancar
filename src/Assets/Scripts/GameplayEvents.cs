public readonly struct RocketInPositionToStartEvt { }

public readonly struct GameCompleted
{
    public float TotalGameTime { get; }

    public GameCompleted(float totalGameTimeInSecs)
    {
        TotalGameTime = totalGameTimeInSecs;
    }
}

public readonly struct GameOverEvt { }
