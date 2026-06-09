using Unity.VisualScripting;
using UnityEngine;

public partial class VFX
{
    public static void Setup(GameManager gameManager, GameSettings gameSettings, IGameLogger logger)
    {
        var vfx = gameManager.AddComponent<VFX>();
        vfx.WireUp(gameSettings.paperExplosionEmitterPrefab);
        logger.Info?.Log("VFX setup complete!");
    }

    private void WireUp(ParticleSystem paperExplosionEmitterPrefab)
    {
        _paperExplosionEmitter = Instantiate(paperExplosionEmitterPrefab);
    }
}
