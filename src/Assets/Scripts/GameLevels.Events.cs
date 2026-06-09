public readonly struct NextLevelEvt
{
    public readonly GameLevels.Level LastLevel { get; }
    public readonly GameLevels.Level NextLevel { get; }

    public NextLevelEvt(GameLevels.Level lastLevel, GameLevels.Level nextLevel)
    {
        LastLevel = lastLevel;
        NextLevel = nextLevel;
    }
}
