using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public MapManager mapManager;
    
    [Header("Camera Settings")]
    public float distanceMultiplier = 1.2f; 
    public float rotationSpeed = 0.5f;
    public float smoothSpeed = 10f; // Controls how "floaty" the camera is
    public float minPitch = 15f;
    public float maxPitch = 85f;

    // We separate target angles from current angles to allow for smooth lerping
    private float targetYaw = 0f;
    private float targetPitch = 45f;
    private float currentYaw = 0f;
    private float currentPitch = 45f;
    private float targetDistance;

    private InputAction lookAction;
    private InputAction orbitActiveAction;

    void Awake()
    {
        lookAction = new InputAction("Look", InputActionType.Value);
        lookAction.AddBinding("<Pointer>/delta");

        orbitActiveAction = new InputAction("OrbitActive", InputActionType.Button);
        orbitActiveAction.AddBinding("<Mouse>/leftButton");
    }

    void OnEnable()
    {
        lookAction.Enable();
        orbitActiveAction.Enable();
    }

    void OnDisable()
    {
        lookAction.Disable();
        orbitActiveAction.Disable();
    }

    void Start()
    {
        if (mapManager == null) mapManager = FindFirstObjectByType<MapManager>();
        
        targetDistance = mapManager.gridSize * distanceMultiplier;
        
        // Snap the camera to the starting position immediately on frame 1
        currentYaw = targetYaw;
        currentPitch = targetPitch;
        UpdateCameraPosition(1f); 
    }

    void LateUpdate()
    {
        // 1. Capture input to update the TARGET rotation
        if (orbitActiveAction.IsPressed())
        {
            Vector2 lookDelta = lookAction.ReadValue<Vector2>();
            
            targetYaw += lookDelta.x * rotationSpeed;
            targetPitch -= lookDelta.y * rotationSpeed;
            
            targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch); 
        }

        // 2. Smoothly move the CURRENT rotation toward the TARGET rotation
        UpdateCameraPosition(Time.deltaTime * smoothSpeed);
    }

    private void UpdateCameraPosition(float t)
    {
        // Mathf.LerpAngle handles the 360-degree wrap-around perfectly
        currentYaw = Mathf.LerpAngle(currentYaw, targetYaw, t);
        currentPitch = Mathf.LerpAngle(currentPitch, targetPitch, t);

        Vector3 targetCenter = Vector3.up * 5.0f;

        // Calculate position on the sphere using spherical coordinates
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        Vector3 position = targetCenter - (rotation * Vector3.forward * targetDistance);

        // Apply to the camera
        transform.position = position;
        transform.LookAt(targetCenter);
    }
}