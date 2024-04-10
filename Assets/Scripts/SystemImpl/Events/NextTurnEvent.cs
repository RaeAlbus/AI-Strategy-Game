using System.Collections;

public class NextTurnEvent : AEvent
{
    public NextTurnEvent() 
    {
        m_canUndo = false;
    }

    public override IEnumerator Do()
    {
        GameController.Instance.NextPhase();

        yield break;
    }
}