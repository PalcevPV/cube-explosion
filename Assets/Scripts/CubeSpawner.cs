using System.Collections.Generic;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField] private Cube _cubePrefab;

    private int _minCubes = 2;
    private int _maxCubes = 6;
    private float _scaleDivider = 2f;

    public List<Cube> Split(Cube cube, float splitterChance)
    {
        List<Cube> newCubes = new List<Cube>();

        Vector3 cubePositon = cube.transform.position;
        Vector3 cubeScale = cube.transform.localScale;

        int cubeCount = Random.Range(_minCubes, _maxCubes + 1);

        for (int i = 0; i < cubeCount; i++)
        {
            Cube newCube = Instantiate(_cubePrefab, cubePositon, Quaternion.identity);
            newCube.transform.localScale = cubeScale / _scaleDivider;
            newCube.Initialize(splitterChance, cube.ExplosionRadius, cube.ExplosionForce);

            newCubes.Add(newCube);
        }

        DestroyCube(cube);

        return newCubes;
    }

    public void DestroyCube(Cube cube)
    {
        Destroy(cube.gameObject);
    }

    public void SetColor(List<Cube> cubes)
    {
        foreach (Cube cube in cubes)
        {
            if (cube.TryGetComponent(out Renderer cubeRenderer))
            {
                cubeRenderer.material.color = Random.ColorHSV();
            }
        }
    }
}