using System.Runtime.CompilerServices;
using UnityEngine;

public partial class SpaceAesthetics
{
    [SerializeField]
    private ParticleSystem _starsEmitter = null!;
    private ParticleSystem.MainModule _starsMainModule;

    private void InitStars()
    {
        Guard.NotNull(_starsEmitter, Logger);
        _starsMainModule = _starsEmitter.main;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AdjustStarsSpeed()
    {
        _starsMainModule.simulationSpeed = _gameSpeed.GlobalSpeed;
    }
}
