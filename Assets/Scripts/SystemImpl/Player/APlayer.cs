using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class APlayer : MonoBehaviour, IPlayer
{
    private const string UNIT_TAG = "Unit";

    [SerializeField] protected int m_allegiance;

    protected List<GridUnit> m_alliedUnits;
    protected EventQueue p_eventQueue;

    protected virtual void Awake()
    {
        var unit_objects = GameObject.FindGameObjectsWithTag(UNIT_TAG);

        m_alliedUnits = new();

        foreach (var unit in unit_objects)
        {
            if (unit.TryGetComponent<GridUnit>(out var component) && component.GetAllegiance() == m_allegiance)
            {
                m_alliedUnits.Add(component);
            }
        }
    }
    protected virtual void Start()
    {
        p_eventQueue = GameController.Instance.EventQueue;
    }

    public int GetAllegiance() => m_allegiance;

    public abstract void OnTurnStart();
    public abstract void ProcessUnit(GridUnit unit);
    public abstract void SelectTargetInArea(List<ICell> area, Func<ICell, bool> predicate);
    public abstract void HandleMoveDestinationSelection(GridUnit for_unit, List<ICell> out_move_path);
}
