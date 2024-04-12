using System.Collections.Generic;
using UnityEngine;

public abstract class APlaceable : MonoBehaviour, IPlaceable
{
    [SerializeField] private GameObject m_effects;
    [SerializeField] protected int m_detonateRange;

    protected IGrid m_grid;
    protected ICell m_cell;

    public void Start()
    {
        m_grid = IGrid.Instance;
        m_cell = m_grid.GetCellFromWorldPos(transform.position);
    }

    protected void DestroyAtCell(ICell cell)
    {
        var unit = GridUtils.GetComponentAtCell<GridUnit>(cell);

        GameObject.Instantiate(m_effects, m_grid.SnapPositionToGrid(cell.GetWorldPos()), Quaternion.identity);

        if (unit == null) return;

        unit.Damage();
    }

    protected void DamageUnitsInArea(List<ICell> area)
    {
        foreach (var cell in area)
        {
            DestroyAtCell(cell);
        }
    }

    public abstract void PlacedBy(IPlayer player);
    public abstract void Detonate();
}
