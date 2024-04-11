using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JammerScript : APlaceable
{
    // DELETE THIS
    private class EnemyAIStub : MonoBehaviour 
    { 
        public void OnEnter() { Debug.Log("entered"); }
        public void OnExit() { Debug.Log("exited"); }
    }

    [SerializeField] private int m_range = 5;

    public override void PlacedBy(IPlayer player)
    {
        // a jammer is a targetable gridunit, but it's not a controllable character
        // as such, we don't register it with the placing player.

        transform.position = m_grid.SnapPositionToGrid(transform.position);
        transform.localScale = (m_grid.GetCellScale() / 5f) * (2 * m_range + 1) * Vector3.one;

        m_cell = m_grid.GetCellFromWorldPos(transform.position);
    }

    public override void Detonate()
    {
        var pos = m_cell.GetPos();
        var area = PathingUtils.FloodCellArea(m_grid, m_detonateRange, (int)pos.x, (int)pos.y, false);

        var colls = GetComponents<SphereCollider>();
        foreach (var coll in colls) { coll.enabled = false; }

        DamageUnitsInArea(area);

        Destroy(gameObject);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Unit") && other.TryGetComponent<EnemyAIStub>(out var component))
        {
            component.OnEnter();
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Unit") && other.TryGetComponent<EnemyAIStub>(out var component))
        {
            component.OnExit();
        }
    }
}
