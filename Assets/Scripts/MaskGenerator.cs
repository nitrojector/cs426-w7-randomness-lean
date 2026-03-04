using UnityEngine;

public static class MaskGenerator
{
    // Generates a solid block mask
    public static bool[,] CreateSquareMask(int size)
    {
        bool[,] mask = new bool[size, size];
        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++) mask[x, z] = true;
        }
        return mask;
    }

    // Generates a rounded shape (great for organic terrain regeneration)
    public static bool[,] CreateCircleMask(int radius)
    {
        int size = radius * 2 + 1;
        bool[,] mask = new bool[size, size];
        int center = radius;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                // If the distance from the center is within the radius, include it
                if (Vector2.Distance(new Vector2(x, z), new Vector2(center, center)) <= radius)
                {
                    mask[x, z] = true;
                }
            }
        }
        return mask;
    }

    // Generates a "+" shape
    public static bool[,] CreateCrossMask(int size, int thickness = 1)
    {
        if (size % 2 == 0) size++; // Force odd size for a perfect center
        bool[,] mask = new bool[size, size];
        int center = size / 2;

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                if (Mathf.Abs(x - center) < thickness || Mathf.Abs(z - center) < thickness)
                {
                    mask[x, z] = true;
                }
            }
        }
        return mask;
    }

    // Generates a hollow frame (useful for creating locked map borders!)
    public static bool[,] CreateBorderMask(int size, int borderThickness)
    {
        bool[,] mask = new bool[size, size];
        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                if (x < borderThickness || x >= size - borderThickness || 
                    z < borderThickness || z >= size - borderThickness)
                {
                    mask[x, z] = true;
                }
            }
        }
        return mask;
    }
}