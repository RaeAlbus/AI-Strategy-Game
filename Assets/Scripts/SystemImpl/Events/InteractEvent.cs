using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractEvent : AEvent
{
    private readonly IUsable m_usable;

    public InteractEvent(IUsable usable) : base(true)
    {
        m_usable = usable;
    }

    public override IEnumerator Do()
    {
        m_usable.Use();

        yield return new WaitForSeconds(1f);
    }
}
