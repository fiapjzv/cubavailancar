public partial class GameLevels
{
    private void Tick(float dt)
    {
        _totalGameTimeInSecs += dt;
        CurrLevel!.ElapsedTime += dt;

        if (CurrLevel.ElapsedTime < CurrLevel.Design.DurationInSecs)
        {
            return;
        }

        _levelIdx++;
        if (_levelIdx < _allLevels.Length)
        {
            var lastLevel = CurrLevel;
            CurrLevel = new Level(_allLevels[_levelIdx]);

            Logger.Info?.Log($"Level changed to {CurrLevel.Design.Number}");
            Events.Publish(new NextLevelEvt(lastLevel, CurrLevel));
            return;
        }

        CurrLevel = null;
        Events.Publish(new GameCompleted(_totalGameTimeInSecs));
    }
}
