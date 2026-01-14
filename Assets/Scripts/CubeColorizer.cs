using System.Collections.Generic;
using UnityEngine;

public class CubeColorizer : MonoBehaviour
{
    public void SetColor(List<GameObject> cubes)
    {
        foreach (GameObject cube in cubes)
        {
            if (cube.TryGetComponent(out Renderer cubeRenderer))
            {
                cubeRenderer.material.color = Random.ColorHSV();
            }
        }
    }
}