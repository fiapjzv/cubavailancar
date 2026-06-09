using System.Runtime.CompilerServices;
using UnityEngine;
using static WobbleLevel;

public partial class Rocket
{
    private WobbleLevel _currWobbleLevel = UNDAMAGED;
    private WobbleParams _currWobbleParams;

    private Vector3 _posOffsets;
    private Vector3 _rotOffsets;

    private void PopulateWobbleRandomOffsets()
    {
        _posOffsets = new Vector3(Random.Range(0f, 100f), Random.Range(0f, 100f), Random.Range(0f, 100f));
        _rotOffsets = new Vector3(Random.Range(0f, 100f), Random.Range(0f, 100f), Random.Range(0f, 100f));
        _currWobbleParams = UpdateWobbleSettings();
    }

    private (Vector3 unstablePos, Quaternion unstableRot) WobbleAround(Vector3 stablePos, Quaternion stableRot)
    {
        var time = Time.time;
        var (posWobbleAmount, posWobbleSpeed, rotWobbleAmount, rotWobbleSpeed) = _currWobbleParams;

        var drift = Wobble(_posOffsets, posWobbleAmount, posWobbleSpeed, time);
        var driftedPos = stablePos + drift;

        var rotAngle = Wobble(_rotOffsets, rotWobbleAmount, rotWobbleSpeed, time);
        var wobbleRotation = Quaternion.Euler(rotAngle);
        wobbleRotation.ToAngleAxis(out var totalAngle, out var localAxis);

        var worldAxis = stableRot * localAxis;
        var rotationDelta = Quaternion.AngleAxis(totalAngle, worldAxis);
        var pivotWorldPos = driftedPos + (stableRot * _tipPivot.localPosition);

        return driftedPos.RotateAround(stableRot, pivotWorldPos, rotationDelta);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector3 Wobble(Vector3 randomSeed, float amount, float speed, float time)
    {
        return new Vector3(
                x: Noise.NormalizedPerlin(randomSeed.x, speed, time),
                y: Noise.NormalizedPerlin(randomSeed.y, speed, time),
                z: Noise.NormalizedPerlin(randomSeed.z, speed, time)
            ) * amount;
    }

    private WobbleParams UpdateWobbleSettings() =>
        _currWobbleLevel switch
        {
            UNDAMAGED => _undamagedParams,
            NOTHING_BUT_A_SCRATCH => _scratchParams,
            DAMAGED => _damagedParams,
            SIGNIFICANT_DAMAGE => _significantDamageParams,
            IMMINENT_CATASTROPHE => _chaosParams,
            _ => _undamagedParams,
        };

    private static readonly WobbleParams _undamagedParams = new(
        posWobbleSpeed: 3f,
        posWobbleAmount: 0.1f,
        rotWobbleSpeed: 5f,
        rotWobbleAmount: 0.5f
    );

    private static readonly WobbleParams _scratchParams = new(
        posWobbleSpeed: 3f,
        posWobbleAmount: 0.1f,
        rotWobbleSpeed: 5f,
        rotWobbleAmount: 1f
    );

    private static readonly WobbleParams _damagedParams = new(
        posWobbleSpeed: 2,
        posWobbleAmount: 0.5f,
        rotWobbleSpeed: 2f,
        rotWobbleAmount: 5f
    );

    private static readonly WobbleParams _significantDamageParams = new(
        posWobbleSpeed: 3f,
        posWobbleAmount: 0.5f,
        rotWobbleSpeed: 3f,
        rotWobbleAmount: 8f
    );

    private static readonly WobbleParams _chaosParams = new(
        posWobbleSpeed: 3f,
        posWobbleAmount: 1f,
        rotWobbleSpeed: 3f,
        rotWobbleAmount: 8f
    );

    private readonly struct WobbleParams
    {
        public float PosWobbleSpeed { get; }
        public float PosWobbleAmount { get; }
        public float RotWobbleSpeed { get; }
        public float RotWobbleAmount { get; }

        public WobbleParams(float posWobbleSpeed, float posWobbleAmount, float rotWobbleSpeed, float rotWobbleAmount)
        {
            PosWobbleSpeed = posWobbleSpeed;
            PosWobbleAmount = posWobbleAmount;
            RotWobbleSpeed = rotWobbleSpeed;
            RotWobbleAmount = rotWobbleAmount;
        }

        public void Deconstruct(
            out float posWobbleAmount,
            out float posWobbleSpeed,
            out float rotWobbleAmount,
            out float rotWobbleSpeed
        )
        {
            posWobbleAmount = PosWobbleAmount;
            posWobbleSpeed = PosWobbleSpeed;
            rotWobbleAmount = RotWobbleAmount;
            rotWobbleSpeed = RotWobbleSpeed;
        }
    }

    private void UpdateWobble(RocketCollidedWithAsteroidEvt evt)
    {
        if (_bladder.CollisionCount == 0)
        {
            _currWobbleLevel = UNDAMAGED;
            return;
        }

        var dmgPercent = (float)_bladder.CollisionCount / Bladder.COLLISION_TO_GAME_OVER;

        _currWobbleLevel =
            dmgPercent > 0.79 ? IMMINENT_CATASTROPHE
            : dmgPercent > 0.59 ? SIGNIFICANT_DAMAGE
            : dmgPercent > 0.39 ? DAMAGED
            : NOTHING_BUT_A_SCRATCH;
        _currWobbleParams = UpdateWobbleSettings();

        Logger.Debug?.Log($"Updating wobble level to {_currWobbleLevel}");
    }
}

public enum WobbleLevel
{
    /// <summary>Continuous regular small vibrancy. Everything is working as planned.</summary>
    UNDAMAGED,

    /// <summary>Minor cosmetic damage. Slightly more noticeable vibration, but highly controllable.</summary>
    NOTHING_BUT_A_SCRATCH,

    /// <summary>Moderate damage. Wobble is visibly affecting stability and trajectory.</summary>
    DAMAGED,

    /// <summary>Severe damage. Heavy, erratic wobbling making navigation quite difficult.</summary>
    SIGNIFICANT_DAMAGE,

    /// <summary>Almost catastrophic damage. Player is about to lose.</summary>
    IMMINENT_CATASTROPHE,
}
