using UnityEngine;

public class MouseWorldPosition : MonoSingleton<MouseWorldPosition>
{
    [Header("GIZOMOS")]
    [SerializeField] private bool _showGizmos = true;
    [SerializeField] private float _gizmosRadius = 0.2f;

    private Camera _mainCamera;

    private void Start()
    {
        _mainCamera = Camera.main;
    }

    public Vector3 GetMouseWorldPosition()
    {
        Ray mouseCameraRay = _mainCamera.ScreenPointToRay(Input.mousePosition);

        return GetPointOnPlane(mouseCameraRay);
    }

    private Vector3 GetPointOnPlane(Ray ray)
    {
        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }
        else
        {
            return Vector3.zero;
        }
    }

    private Vector3 GetPointPhysicsRaycast(Ray ray)
    {
        if (Physics.Raycast(ray, out RaycastHit hitInfo))
        {
            return hitInfo.point;
        }
        else
        {
            return Vector3.zero;
        }
    }

    private void OnDrawGizmos()
    {
        if (_mainCamera == null || !_showGizmos) return;

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(GetMouseWorldPosition(), _gizmosRadius);
    }
}
