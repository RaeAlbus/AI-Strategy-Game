using System;
using System.Collections;
using UnityEngine;

public class CursorSelectCellEvent : AEvent
{
    private readonly CursorBehaviour m_cursor;

    private readonly Action m_OnCompleted;
    private readonly Func<bool> m_Predicate;

    public CursorSelectCellEvent(CursorBehaviour cursor, Func<bool> predicate, Action on_completion = null) : base(true)
    {
        m_cursor = cursor;
        m_cursor.Selected = null;

        m_OnCompleted = on_completion;
        m_Predicate = predicate;
    }

    public override IEnumerator Do()
    {
        m_cursor.gameObject.SetActive(true);

        yield return new WaitUntil(m_Predicate);

        m_cursor.gameObject.SetActive(false);

        m_OnCompleted?.Invoke();
    }

    public override void Undo()
    {
        m_cursor.gameObject.SetActive(false);

        m_cursor.Selected = null;
    }
}
