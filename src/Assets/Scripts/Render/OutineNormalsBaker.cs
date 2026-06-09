using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Normal = UnityEngine.Vector3;
using Vertex = UnityEngine.Vector3;

public static class OutlineNormalsBaker
{
    public static void BakeNormalsIntoUVChannel(
        MeshFilter meshFilter,
        IGameLogger logger,
        int uvIndex = SMOOTHED_NORMALS_UV_CHANNEL_INDEX
    )
    {
        var sw = Stopwatch.StartNew();
        // NOTE: Use .mesh to create a unique instance so we don't overwrite the original file
        var mesh = meshFilter.mesh;

        var vertexKey = AsVertexKeys(mesh.vertices);
        var normals = mesh.normals;

        var smoothNormals = new List<Normal>(vertexKey.Length);
        var averageNormals = new Dictionary<SafeFloatKey, Normal>();

        for (var i = 0; i < vertexKey.Length; i++)
        {
            var key = vertexKey[i];
            if (!averageNormals.TryAdd(key, normals[i]))
            {
                averageNormals[key] += normals[i];
            }
        }

        for (var i = 0; i < vertexKey.Length; i++)
        {
            var key = vertexKey[i];
            smoothNormals.Add(averageNormals[key].normalized);
        }

        mesh.SetUVs(uvIndex, smoothNormals);
        logger.Debug?.Log(
            $"Success! Smooth normals baked into UV{uvIndex + 1} for {mesh.name} in {sw.ElapsedMilliseconds}ms"
        );
    }

    private static SafeFloatKey[] AsVertexKeys(Vertex[] vertices)
    {
        var result = new SafeFloatKey[vertices.Length];
        for (var i = 0; i < vertices.Length; i++)
        {
            result[i] = new SafeFloatKey(vertices[i]);
        }
        return result;
    }

    public const int SMOOTHED_NORMALS_UV_CHANNEL_INDEX = 1;
}
