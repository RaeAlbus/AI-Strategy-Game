using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateOccupancyMapEvent : AEvent
{

    private readonly ReferenceContainer<GridUnit> m_unitContainer;

    public UpdateOccupancyMapEvent(ReferenceContainer<GridUnit> unit)
    {
        m_canUndo = false;
        m_unitContainer = unit;
    }

    public override IEnumerator Do()
    {
        yield break;
    }

}
