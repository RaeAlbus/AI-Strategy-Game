using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayer
{
    int GetAllegiance();
    void OnTurnStart();

    IEnumerator IESelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate);
}
