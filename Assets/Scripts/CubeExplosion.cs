using System.Collections.Generic;
using UnityEngine;

public class CubeExplosion : MonoBehaviour
{
    public void Explode(List<Cube> cubes, float _explosionRadius = 100f, float _explosionForce = 100f)
    {
        foreach (Cube cube in cubes)
        {
            if (cube.TryGetComponent(out Rigidbody cubeRigidbody))
            {                    
                cubeRigidbody.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
            }
        }
    }
}                   