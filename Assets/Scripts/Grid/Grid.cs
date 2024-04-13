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
    private Dictionary<Vector2Int, ICell> cellMapping;
    public Dictionary<Vector2Int,ICell> CellMapping {  get { return cellMapping; } }
    private Vector3 offset;
    private float scale;
    private Vector2Int gridDimensions;
    private TerrainMeshGeneration mesh;
    public Grid(int xDim, int yDim, TerrainMeshGeneration mesh,float degreesThreshhold=20)
    {
        gridDimensions = new Vector2Int(xDim, yDim);
        this.scale = mesh.Step;
        this.offset = mesh.GetComponent<MeshFilter>().sharedMesh.vertices[0];

        cellMapping = new Dictionary<Vector2Int, ICell>();
        Vector3[] verts = mesh.GetComponent<MeshFilter>().sharedMesh.vertices;
        int index = 0;
        this.mesh = mesh;
        for (int y = 0; y < yDim+1; y++)
        {
            for (int x = 0; x < xDim+1; x++)
            {
                Vector2Int cellPos = new Vector2Int(x, y);
                Vector3 worldPos = new Vector3(x * this.scale, 0, y * this.scale) + this.offset - GetCellOffset();
                float height = verts[index].y;
                worldPos = new Vector3(worldPos.x, height, worldPos.z);
                Vector3 norm = mesh.GetComponent<MeshFilter>().sharedMesh.normals[index];
                ICell.State state = DeterminateStateFromHeight(height); //DetermineStateBasedOnNormal(norm,degreesThreshhold); // Placeholder for your state determination logic
                ICell cell = new Cell(cellPos, worldPos, state, norm, 1f);
                cellMapping[cellPos] = cell;
                index++;
            }
        }
        
    }
    private ICell.State DetermineStateBasedOnNormal(Vector3 norm,float degreesThreshhold)
    {
        float angle = Vector3.Angle(norm, Vector3.up);
        return angle<degreesThreshhold? ICell.State.Traversable:ICell.State.Obstacle;
    }

    private ICell.State DeterminateStateFromHeight(float height)
    {
        float cutoff = 0.4f;
        return height < cutoff ? ICell.State.Obstacle : ICell.State.Traversable;
    }

    public ICell GetCellFromPos(Vector2 pos)
    {
        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.y));
        gridPos = ClampToGridDimensions(gridPos);

        return cellMapping.TryGetValue(gridPos, out ICell cell) ? cell : null;
    }

    public ICell GetCellFromWorldPos(Vector3 pos)
    {
        Vector2Int gridPos = WorldToGridPos(pos);
        return GetCellFromPos(gridPos);
    }
    private Vector2Int WorldToGridPos(Vector3 worldPos)
    {
        Vector3 localPos = worldPos - offset;
        Vector2Int gridPos = new Vector2Int(Mathf.FloorToInt(localPos.x / scale), Mathf.FloorToInt(localPos.z / scale));
        return ClampToGridDimensions(gridPos);
    }
    private Vector2Int ClampToGridDimensions(Vector2Int gridPos)
    {
        return new Vector2Int(
            Mathf.Clamp(gridPos.x, 0, gridDimensions.x - 1),
            Mathf.Clamp(gridPos.y, 0, gridDimensions.y - 1));
    }

    public Vector3 GetCellOffset()
    {
        return 0.5f * GetCellScale() * (Vector3.right + Vector3.forward);
    }

    public float GetCellScale()
    {
        return mesh.Step;
    }

    public (int x, int y) GetGridSize()
    {
        return (gridDimensions.x, gridDimensions.y);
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

    public void SetCell(Vector2Int pos, ICell cell)
    {
        this.cellMapping[pos] = cell;
    }

    public IGrid CloneGrid()
    {
        // Create a new instance of Grid with the same dimensions and mesh
        Grid clonedGrid = new Grid(gridDimensions.x, gridDimensions.y, mesh);

        // Iterate over the cells in the original grid
        foreach (var kvp in cellMapping)
        {
            // Clone the cell
            ICell clonedCell = kvp.Value.CloneCell(); // Assuming you have a CloneCell method in the ICell interface

            // Set the cell in the cloned grid
            clonedGrid.SetCell(kvp.Key, clonedCell);
        }

        return clonedGrid;
    }
}

