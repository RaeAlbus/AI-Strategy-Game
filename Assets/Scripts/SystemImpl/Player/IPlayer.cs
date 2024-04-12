using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayer
{
    int GetAllegiance();
    void OnTurnStart();

    void ProcessUnit(GridUnit unit);
    void SelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate);
    void HandleMoveDestinationSelection(GridUnit for_unit, List<ICell> out_move_path);
}
