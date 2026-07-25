using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float rotationSpeed = 5f;
    public float zoomSpeed = 10f;
    public float minDistance = 5f;
    public float maxDistance = 100f;
    public float autoFocusSpeed = 2f;
    
    private float currentDistance = 20f;
    private Vector3 focusPoint = Vector3.zero;
    private float yaw = 0f;
    private float pitch = 20f;
    
    void Start()
    {
        currentDistance = Vector3.Distance(transform.position, focusPoint);
        
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }
    
    void LateUpdate()
    {
        AutoFocusOnPlanets();
        HandleRotation();
        HandleZoom();
        UpdateCameraPosition();
    }
    
    void AutoFocusOnPlanets()
    {
        GravityBody[] bodies = FindObjectsOfType<GravityBody>();
        
        if (bodies.Length > 0)
        {
            Vector3 center = Vector3.zero;
            foreach (GravityBody body in bodies)
            {
                center += body.transform.position;
            }
            center /= bodies.Length;
            
            focusPoint = Vector3.Lerp(focusPoint, center, Time.deltaTime * autoFocusSpeed);
        }
    }
    
    void HandleRotation()
    {
        if (Input.GetMouseButton(1))
        {
            float horizontal = Input.GetAxis("Mouse X") * rotationSpeed;
            float vertical = -Input.GetAxis("Mouse Y") * rotationSpeed;
            
            yaw += horizontal;
            pitch += vertical;
            
            pitch = Mathf.Clamp(pitch, -89f, 89f);
        }
    }
    
    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            currentDistance -= scroll * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }
    }
    
    void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 direction = rotation * Vector3.back;
        
        transform.position = focusPoint + direction * currentDistance;
        transform.LookAt(focusPoint);
    }
}