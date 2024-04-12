using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorBehaviour : MonoBehaviour
{
    [SerializeField] private float m_updateDur = 0.1f;

    [HideInInspector] public ICell Selected;

    private IGrid m_grid;

    private Vector2 m_moveDir;
    private Coroutine m_routine;

    private void Start()
    {
        m_grid = IGrid.Instance;

        transform.position = m_grid.SnapPositionToGrid(transform.position);
        transform.localScale *= m_grid.GetCellScale();

        m_routine = StartCoroutine(IECursorUpdate());
    }

    private void OnEnable()
    {
        Selected = null;

        if (m_grid == null) return;

        m_routine = StartCoroutine(IECursorUpdate());
    }

    private void OnDisable()
    {
        if (m_routine != null) StopCoroutine(m_routine);
    }

    // this drops inputs sometimes bc of update cycles but i dont care :)
    public void OnLateralInput(InputAction.CallbackContext context)
    {
        if (!gameObject.activeInHierarchy) return;

        m_moveDir = context.ReadValue<Vector2>();
    }

    public void OnActivateInput(InputAction.CallbackContext context)
    {
        if (!gameObject.activeInHierarchy || !context.performed) return;

        Debug.DrawRay(transform.position, Vector3.up, Color.red, 10f);
        Selected = m_grid.GetCellFromWorldPos(transform.position);
        Debug.DrawRay(Selected.GetWorldPos(), Vector3.up, Color.green, 10f);
    }

    private IEnumerator IECursorUpdate()
    {
        float cell_scale = m_grid.GetCellScale();

        while (true)
        {
            yield return new WaitForSeconds(m_updateDur);

            var n_pos = transform.position + new Vector3(m_moveDir.x * cell_scale, 0f, m_moveDir.y * cell_scale);
            ICell cell;
            if ((cell = m_grid.GetCellFromWorldPos(n_pos)) != null)
            {
                transform.position = m_grid.SnapPositionToGrid(n_pos);
                Vector3 normal = ((Cell)cell).Norm;
                transform.up = normal;
                transform.position += Vector3.up * (cell.GetWorldPos().y - transform.position.y);
            }
                
        }
    }
}
