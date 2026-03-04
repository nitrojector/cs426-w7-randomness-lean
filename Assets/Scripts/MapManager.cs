using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class MapManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int gridSize = 11; // Will automatically force to odd number
    public float minHeight = 1f;
    public float maxHeight = 10f;
    public float noiseScale = 0.3f;
    
    [Header("Sea Level")]
    public float seaLevel = 4f;

    [Header("Regeneration Settings")]
    public bool maintainPlayerHeight = false; // Toggle this in the Inspector!

    [Header("Colors")]
    public Color landColor = new Color(0.2f, 0.8f, 0.2f); // Green
    public Color seaColor = new Color(0.2f, 0.5f, 0.9f); // Light blue
    public Color playerColor = Color.red;
    public Color startColor = Color.yellow;
    public Color goalColor = Color.magenta;
    
    [Header("Current Level Data")]
    public bool[,] currentGenerationMask;
    public int maxMoves; // If you want to track moves later

    public BlockController[,] blocks;
    private float noiseOffsetX;
    private float noiseOffsetY;

    // Track grid positions (x, z indices of the 2D array)
    public Vector2Int playerPos;
    public Vector2Int startPos;
    public Vector2Int goalPos;

    public event Action OnGoalReached;

    void Start()
    {
        if (gridSize % 2 == 0) gridSize++; // Ensure grid is odd
        blocks = new BlockController[gridSize, gridSize];
        
        // Randomize the first noise map
        noiseOffsetX = Random.Range(0f, 1000f);
        noiseOffsetY = Random.Range(0f, 1000f);

    }

    /// <summary>
    /// DEPRECATED
    /// </summary>
    // private void GenerateInitialMap()
    // {
    //     GameObject blockPrefab = Resources.Load<GameObject>("Block");
    //     if (blockPrefab == null)
    //     {
    //         Debug.LogError("Block prefab not found! Ensure it is inside a 'Resources' folder and named 'Block'.");
    //         return;
    //     }
    //
    //     int halfGrid = gridSize / 2;
    //
    //     for (int x = 0; x < gridSize; x++)
    //     {
    //         for (int z = 0; z < gridSize; z++)
    //         {
    //             // Center the grid around the origin (0,0,0) with 1 unit spacing
    //             Vector3 pos = new Vector3(x - halfGrid, 0, z - halfGrid);
    //             GameObject blockObj = Instantiate(blockPrefab, pos, Quaternion.identity, transform);
    //             blockObj.name = $"Block_{x}_{z}";
    //
    //             float height = GetNoiseHeight(x, z, noiseOffsetX, noiseOffsetY);
    //             
    //             BlockController bc = blockObj.AddComponent<BlockController>();
    //             bc.Initialize(this, height);
    //             blocks[x, z] = bc;
    //         }
    //     }
    // }

    private float GetNoiseHeight(int x, int z, float offsetX, float offsetY)
    {
        float noiseVal = Mathf.PerlinNoise(x * noiseScale + offsetX, z * noiseScale + offsetY);
        return Mathf.Lerp(minHeight, maxHeight, noiseVal);
    }

    // --- REQUIREMENT 1: Masked Regeneration ---

    public void RegenerateWithMask(bool[,] mask) => RegenerateWithMask(mask, playerPos);
    
    public void RegenerateWithMask(bool[,] mask, Vector2Int center) 
    {
        int maskSize = mask.GetLength(0);
        int halfMask = maskSize / 2;

        // Generate new offsets for the newly randomized terrain mask
        float newOffsetX = Random.Range(0f, 1000f);
        float newOffsetY = Random.Range(0f, 1000f);

        float offsetCorrection = 0f;

        // NORMALIZE: Only calculate the offset if the toggle is enabled
        if (maintainPlayerHeight)
        {
            float oldPlayerHeight = blocks[playerPos.x, playerPos.y].targetHeight;
            float rawNewPlayerHeight = GetNoiseHeight(playerPos.x, playerPos.y, newOffsetX, newOffsetY);
            offsetCorrection = oldPlayerHeight - rawNewPlayerHeight;
        }

        for (int mx = 0; mx < maskSize; mx++)
        {
            for (int mz = 0; mz < maskSize; mz++)
            {
                if (mask[mx, mz])
                {
                    // Map mask coordinate back to world grid coordinates
                    int gridX = center.x + (mx - halfMask);
                    int gridZ = center.y + (mz - halfMask);

                    if (gridX >= 0 && gridX < gridSize && gridZ >= 0 && gridZ < gridSize)
                    {
                        float rawHeight = GetNoiseHeight(gridX, gridZ, newOffsetX, newOffsetY);
                        
                        // Apply offset (if any) and clamp to keep it inside min/max bounds
                        float finalHeight = Mathf.Clamp(rawHeight + offsetCorrection, minHeight, maxHeight);

                        // PREVENT DROWNING: Ensure the player's specific block never drops below sea level
                        if (gridX == playerPos.x && gridZ == playerPos.y)
                        {
                            finalHeight = Mathf.Max(finalHeight, seaLevel);
                        }

                        blocks[gridX, gridZ].SetTargetHeight(finalHeight);
                    }
                }
            }
        }
    }
    // --- REQUIREMENT 2: Set Arbitrary Height Map ---
    public void SetHeightMap(float[,] newHeights)
    {
        if (newHeights.GetLength(0) != gridSize || newHeights.GetLength(1) != gridSize)
        {
            Debug.LogError("Heightmap size does not match grid size.");
            return;
        }

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                blocks[x, z].SetTargetHeight(newHeights[x, z]);
            }
        }
    }

    // --- REQUIREMENT 3: Set Sea Level ---
    public void SetSeaLevel(float newSeaLevel)
    {
        seaLevel = newSeaLevel;
        RefreshAllBlocks(); 
    }

    // --- REQUIREMENT 4: Rerender Map Display ---
    public void RefreshAllBlocks()
    {
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                blocks[x, z].UpdateColor();
            }
        }
    }

    // Manage standard entities across the board
    public void UpdateEntities(Vector2Int pPos, Vector2Int sPos, Vector2Int gPos)
    {
        // Revert old locations back to normal
        blocks[playerPos.x, playerPos.y].SetBlockType(BlockController.BlockType.Normal);
        blocks[startPos.x, startPos.y].SetBlockType(BlockController.BlockType.Normal);
        blocks[goalPos.x, goalPos.y].SetBlockType(BlockController.BlockType.Normal);

        playerPos = pPos;
        startPos = sPos;
        goalPos = gPos;

        // Apply new locations (Order matters: Player renders over Goal/Start if stacked)
        blocks[goalPos.x, goalPos.y].SetBlockType(BlockController.BlockType.Goal);
        blocks[startPos.x, startPos.y].SetBlockType(BlockController.BlockType.Start);
        blocks[playerPos.x, playerPos.y].SetBlockType(BlockController.BlockType.Player);

        if (playerPos == goalPos)
        {
            OnGoalReached?.Invoke();
        }
    }

    // Checking helper for the GameController
