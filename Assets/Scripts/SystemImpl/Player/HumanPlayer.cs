using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanPlayer : APlayer
{
    [SerializeField] private CursorBehaviour m_cursor;

    private void Awake()
    {
        m_cursor.gameObject.SetActive(false);
    }

    public override void OnTurnStart()
    {
        GameController.Instance.EventQueue.AddToQueue(
            new CursorSelectAllyEvent(m_allegiance, m_cursor, OnAllySelectedCallback));
    }

    private void OnAllySelectedCallback()
    {
        var unit = m_cursor.Selected;

        GameController.Instance.EventQueue.DoInstantly(new DrawMoveAreaEvent(unit));

        // open UI for unit
    }
}
