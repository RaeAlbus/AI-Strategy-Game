using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Place", order = 1)]
public class PlaceAction : AMovePreviewUnitAction
{
    [SerializeField] private GameObject m_toInstantiate;

    public override IEnumerator ActionEnumeration()
    {
        var cell_area = m_cellCache;

        var target_ref = new ReferenceContainer<ICell>();

        var event_list = new List<EventQueue.EventEntry>
        {
            // transfer camera to target
            new(new SetCameraTargetEvent(() => target_ref.Value.GetWorldPos()), requeue: false),
            
            // play place animation
            // TODO add to queue 

            // delay
            new(new DelayEvent(0.75f), requeue: false),

            new(new DumpAreaEvent(), requeue: false),

            // interact with cell
            new(new PlaceObjectEvent(m_toInstantiate, target_ref, p_associatedPlayer), requeue: false)
        };

        // see ShootAction for why these are in this order
        GameController.Instance.EventQueue.AddSequenceToFront(event_list);

        p_associatedPlayer.SelectTargetInArea(cell_area,
            (ICell target) =>
            {
                var component = GridUtils.GetComponentAtCell<MonoBehaviour>(target);

                if (component == null)
                {
                    target_ref.Value = target;
                    return true;
                }

                return false;
            });

        yield break;
    }

    protected override bool CanTakeActionPredicate(GridUnit prospective) => m_cellCache.Any((ICell cell) => GridUtils.GetComponentAtCell<MonoBehaviour>(cell) == null);
}
