using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaView : MonoBehaviour
{
    [SerializeField] private GameObject m_tile;
    private IGrid m_grid;

    private List<ICell> m_drawnCells;

    private void Start()
    {
        m_grid = IGrid.Instance;
    }

    public void DrawArea(List<ICell> cells)
    {
        if (transform.childCount > 0)
            for (int child_index = transform.childCount - 1; child_index >= 0; --child_index)
                Destroy(transform.GetChild(child_index).gameObject);

        if (cells == null || cells.Count <= 0) return;

        Vector3 center_offset = m_grid.GetCellOffset();
        foreach (ICell cell in cells)
        {
            Vector3 pos = cell.GetWorldPos();
            Vector2 gridPos = cell.GetPos();
            var tile = GameObject.Instantiate(m_tile, transform);
            tile.transform.position = pos + center_offset;
            tile.transform.localScale *= m_grid.GetCellScale();

            Vector3 normal = ((Cell)cell).Norm;
            tile.transform.up = normal;
        }

        m_drawnCells = cells;
    }
    private float GetHeightAtPosition(Vector2 position)
    {
        ICell cell = m_grid.GetCellFromPos(position);
        return cell.GetWorldPos().y;  
    }

    public void DumpArea() => DrawArea(null);

    public List<ICell> GetDrawnCells() => m_drawnCells;
}
