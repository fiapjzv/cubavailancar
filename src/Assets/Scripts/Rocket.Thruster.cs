using UnityEngine;

public partial class Rocket
{
    [SerializeField]
    private Transform[] _thrusterFlameMeshes = null!;

    private ThrusterBaseTransform[] _thrusterBaseTransforms = null!;
    private int _currFlameToAnimate;
    private float _thrusterTimer;

    private void SetupThruster()
    {
        Guard.NotNull(_thrusterFlameMeshes, Logger);
        _thrusterBaseTransforms = new ThrusterBaseTransform[_thrusterFlameMeshes.Length];

        for (var i = 0; i < _thrusterFlameMeshes.Length; i++)
        {
            var mesh = _thrusterFlameMeshes[i];
            _thrusterBaseTransforms[i] = new ThrusterBaseTransform(mesh);
        }
    }

    private void AnimateThruster(float deltaTime)
    {
        _thrusterTimer += deltaTime;

        if (_thrusterTimer < THRUST_FIRE_FRAME_DURATION)
        {
            return;
        }

        _thrusterTimer = 0;

        var scale = Random.Range(BASE_THRUSTER_FLAME_SCALE, BASE_THRUSTER_FLAME_SCALE + THRUSTER_FLAME_SCALE_VARIANCE);
        var offsetX = Random.Range(-THRUSTER_FLAME_POS_VARIANCE, THRUSTER_FLAME_POS_VARIANCE);
        var offsetZ = Random.Range(-THRUSTER_FLAME_POS_VARIANCE, THRUSTER_FLAME_POS_VARIANCE);
        var flip = Random.value > 0.5f ? 1f : -1f;

        var fire = _thrusterFlameMeshes[_currFlameToAnimate];
        ref var baseTransform = ref _thrusterBaseTransforms[_currFlameToAnimate];

        fire.localScale = new Vector3(
            baseTransform.LocalScale.x * scale * flip,
            baseTransform.LocalScale.y,
            baseTransform.LocalScale.z * scale
        );

        fire.localPosition = new Vector3(
            baseTransform.LocalPos.x + offsetX,
            baseTransform.LocalPos.y,
            baseTransform.LocalPos.z + offsetZ
        );

        _currFlameToAnimate = (_currFlameToAnimate + 1) % _thrusterFlameMeshes.Length;
    }

    private void SetThrusterStrength(SetThrusterStrengthEvt evt)
    {
        Logger.Debug?.Log($"Updating thruster strength to {evt.Strength}");
        for (var i = 0; i < _thrusterFlameMeshes.Length; i++)
        {
            var mesh = _thrusterFlameMeshes[i];
            ref var baseTransform = ref _thrusterBaseTransforms[i];

            baseTransform.ThrusterStrength = evt.Strength;
            mesh.localScale = new Vector3(
                baseTransform.LocalScale.x,
                baseTransform.LocalScale.y,
                baseTransform.LocalScale.z
            );
        }
    }

    private struct ThrusterBaseTransform
    {
        public Vector3 LocalPos { get; }
        public Vector3 LocalScale => _baseScale * ThrusterStrength;

        public float ThrusterStrength { get; set; }

        private readonly Vector3 _baseScale;

        public ThrusterBaseTransform(Transform mesh)
        {
            LocalPos = mesh.localPosition;
            _baseScale = mesh.localScale;
            ThrusterStrength = 1f;
        }
    }

    private const float THRUST_FIRE_FRAME_DURATION = 0.1f;
    private const float BASE_THRUSTER_FLAME_SCALE = 0.7f;
    private const float THRUSTER_FLAME_SCALE_VARIANCE = 0.2f;
    private const float THRUSTER_FLAME_POS_VARIANCE = 0.1f;
}