// Checking helper for the GameController
    public bool IsValidMove(int x, int z)
    {
        if (x < 0 || x >= gridSize || z < 0 || z >= gridSize) return false;

        if (blocks[x, z] == null)
        {
            Debug.LogWarning("Block at (" + x + ", " + z + ") is null. This should not happen.");
            return false;
        } 

        if (blocks[x, z].targetHeight < seaLevel) return false; // Prevent walking on water
        return true;
    }    
    public void LoadLevel(Level levelData)
    {
        // 1. Validate & Clean Level Size
        if (levelData.size % 2 == 0) levelData.size++; // Force odd
        gridSize = levelData.size;

        // 2. Validate Dimensions (Throw errors on mismatch)
        if (levelData.heightMap != null && 
           (levelData.heightMap.GetLength(0) != gridSize || levelData.heightMap.GetLength(1) != gridSize))
        {
            throw new ArgumentException($"HeightMap dimensions ({levelData.heightMap.GetLength(0)}x{levelData.heightMap.GetLength(1)}) must match the calculated level size ({gridSize}x{gridSize}).");
        }

        if (levelData.inertMask != null && 
           (levelData.inertMask.GetLength(0) != gridSize || levelData.inertMask.GetLength(1) != gridSize))
        {
            throw new ArgumentException($"InertMask dimensions ({levelData.inertMask.GetLength(0)}x{levelData.inertMask.GetLength(1)}) must match the calculated level size ({gridSize}x{gridSize}).");
        }

        // 3. Apply Level Parameters
        maxHeight = levelData.mapMax;
        seaLevel = levelData.seaLevel;
        maxMoves = levelData.maxMoves;
        
        // As you noted, the generation mask is independent of the map size (it centers on the player)
        currentGenerationMask = levelData.generationMask; 

        // 4. Clear existing map (if any)
        if (blocks != null)
        {
            foreach (var block in blocks)
            {
                if (block != null) Destroy(block.gameObject);
            }
        }

        blocks = new BlockController[gridSize, gridSize];
        
        GameObject blockPrefab = Resources.Load<GameObject>("Block");
        int halfGrid = gridSize / 2;

        // Setup random offsets in case we need procedural fill
        noiseOffsetX = Random.Range(0f, 1000f);
        noiseOffsetY = Random.Range(0f, 1000f);

        // 5. Build the Map
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 pos = new Vector3(x - halfGrid, 0, z - halfGrid);
                GameObject blockObj = Instantiate(blockPrefab, pos, Quaternion.identity, transform);
                blockObj.name = $"Block_{x}_{z}";

                // Use the provided heightMap, otherwise fallback to procedural noise
                float height = levelData.heightMap != null ? 
                               levelData.heightMap[x, z] : 
                               GetNoiseHeight(x, z, noiseOffsetX, noiseOffsetY);

                BlockController bc = blockObj.AddComponent<BlockController>();
                bc.Initialize(this, height);

                // Apply inert mask if provided
                if (levelData.inertMask != null)
                {
                    bc.Inert = levelData.inertMask[x, z];
                }

                blocks[x, z] = bc;
            }
        }
        
        // Make sure the start location is actually above sea level initially
        if (blocks[levelData.startPos.x, levelData.startPos.y].targetHeight < seaLevel)
        {
            // Boost them up just above the water
            blocks[levelData.startPos.x, levelData.startPos.y].SetTargetHeight(seaLevel + 1f);
        }

        // 6. Set initial entities
        UpdateEntities(levelData.startPos, levelData.startPos, levelData.goalPos);
        RefreshAllBlocks();
    }
}