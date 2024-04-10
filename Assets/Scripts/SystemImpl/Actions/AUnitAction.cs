using System.Collections;
using UnityEngine;

// [CreateAssetMenu(fileName = "UnitAction", menuName = "ScriptableObjects/Generic", order = 1)]
public abstract class AUnitAction : ScriptableObject
{
    [SerializeField] protected string p_actionName;
    [SerializeField] protected int p_maxActionResources;

    protected IPlayer p_associatedPlayer;
    protected GridUnit p_associatedUnit;

    public abstract bool CanTakeAction(GridUnit prospective_unit);
    public abstract IEnumerator ActionEnumeration();

    public virtual void TogglePreviewForUnit(GridUnit unit, bool preview_state)
    {
        // pass
    }

    public void SetPlayer(IPlayer player) => p_associatedPlayer = player;
    public void SetUnit(GridUnit unit) => p_associatedUnit = unit;
    public string GetActionName() => p_actionName;
    public int GetMaxActionResources() => p_maxActionResources;
}
