using System.Collections;

public class NextTurnEvent : AEvent
{
    public NextTurnEvent() : base(false) { }

    public override IEnumerator Do()
    {
        GameController.Instance.NextPhase();

        GameController.Instance.EventQueue.ClearHistory();

        yield break;
    }
}