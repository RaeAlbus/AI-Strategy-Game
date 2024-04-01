using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventQueue : MonoBehaviour
{
    private struct EventEntry
    {
        public IEvent Event;
        public bool WasInstant;

        public EventEntry(IEvent e, bool was_instant)
        {
            Event = e;
            WasInstant = was_instant;
        }
    }

    private Queue<EventEntry> m_queue;
    private Coroutine m_coroutine;

    private Stack<EventEntry> m_history;

    private void Awake()
    {
        m_queue = new Queue<EventEntry>();
        m_history = new Stack<EventEntry>();
    }

    private IEnumerator IEProcessEvents()
    {
        while (m_queue.Count > 0)
        {
            var ev = m_queue.Dequeue();

            m_history.Push(ev);

            yield return ev.Event.Do();
        }
    }

    public void Undo()
    {
        if (m_history.Count > 0)
        {
            var ev = m_history.Pop();

            if (ev.Event.CanUndo())
                ev.Event.Undo();

            // if the event we undid was instant (i.e. not a "phase," like
            // drawing an area), undo the next immediately.
            if (ev.WasInstant)
                Undo();
        }
    }

    public void AddToQueue(IEvent e)
    {
        m_queue.Enqueue(new EventEntry(e, false));

        // funky operator that's basically just "if null do this"
        m_coroutine ??= StartCoroutine(IEProcessEvents());
    }

    public void DoInstantly(IEvent e)
    {
        e.Do();

        m_history.Push(new EventEntry(e, true));
    }
}
