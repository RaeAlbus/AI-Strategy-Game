using System.Collections;
using System.Collections.Generic;

public class DrawAreaEvent : AEvent
{
    private readonly List<ICell> m_cells;

    public DrawAreaEvent(List<ICell> cells) : base(true) {  m_cells = cells; }

    public override IEnumerator Do()
    {
        GameController.Instance.AreaView.DrawArea(m_cells);

        yield break;
    }

    public override void Undo() => GameController.Instance.AreaView.DumpArea();
}
