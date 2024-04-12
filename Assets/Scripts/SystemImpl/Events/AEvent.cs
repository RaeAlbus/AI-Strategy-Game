using System.Collections;

public abstract class AEvent : IEvent
{
    protected bool m_canUndo;

    public AEvent(bool canUndo) => m_canUndo = canUndo;

    public abstract IEnumerator Do();

    public virtual void Undo() 
    {
        // pass
    }

    public bool CanUndo() => m_canUndo;
}
