using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    [SerializeField] private float m_lerpSpeed = 0.5f;
    [SerializeField] private Vector3 m_offset;

    private Vector3 m_trackedPosition;
    private Transform m_tracked;

    private void LateUpdate()
    {
        m_trackedPosition = m_tracked != null ? m_tracked.position : m_trackedPosition;

        transform.position = Vector3.Lerp(transform.position, m_trackedPosition + m_offset, m_lerpSpeed * Time.deltaTime);
    }

    public Transform GetTracked() => m_tracked;
    public void SetTracked(Transform tracked) => m_tracked = tracked;
}
