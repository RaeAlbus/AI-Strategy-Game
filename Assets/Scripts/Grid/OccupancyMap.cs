using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OccupancyMap : IGrid
{

    private int width, height;
    private Grid m_data;

    // Write a constructor that takes an IGrid as a parameter and sets its own size off of the grid's size
    public OccupancyMap(TerrainMeshGeneration terrain)
    {
        (width, height) = (terrain.Width, terrain.Depth);
        for(int x= 0; x < width; x++)
        {
            for(int y= 0; y < height; y++)
            {
                Debug.Log("Loaded Height:" + terrain.GetHeight(new Vector3(x, 0, y)));
            }
        }
    }

    public ICell GetCellFromPos(Vector2 pos)
    {
        throw new System.NotImplementedException();
    }

    public ICell GetCellFromWorldPos(Vector3 pos)
    {
        throw new System.NotImplementedException();
    }

    public Vector3 GetCellOffset()
    {
        throw new System.NotImplementedException();
    }

    public float GetCellScale()
    {
        throw new System.NotImplementedException();
    }

    public (int x, int y) GetGridSize()
    {
        throw new System.NotImplementedException();
    }

    public Vector3 SnapPositionToGrid(Vector3 position)
    {
        throw new System.NotImplementedException();
    }
}
