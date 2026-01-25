using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CubeSpawner), typeof(CubeExplosion))]
public class CubeHandler : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private CubeExplosion _cubeExplosion;
    [SerializeField] private RaycastHandler _raycastHandler;
    private List<Cube> _cubes = new List<Cube>();

    private void Awake()
    {
        _cubeSpawner = GetComponent<CubeSpawner>();
        _cubeExplosion = GetComponent<CubeExplosion>();
    }

    private void OnEnable()
    {
        _raycastHandler.CubeClicked += TrySplit;
    }

    private void OnDisable()
    {
        _raycastHandler.CubeClicked -= TrySplit;
    }

    private void TrySplit(Cube cube)
    {

        if (cube.CanSplit())
        {
            List<Cube> newCubes = _cubeSpawner.Split(cube, cube.SplitterChance);
            _cubeSpawner.SetColor(newCubes);
            _cubeExplosion.Explode(newCubes, cube.ExplosionRadius, cube.ExplosionForce);

            _cubes.Remove(cube);
            _cubes.AddRange(newCubes);
        }
        else
        {
            _cubes.Remove(cube);
            _cubeExplosion.Explode(_cubes, cube.ExplosionRadius, cube.ExplosionForce);
            _cubeSpawner.DestroyCube(cube);
        }
    }
}