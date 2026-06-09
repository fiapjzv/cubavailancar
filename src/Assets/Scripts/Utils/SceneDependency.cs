using System;
using System.Threading.Tasks;

public interface ISceneDependency
{
    float LoadWeight { get; }
    Task Load(Action<ISceneDependency, float> informProgress);
}

public static partial class SceneDependency
{
    public static ISceneDependency[] Dependencies(
        this Scene scene,
        UnityEngine.AsyncOperation sceneLoad,
        IGameLogger logger
    )
    {
        return scene switch
        {
            Scene.Bootstrap => throw new NotImplementedException(),
            Scene.MainMenu => new[] { new Unity(sceneLoad, 1, logger) },
            Scene.InGame => new[] { new Unity(sceneLoad, 1, logger) },
            Scene.IntroCutscene => new[] { new Unity(sceneLoad, 1, logger) },
            _ => throw new ArgumentOutOfRangeException(nameof(scene), scene, null),
        };
    }
}
