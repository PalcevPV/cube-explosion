using UnityEngine;

public class RaycastHandler : MonoBehaviour
{
    [SerializeField] private ClickInput _input;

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
        Debug.DrawRay(ray.origin, ray.direction * 20, Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Cube cube = hit.collider.gameObject.GetComponent<Cube>();

            if (cube != null)
            {
                cube.OnClicked();
            }
        }
    }
}
