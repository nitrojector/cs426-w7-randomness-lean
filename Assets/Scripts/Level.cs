using UnityEngine;

public class Level
{
    /// <summary>
    /// Starting height map
    /// </summary>
    public float[,] heightMap;
    
    /// <summary>
    /// Inert mask of the height map
    /// </summary>
    public bool[,] inertMask;
    
    /// <summary>
    /// Generation mask for player
    /// </summary>
    public bool[,] generationMask;

    /// <summary>
    /// Max height of values on map
    /// </summary>
    public float mapMax;
    
    /// <summary>
    /// Value of sea level for the map
    /// </summary>
    public float seaLevel;
    
    /// <summary>
    /// Starting position of player
    /// </summary>
    public Vector2Int startPos;
    
    /// <summary>
    /// Ending position of player
    /// </summary>
    public Vector2Int goalPos;
}