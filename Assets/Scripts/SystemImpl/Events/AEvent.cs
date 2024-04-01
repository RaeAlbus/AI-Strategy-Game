public abstract class AEvent : IEvent
{
    protected bool m_canUndo;
    protected bool m_isDone;

    public abstract void Do();

    public virtual void Undo() 
    {
        // pass
    }

    public bool IsDone() => m_isDone;
    public bool CanUndo() => m_canUndo;
}
