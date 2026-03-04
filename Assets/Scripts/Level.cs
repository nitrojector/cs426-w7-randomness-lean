using UnityEngine;

public class Level
{
    /// <summary>
    /// The size of the level (number of chunks in x/z direction)
    /// The actual number of blocks is size*size.
    /// Must be odd (will be forced to odd if even)
    /// </summary>
    public int size = 11;
    
    /// <summary>
    /// Starting height map, if 
    /// </summary>
    public float[,] heightMap;
    
    /// <summary>
    /// Inert mask of the height map, needs to match size of <see cref="heightMap"/>
    /// </summary>
    public bool[,] inertMask;
    
    /// <summary>
    /// Generation mask for player, the blocks around the player that gets randomized again
    /// </summary>
    public bool[,] generationMask;

    /// <summary>
    /// Max height of values on map
    /// </summary>
    public float mapMax = 16;
    
    /// <summary>
    /// Value of sea level for the map
    /// </summary>
    public float seaLevel = 8;

    /// <summary>
    /// Maximum number of moves allowed to complete the level (0 for unlimited)
    /// </summary>
    public int maxMoves = 0;
    
    /// <summary>
    /// Starting position of player
    /// </summary>
    public Vector2Int startPos;
    
    /// <summary>
    /// Ending position of player
    /// </summary>
    public Vector2Int goalPos;
}