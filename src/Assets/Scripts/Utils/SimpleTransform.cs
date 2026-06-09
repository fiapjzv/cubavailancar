using UnityEngine;

public readonly struct SimpleTransform
{
    public Vector3 Pos { get; }
    public Quaternion Rot { get; }

    public SimpleTransform(Vector3 pos, Quaternion rot)
    {
        Pos = pos;
        Rot = rot;
    }

    public override string ToString()
    {
        return $"({Pos}) @ ({Rot})";
    }
}
