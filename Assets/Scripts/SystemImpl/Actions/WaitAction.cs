using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Wait", order = 1)]
public class WaitAction : AUnitAction
{
    public override IEnumerator ActionEnumeration()
    {
        GameController.Instance.EventQueue.AddToQueue(new DelayEvent(1f), true, false);

        yield break;
    }

    public override bool CanTakeAction(GridUnit prospective_unit)
    {
        return true;
    }
}
