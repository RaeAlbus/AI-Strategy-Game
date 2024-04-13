using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Shoot", order = 1)]
public class ShootAction : AMovePreviewUnitAction
{
    // this doesnt gain anything from being an enumeration, really
    // it'll just add events to the queue, really, nothing special.
    public override IEnumerator ActionEnumeration()
    {
        AssignValuesToCache(p_associatedUnit); // wasteful to do this again, but the AI doesnt call this so it needs to happen?

        var event_queue = GameController.Instance.EventQueue;

        var start_pos = m_unitPositionCache;
        var cell_area = m_cellCache;

        var target_ref = new ReferenceContainer<GridUnit>();

        // SEE BELOW FOR WHY THE BEHAVIOR IS BEFORE THE SELECTION (tldr it's not)

        var event_sequence = new List<EventQueue.EventEntry>
        {
            new(new SetCameraTargetEvent(() => p_associatedUnit.transform.position), logged: false),

            // play shoot animation
            new(new PlayUnitAnimEvent(p_associatedUnit, UnitAnimations.SHOOT), logged: false),

            new(new DelayEvent(0.65f), logged: false),

            // transfer camera to target
            new(new SetCameraTargetEvent(() => target_ref.Value.transform.position), logged: false),

            new(new DelayEvent(0.5f), logged: false),

            // damage target
            // this is instantaneous for now, but TODO
            new(new LambdaEvent(false, () => { target_ref.Value.Damage(); return null; }, null), logged : false),

            new(new DelayEvent(1f), logged : false),

            new(new DumpAreaEvent(), logged: false)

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
                var component = GridUtils.GetComponentAtCell<GridUnit>(target);

                if (component != null && component.GetAllegiance() != p_associatedUnit.GetAllegiance())
                {
                    target_ref.Value = component;
                    return true;
                }

                return false;
            });

        yield break;
    }

    protected override bool CanTakeActionPredicate(GridUnit prospective)
    {
        return m_cellCache.Any((ICell cell) => ExistsAndNotAllied(prospective, GridUtils.GetComponentAtCell<GridUnit>(cell)));
    }

    private bool ExistsAndNotAllied(GridUnit prospective_unit, GridUnit compared)
    {
        return compared != null && compared.GetAllegiance() != prospective_unit.GetAllegiance();
    }
}
