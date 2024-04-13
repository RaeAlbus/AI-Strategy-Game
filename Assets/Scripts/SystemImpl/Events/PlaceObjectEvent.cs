using System.Collections;
using UnityEngine;

public class PlaceObjectEvent : AEvent
{
    private readonly GameObject m_prefab;
    private readonly ReferenceContainer<ICell> m_cell;
    private readonly IPlayer m_player;

    public PlaceObjectEvent(GameObject prefab, ReferenceContainer<ICell> cell, IPlayer player) : base(false)
    {
        m_prefab = prefab;
        m_cell = cell;
        m_player = player;
    }

    public override IEnumerator Do()
    {
        var go = GameObject.Instantiate(m_prefab, m_cell.Value.GetWorldPos() + IGrid.Instance.GetCellOffset(), Quaternion.identity);

        if (go.TryGetComponent<APlaceable>(out var component))
        {
            component.Start(); // to ensure init happens
            component.PlacedBy(m_player);
        }

        yield return new WaitForSeconds(1f);
    }
}
