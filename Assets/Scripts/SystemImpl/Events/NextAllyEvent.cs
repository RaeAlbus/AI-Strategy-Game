using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.UI.CanvasScaler;

public class NextAllyEvent : AEvent
{
    private const string UNIT_TAG = "Unit";
    private const string PLACEABLE_TAG = "Placeable";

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

        var units = GameObject.FindGameObjectsWithTag(UNIT_TAG);
        var placeables = GameObject.FindGameObjectsWithTag(PLACEABLE_TAG);

        foreach (var unit in units)
        {
            if (HasAllyActed(unit, out var component))
            {
                pending_unit = component;
                break;
            }
        }

        foreach (var placeable in placeables)
        {
            if (HasAllyActed(placeable, out var component))
            {
                pending_unit = component;
                break;
            }
        }

        if (pending_unit != null) m_player.ProcessUnit(pending_unit);

        yield break;
    }

    private bool HasAllyActed(GameObject unit, out GridUnit component)
    {
        return unit.TryGetComponent<GridUnit>(out component)
                && component.GetAllegiance() == m_player.GetAllegiance()
                && !m_hasActed.Contains(component);
    }
}
