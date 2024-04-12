using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateOccupancyMapEvent : AEvent
{

    private readonly ReferenceContainer<GridUnit> m_unitContainer;
    private BlackboardComponent blackboardComponent;
    private Vector3 m_initialPos;

    public UpdateOccupancyMapEvent(ReferenceContainer<GridUnit> unit)
    {
        m_canUndo = false;
        m_unitContainer = unit;
    }

    public override IEnumerator Do()
    {
        blackboardComponent = m_unitContainer.Value.gameObject.GetComponent<BlackboardComponent>();
        blackboardComponent.UpdateBlackboard();
        yield break;
    }

}
