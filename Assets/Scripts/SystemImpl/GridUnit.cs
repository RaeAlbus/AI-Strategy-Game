using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridUnit : MonoBehaviour
{
    [SerializeField] private int m_maxHP = 1; // max hp
    [SerializeField] private int m_hp; // current hp
    [Space(10)]
    [SerializeField] private int m_move = 6;
    [Space(10)]
    [SerializeField] private int m_maxActionCount = 1; // max actions
    [SerializeField] private int m_actionCount; // current actions
    [Space(10)]
    [SerializeField] private int m_allegiance;
    [Space(10)]
    [SerializeField] private UnitAction[] m_unitActions;

    private IGrid m_grid;
    private ICell m_currentCell;

    private void Start()
    {
        m_hp = m_maxHP;
        m_actionCount = m_maxActionCount;

        m_grid = IGrid.Instance;

        transform.position = m_grid.SnapPositionToGrid(transform.position);
        m_currentCell = m_grid.GetCellFromWorldPos(transform.position);
    }

    public int GetAllegiance() => m_allegiance;
    public int GetMove() => m_move;
    public ICell GetCurrentCell() => m_currentCell;

    public UnitAction[] GetUnitActions() => m_unitActions;
}
