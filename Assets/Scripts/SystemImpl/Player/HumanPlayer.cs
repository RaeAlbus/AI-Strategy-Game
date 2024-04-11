using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HumanPlayer : APlayer
{
    [SerializeField] private CursorBehaviour m_cursor;
    [SerializeField] private GridUnit.ActionEntry m_freeAction;

    // hacky, but needed. Otherwise, the reference isn't properly passed into the event.
    private ReferenceContainer<GridUnit> m_selectedUnit;
    private ReferenceContainer<GridUnit.ActionEntry> m_action;

    private List<GridUnit> m_hasActedThisTurn;
    private bool m_canUndo;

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
        if (m_cursor.Selected == null) return false;

        var component = GridUtils.GetComponentAtCell<GridUnit>(m_cursor.Selected);

        if (component != null && component.GetAllegiance() == m_allegiance && !m_hasActedThisTurn.Contains(component))
        {
            m_selectedUnit.Value = component;
            return true;
        }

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
            new(new ClearHistoryEvent(), pass_through: false, requeue: true),

            // focus camera
            new(new SetCameraTargetEvent(() => m_cursor.transform)),
            
            // show cursor and select a cell that has an allied unit
            new(new CursorSelectCellEvent(m_cursor, IsAllySelectedPredicate)),
            
            // handle move
            new(new ProcessActionEvent(this, m_selectedUnit, m_freeAction), pass_through: false, requeue: true),
            
            // open UI for unit
            new(new UnitInterfaceToggleEvent(m_selectedUnit, m_action)),
            
            // process action chosen
            new(new ProcessActionEvent(this, m_selectedUnit, m_action)),

            new(new ClearHistoryEvent(), pass_through: false, requeue: true),

            new(new NextAllyEvent(this, m_selectedUnit, m_hasActedThisTurn), false)
        };

        p_eventQueue.AddSequenceToFront(event_seq);
    }


    public override void SelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate)
    {
        var event_seq = new List<EventQueue.EventEntry>
        {
            // draw area
            new(new DrawAreaEvent(area), requeue: false),

            // focus camera
            new(new SetCameraTargetEvent(() => m_cursor.transform), requeue: false),

            // cursor select area
            new(new CursorSelectCellEvent(
                    m_cursor,
                    () => m_cursor.Selected != null && predicate(m_cursor.Selected) 
                    && (area == null || area.Contains(m_cursor.Selected))), // if there is no constraining area or if we're in it
                    requeue: false), 

            new(new DumpAreaEvent(), requeue: false)
        };

        p_eventQueue.AddSequenceToFront(event_seq);

        // the "valid selection" predicate handles keeping track of the reference, so we're done here.
    }

    public override void HandleMoveDestinationSelection(GridUnit for_unit, List<ICell> out_move_path)
    {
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
            }), requeue: false),

            // draw the move area for that unit
            new(new DrawMoveAreaEvent(for_unit, cell_list), requeue: false),

            // activate cursor pathtrailing
            new(new PathtraceToggleEvent(true, m_cursor.gameObject, cell_list), requeue: false),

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
                    () => out_move_path.AddRange(m_cursor.GetComponent<PathtraceBehaviour>().GetPath())), requeue : false),

            // untoggle pathtrailing
            new(new PathtraceToggleEvent(false, m_cursor.gameObject), requeue: false)
        };

        p_eventQueue.AddSequenceToFront(event_seq);
    }
}
