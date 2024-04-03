using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Shoot", order = 1)]
public class ShootAction : AUnitAction
{
    [SerializeField] private int m_shootRange = 7;

    // this doesnt gain anything from being an enumeration, really
    // it'll just add events to the queue, really, nothing special.
    public override IEnumerator ActionEnumeration()
    {
        var start_pos = p_associatedUnit.GetCurrentCell().GetPos();
        var cell_area = PathingUtils.FloodCellArea(IGrid.Instance, m_shootRange, (int)start_pos.x, (int)start_pos.y, false);

        var target_ref = new ReferenceContainer<GridUnit>();

        // wait till associated player chooses a valid target in the area
        yield return p_associatedPlayer.IESelectTargetInArea(cell_area, 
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

        // play shoot animation
        // TODO add to queue 

        // transfer camera to target
        GameController.Instance.EventQueue.AddToQueue(new SetCameraTargetEvent(target_ref));

        GameController.Instance.EventQueue.AddToQueue(new DelayEvent(0.75f));

        // damage target
        // this is instantaneous for now, but TODO
        GameController.Instance.EventQueue.AddToQueue(new LambdaEvent(false, () => { target_ref.Value.Damage(); return null; }, null));

        GameController.Instance.EventQueue.AddToQueue(new DelayEvent(1f));

        GameController.Instance.EventQueue.AddToQueue(new DumpAreaEvent());

        // transfer camera?
        

        yield break;
    }
}
