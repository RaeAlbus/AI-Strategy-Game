using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateOccupancyMapEvent : AEvent
{

    private readonly ReferenceContainer<GridUnit> m_unitContainer;
    private CharacterController m_unitCC;
    private Vector3 m_initialPos;

    public UpdateOccupancyMapEvent(ReferenceContainer<GridUnit> unit)
    {
        m_canUndo = false;
        m_unitContainer = unit;
    }

    public override IEnumerator Do()
    {
        m_unitCC = m_unitContainer.Value.gameObject.GetComponent<CharacterController>();
        m_initialPos = m_unitCC.transform.position;
        
        RaycastHit hit;
        float maxDistance = 10f;

        // Raycast in all directions
        for (float angle = 0; angle < 360; angle += 45)
        {
            Vector3 direction = Quaternion.Euler(0, angle, 0) * m_unitCC.transform.forward;
            if (Physics.Raycast(m_initialPos, direction, out hit, maxDistance))
            {
                // Update occupancy map based on the hit position
                Vector2Int hitPos = new Vector2Int(Mathf.RoundToInt(hit.point.x), Mathf.RoundToInt(hit.point.z));
                //AIBlackboard.Instance.UpdateOccupancyMap(hitPos, true); // Update occupancy map, assuming the tile is occupied
            }
        }
        yield break;
    }

}
