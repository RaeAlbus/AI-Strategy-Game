using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextAllyEvent : AEvent
{
    private const string UNIT_TAG = "Unit";

    private readonly ReferenceContainer<GridUnit> m_actedAlly;
    private readonly List<GridUnit> m_hasActed;
    private readonly IPlayer m_player;

    public NextAllyEvent(IPlayer player, ReferenceContainer<GridUnit> acted_ally, List<GridUnit> has_acted) : base(false)
    {
        m_player = player;
        m_actedAlly = acted_ally;
        m_hasActed = has_acted;
    }

    public override IEnumerator Do()
    {
        m_hasActed.Add(m_actedAlly);

        GridUnit pending_unit = null;

        var unit_objects = GameObject.FindGameObjectsWithTag(UNIT_TAG);
        foreach (var unit in unit_objects)
        {
            if (unit.TryGetComponent<GridUnit>(out var component)
                && component.GetAllegiance() == m_player.GetAllegiance()
                && !m_hasActed.Contains(component))
            {
                pending_unit = component;
                break;
            }
        }

        if (pending_unit != null) m_player.ProcessUnit(pending_unit);

        yield break;
    }
}
