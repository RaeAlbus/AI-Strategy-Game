using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveUnitEvent : AEvent
{
    private readonly ReferenceContainer<GridUnit> m_unitContainer;
    private readonly List<ICell> m_path;
    private readonly float m_moveSpeed;
    private readonly IGrid m_grid;

    private Vector3 m_initialPos;

    private CharacterController m_unitCC;

    private ICell m_prevLog;

    public MoveUnitEvent(ReferenceContainer<GridUnit> unitContainer, List<ICell> path, float speed) : base(true)
    {
        m_unitContainer = unitContainer;
        m_path = path;
        m_moveSpeed = speed;
        m_grid = IGrid.Instance;
    }

    public override IEnumerator Do()
    {
        // if there isn't a CC on a character ordained to move, we don't care.
        if (!m_unitContainer.Value.gameObject.TryGetComponent(out m_unitCC))
        {
            yield break;
        }

        m_initialPos = m_unitCC.transform.position;

        m_prevLog = m_unitContainer.Value.GetCurrentCell();

        int index = 0;

        while (index < m_path.Count)
        {
            var dest = m_path[index].GetWorldPos() + m_grid.GetCellOffset();
            var to_dest = dest - m_unitCC.transform.position;
            to_dest.y = 0f;

            if (to_dest.sqrMagnitude < 0.05f)
            {
                ++index;
                continue;
            }

            m_unitCC.transform.position = Vector3.MoveTowards(m_unitCC.transform.position, dest, Time.deltaTime * m_moveSpeed);
            //m_unitCC.SimpleMove(Vector3.zero);
            //var dir_to_dest = to_dest.normalized;
            //m_unitCC.SimpleMove(dir_to_dest * m_moveSpeed);

            yield return new WaitForEndOfFrame();
        }

        var final_pos = m_path[^1].GetWorldPos() + m_grid.GetCellOffset();
        final_pos.y = m_unitCC.transform.position.y;

        m_unitCC.transform.position = final_pos;

        m_unitContainer.Value.UpdateCell();
    }

    public override void Undo()
    {
        if (m_unitCC == null) return;

        m_unitCC.transform.position = m_initialPos;
        m_unitContainer.Value.SetCell(m_prevLog);
    }
}
