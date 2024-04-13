using System.Collections;
using UnityEngine;

public class PlayUnitAnimEvent : AEvent
{
    private readonly ReferenceContainer<GridUnit> m_unitContainer;
    private readonly string m_unitAnim;

    public PlayUnitAnimEvent(ReferenceContainer<GridUnit> unitContainer, string anim) : base(false)
    {
        m_unitContainer = unitContainer;
        m_unitAnim = anim;
    }

    public override IEnumerator Do()
    {
        if (!m_unitContainer.Value.gameObject.TryGetComponent<Animator>(out var animator)) yield break;

        animator.Play(m_unitAnim);

        yield break;
    }
}
