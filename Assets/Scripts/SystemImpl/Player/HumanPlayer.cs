using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HumanPlayer : APlayer
{
    [SerializeField] private CursorBehaviour m_cursor;
    [SerializeField] private GridUnit.ActionEntry m_freeAction;
    [SerializeField] private float m_scaledSpeed = 4f;

    // hacky, but needed. Otherwise, the reference isn't properly passed into the event.
    private ReferenceContainer<GridUnit> m_selectedUnit;
    private ReferenceContainer<GridUnit.ActionEntry> m_action;

    private List<GridUnit> m_hasActedThisTurn;
    private bool m_canUndo;
    private bool m_pendingSelection;

    protected override void Awake()
    {
        base.Awake();

        m_cursor.gameObject.SetActive(false);
        m_selectedUnit = new ReferenceContainer<GridUnit>();
        m_action = new ReferenceContainer<GridUnit.ActionEntry>();

        m_hasActedThisTurn = new List<GridUnit>();
    }

    public override void OnTurnStart()
    {
        m_hasActedThisTurn.Clear();
        m_pendingSelection = false;

        int dead_units = 0;
        foreach (var unit in m_alliedUnits)
        {
            if (unit == null)
            {
                ++dead_units;
                continue;
            }
        }

        if (dead_units >= m_alliedUnits.Count)
        {
            Debug.Log("Game Over!");
            return;
        } else
        {
            // if we have someone alive, kick off the "process unit" cycle.
            ProcessUnit(null);
            m_canUndo = true;
        }

        p_eventQueue.AddToQueue(new LambdaEvent(false, () =>
        {
            m_canUndo = false;
            return null;
        }, null));
        p_eventQueue.AddToQueue(new NextTurnEvent());
    }

    private bool IsAllySelectedPredicate()
    {
        // this is the only time we dont care if we're pending a selection.

        if (m_cursor.Selected == null) return false;

        var component = GridUtils.GetComponentAtCell<GridUnit>(m_cursor.Selected);

        if (component != null && component.GetAllegiance() == m_allegiance && !m_hasActedThisTurn.Contains(component))
        {
            m_selectedUnit.Value = component;
            return true;
        }

        m_cursor.Selected = null;

        return false;
    }


    // idk if this should be here (or in the GameController). Whatever.
    public void OnBackInput(InputAction.CallbackContext context)
    {
        if (m_canUndo && context.canceled)
        {
            p_eventQueue.Undo();
        }
    }

    public override void ProcessUnit(GridUnit unit)
    {
        // if processing a new non-null ally, add them
        if (unit != null && !m_alliedUnits.Contains(unit)) m_alliedUnits.Add(unit);

        // a seq add like this is not needed for regular turn-start stuff, but it is needed
        // for allies that spawn in during a turn, like turrets. Otherwise, they'd have their
        // actions pushed to the queue after the NextTurn event, which is incorrect.
        var event_seq = new List<EventQueue.EventEntry>
        {
            new(new ClearHistoryEvent(), pass_through: false, logged: true),

            // focus camera
            new(new SetCameraTargetEvent(() => m_cursor.transform)),
            
            // show cursor and select a cell that has an allied unit
            new(new CursorSelectCellEvent(m_cursor, IsAllySelectedPredicate)),
            
            // handle move
            new(new ProcessActionEvent(this, m_selectedUnit, m_freeAction)),
            // issue comes when you undo a move that was enqueued by an action before all the other action bits
            // have a chance to run; they dont get un-queued, so they stay there and build up as the action is
            // processed over and over.

            // open UI for unit
            new(new UnitInterfaceToggleEvent(m_selectedUnit, m_action), pass_through: false, logged: true),
            
            // process action chosen
            new(new ProcessActionEvent(this, m_selectedUnit, m_action)),

            new(new ClearHistoryEvent(), pass_through: false, logged: true),

            new(new NextAllyEvent(this, m_selectedUnit, m_hasActedThisTurn), false)
        };

        p_eventQueue.AddSequenceToFront(event_seq);
    }


    public override void SelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate)
    {
        m_pendingSelection = true;

        var event_seq = new List<EventQueue.EventEntry>
        {
            // draw area
            new(new DrawAreaEvent(area), logged: false),

            // focus camera
            new(new SetCameraTargetEvent(() => m_cursor.transform), logged: false),

            // cursor select area
            new(new CursorSelectCellEvent(
                    m_cursor,
                    () => m_cursor.Selected != null && predicate(m_cursor.Selected) 
                    && (area == null || area.Contains(m_cursor.Selected))), // if there is no constraining area or if we're in it
                    logged: false), 

            new(new DumpAreaEvent(), logged: false),

            new(new LambdaEvent(true, () => { m_pendingSelection = false;  return null; }, () => m_pendingSelection = true), logged: false)
        };

        p_eventQueue.AddSequenceToFront(event_seq);

        // the "valid selection" predicate handles keeping track of the reference, so we're done here.
    }

    public override void HandleMoveDestinationSelection(GridUnit for_unit, List<ICell> out_move_path)
    {
        m_pendingSelection = true;

        var cell_list = new List<ICell>();
        var event_seq = new List<EventQueue.EventEntry>
        {
            new(new LambdaEvent(true, () => 
            {
                cell_list.Clear();
                out_move_path.Clear();
                return null;
            }, () => {
                cell_list.Clear();
                out_move_path.Clear();
            }), logged: false),

            // draw the move area for that unit
            new(new DrawMoveAreaEvent(for_unit, cell_list), logged: false),

            // activate cursor pathtrailing
            new(new PathtraceToggleEvent(true, m_cursor.gameObject, cell_list), logged: false),

            // get move destination
            new(new CursorSelectCellEvent(
                    m_cursor,
                    () => {
                        if (m_cursor.Selected == null) return false;

                        var at_dest = GridUtils.GetComponentAtCell<GridUnit>(m_cursor.Selected);

                        return
                            cell_list.Contains(m_cursor.Selected)
                            && (at_dest == null || at_dest.Equals(for_unit));
                    },
                    () => out_move_path.AddRange(m_cursor.GetComponent<PathtraceBehaviour>().GetPath())), 
                logged : false),

            // untoggle pathtrailing
            new(new PathtraceToggleEvent(false, m_cursor.gameObject), logged: false),

            new(new LambdaEvent(true, () => { m_pendingSelection = false;  return null; }, () => m_pendingSelection = true), logged: false)
        };

        p_eventQueue.AddSequenceToFront(event_seq);
    }

    public void ToggleTimescale(InputAction.CallbackContext context)
    {
        if (!context.canceled) return;

        if (Time.timeScale <= 1f)
        {
            Time.timeScale = m_scaledSpeed;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void EndTurn(InputAction.CallbackContext context)
    {
        if (!context.canceled || m_pendingSelection || !m_canUndo) return;

        p_eventQueue.Undo();

        // if it's not your turn, you can't end it.
        if (!m_canUndo) return;

        p_eventQueue.DoInstantly(new ClearQueueEvent());

        p_eventQueue.AddToQueue(new LambdaEvent(false, () =>
            {
                m_canUndo = false;
                return null;
            }, null));
        p_eventQueue.AddToQueue(new ClearHistoryEvent());
        p_eventQueue.AddToQueue(new NextTurnEvent());

    }
}
