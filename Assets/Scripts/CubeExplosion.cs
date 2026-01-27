using System.Collections.Generic;
using UnityEngine;

public class CubeExplosion : MonoBehaviour
{
    public void ExplodeNewCubes(List<Cube> cubes, Vector3 explosionPosition)
    {
        float explosionRadius = 100f;
        float explosionForce = 100f;

        foreach (Cube cube in cubes)
        {
            if (cube.TryGetComponent(out Rigidbody cubeRigidbody))
            {
                cubeRigidbody.AddExplosionForce(explosionForce, explosionPosition, explosionRadius);
            }
        }
    }

    public void ExplodeInRadius(Vector3 explosionPosition, float explosionRadius, float explosionForce)
    {
        foreach (Rigidbody explodableObject in GetExplodableeObjects(explosionPosition, explosionRadius))
        {
            explodableObject.AddExplosionForce(explosionForce, explosionPosition, explosionRadius);
        }
    }

    private List<Rigidbody> GetExplodableeObjects(Vector3 explosionPosition, float explosionRadius)
    {
        Collider[] hits = Physics.OverlapSphere(explosionPosition, explosionRadius);

        List<Rigidbody> cubes = new List<Rigidbody>();

        foreach (Collider hit in hits)
        {
            if (hit.attachedRigidbody != null)
            {
                cubes.Add(hit.attachedRigidbody);
            }
        }

        return cubes;
    }
}