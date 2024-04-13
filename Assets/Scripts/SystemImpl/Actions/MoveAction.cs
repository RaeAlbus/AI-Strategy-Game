using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Move", order = 1)]
public class MoveAction : AUnitAction
{
    [SerializeField] private float m_moveSpeed = 25f;

    public override IEnumerator ActionEnumeration()
    {
        var move_path = new List<ICell>();

        var event_list = new List<EventQueue.EventEntry>
        {
            // follow unit
            new(new SetCameraTargetEvent(() => p_associatedUnit.transform), logged: false),

            new(new PlayUnitAnimEvent(p_associatedUnit, UnitAnimations.WALK), logged: false),

            // do move action
            new(new MoveUnitEvent(p_associatedUnit, move_path, m_moveSpeed), logged: false),

            new(new PlayUnitAnimEvent(p_associatedUnit, UnitAnimations.IDLE), logged: false),

            // clear move area
            new(new DumpAreaEvent(), logged: false)
        };

        // see ShootAction for why these are in this order
        GameController.Instance.EventQueue.AddSequenceToFront(event_list);

        p_associatedPlayer.HandleMoveDestinationSelection(p_associatedUnit, move_path);

        yield break;
    }

    public override bool CanTakeAction(GridUnit _)
    {
        // the only limiting feature to move is having enough actions, which is
        // a separate predicate checked before this one.
        return true;
    }
}
