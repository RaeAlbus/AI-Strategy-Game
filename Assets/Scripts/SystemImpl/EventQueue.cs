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
        public bool Requeue;

        public EventEntry(IEvent e, bool pass_through, bool requeue)
        {
            Event = e;
            PassThrough = pass_through;
            Requeue = requeue;
        }

        public EventEntry(IEvent e, bool requeue)
        {
            Event = e;
            PassThrough = true;
            Requeue = requeue;
        }

        public EventEntry(IEvent e)
        {
            Event = e;
            PassThrough = true;
            Requeue = true;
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
        Debug.Log("Starting with " + m_queue[0].Event.GetType());

        while (m_queue.Count > 0)
        {
            var ev = PopEvent();

            Debug.Log("Popped " + ev.Event.GetType());
            m_history.Push(ev);

            yield return ev.Event.Do();
        }
    }

    public void Undo()
    {
        Debug.LogWarning("New Undo");

        if (m_coroutine != null)
        {
            StopCoroutine(m_coroutine);
            m_coroutine = null;
        }

        DebugQueue();

        bool first_pop = true;

        while (m_history.Count > 0)
        {
            var ev = m_history.Pop();

            /*if (!first_pop && !ev.PassThrough)
            {
                break;
            */

            if (ev.Event.CanUndo())
            {
                ev.Event.Undo();

                if (ev.Requeue)
                {
                    Debug.LogWarning("Requeued " + ev.Event.GetType());
                    PushToFront(ev);
                }

                if (!first_pop && !ev.PassThrough)
                {
                    break;
                }

                first_pop = false;
            }
        }

        m_coroutine = StartCoroutine(IEProcessEvents());
    }

    public void AddToQueue(IEvent e, bool pass_through = true, bool requeue = true)
    {
        PushToEnd(new EventEntry(e, pass_through, requeue));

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

        m_history.Push(new EventEntry(e, requeue: false));
    }

    public void ClearHistory()
    {
        m_history.Clear();
    }

    private void DebugQueue()
    {
        var builder = new StringBuilder("Queue: \n");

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
