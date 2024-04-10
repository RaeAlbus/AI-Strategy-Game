using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathtraceToggleEvent : AEvent
{
    private static PathtraceBehaviour m_Pathtrace;
    private static int m_PathtraceInstanceID;

    private readonly bool m_state;


    public PathtraceToggleEvent(bool state, GameObject pathtrace_owner, List<ICell> bound_area = null)
    {
        m_canUndo = true;
        m_state = state;
        
        if (m_Pathtrace == null || m_PathtraceInstanceID != pathtrace_owner.GetInstanceID())
        {
            m_Pathtrace = pathtrace_owner.GetComponent<PathtraceBehaviour>();
            m_PathtraceInstanceID = pathtrace_owner.GetInstanceID();
        }

        m_Pathtrace.SetBoundArea(bound_area);
    }

    public override IEnumerator Do()
    {
        m_Pathtrace.enabled = m_state;

        yield break;
    }

    public override void Undo()
    {
        m_Pathtrace.enabled = !m_state;
    }
}
