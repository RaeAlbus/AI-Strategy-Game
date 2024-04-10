using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public interface IGrid
{
    public static IGrid Instance;

    public Vector3 SnapPositionToGrid(Vector3 position);
    public ICell GetCellFromWorldPos(Vector3 pos);
    public ICell GetCellFromPos(Vector2 pos);
    public (int x, int y) GetGridSize();
    public float GetCellScale();
    public Vector3 GetCellOffset();
    
}

public class Grid : IGrid
{
    private List<ICell> cells;
    private Dictionary<Vector2, ICell> cellPosMap;
    private int xDim;
    private int yDim;
    private float scale;
    private Vector3 offset;

    public Grid(int xDim, int yDim, float scale, Vector3 offset, TerrainMeshGeneration mesh)
    {
        cellPosMap = new Dictionary<Vector2, ICell>();
        cells = new List<ICell> ();
        for(int x = 0; x < xDim; x++)
        {
            for (int y = 0; y < yDim; y++) {
                Vector3 wPos = new Vector3(x, 0, y);
                float _height = mesh.GetHeight(wPos);
                ICell cell = new Cell(new Vector2(x, y), new Vector3(x, _height, y) * scale + offset, ICell.State.Traversable);
                cells.Add(cell);
                cellPosMap.Add(new Vector2(x, y), cell);
            }
            
        }
        this.scale = scale;
        this.offset = offset;
        this.xDim = xDim;
        this.yDim = yDim;
    }

    /// <summary>
    /// Get the cell from a Vector2 cell position on the grid.
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    public ICell GetCellFromPos(Vector2 pos)
    {
        return cellPosMap[pos];
    }

    /// <summary>
    /// Get the cell position from a world position.
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    public ICell GetCellFromWorldPos(Vector3 pos)
    {
        ICell closest = cells[0];
        float closestDist = Vector3.Distance(pos, closest.GetWorldPos());
        for(int i =1; i < cells.Count; i++)
        {
            Vector3 worldPos = cells[i].GetWorldPos();
            float dist = Vector3.Distance(worldPos, pos);
            if (dist < closestDist)
            {
                closest = cells[i];
                closestDist = dist;
            }
        }
        return closest;
    }

    public (int x, int y) GetGridSize()
    {
        return (xDim, yDim);  // STUB
    }
    public bool OnGrid(Vector2 pos)
    {
        return this.cellPosMap.ContainsKey(pos);
    }

    public float GetCellScale()
    {
        return scale;
    }

    public Vector3 SnapPositionToGrid(Vector3 position)
    {
        return position; // STUB
    }

    public Vector3 GetCellOffset()
    {
        return Vector3.zero; // STUB
    }

}
