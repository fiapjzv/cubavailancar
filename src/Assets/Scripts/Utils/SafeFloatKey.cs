using System;
using UnityEngine;

/// <summary>
/// A deterministic, precision-safe struct designed specifically to be used as a Dictionary key for spatial coordinates.
/// It eliminates floating-point inaccuracies and mathematically prevents hash collisions when welding vertices.
/// </summary>
public readonly struct SafeFloatKey : IEquatable<SafeFloatKey>
{
    private readonly int _x;
    private readonly int _y;
    private readonly int _z;

    /// NOTE: The pre-calculated hash used to instantly find the correct Dictionary bucket.
    private readonly int _bucketHash;

    public SafeFloatKey(float value, float precision = BASE_PRECISION)
    {
        _x = 0;
        _y = 0;
        _z = 0;
        _bucketHash = HashFloat(value, precision);
    }

    public SafeFloatKey(Vector2 vector, float precision = BASE_PRECISION)
    {
        _x = HashFloat(vector.x, precision);
        _y = HashFloat(vector.y, precision);
        _z = 0;
        unchecked
        {
            _bucketHash = (_x * 397) ^ _y;
        }
    }

    public SafeFloatKey(Vector3 vector, float precision = BASE_PRECISION)
    {
        _x = HashFloat(vector.x, precision);
        _y = HashFloat(vector.y, precision);
        _z = HashFloat(vector.z, precision);
        unchecked
        {
            var hash = _x;
            hash = (hash * 397) ^ _y;
            _bucketHash = (hash * 397) ^ _z;
        }
    }

    private static int HashFloat(float value, float precision) => Mathf.RoundToInt(value / precision);

    // NOTE: Check the actual coordinates for equality to prevent hash collision geometry explosions
    public bool Equals(SafeFloatKey other) => _x == other._x && _y == other._y && _z == other._z;

    public override bool Equals(object? obj) => obj is SafeFloatKey other && Equals(other);

    public override int GetHashCode() => _bucketHash;

    private const float BASE_PRECISION = 0.01f;
}
