using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class EventQueue : MonoBehaviour
{
    public struct EventEntry
    {
        public IEvent Event;
        public bool PassThrough;

        public EventEntry(IEvent e, bool pass_through)
        {
            Event = e;
            PassThrough = pass_through;
        }

        public EventEntry(IEvent e)
        {
            Event = e;
            PassThrough = true;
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

            yield return ev.Event.Do();

            m_history.Push(ev);
        }
    }

    public void Undo()
    {
        // DebugQueue();
        if (m_history.Count > 0)
        {
            var ev = m_history.Pop();

            // if this is a blocking event, exit early
            if (!ev.PassThrough)
                return;

            if (ev.Event.CanUndo())
                ev.Event.Undo();

            Debug.Log(ev.Event.GetType() + " " + (ev.Event.CanUndo() ? " was undone" : " wasn't undone"));

            // TODO fix: this doesn't work
            // it has to re-add the event that was just undone to the front of the queue
            // meaning it also has to stop and restart the coroutine.
        }
    }

    public void AddToQueue(IEvent e, bool pass_through = true)
    {
        PushToEnd(new EventEntry(e, pass_through));

        // funky operator that's basically just "if null do this"
        m_coroutine ??= StartCoroutine(IEProcessEvents());
    }

    public void AddToFront(IEvent e, bool pass_through = true)
    {
        PushToFront(new EventEntry(e, pass_through));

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

        m_history.Push(new EventEntry(e));
    }

    public void ClearHistory()
    {
        m_history.Clear();
    }

    private void DebugQueue()
    {
        var builder = new StringBuilder();

        foreach (var e in m_queue)
        {
            builder
                .Append(e.Event.GetType())
                .Append(',')
                .Append(e.PassThrough)
                .Append('\n');
        }

        Debug.Log(builder.ToString());
    }
}
