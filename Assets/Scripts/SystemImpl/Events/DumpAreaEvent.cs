using System.Collections;
using System.Collections.Generic;

public class DumpAreaEvent : AEvent
{
    private List<ICell> m_area;

    public DumpAreaEvent() : base(true) { }

    public override IEnumerator Do()
    {
        m_area = GameController.Instance.AreaView.GetDrawnCells();
        GameController.Instance.AreaView.DumpArea();

        yield break;
    }

    public override void Undo()
    {
        GameController.Instance.AreaView.DrawArea(m_area);
    }
}
