using System.Collections;
using UnityEngine;

public class ProcessActionEvent : AEvent
{
    private IPlayer m_associatedPlayer;
    private ReferenceContainer<GridUnit> m_unitContainer;
    private ReferenceContainer<GridUnit.ActionEntry> m_actionContainer;

    private bool m_wasUndone;

    public ProcessActionEvent(IPlayer player, ReferenceContainer<GridUnit> unit_container, ReferenceContainer<GridUnit.ActionEntry> action_container) : base(true)
    {
        m_associatedPlayer = player;
        m_unitContainer = unit_container;
        m_actionContainer = action_container;
    }

    public override IEnumerator Do()
    {
        m_actionContainer.Value.Behavior.SetPlayer(m_associatedPlayer);
        m_actionContainer.Value.Behavior.SetUnit(m_unitContainer.Value);

        // m_unitContainer.Value.DecrementActions();

        --m_actionContainer.Value.ResourcesLeft;

        yield return m_actionContainer.Value.Behavior.ActionEnumeration();
    }

    public override void Undo()
    {
        m_wasUndone = true;
        ++m_actionContainer.Value.ResourcesLeft;
    }
}
