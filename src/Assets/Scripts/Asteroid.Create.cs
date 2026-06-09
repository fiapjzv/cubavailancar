using UnityEngine;

public partial class Asteroid
{
    private const float NOISE_SCALE = 1.2f;
    private const float DISPLACEMENT_STRENGTH = 1.25f;

    public static Asteroid Create(Asteroids pool, GameObject asteroidPrefab, IGameLogger logger)
    {
        var asteroidObj = Instantiate(asteroidPrefab, pool.transform, worldPositionStays: false);
        var meshFilter = asteroidObj.GetComponentInChildren<MeshFilter>();

        if (meshFilter is null)
        {
            throw Guard.Panic("Asteroid creation failed: missing MeshFilter.");
        }

        var mesh = meshFilter.mesh;
        var vertices = mesh.vertices;

        var seedX = Random.Range(0f, 1000f);
        var seedY = Random.Range(0f, 1000f);

        for (var v = 0; v < vertices.Length; v++)
        {
            var vertex = vertices[v];

            var noiseXY = Mathf.PerlinNoise(vertex.x * NOISE_SCALE + seedX, vertex.y * NOISE_SCALE + seedY);
            var noiseYZ = Mathf.PerlinNoise(vertex.y * NOISE_SCALE + seedX, vertex.z * NOISE_SCALE + seedY);
            var noiseXZ = Mathf.PerlinNoise(vertex.z * NOISE_SCALE + seedX, vertex.x * NOISE_SCALE + seedY);

            var noise = (noiseXY + noiseYZ + noiseXZ) / 3f;
            var displacement = (noise - 0.5f) * 2f * DISPLACEMENT_STRENGTH;

            vertices[v] = vertex + vertex.normalized * displacement;
        }

        logger.Debug?.Log($"Asteroid created with {vertices.Length} vertices");
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return Guard.NotNull(asteroidObj.GetComponent<Asteroid>(), logger);
    }
}
