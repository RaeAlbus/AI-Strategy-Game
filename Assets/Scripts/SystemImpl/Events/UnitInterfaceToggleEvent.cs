using System.Collections;
using UnityEngine;

public class UnitInterfaceToggleEvent : AEvent
{
    private const string UI_TAG = "UIObject";

    private static UnitInterfaceBehaviour m_UnitInterface;

    private ReferenceContainer<GridUnit> m_unitReference;
    private ReferenceContainer<GridUnit.ActionEntry> m_chosenAction;

    public UnitInterfaceToggleEvent(ReferenceContainer<GridUnit> unitReference, ReferenceContainer<GridUnit.ActionEntry> chosenAction) : base(true)
    {
        m_unitReference = unitReference;
        m_chosenAction = chosenAction;

        if (m_UnitInterface == null)
        {
            m_UnitInterface = GameObject.FindGameObjectWithTag(UI_TAG).GetComponent<UnitInterfaceBehaviour>();
            m_UnitInterface.gameObject.SetActive(false);
        }
    }

    public override IEnumerator Do()
    {
        m_UnitInterface.enabled = true;
        m_UnitInterface.InitUnitUI(m_unitReference.Value);

        yield return new WaitUntil(() => m_UnitInterface.GetAction().IsValid());

        m_chosenAction.Value = m_UnitInterface.GetAction();
        m_UnitInterface.enabled = false;
    }

    public override void Undo()
    {
        //Debug.LogError("TODO!");
        //Debug.Break();
        // TODO, but this will probably involve enqueuing the same event again to the front of the queue
        // as well as resetting the current-action 
        m_chosenAction.Value = null;
        m_UnitInterface.enabled = false;
    }
}
