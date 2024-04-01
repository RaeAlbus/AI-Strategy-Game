using System.Collections;

public class DrawMoveAreaEvent : AEvent
{
    private GridUnit m_unit;

    public DrawMoveAreaEvent(GridUnit unit)
    {
        m_unit = unit;
        m_canUndo = true;
    }

    public override IEnumerator Do()
    {
        var cell_pos = m_unit.GetCurrentCell().GetPos();

        var cells = PathingUtils.FloodCellArea(IGrid.Instance, m_unit.GetMove(), (int)cell_pos.x, (int)cell_pos.y);

        GameController.Instance.AreaView.DrawArea(cells);

        yield break;
    }

    public override void Undo() => GameController.Instance.AreaView.DumpArea();
}
