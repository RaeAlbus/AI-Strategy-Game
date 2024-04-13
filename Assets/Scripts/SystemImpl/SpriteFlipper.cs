using UnityEngine;

public class SpriteFlipper : MonoBehaviour
{
    private SpriteRenderer m_renderer;
    private Vector3 m_previousPosition;

    private void Awake()
    {
        m_renderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        m_renderer.flipX = (m_previousPosition - transform.position).x <= 0f;

        m_previousPosition = transform.position;
    }
}
