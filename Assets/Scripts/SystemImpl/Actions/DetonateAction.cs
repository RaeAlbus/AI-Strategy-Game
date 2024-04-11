using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Detonate", order = 1)]
public class DetonateAction : AUnitAction
{
    [SerializeField] private string m_tag = "Placeable";
    private IGrid m_grid;

    public override IEnumerator ActionEnumeration()
    {
        m_grid = IGrid.Instance;

        var move_path = new List<ICell>();
        var cell_ref = new ReferenceContainer<ICell>();

        var event_list = new List<EventQueue.EventEntry>
        {
            // follow target
            new(new SetCameraTargetEvent(() => cell_ref.Value.GetWorldPos()), requeue: false),

            new(new DelayEvent(.5f), requeue: false),

            // do detonation
            new(new DetonateEvent(cell_ref), requeue: false),

            // wait a mo'
            new(new DelayEvent(2f), requeue: false)
        };

        // see ShootAction for why these are in this order
        GameController.Instance.EventQueue.AddSequenceToFront(event_list);

        p_associatedPlayer.SelectTargetInArea(null, 
            (ICell target) =>
            {
                var component = GridUtils.GetComponentAtCell<APlaceable>(target, LayerMask.GetMask("Default"));

                if (component != null)
                {
                    cell_ref.Value = m_grid.GetCellFromWorldPos(component.transform.position);
                    return true;
                }

                return false;
            });

        yield break;
    }

    public override bool CanTakeAction(GridUnit _) => GameObject.FindGameObjectsWithTag(m_tag).Length > 0;
}
