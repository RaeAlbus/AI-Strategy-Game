using System;
using System.Collections;

public class LambdaEvent : AEvent
{
    private readonly Func<IEnumerator> m_do;
    private readonly Action m_undo;

    public LambdaEvent(bool can_undo, Func<IEnumerator> do_l, Action undo_l)
    {
        m_canUndo = can_undo;
        m_do = do_l;
        m_undo = undo_l;
    }

    public override IEnumerator Do()
    {
        yield return m_do.Invoke();
    }

    public override void Undo()
    {
        m_undo();
    }
}
