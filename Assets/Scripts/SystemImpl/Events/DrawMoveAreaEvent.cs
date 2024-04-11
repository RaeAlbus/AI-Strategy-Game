using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawMoveAreaEvent : AEvent
{
    private ReferenceContainer<GridUnit> m_unit;
    private List<ICell> m_outputCells;

    public DrawMoveAreaEvent(ReferenceContainer<GridUnit> unit, List<ICell> output_cells)
    {
        m_unit = unit;
        m_canUndo = true;

        m_outputCells = output_cells;
    }

    public override IEnumerator Do()
    {
        var cell_pos = m_unit.Value.GetCurrentCell().GetPos();

        var cells = PathingUtils.FloodCellArea(IGrid.Instance, m_unit.Value.GetMove(), (int)cell_pos.x, (int)cell_pos.y, true, true);

        m_outputCells.AddRange(cells);

        GameController.Instance.AreaView.DrawArea(cells);

        yield break;
    }

    public override void Undo() => GameController.Instance.AreaView.DumpArea();
}
