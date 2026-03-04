using System;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements; // Required for the new Input System

public class GameController : MonoBehaviour
{
    public MapManager mapManager;
    
    public UIDocument uiDocument;

    // Code-defined Input Actions (no Editor setup required!)
    private InputAction moveAction;
    private InputAction regenerateAction;
    private InputAction quitAction;
    private InputAction resetAction;
    
    public const float InitialTime = 30f;
    
    private int score = 0;
    private float timeLeft = InitialTime;

    private Label scoreTimeDisplay;
    private Label endDisplay;

    private bool endReached = false;

    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        regenerateAction = InputSystem.actions.FindAction("Jump");
        quitAction = InputSystem.actions.FindAction("Quit");
        resetAction = InputSystem.actions.FindAction("Reset");

        if (uiDocument != null)
        {
            scoreTimeDisplay = uiDocument.rootVisualElement.Q<Label>("timer");
            endDisplay = uiDocument.rootVisualElement.Q<Label>("end");

            scoreTimeDisplay.style.display = DisplayStyle.Flex;
            endDisplay.style.display = DisplayStyle.None;
        }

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
        if (mapManager == null) mapManager = FindFirstObjectByType<MapManager>();

        mapManager.OnGoalReached += HandleGoalReached;
        
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        bool end = timeLeft <= 0.0;
        SetEndDisplay(end);
        if (end)
        {
            timeLeft = 0.0f;
            if (!endReached)
            {
                SoundManager.Instance.PlaySFX(SoundManager.SFX.GameConclude);
                endReached = true;
            }
        }
        
        if (quitAction.triggered)
        {
            Application.Quit();
        }

        if (resetAction.triggered)
        {
            ResetGame();
        }
        
        SetTimeScore(timeLeft, score);
    }

    private void ResetGame()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.LoadRandomLevel();
        }

        score = 0;
        timeLeft = InitialTime;
        endReached = false;
        SetEndDisplay(false);
    }

    // private void SetupGame()
    // {
    //
    //     int center = mapManager.gridSize / 2;
    //     Vector2Int start = new Vector2Int(center, center);
    //     Vector2Int goal = new Vector2Int(mapManager.gridSize - 1, mapManager.gridSize - 1);
    //
    //     // Make sure the start location is actually above sea level initially
    //     if (mapManager.blocks[start.x, start.y].targetHeight < mapManager.seaLevel)
    //     {
    //         mapManager.blocks[start.x, start.y].SetTargetHeight(mapManager.seaLevel + 1f);
    //     }
    //
    //     mapManager.UpdateEntities(start, start, goal);
    // }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        if (timeLeft <= 0.0) return;
        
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
        
        if (dx == 0 && dz == 0) return; // No movement detected
        
        SoundManager.Instance.PlaySFX(SoundManager.SFX.Move);

        int newX = mapManager.playerPos.x + dx;
        int newZ = mapManager.playerPos.y + dz;

        if (mapManager.IsValidMove(newX, newZ))
        {
            mapManager.UpdateEntities(new Vector2Int(newX, newZ), mapManager.startPos, mapManager.goalPos);
        }
    }
    
    private void OnRegeneratePerformed(InputAction.CallbackContext context)
    {
        if (mapManager == null || mapManager.blocks == null || mapManager.currentGenerationMask == null) return;
        
        if (timeLeft <= 0.0) return;

        mapManager.RegenerateWithMask(mapManager.currentGenerationMask, mapManager.playerPos);
    }
    
    private void HandleGoalReached()
    {
        SoundManager.Instance.PlaySFX(SoundManager.SFX.NewMap);
        LevelManager.Instance.LoadRandomLevel();
        timeLeft = Mathf.Min(timeLeft + 3.0f, InitialTime);
        score += 1;
    }

    private void SetTimeScore(float time, int score)
    {
        scoreTimeDisplay.text = $"{time:F2} | {score}";
    }

    private void SetEndDisplay(bool end)
    {
        scoreTimeDisplay.style.display = !end ? DisplayStyle.Flex : DisplayStyle.None;
        endDisplay.style.display = end ? DisplayStyle.Flex : DisplayStyle.None;
        if (end) endDisplay.text = $"GG, you won\n{score}\nChickens";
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