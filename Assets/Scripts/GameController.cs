using UnityEngine;
using UnityEngine.InputSystem; // Required for the new Input System

public class GameController : MonoBehaviour
{
    public MapManager mapManager;

    // Code-defined Input Actions (no Editor setup required!)
    private InputAction moveAction;
    private InputAction regenerateAction;

    void Awake()
    {
        // Define Movement as a 2D Vector composite (WASD)
        moveAction = InputSystem.actions.FindAction("Move");

        // Define Regenerate as a discrete button press (Space)
        regenerateAction = InputSystem.actions.FindAction("Jump");

        // Subscribe to the 'performed' events
        moveAction.performed += OnMovePerformed;
        regenerateAction.performed += OnRegeneratePerformed;
    }

    void OnEnable()
    {
        moveAction.Enable();
        regenerateAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        regenerateAction.Disable();
    }

    void Start()
    {
        if (mapManager == null) mapManager = FindObjectOfType<MapManager>();

        // Delay setup slightly so MapManager's Start() finishes instantiating blocks
        Invoke(nameof(SetupGame), 0.1f); 
    }

    private void SetupGame()
    {
        mapManager.OnGoalReached += HandleGoalReached;

        int center = mapManager.gridSize / 2;
        Vector2Int start = new Vector2Int(center, center);
        Vector2Int goal = new Vector2Int(mapManager.gridSize - 1, mapManager.gridSize - 1);

        // Make sure the start location is actually above sea level initially
        if (mapManager.blocks[start.x, start.y].targetHeight < mapManager.seaLevel)
        {
            mapManager.blocks[start.x, start.y].SetTargetHeight(mapManager.seaLevel + 1f);
        }

        mapManager.UpdateEntities(start, start, goal);
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        if (mapManager == null || mapManager.blocks == null) return;

        Vector2 moveInput = context.ReadValue<Vector2>();
        
        // Ignore key releases
        if (moveInput == Vector2.zero) return;

        // Get the camera's orientation
        Transform camTransform = Camera.main.transform;
        Vector3 camForward = camTransform.forward;
        Vector3 camRight = camTransform.right;

        // Flatten the camera vectors on the Y axis so movement stays purely horizontal
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        // Calculate the desired physical direction in world space
        Vector3 worldMoveDir = (camForward * moveInput.y) + (camRight * moveInput.x);

        int dx = 0;
        int dz = 0;

        // Because our grid is strict integers, we must determine the dominant axis of the world movement
        if (Mathf.Abs(worldMoveDir.x) > Mathf.Abs(worldMoveDir.z))
        {
            // Moving primarily along the X axis
            dx = worldMoveDir.x > 0 ? 1 : -1;
        }
        else
        {
            // Moving primarily along the Z axis
            dz = worldMoveDir.z > 0 ? 1 : -1;
        }

        int newX = mapManager.playerPos.x + dx;
        int newZ = mapManager.playerPos.y + dz;

        if (mapManager.IsValidMove(newX, newZ))
        {
            mapManager.UpdateEntities(new Vector2Int(newX, newZ), mapManager.startPos, mapManager.goalPos);
        }
    }
    private void OnRegeneratePerformed(InputAction.CallbackContext context)
    {
        if (mapManager == null || mapManager.blocks == null) return;

        int maskSize = 7;
        bool[,] mask = new bool[maskSize, maskSize];
        
        // Fill 7x7 mask with 1s
        for (int x = 0; x < maskSize; x++)
        {
            for (int z = 0; z < maskSize; z++)
            {
                mask[x, z] = true; 
            }
        }

        mapManager.RegenerateWithMask(mask, mapManager.playerPos);
    }

    private void HandleGoalReached()
    {
        Debug.Log("Event Triggered: Congratulations! You've reached the goal!");
    }

    private void OnDestroy()
    {
        if (mapManager != null)
            mapManager.OnGoalReached -= HandleGoalReached;
            
        // Unsubscribe from input events to prevent memory leaks
        moveAction.performed -= OnMovePerformed;
        regenerateAction.performed -= OnRegeneratePerformed;
    }
}