using System;
using UnityEngine;

public static class Graphics
{
    public static int ShaderPropId(ShaderProp prop)
    {
        var propMagicString = prop switch
        {
            ShaderProp.BASE_COLOR => "_BaseColor",
            ShaderProp.ROTATION => "_Rotation",
            _ => throw new ArgumentOutOfRangeException(nameof(prop), prop, null),
        };

        return Shader.PropertyToID(propMagicString);
    }

    public static Color FromRGBString(string rgb)
    {
        if (!ColorUtility.TryParseHtmlString(rgb, out var color))
        {
            Guard.Panic($"{rgb} This is not a valid RGB color. Example: #C76A3D");
        }

        return color;
    }
}

public enum ShaderProp
{
    BASE_COLOR,
    ROTATION,
}
