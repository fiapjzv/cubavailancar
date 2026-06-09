using System.Linq;
using UnityEngine;

public partial class Rocket
{
    private void SmoothNormalsForOutline()
    {
        var rocketGeoMeshFilter = GetComponentsInChildren<MeshFilter>()
            .FirstOrDefault(m => m.mesh.name.Contains(ROCKET_MESH_NAME));
        rocketGeoMeshFilter = Guard.NotNull(rocketGeoMeshFilter, Logger);
        OutlineNormalsBaker.BakeNormalsIntoUVChannel(rocketGeoMeshFilter, Logger);
    }

    private const string ROCKET_MESH_NAME = "rocket";
}
