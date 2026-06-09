using System.Threading;

public partial class GameManager
{
    private static (IEvents, IGameLogger) SetupBasicServices()
    {
        const LogLvl _logLvl =
#if DEBUG
        LogLvl.DEBUG;
#else
        LogLvl.INFO;
#endif
        var logger = new UnityLogger(_logLvl);
        var events = new UnityEvents(SynchronizationContext.Current, logger);
        var i18N = new I18NImpl(events, logger);
        var scenes = new Scenes(events, logger);

        Service.Register<IGameLogger>(logger);
        Service.Register<IEvents>(events);
        Service.Register<I18N>(i18N);
        Service.Register(new PlayerPreferences());
        Service.RegisterPrivate(scenes);
        logger.Info?.Log("Setup services complete");
        return (events, logger);
    }

    private static void SetupGameServices(IEvents events, IGameLogger logger)
    {
        Service.Register<IGameGrid>(new GameGrid(logger));
        Service.Register<IGameSpeed>(new GameSpeed(events, logger));
    }
}
