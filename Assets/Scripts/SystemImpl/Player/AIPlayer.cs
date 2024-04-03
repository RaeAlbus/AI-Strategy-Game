using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIPlayer : APlayer
{
    private ICell m_currentlyTargetedCell;

    public override void OnTurnStart()
    {
        foreach (var unit in m_alliedUnits)
        {

        }
    }

    public override void SelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate)
    {
        // technically a stub implementation.
        // I was of the mind that the AI would pick a location, validating it during the decision process.
        // As such, we don't really need to re-evaluate it here since we already know it's good.
        predicate(m_currentlyTargetedCell);
    }

    public override void HandleMoveDestinationSelection(GridUnit for_unit, List<ICell> out_move_path)
    {
        throw new NotImplementedException();
    }
}
