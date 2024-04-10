using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceObjectEvent : AEvent
{
    private GameObject m_prefab;
    private ReferenceContainer<ICell> m_cell;

    public PlaceObjectEvent(GameObject prefab, ReferenceContainer<ICell> cell)
    {
        m_prefab = prefab;
        m_cell = cell;
    }

    public override IEnumerator Do()
    {
        // GameObject.Instantiate(m_prefab)

        yield break;
    }
}
