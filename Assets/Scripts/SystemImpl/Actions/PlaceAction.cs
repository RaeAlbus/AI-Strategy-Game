using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Place", order = 1)]
public class PlaceAction : AMovePreviewUnitAction
{
    public override IEnumerator ActionEnumeration()
    {
        var cell_area = m_cellCache;

        var useable_ref = new ReferenceContainer<AUsable>();

        var event_list = new List<EventQueue.EventEntry>
        {
            // transfer camera to target
            new(new SetCameraTargetEvent(useable_ref.Value.GetCell().GetWorldPos())),
            
            // play interact animation
            // TODO add to queue 

            // delay
            new(new DelayEvent(0.75f)),

            // interact with cell
            // new(new InteractEvent((AUsable)useable_ref)),

            new(new DelayEvent(1f), true),

            new(new DumpAreaEvent())

            // transfer camera?
        };

        // see ShootAction for why these are in this order
        GameController.Instance.EventQueue.AddSequenceToFront(event_list);

        p_associatedPlayer.SelectTargetInArea(cell_area,
            (ICell target) =>
            {
                var component = GridHelpers.GetComponentAtCell<AUsable>(target);

                if (component != null)
                {
                    useable_ref.Value = component;
                    return true;
                }

                return false;
            });

        yield break;
    }

    protected override bool CanTakeActionPredicate(GridUnit prospective) => m_cellCache.Any((ICell cell) => GridHelpers.GetComponentAtCell<MonoBehaviour>(cell) == null);
}
