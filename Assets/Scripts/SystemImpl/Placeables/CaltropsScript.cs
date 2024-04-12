using System.Collections.Generic;
using UnityEngine;

public class CaltropsScript : APlaceable
{
    [SerializeField] private float m_traversability = 2f;
    [SerializeField] private int m_radius = 2;
    [SerializeField] private GameObject m_effect;

    private Stack<(Transform child, float o_traverse)> m_childStack;

    private void Awake()
    {
        m_childStack = new Stack<(Transform child, float o_traverse)>();
    }

    public override void PlacedBy(IPlayer player)
    {
        var cell = m_grid.GetCellFromWorldPos(transform.position);
        var cell_pos = cell.GetPos();

        var cells =  PathingUtils.FloodCellArea(m_grid, m_radius, (int)cell_pos.x, (int)cell_pos.y);

        foreach (ICell ncell in cells)
        {
            if (ncell.GetTraversability() >= m_traversability) continue;

            var o_traverse = ncell.GetTraversability();

            ncell.SetTraversability(m_traversability);

            // don't spawn an effect if we're already there
            if (ncell == cell) continue;

            var go = GameObject.Instantiate(m_effect);
            go.transform.position = m_grid.SnapPositionToGrid(ncell.GetWorldPos());
            go.transform.localScale = (Vector3.right + Vector3.forward) * m_grid.GetCellScale() + Vector3.up;

            m_childStack.Push((go.transform, o_traverse));
        }

        m_cell = m_grid.GetCellFromWorldPos(transform.position);
        transform.position = m_grid.SnapPositionToGrid(transform.position);
    }

    public override void Detonate()
    {
        while (m_childStack.Count > 0)
        {
            var (child, o_traverse) = m_childStack.Pop();

            var cell = m_grid.GetCellFromWorldPos(child.position);
            cell.SetTraversability(o_traverse);

            DestroyAtCell(cell);

            Destroy(child.gameObject);
        }

        DestroyAtCell(m_cell);

        Destroy(gameObject);
    }
}
