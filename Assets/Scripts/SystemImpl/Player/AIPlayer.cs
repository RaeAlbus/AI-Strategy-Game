using System;
using System.Collections.Generic;
using UnityEngine;

public class AIPlayer : APlayer
{
    private ICell m_currentlyTargetedCell;

    public override void OnTurnStart()
    {
        foreach (var unit in m_alliedUnits)
        {
            if (unit == null) continue;

            ProcessUnit(unit);
        }

        p_eventQueue.AddToQueue(new NextTurnEvent());
    }

    public override void ProcessUnit(GridUnit unit)
    {
        p_eventQueue.AddToQueue(new SetCameraTargetEvent(() => unit.transform.position));

        var unit_actions = unit.GetUnitActions();

        var valid_actions = new List<GridUnit.ActionEntry>();

        for (int i = 0; i < unit_actions.Length; ++i)
        {
            if (unit_actions[i].Behavior.CanTakeAction(unit))
            {
                valid_actions.Add(unit_actions[i]);
            }
        }

        p_eventQueue.AddToQueue(new DelayEvent(0.25f));

        p_eventQueue.AddToQueue(new ProcessActionEvent(this, unit, valid_actions[UnityEngine.Random.Range(0, valid_actions.Count)]));

        p_eventQueue.AddToQueue(new UpdateOccupancyMapEvent(unit));
    }

    public override void SelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate)
    {
        m_currentlyTargetedCell = null;
        // technically a stub implementation.
        // I was of the mind that the AI would pick a location, validating it during the decision process.
        // As such, we don't really need to re-evaluate it here since we already know it's good.

        // STUB (cheats, always targets the player)

        var go = GameObject.FindGameObjectsWithTag("Unit");
        var gop = GameObject.FindGameObjectsWithTag("Placeable");

        foreach (var g in go)
        {
            if (g.TryGetComponent<GridUnit>(out var component) && area.Contains(component.GetCurrentCell()) && component.GetAllegiance() != GetAllegiance())
            {
                m_currentlyTargetedCell = component.GetCurrentCell();
                break;
            }
        }

        if (m_currentlyTargetedCell == null)
        {
            foreach (var g in gop)
            {
                if (g.TryGetComponent<GridUnit>(out var component) && area.Contains(component.GetCurrentCell()) && component.GetAllegiance() != GetAllegiance())
                {
                    m_currentlyTargetedCell = component.GetCurrentCell();
                    break;
                }
            }
        }

        predicate(m_currentlyTargetedCell);
    }

    public override void HandleMoveDestinationSelection(GridUnit for_unit, List<ICell> out_move_path)
    {
        // var cell_pos = for_unit.GetCurrentCell().GetPos();

        // var cells = PathingUtils.FloodCellArea(IGrid.Instance, for_unit.GetMove(), (int)cell_pos.x, (int)cell_pos.y);

        var start_cell = for_unit.GetCurrentCell();
        var sc_pos = start_cell.GetPos();

        //ICell dest_cell;
        //do
        //{
        //    dest_cell = cells[UnityEngine.Random.Range(0, cells.Count)];
        //} while (dest_cell != null && GridHelpers.GetComponentAtCell<GridUnit>(dest_cell));

        BlackboardComponent bc = for_unit.gameObject.GetComponent<BlackboardComponent>();

        BlackBoardLocal lb = bc.myBlackboard;

        print(lb);

        var dest_pos = lb.selectDestination(for_unit);
        var cells = PathingUtils.FloodCellArea(IGrid.Instance, for_unit.GetMove(), (int)sc_pos.x, (int)sc_pos.y, true, true);

        out_move_path.Add(start_cell);
        out_move_path.AddRange(PathingUtils.AStar(IGrid.Instance, (int)sc_pos.x, (int)sc_pos.y, (int)dest_pos.x, (int)dest_pos.y, cells));
    }
}
