using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class AMovePreviewUnitAction : AUnitAction
{
    [SerializeField] private int m_range = 1;

    protected int m_unitID;
    protected ICell m_unitPositionCache;
    protected List<ICell> m_cellCache;

    protected void AssignValuesToCache(GridUnit prospective_unit)
    {
        if (m_unitID != prospective_unit.gameObject.GetInstanceID() || m_cellCache == null || prospective_unit.GetCurrentCell() != m_unitPositionCache)
        {
            m_unitID = prospective_unit.gameObject.GetInstanceID();
            m_unitPositionCache = prospective_unit.GetCurrentCell();

            var start_pos = m_unitPositionCache.GetPos();
            m_cellCache = PathingUtils.FloodCellArea(IGrid.Instance, m_range, (int)start_pos.x, (int)start_pos.y, false);
        }
    }

    public override void TogglePreviewForUnit(GridUnit for_unit, bool preview_state)
    {
        AssignValuesToCache(for_unit);

        IEvent e;

        if (preview_state)
        {
            e = new DrawAreaEvent(m_cellCache);
        }
        else
        {
            e = new DumpAreaEvent();
        }

        GameController.Instance.EventQueue.DoInstantly(e);
    }

    public override bool CanTakeAction(GridUnit prospective_unit)
    {
        AssignValuesToCache(prospective_unit);

        return CanTakeActionPredicate(prospective_unit);
    }

    protected abstract bool CanTakeActionPredicate(GridUnit prospective);
}
