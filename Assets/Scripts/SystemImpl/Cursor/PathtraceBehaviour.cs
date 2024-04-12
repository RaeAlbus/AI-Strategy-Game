using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathtraceBehaviour : MonoBehaviour
{
    [SerializeField] private float m_yOffset = 3f;

    private Vector3 m_priorPos;
    private List<ICell> m_path;
    private List<ICell> m_boundArea;

    private LineRenderer m_lineRenderer;
    private IGrid m_grid;

    private void Awake()
    {
        m_lineRenderer = GetComponent<LineRenderer>();
        m_path = new List<ICell>();
    }

    private void Start()
    {
        m_grid = IGrid.Instance;
    }

    private void OnEnable()
    {
        m_lineRenderer.enabled = true;
        m_lineRenderer.positionCount = 0;

        m_priorPos = transform.position;
        m_path.Clear();
    }

    private void OnDisable()
    {
        m_lineRenderer.enabled = false;
    }

    public void SetBoundArea(List<ICell> area)
    {
        if (area != null) m_boundArea = area;
        else m_boundArea.Clear();
    }

    public List<ICell> GetPath() => m_path;

    private void Update()
    {
        if (m_path.Count == 0) m_path.Add(m_grid.GetCellFromWorldPos(transform.position));

        if ((transform.position - m_priorPos).sqrMagnitude > Mathf.Pow(m_grid.GetCellScale(), 1.9f)) 
        {
            // if we can't reach that area, don't bother pathfinding to it.
            if (!m_boundArea.Contains(m_grid.GetCellFromWorldPos(transform.position))) return;

            AddPathCell();

            // could do a linq thing, but that seems like overkill
            var positions = new Vector3[m_path.Count];

            for (int i = 0; i < positions.Length; ++i)
            {
                positions[i] = m_path[i].GetWorldPos() + m_grid.GetCellOffset() + Vector3.up * m_yOffset;
            }

            m_lineRenderer.positionCount = m_path.Count;
            m_lineRenderer.SetPositions(positions);

            m_priorPos = transform.position;
        }
    }

    private void AddPathCell()
    {
        var prior_cell = m_path[m_path.Count - 1];

        var cell = m_grid.GetCellFromWorldPos(transform.position);

        if (cell.GetState() == ICell.State.Obstacle) return;

        int index = m_path.IndexOf(cell);

        // if cell already exists in path, cutoff extraneous cells
        if (index > 0)
        {
            m_path.RemoveRange(index + 1, m_path.Count - (index + 1));
        } 
        else // otherwise, route to that cell
        {
            // if the cell is a passable neighbor to the most recent cell in the chain, add it
            // a bit unoptimized (could just be a coordinate check), but whatever. It's neat.
            if (PathingUtils.GetNeighbors(m_grid, prior_cell, true).Contains(cell))
            {
                m_path.Add(cell);
            }
            else // if it's not a neighbor (i.e. if you move onto an obstacle tile and off the other side), we need to route to it.
            {
                var p_cell_pos = prior_cell.GetPos();
                var cell_pos = cell.GetPos();

                var path = PathingUtils.AStar(m_grid, (int)p_cell_pos.x, (int)p_cell_pos.y, (int)cell_pos.x, (int)cell_pos.y, m_boundArea);

                if (path.Length == 0) return;
                
                // remove cells from the path that would be duplicate adds.
                var range_path = new List<ICell>(path);
                for (int i = path.Length - 1; i >= 0; --i)
                {
                    if (m_path.Contains(path[i]))
                    {
                        range_path.RemoveRange(0, i + 1);

                        var p_index = m_path.IndexOf(path[i]);

                        m_path.RemoveRange(p_index + 1, m_path.Count - (p_index + 1));

                        break;
                    }
                }

                m_path.AddRange(range_path);
            }
        }
    }
}
