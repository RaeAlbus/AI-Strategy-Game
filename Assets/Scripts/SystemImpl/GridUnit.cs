using System;
using UnityEngine;
using UnityEngine.Events;

public class GridUnit : MonoBehaviour
{
    [Serializable]
    public class ActionEntry
    {
        public int ResourcesLeft;
        public string Name;
        public AUnitAction Behavior;

        public ActionEntry(int resources_left, string name, AUnitAction behavior)
        {
            ResourcesLeft = resources_left;
            Name = name;
            Behavior = behavior;
        }

        public bool IsValid() => ResourcesLeft >= 0;

        public static implicit operator ActionEntry(AUnitAction a) => new(a.GetMaxActionResources(), a.GetActionName(), a);
    }

    [SerializeField] private UnityEvent<ICell> OnUnitDeath;
    [SerializeField] private GameObject m_deathEffect;

    [Space(10)]

    [SerializeField] private int m_maxHP = 1; // max hp
    [SerializeField] private int m_hp; // current hp
    [Space(10)]
    [SerializeField] private int m_move = 6;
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

        m_grid = IGrid.Instance;

        transform.position = m_grid.SnapPositionToGrid(transform.position);
        m_currentCell = m_grid.GetCellFromWorldPos(transform.position);

        if (Physics.Raycast(transform.position, Vector3.down, out var hit, 900f))
        {
            var pos = transform.position;
            pos.y = hit.point.y + 2.5f; // 1f comes from 1/2 capsule height, but im too lazy to get the component.
            transform.position = pos;
        }

        m_unitActionEntries = new ActionEntry[m_unitActions.Length];

        int i = 0;
        foreach (AUnitAction action in m_unitActions)
        {
            m_unitActionEntries[i] = new ActionEntry(action.GetMaxActionResources(), action.GetActionName(), action);
            ++i;
        }
    }

    public void Damage()
    {
        m_hp -= 1;

        if (m_hp <= 0)
        {
            OnUnitDeath?.Invoke(m_currentCell);

            GameObject.Instantiate(m_deathEffect, m_currentCell.GetWorldPos() + m_grid.GetCellOffset(), Quaternion.identity);

            Destroy(gameObject);
        } 
    }

    /*
    public void DecrementActions()
    {
        --m_actionCount;
    }

    public bool HasActionsLeft()
    {
        return m_actionCount > 0;
    }
    */

    public int GetAllegiance() => m_allegiance;
    public int GetMove() => m_move;
    public ICell GetCurrentCell()
    {
        m_currentCell = m_grid.GetCellFromWorldPos(transform.position);

        return m_currentCell;
    }

    public ActionEntry[] GetUnitActions() => m_unitActionEntries;

    //TEMP
    
    public override string ToString()
    {
        return gameObject.name;
    }

    public void UpdateCell()
    {
        m_currentCell = m_grid.GetCellFromWorldPos(transform.position);
    }

    public void SetCell(ICell cell) => m_currentCell = cell;
}
