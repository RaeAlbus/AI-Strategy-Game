using System.Collections;

public class ClearHistoryEvent : AEvent
{
    public ClearHistoryEvent() : base(false) { }

    public override IEnumerator Do()
    {
        GameController.Instance.EventQueue.ClearHistory();

        yield break;
    }
}