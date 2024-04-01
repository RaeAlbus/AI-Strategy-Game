using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridUnit : MonoBehaviour
{
    [SerializeField] private int m_mHP = 1; // max hp
    [SerializeField] private int m_hp; // current hp

    [SerializeField] private int m_move = 6;

    [SerializeField] private int m_mActionCount = 1; // max actions
    [SerializeField] private int m_actionCount; // current actions

    private IGrid m_grid;

    private void Start()
    {
        m_hp = m_mHP;
        m_actionCount = m_mActionCount;

        m_grid = IGrid.Instance;

        transform.position = m_grid.SnapPositionToGrid(transform.position);
    }
}
