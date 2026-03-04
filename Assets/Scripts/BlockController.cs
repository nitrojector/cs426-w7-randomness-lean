using UnityEngine;

public class BlockController : MonoBehaviour
{
    public float targetHeight;
    private float currentHeight;
    public float lerpSpeed = 5f;

    public enum BlockType { Normal, Player, Start, Goal }
    public BlockType currentType = BlockType.Normal;

    private MapManager mapManager;
    private Renderer rend;

    public void Initialize(MapManager manager, float initialHeight)
    {
        mapManager = manager;
        targetHeight = initialHeight;
        currentHeight = initialHeight; // Start directly at the first generated height
        
        rend = GetComponent<Renderer>();
        UpdateTransform();
        UpdateColor();
    }

    public void SetTargetHeight(float height)
    {
        targetHeight = height;
        UpdateColor();
    }

    public void SetBlockType(BlockType type)
    {
        currentType = type;
        UpdateColor();
    }

    void Update()
    {
        // Only lerp if there is a noticeable difference
        if (Mathf.Abs(currentHeight - targetHeight) > 0.001f)
        {
            currentHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * lerpSpeed);
            UpdateTransform();
        }
    }

    private void UpdateTransform()
    {
        // Scale the Y and adjust the position so it sits flat on the y=0 plane
        transform.localScale = new Vector3(1, currentHeight, 1);
        transform.localPosition = new Vector3(transform.localPosition.x, currentHeight / 2f, transform.localPosition.z);
    }

    public void UpdateColor()
    {
        if (rend == null) return;

        // Visual priority hierarchy
        if (currentType == BlockType.Player)
            rend.material.color = mapManager.playerColor;
        else if (currentType == BlockType.Start)
            rend.material.color = mapManager.startColor;
        else if (currentType == BlockType.Goal)
            rend.material.color = mapManager.goalColor;
        else if (targetHeight >= mapManager.seaLevel)
            rend.material.color = mapManager.landColor;
        else
            rend.material.color = mapManager.seaColor;
    }
}