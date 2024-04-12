using UnityEngine;

public class TurretScript : APlaceable
{
    private GridUnit m_unitRep;

    void Awake()
    {
        m_unitRep = GetComponent<GridUnit>();
    }

    public override void PlacedBy(IPlayer player)
    {
        //player.ProcessUnit(m_unitRep);
        m_cell = m_grid.GetCellFromWorldPos(transform.position);
    }

    public override void Detonate()
    {
        var pos = m_cell.GetWorldPos();
        var area = PathingUtils.FloodCellArea(m_grid, m_detonateRange, (int)pos.x, (int)pos.y, false);

        DamageUnitsInArea(area);

        Destroy(gameObject);
    }
}
