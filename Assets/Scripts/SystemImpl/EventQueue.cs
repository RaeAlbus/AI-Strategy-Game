using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public class EventQueue : MonoBehaviour
{
    public struct EventEntry
    {
        public IEvent Event;
        public bool WasInstant;

        public EventEntry(IEvent e, bool was_instant)
        {
            Event = e;
            WasInstant = was_instant;
        }

        public EventEntry(IEvent e)
        {
            Event = e;
            WasInstant = false;
        }
    }

    private List<EventEntry> m_queue;
    private Coroutine m_coroutine;

    private Stack<EventEntry> m_history;

    private void Awake()
    {
        m_queue = new List<EventEntry>();
        m_history = new Stack<EventEntry>();
    }

    private EventEntry PopEvent()
    {
        var e = m_queue[0];
        m_queue.RemoveAt(0);
        return e;
    }

    private void PushToEnd(EventEntry e)
    {
        m_queue.Add(e);
    }

    private void PushToFront(EventEntry e)
    {
        m_queue.Insert(0, e);
    }

    private IEnumerator IEProcessEvents()
    {
        while (m_queue.Count > 0)
        {
            var ev = PopEvent();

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

            Debug.LogError("SEE TODO!");

            // TODO fix: this doesn't work
            // it has to re-add the event that was just undone to the front of the queue
            // meaning it also has to stop and restart the coroutine.

            // if the event we undid was instant (i.e. not a "phase," like
            // drawing an area), undo the next immediately.
            if (ev.WasInstant)
                Undo();
        }
    }

    public void AddToQueue(IEvent e, bool skip_instantly = false)
    {
        PushToEnd(new EventEntry(e, skip_instantly));

        // funky operator that's basically just "if null do this"
        m_coroutine ??= StartCoroutine(IEProcessEvents());
    }

    public void AddToFront(IEvent e, bool skip_instantly = false)
    {
        PushToFront(new EventEntry(e, skip_instantly));

        // funky operator that's basically just "if null do this"
        m_coroutine ??= StartCoroutine(IEProcessEvents());
    }

    public void AddSequenceToFront(List<EventEntry> sequence)
    {
        sequence.AddRange(m_queue);
        m_queue = sequence;
    }

    public void DoInstantly(IEvent e)
    {
        var enumerator = e.Do();

        while (enumerator.MoveNext());

        m_history.Push(new EventEntry(e, true));
    }
}
