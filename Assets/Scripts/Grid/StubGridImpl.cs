using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Random = System.Random;

// don't use this implementation for the project; it's meant to be just for implementing the system mechanics.
public class StubGridImpl : MonoBehaviour, IGrid
{
    [SerializeField] private Vector2Int m_halfExtents = new Vector2Int(1, 1) * 50;
    [SerializeField] private float m_gridY = 0f;
    [SerializeField] private float m_cellSize = 1f;
    [SerializeField, Range(0f, 1f)] private float m_impassiblePercentage = 0.05f;
    [SerializeField] private int m_seed = 0;
    [Space(10)]
    [SerializeField] private float m_debugSphereRadius = 0.25f;

    private Dictionary<Vector2Int, Cell> m_cellMap;
    private List<Cell> m_cellList;

    void Awake()
    {
        if (IGrid.Instance != null && !IGrid.Instance.Equals(this)) Destroy(this.gameObject);
        IGrid.Instance = this;



        m_cellMap = new();

        Random random = new Random(m_seed);

        for (int x = 0; x < m_halfExtents.x * 2; ++x)
        {
            for (int y = 0; y < m_halfExtents.y * 2; ++y)
            {
                Vector2Int grid_pos = new(x, y);
                Vector3 world_pos = new Vector3(x * m_cellSize, m_gridY, y * m_cellSize) + transform.position;

                var cell = new Cell(
                        grid_pos,
                        world_pos,
                        random.NextDouble() > m_impassiblePercentage ? ICell.State.Traversable : ICell.State.Obstacle);

                if (cell.GetState() == ICell.State.Obstacle) cell.SetTraversability(ICell.OBSTACLE_VALUE);

                m_cellMap.Add(
                    new(x, y), 
                    new Cell(
                        grid_pos, 
                        world_pos, 
                        random.NextDouble() > m_impassiblePercentage ? ICell.State.Traversable : ICell.State.Obstacle));
            }
        }

        m_cellList = m_cellMap.Values.ToList();
    }

    public ICell GetCellFromPos(Vector2 pos)
    {
        Vector2Int key = new(Mathf.FloorToInt(pos.x), Mathf.FloorToInt(pos.y));

        if (m_cellMap.TryGetValue(key, out Cell cell)) return cell;
        else
        {
            Debug.LogError($"Cell at {pos} does not exist.");
            return null;
        }
    }

    public ICell GetCellFromWorldPos(Vector3 pos)
    {
        Vector2Int key = new(
            Mathf.FloorToInt((pos.x - transform.position.x) / m_cellSize), 
            Mathf.FloorToInt((pos.z - transform.position.z) / m_cellSize));

        if (m_cellMap.TryGetValue(key, out Cell cell)) return cell;
        else return null;
    }

    public (int x, int y) GetGridSize()
    {
        var max_extent = m_cellList.Aggregate((l, r) => l.GetPos().magnitude < r.GetPos().magnitude ? r : l);
        var pos = max_extent.GetPos();

        // a 20 cell-wide grid would return (19, 19), so we need to add 1
        return ((int)pos.x + 1, (int)pos.y + 1);
    }

    public float GetCellScale()
    {
        return m_cellSize;
    }

    public Vector3 SnapPositionToGrid(Vector3 position)
    {
        var curr_cell = GetCellFromWorldPos(position);

        return curr_cell.GetWorldPos() + GetCellOffset();
    }

    public Vector3 GetCellOffset()
    {
        return 0.5f * GetCellScale() * (Vector3.right + Vector3.forward);
    }

    private void OnDrawGizmosSelected()
    {
        if (m_cellList == null) return;

        Vector3 center_offset = GetCellOffset();

        foreach (var cell in m_cellList)
        {
            if (cell.GetState() == ICell.State.Obstacle) Gizmos.color = Color.red;
            else if (cell.GetTraversability() > 1f) Gizmos.color = Color.magenta;
            else Gizmos.color = Color.blue;

            Gizmos.DrawSphere(cell.GetWorldPos() + center_offset, m_debugSphereRadius);
        }
    }
}
