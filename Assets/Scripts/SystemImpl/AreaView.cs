using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AreaView : MonoBehaviour
{
    [SerializeField] private GameObject m_tile;
    private IGrid m_grid;

    private void Start()
    {
        m_grid = IGrid.Instance;
    }

    /* TEST STUFF
    private void Start()
    {
        var cells = PathingUtils.FloodCellArea(m_grid, 15, 10, 10);

        Debug.Log(cells.Count);
        DrawArea(cells);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hit, 250f))
            {
                var cell = m_grid.GetCellFromWorldPos(hit.point);
                var cell_pos = cell.GetPos();

                DrawArea(PathingUtils.FloodCellArea(m_grid, 7, (int)cell_pos.x, (int)cell_pos.y));
            }
        }
    }
    */// END TEST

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
    }
    private float GetHeightAtPosition(Vector2 position)
    {
        ICell cell = m_grid.GetCellFromPos(position);
        return cell.GetWorldPos().y;  
    }

    public void DumpArea() => DrawArea(null);
}
