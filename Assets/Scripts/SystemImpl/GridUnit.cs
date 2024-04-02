using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridUnit : MonoBehaviour
{
    public struct ActionEntry
    {
        public int ResourcesLeft;
        public string Name;
        public Func<IEnumerator> Behavior;

        public ActionEntry(int resources_left, string name, Func<IEnumerator> behavior)
        {
            ResourcesLeft = resources_left;
            Name = name;
            Behavior = behavior;
        }

        public bool IsValid() => ResourcesLeft >= 0;
    }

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
    [SerializeField] private AUnitAction[] m_unitActions;
    private ActionEntry[] m_unitActionEntries;

    private IGrid m_grid;
    private ICell m_currentCell;

    private void Start()
    {
        m_hp = m_maxHP;
        m_actionCount = m_maxActionCount;

        m_grid = IGrid.Instance;

        transform.position = m_grid.SnapPositionToGrid(transform.position);
        m_currentCell = m_grid.GetCellFromWorldPos(transform.position);

        int i = 0;
        foreach (AUnitAction action in m_unitActions)
        {
            m_unitActionEntries[i] = new ActionEntry(action.GetMaxActionResources(), action.GetActionName(), action.ActionEnumeration);
        }
    }

    public int GetAllegiance() => m_allegiance;
    public int GetMove() => m_move;
    public ICell GetCurrentCell() => m_currentCell;

    public ActionEntry[] GetUnitActions() => m_unitActionEntries;
}
