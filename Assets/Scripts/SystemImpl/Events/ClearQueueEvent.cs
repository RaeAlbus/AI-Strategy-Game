using System.Collections;

public class ClearQueueEvent : AEvent
{
    public ClearQueueEvent() : base(false) { }

    public override IEnumerator Do()
    {
        GameController.Instance.EventQueue.ClearQueue();

        yield break;
    }
}
