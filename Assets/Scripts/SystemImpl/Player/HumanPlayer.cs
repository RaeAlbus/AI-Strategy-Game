using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class HumanPlayer : APlayer
{
    [SerializeField] private CursorBehaviour m_cursor;
    [SerializeField] private float m_moveSpeed = 10f;

    private EventQueue m_eventQueue;
    private IGrid m_grid;

    // hacky, but needed. Otherwise, the reference isn't properly passed into the event.
    private ReferenceContainer<GridUnit> m_selectedUnit;
    private ReferenceContainer<GridUnit.ActionEntry> m_action;

    private void Awake()
    {
        m_cursor.gameObject.SetActive(false);
        m_selectedUnit = new ReferenceContainer<GridUnit>();
        m_action = new ReferenceContainer<GridUnit.ActionEntry>();
    }

    private void Start()
    {
        m_eventQueue = GameController.Instance.EventQueue;
        m_grid = IGrid.Instance;
    }

    public override void OnTurnStart()
    {
        // focus camera on cursor
        m_eventQueue.AddToQueue(new SetCameraTargetEvent(m_cursor.transform));

        // show cursor and select a cell that has an allied unit
        m_eventQueue.AddToQueue(new CursorSelectCellEvent(m_cursor, IsAllySelectedPredicate));

        // draw the move area for that unit
        // alternative would be to make this AddToQueue a DoInstantly lambda in the CursorSelectCallEvent's
        // OnCompleted field. It would be a little more cursed, but then I wouldn't need to use a ReferenceContainer.
        var cell_list = new List<ICell>();
        m_eventQueue.AddToQueue(new DrawMoveAreaEvent(m_selectedUnit, cell_list), true);

        // activate cursor pathtrailing
        m_eventQueue.AddToQueue(new PathtraceToggleEvent(true, m_cursor.gameObject, cell_list), true);

        // TODO make sure you cant move onto an enemy unit's tile.
        // you can move through them, just not on them.
        Debug.LogWarning("TODO!");

        // get move destination
        var move_path = new List<ICell>();
        m_eventQueue.AddToQueue(
            new CursorSelectCellEvent(
                m_cursor, 
                () => m_cursor.Selected != null && cell_list.Contains(m_cursor.Selected),
                () => move_path.AddRange(m_cursor.GetComponent<PathtraceBehaviour>().GetPath())));

        m_eventQueue.AddToQueue(new PathtraceToggleEvent(false, m_cursor.gameObject), true);

        // follow unit
        m_eventQueue.AddToQueue(new SetCameraTargetEvent(m_selectedUnit));

        // do move action
        m_eventQueue.AddToQueue(new MoveUnitEvent(m_selectedUnit, move_path, m_moveSpeed));

        // clear move area
        m_eventQueue.AddToQueue(new DumpAreaEvent());

        // open UI for unit
        m_eventQueue.AddToQueue(new UnitInterfaceToggleEvent(m_selectedUnit, m_action));

        // process action chosen
        m_eventQueue.AddToQueue(new ProcessActionEvent(this, m_selectedUnit, m_action));

        m_eventQueue.AddToQueue(new NextTurnEvent());
    }

    private bool IsAllySelectedPredicate()
    {
        if (m_cursor.Selected == null) return false;

        var component = GridHelpers.GetGridUnitAtCell(m_cursor.Selected);

        if (component != null && component.GetAllegiance() == m_allegiance)
        {
            m_selectedUnit.Value = component;
            return true;
        }

        return false;
    }


    // idk if this should be here (or in the GameController). Whatever.
    public void OnBackInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            m_eventQueue.Undo();
        }
    }

    public override IEnumerator IESelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate)
    {
        // draw area
        m_eventQueue.AddToQueue(new DrawAreaEvent(area));

        // focus camera
        m_eventQueue.AddToQueue(new SetCameraTargetEvent(m_cursor.transform));

        // cursor select area
        m_eventQueue.AddToQueue(
            new CursorSelectCellEvent(
                m_cursor,
                () => m_cursor.Selected != null && predicate(m_cursor.Selected) && area.Contains(m_cursor.Selected)));

        m_eventQueue.AddToFront(new DumpAreaEvent());

        // the "valid selection" predicate handles keeping track of the reference, so we're done here.

        yield break;
    }
}
