using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CubeSpawner), typeof(CubeExplosion))]
public class CubeHandler : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private CubeExplosion _cubeExplosion;
    [SerializeField] private List<Cube> _cubes;

    private void Awake()
    {
        _cubeSpawner = GetComponent<CubeSpawner>();
        _cubeExplosion = GetComponent<CubeExplosion>();
    }

    private void OnEnable()
    {
        foreach (var cube in _cubes)
        {
            cube.SplitRequest += TrySplit;
        }
    }

    private void OnDisable()
    {
        foreach (var cube in _cubes)
        {
            cube.SplitRequest -= TrySplit;
        }
    }

    private void TrySplit(Cube cube)
    {
        if (cube.CanSplit())
        {
            List<Cube> newCubes = _cubeSpawner.Split(cube, cube.SplitterChance);
            _cubeSpawner.SetColor(newCubes);
            _cubeExplosion.Explode(newCubes);

            SubscribeCubes(newCubes);
        }
        else
        {
            cube.SplitRequest -= TrySplit;
            Destroy(cube.gameObject);
        }
    }

    private void SubscribeCubes(List<Cube> cubes)
    {
        foreach (var cube in cubes)
        {
            cube.SplitRequest += TrySplit;
        }

        _cubes.AddRange(cubes);
    }
}