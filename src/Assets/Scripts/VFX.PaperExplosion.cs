using UnityEngine;

public partial class VFX
{
    [SerializeField]
    private ParticleSystem _paperExplosionEmitter = null!;

    // NOTE: this number must match
    private readonly ParticleSystem.Particle[] _particleBuffer = new ParticleSystem.Particle[150];

    private void OnSpawnExplosion(RocketCollidedWithAsteroidEvt evt)
    {
        //TODO: fix this
        return;

        Guard.NotNull(_paperExplosionEmitter, Logger);

        var dirToCamera = (_cam.transform.position - evt.ContactPoint).normalized;
        var explosionDirection = Vector3.Lerp(evt.SurfaceNormal, dirToCamera, PARTICLES_SKEW_FACTOR).normalized;

        _paperExplosionEmitter.transform.SetPositionAndRotation(
            evt.ContactPoint,
            // Quaternion.LookRotation(explosionDirection)
            Quaternion.LookRotation(evt.SurfaceNormal)
        );

        var particlesCount = Random.Range(MIN_PAPER_BALLS_PER_BURST, MAX_PAPER_BALLS_PER_BURST);
        _paperExplosionEmitter.Emit(particlesCount);

        var aliveCount = _paperExplosionEmitter.GetParticles(_particleBuffer);
        var startIndex = Mathf.Max(0, aliveCount - particlesCount);

        Logger.Debug?.Log($"Kabum! {aliveCount}");
        for (var i = startIndex; i < aliveCount; i++)
        {
            _particleBuffer[i].velocity += new Vector3(0, 0, _kabum);
            // _particleBuffer[i].velocity += evt.Asteroid.Velocity;
            Logger.Debug?.Log($"Adding velocity {_particleBuffer[i].velocity}");
        }

        _paperExplosionEmitter.SetParticles(_particleBuffer, aliveCount);
    }

    [SerializeField]
    private float _kabum = -10;
    private const int MIN_PAPER_BALLS_PER_BURST = 15;
    private const int MAX_PAPER_BALLS_PER_BURST = 30;
    private const float PARTICLES_SKEW_FACTOR = 0.25f;
}
