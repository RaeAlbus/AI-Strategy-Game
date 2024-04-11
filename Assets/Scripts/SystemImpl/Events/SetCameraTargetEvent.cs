using System;
using System.Collections;
using UnityEngine;

public class SetCameraTargetEvent : AEvent
{
    private static CameraBehaviour cameraBehaviour;
    private static Transform cameraHook;

    private readonly Func<Vector3> m_posSupplier;
    private readonly Func<Transform> m_transformSupplier;
    private Transform m_target;

    private Transform m_prior;

    public SetCameraTargetEvent()
    {
        m_canUndo = true;

        if (cameraHook == null)
        {
            cameraHook = new GameObject("Camera Hook").transform;
        }

        if (cameraBehaviour == null)
        {
            cameraBehaviour = Camera.main.GetComponent<CameraBehaviour>();
        }
    }

    public SetCameraTargetEvent(Func<Transform> transformSupplier) : this()
    {
        m_transformSupplier = transformSupplier;
    }

    public SetCameraTargetEvent(Func<Vector3> posSupplier) : this()
    {
        m_posSupplier = posSupplier;

        m_target = cameraHook;
    }

    public override IEnumerator Do()
    {
        m_prior = cameraBehaviour.GetTracked();

        // if we have a source of a static position, update the hook to that position
        if (m_posSupplier != null && cameraHook != null) cameraHook.transform.position = m_posSupplier();

        // likewise for transform sources
        if (m_target == null && m_transformSupplier != null) m_target = m_transformSupplier();

        cameraBehaviour.SetTracked(m_target);

        yield break;
    }

    public override void Undo()
    {
        cameraBehaviour.SetTracked(m_prior);
    }
}
