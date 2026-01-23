using System;
using UnityEngine;

public class RaycastHandler : MonoBehaviour
{
    [SerializeField] private ClickInput _input;

    public event Action<Cube> CubeClicked;

    private void OnEnable()
    {
        _input.Clicked += PerformRaycast;
    }

    private void OnDisable()
    {
        _input.Clicked -= PerformRaycast;
    }

    private void PerformRaycast()
    {
        Vector3 mousePosition = Input.mousePosition;
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject.TryGetComponent(out Cube cube))
            {
                CubeClicked?.Invoke(cube);
            }
        }
    }
} 