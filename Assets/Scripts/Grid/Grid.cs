using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting.FullSerializer;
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
    private Dictionary<Vector2, ICell> cellMapping;
    private Vector3 offset;
    private float scale;
    private int xDim, yDim;
    private TerrainMeshGeneration mesh;
    public Grid(int xDim, int yDim, float scale, Vector3 offset, TerrainMeshGeneration mesh)
    {
        cellMapping = new Dictionary<Vector2, ICell>();
        Vector3[] verts = mesh.GetComponent<MeshFilter>().sharedMesh.vertices;
        Vector3[] normals = mesh.GetComponent<MeshFilter>().sharedMesh.normals; // Get normals
        int index = 0;
        for (int y = 0; y < yDim; y++)
        {
            for (int x = 0; x < xDim; x++)
            {
                Vector2 cellPos = new Vector2(x, y);
                Vector3 worldPos = mesh.Step * cellPos;
                float height = verts[index].y;
                worldPos = new Vector3(worldPos.x, height, worldPos.y) + offset;

                // Determine if cell is traversable based on the angle of its normal
                float angle = Vector3.Angle(normals[index], Vector3.up);
                ICell.State state = angle <= 20f ? ICell.State.Traversable : ICell.State.Obstacle;

                ICell cell = new Cell(cellPos, worldPos, state);
                cellMapping[cellPos] = cell;
                index++;
            }
        }
        this.xDim = xDim;
        this.yDim = yDim;
        this.scale = scale;
        this.offset = offset;
        this.mesh = mesh;
    }

    public ICell GetCellFromPos(Vector2 pos)
    {
        // Clamp pos to ensure it's within the grid bounds
        Vector2 clampedPos = new Vector2(Mathf.RoundToInt(Mathf.Clamp(pos.x, 0, xDim - 1)), Mathf.RoundToInt(Mathf.Clamp(pos.y, 0, yDim - 1)));
        return cellMapping[clampedPos];
    }

    public ICell GetCellFromWorldPos(Vector3 pos)
    {
        // Convert world position to grid coordinates
        Vector2 gridPos = new Vector2((pos.x - offset.x) / scale, (pos.z - offset.z) / scale);
        return GetCellFromPos(gridPos);
    }

    public Vector3 GetCellOffset()
    {
        return offset;
    }

    public float GetCellScale()
    {
        return mesh.Step;
    }

    public (int x, int y) GetGridSize()
    {
        return (xDim, yDim);
    }

    public Vector3 SnapPositionToGrid(Vector3 position)
    {
        // Convert world position to grid position
        Vector2 gridPos = new Vector2((position.x - offset.x) / scale, (position.z - offset.z) / scale);
        // Round the position to snap to the closest grid cell center
        Vector2 snappedGridPos = new Vector2(Mathf.Round(gridPos.x), Mathf.Round(gridPos.y));
        // Convert back to world position
        Vector3 snappedWorldPos = new Vector3(snappedGridPos.x * scale + offset.x, position.y, snappedGridPos.y * scale + offset.z);
        return snappedWorldPos;
    }
}

