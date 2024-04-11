using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawAreaEvent : AEvent
{
    private readonly List<ICell> m_cells;

    public DrawAreaEvent(List<ICell> cells)
    {
        m_cells = cells;
    }

    public override IEnumerator Do()
    {
        GameController.Instance.AreaView.DrawArea(m_cells);

        yield break;
    }

    public override void Undo() => GameController.Instance.AreaView.DumpArea();
}
