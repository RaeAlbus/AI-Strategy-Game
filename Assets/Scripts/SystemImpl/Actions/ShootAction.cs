using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Shoot", order = 1)]
public class ShootAction : AUnitAction
{
    [SerializeField] private int m_shootRange = 7;

    private int m_unitID;
    private ICell m_unitPositionCache;
    private List<ICell> m_cellCache;

    // this doesnt gain anything from being an enumeration, really
    // it'll just add events to the queue, really, nothing special.
    public override IEnumerator ActionEnumeration()
    {
        var event_queue = GameController.Instance.EventQueue;

        var start_pos = p_associatedUnit.GetCurrentCell().GetPos();
        var cell_area = PathingUtils.FloodCellArea(IGrid.Instance, m_shootRange, (int)start_pos.x, (int)start_pos.y, false);

        var target_ref = new ReferenceContainer<GridUnit>();

        // SEE BELOW FOR WHY THE BEHAVIOR IS BEFORE THE SELECTION (tldr it's not)

        var event_sequence = new List<EventQueue.EventEntry>
        {
            // play shoot animation
            // TODO add to queue 

            // transfer camera to target
            new(new SetCameraTargetEvent(target_ref)),

            new(new DelayEvent(0.75f)),

            // damage target
            // this is instantaneous for now, but TODO
            new(new LambdaEvent(false, () => { target_ref.Value.Damage(); return null; }, null)),

            new(new DelayEvent(1f), true),

            new(new DumpAreaEvent())

            // transfer camera?
        };

        event_queue.AddSequenceToFront(event_sequence);

        // wait till associated player chooses a valid target in the area
        // this is done AFTER adding the sequence to the front so the events added by this
        // method call are added FURTHER in front.
        //
        // cursed, i know.
        p_associatedPlayer.SelectTargetInArea(cell_area,
            (ICell target) =>
            {
                var component = GridHelpers.GetGridUnitAtCell(target);

                if (component != null && component.GetAllegiance() != p_associatedUnit.GetAllegiance())
                {
                    target_ref.Value = component;
                    return true;
                }

                return false;
            });

        yield break;
    }

    public override void TogglePreviewForUnit(GridUnit for_unit, bool preview_state)
    {
        AssignValuesToCache(for_unit);

        IEvent e;

        if (preview_state)
        {
            e = new DrawAreaEvent(m_cellCache);
        }
        else
        {
            e = new DumpAreaEvent();
        }

        GameController.Instance.EventQueue.DoInstantly(e);
    }

    public override bool CanTakeAction(GridUnit prospective_unit)
    {
        AssignValuesToCache(prospective_unit);

        return m_cellCache.Any((ICell cell) => ExistsAndNotAllied(prospective_unit, GridHelpers.GetGridUnitAtCell(cell)));
    }

    // fills in the cache values if they need to be updated
    private void AssignValuesToCache(GridUnit prospective_unit)
    {
        if (m_unitID != prospective_unit.gameObject.GetInstanceID() || m_cellCache == null || prospective_unit.GetCurrentCell() != m_unitPositionCache)
        {
            m_unitID = prospective_unit.gameObject.GetInstanceID();
            m_unitPositionCache = prospective_unit.GetCurrentCell();

            var start_pos = m_unitPositionCache.GetPos();
            m_cellCache = PathingUtils.FloodCellArea(IGrid.Instance, m_shootRange, (int)start_pos.x, (int)start_pos.y, false);
        }
    }

    private bool ExistsAndNotAllied(GridUnit prospective_unit, GridUnit compared)
    {
        return compared != null && compared.GetAllegiance() != prospective_unit.GetAllegiance();
    }
}
