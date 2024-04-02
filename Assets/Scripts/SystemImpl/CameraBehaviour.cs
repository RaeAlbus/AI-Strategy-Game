using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour
{
    [SerializeField] private float m_lerpSpeed = 0.5f;
    [SerializeField] private Vector3 m_offset;

    private Transform m_tracked;

    private void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, m_tracked.position + m_offset, m_lerpSpeed * Time.deltaTime);
    }

    public Transform GetTracked() => m_tracked;
    public void SetTracked(Transform tracked) => m_tracked = tracked;
}
