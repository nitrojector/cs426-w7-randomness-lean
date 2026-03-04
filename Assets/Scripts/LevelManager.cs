using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    
    public MapManager mapManager;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (mapManager == null) mapManager = FindFirstObjectByType<MapManager>();
        
        LoadRandomLevel();
    }
    
    public void LoadRandomLevel()
    {
        Level testLevel = new Level();
        
        // Basic Level Config
        testLevel.size = 15;
        testLevel.mapMax = 16f;
        testLevel.seaLevel = 8f;
        testLevel.maxMoves = 25;

        // Start in the bottom left, Goal in the top right
        testLevel.startPos = new Vector2Int(Random.Range(0, testLevel.size), Random.Range(0, testLevel.size));
        testLevel.goalPos = new Vector2Int(Random.Range(0, testLevel.size), Random.Range(0, testLevel.size));

        // 1. Give the player a 7x7 Circular regeneration brush (Radius 3)
        testLevel.generationMask = MaskGenerator.CreateCircleMask(3);

        // 2. Lock the outer 2 layers of the map so they are inert borders
        // testLevel.inertMask = MaskGenerator.CreateBorderMask(testLevel.size, 2);

        // 3. We leave heightMap null. The MapManager will handle procedural generation!
        testLevel.heightMap = null; 

        // Hand the level off to the map manager to build
        mapManager.LoadLevel(testLevel);
    }
}