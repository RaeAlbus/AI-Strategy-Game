using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventQueue : MonoBehaviour
{
    public static EventQueue Instance;

    private Queue<IEvent> m_queue;
    private Coroutine m_coroutine;

    private Stack<IEvent> m_history;

    private void Awake()
    {
        if (Instance != null && !Instance.Equals(this)) Destroy(gameObject);

        m_queue = new Queue<IEvent>();
        m_history = new Stack<IEvent>();
    }

    private IEnumerator IEProcessEvents()
    {
        while (m_queue.Count > 0)
        {
            var ev = m_queue.Dequeue();

            ev.Do();

            yield return new WaitUntil(() => ev.IsDone());
        }
    }

    public void Undo()
    {
        if (m_history.Count > 0)
        {
            var ev = m_history.Pop();

            if (ev.CanUndo())
                ev.Undo();
        }
    }

    public void AddToQueue(IEvent e)
    {
        m_queue.Enqueue(e);

        // funky operator that's basically just "if null do this"
        m_coroutine ??= StartCoroutine(IEProcessEvents());
    }
}
