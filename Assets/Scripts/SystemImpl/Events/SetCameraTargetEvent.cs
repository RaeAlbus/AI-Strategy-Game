using System.Collections;
using UnityEngine;

public class SetCameraTargetEvent : AEvent
{
    private static CameraBehaviour cameraBehaviour;

    private readonly ReferenceContainer<GridUnit> m_unitContainer; // oops, disgusting
    private readonly Transform m_target;

    private Transform m_prior;

    public SetCameraTargetEvent(Transform target)
    {
        m_canUndo = true;
        m_target = target;

        if (cameraBehaviour == null)
        {
            cameraBehaviour = Camera.main.GetComponent<CameraBehaviour>();
        }
    }

    public SetCameraTargetEvent(ReferenceContainer<GridUnit> unit_target) : this((Transform)null) // why is this allowed? tf?
    {
        m_unitContainer = unit_target;
    }

    public override IEnumerator Do()
    {
        m_prior = cameraBehaviour.GetTracked();

        cameraBehaviour.SetTracked(m_target == null ? m_unitContainer.Value.transform : m_target);

        yield break;
    }

    public override void Undo()
    {
        cameraBehaviour.SetTracked(m_prior);
    }
}
