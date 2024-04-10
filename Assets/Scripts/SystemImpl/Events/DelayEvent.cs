using System.Collections;
using UnityEngine;

public class DelayEvent : AEvent
{
    private float m_duration;

    public DelayEvent(float duration)
    {
        m_canUndo = false;

        m_duration = duration;
    }

    public override IEnumerator Do()
    {
        yield return new WaitForSeconds(m_duration);
    }
}
