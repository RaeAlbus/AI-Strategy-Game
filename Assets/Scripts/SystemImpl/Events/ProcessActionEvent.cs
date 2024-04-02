using System.Collections;
using UnityEngine;

public class ProcessActionEvent : AEvent
{
    private ReferenceContainer<GridUnit.ActionEntry> m_actionContainer;

    public ProcessActionEvent(ReferenceContainer<GridUnit.ActionEntry> actionContainer)
    {
        m_actionContainer = actionContainer;
    }

    public override IEnumerator Do()
    {
        Debug.Log(m_actionContainer.Value.ToString());

        yield break;
    }
}
