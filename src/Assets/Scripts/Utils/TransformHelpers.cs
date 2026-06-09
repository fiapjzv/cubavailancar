using System.Runtime.CompilerServices;
using UnityEngine;

public static class TransformHelpers
{
    /// <summary>
    /// Calculates a new position and rotation as if the object orbited around a pivot point.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (Vector3 pos, Quaternion rot) RotateAround(
        this Vector3 objPos,
        Quaternion objRot,
        Vector3 pivot,
        Quaternion rotDelta
    )
    {
        var finalRotation = rotDelta * objRot;
        var offsetFromPivot = objPos - pivot;
        var finalPosition = pivot + (rotDelta * offsetFromPivot);
        return (finalPosition, finalRotation);
    }
}
