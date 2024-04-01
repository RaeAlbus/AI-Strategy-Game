using System;
using System.Collections;
using UnityEngine;

public class CursorSelectAllyEvent : AEvent
{
    private readonly int m_allegiance;
    private readonly CursorBehaviour m_cursor;

    private readonly Action m_OnCompleted;

    public CursorSelectAllyEvent(int allegiance, CursorBehaviour cursor, Action on_completion)
    {
        m_canUndo = true;
        m_allegiance = allegiance;
        m_cursor = cursor;

        m_OnCompleted = on_completion;
    }

    public override IEnumerator Do()
    {
        m_cursor.gameObject.SetActive(true);

        yield return new WaitUntil(AllySelectedPredicate);

        m_cursor.gameObject.SetActive(false);

        m_OnCompleted.Invoke();
    }

    public override void Undo() => m_cursor.Selected = null;

    private bool AllySelectedPredicate()
    {
        var unit = m_cursor.Selected;

        return unit != null && unit.GetAllegiance() == m_allegiance;
    }
}
