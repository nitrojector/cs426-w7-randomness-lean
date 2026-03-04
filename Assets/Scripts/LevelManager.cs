using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public MapManager mapManager;

    void Start()
    {
        if (mapManager == null) mapManager = FindFirstObjectByType<MapManager>();
        
        LoadTestLevel();
    }

    public void LoadTestLevel()
    {
        Level testLevel = new Level();
        
        // Basic Level Config
        testLevel.size = 15;
        testLevel.mapMax = 12f;
        testLevel.seaLevel = 3.5f;
        testLevel.maxMoves = 25;

        // Start in the bottom left, Goal in the top right
        testLevel.startPos = new Vector2Int(2, 2);
        testLevel.goalPos = new Vector2Int(12, 12);

        // 1. Give the player a 7x7 Circular regeneration brush (Radius 3)
        testLevel.generationMask = MaskGenerator.CreateCircleMask(3);

        // 2. Lock the outer 2 layers of the map so they are inert borders
        testLevel.inertMask = MaskGenerator.CreateBorderMask(testLevel.size, 2);

        // 3. We leave heightMap null. The MapManager will handle procedural generation!
        testLevel.heightMap = null; 

        // Hand the level off to the map manager to build
        mapManager.LoadLevel(testLevel);
    }
}