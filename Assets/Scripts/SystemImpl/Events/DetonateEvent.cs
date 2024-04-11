using System.Collections;
using UnityEngine;

public class DetonateEvent : AEvent
{
    private readonly ReferenceContainer<ICell> m_detonateAt;

    public DetonateEvent(ReferenceContainer<ICell> detonateAt)
    {
        m_detonateAt = detonateAt;
    }

    public override IEnumerator Do()
    {
        var cell = m_detonateAt.Value;

        var placeable = GridUtils.GetComponentAtCell<APlaceable>(cell, LayerMask.GetMask("Default"));

        placeable.Detonate();

        yield break;
    }
}
