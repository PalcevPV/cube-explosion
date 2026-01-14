using UnityEngine;
using System.Collections.Generic;

public class CubeSplitter : MonoBehaviour
{
    [SerializeField] private GameObject _cubePrefab;

    private int _minCubes = 2;
    private int _maxCubes = 6;
    private float _scaleDivider = 2f;

    public List<GameObject> Split(float splitterChance)
    {
        List<GameObject> newCubes = new List<GameObject>();

        Vector3 cubePositon = transform.position;
        Vector3 cubeScale = transform.localScale;

        int cubeCount = Random.Range(_minCubes, _maxCubes);

        for (int i = 0; i < cubeCount; i++)
        {
            GameObject newCube = Instantiate(_cubePrefab, cubePositon, Quaternion.identity);
            newCube.transform.localScale = cubeScale / _scaleDivider;
            if (newCube.TryGetComponent<Cube>(out Cube component))
            {
                component.Initialize(splitterChance);
            }

            newCubes.Add(newCube);
        }

        Destroy(gameObject);

        return newCubes;
    }
}