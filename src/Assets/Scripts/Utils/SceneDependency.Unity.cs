using System;
using System.Threading.Tasks;

public static partial class SceneDependency
{
    public class Unity : ISceneDependency
    {
        private readonly UnityEngine.AsyncOperation _unityLoad;
        private readonly IGameLogger _logger;

        public float LoadWeight { get; }

        public Unity(UnityEngine.AsyncOperation unityLoad, float loadWeight, IGameLogger logger)
        {
            if (loadWeight is < 0 or > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(loadWeight), loadWeight, "Expected value between 0-1");
            }

            LoadWeight = loadWeight;
            _logger = logger;
            _unityLoad = unityLoad;
        }

        public async Task Load(Action<ISceneDependency, float> informProgress)
        {
            _logger.Debug?.Log("Starting Unity scene load");
            while (_unityLoad.progress < MAX_PROGRESS)
            {
                informProgress(this, _unityLoad.progress);
                _logger.Debug?.Log($"Unity async load scene progress {_unityLoad.progress}");
                await Task.Yield();
            }

            _logger.Debug?.Log("Unity scene load dependency is DONE!");
            informProgress(this, 1f);
        }

        // NOTE: unity decided that progress only goes until 0.9
        //       using 0.89 because of floating number errors 🫠
        private const float MAX_PROGRESS = 0.89f;
    }
}
